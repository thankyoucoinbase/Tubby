using Photon.Pun;
using UnityEngine;

namespace GrahamVR
{
	public class GrahamVRLever : MonoBehaviourPun, IPunObservable
	{
		[Header("Set by Tools > Tubby > Add Lever + Gate")]
		public Transform handle;

		[HideInInspector]
		public Vector3 axisLocal;

		public float throwAngle;

		public Vector3 tipLocal;

		[HideInInspector]
		public float grabRadius;

		public bool startDown;

		public bool openWhenDown;

		[Header("Gate")]
		public GrahamVRGate gate;

		[Header("Audio")]
		public AudioClip clunkUp;

		public AudioClip clunkDown;

		public AudioClip moveLoop;

		[Range(0f, 1f)]
		public float volume;

		[Header("Feel")]
		public float snapSpeed;

		public float handleMass;

		private float angle;

		private float netAngle;

		private float angleVel;

		private float lastAngle;

		private Rigidbody rb;

		private Vector3 axisW;

		private Vector3 upDirW;

		private Vector3 pivotW;

		private Quaternion upRotW;

		private Vector3 upPosW;

		private AudioSource oneShots;

		private AudioSource loopSource;

		private GrahamVRGrabPhysics[] hands;

		private float nextHandSearch;

		private GrahamVRGrabPhysics holder;

		private int lastEnd;

		private bool gateSent;

		private bool lastSentDown;

		public bool IsDown { get; private set; }

		private bool Networked
		{
			get
			{
				// Rebuilt from native code (token 0x06000224, RVA 0x310B218)
				return PhotonNetwork.InRoom && photonView != null && photonView.ViewID != 0;
			}
		}

		private bool InControl
		{
			get
			{
				// Rebuilt from native code (token 0x06000225, RVA 0x310B2E8)
				return !Networked || photonView.IsMine;
			}
		}

		private void Awake()
		{
			// Rebuilt from native code (token 0x06000226, RVA 0x310B328)
			oneShots = MakeSource(false);
			if (moveLoop != null)
			{
				loopSource = MakeSource(true);
				loopSource.clip = moveLoop;
			}
			if (handle == null) return;
			pivotW = handle.position;
			upDirW = (handle.TransformPoint(tipLocal) - pivotW).normalized;
			axisW = Vector3.Cross(Vector3.up, upDirW);
			if (axisW.sqrMagnitude < 1e-06f) axisW = transform.right;
			axisW = axisW.normalized;
			throwAngle = Mathf.Clamp((90f - Vector3.Angle(upDirW, Vector3.up)) * 2f, 30f, 160f);
			axisLocal = transform.InverseTransformDirection(axisW);
			upRotW = handle.rotation;
			upPosW = handle.position;
			var col = handle.GetComponent<Collider>();
			if (col == null)
			{
				var box = handle.gameObject.AddComponent<BoxCollider>();
				var filter = handle.GetComponent<MeshFilter>();
				if (filter != null && filter.sharedMesh != null)
				{
					var bounds = filter.sharedMesh.bounds;
					var scale = handle.lossyScale;
					box.center = bounds.center;
					box.size = bounds.size + new Vector3(0.025f / Mathf.Max(0.0001f, Mathf.Abs(scale.x)), 0.025f / Mathf.Max(0.0001f, Mathf.Abs(scale.y)), 0.025f / Mathf.Max(0.0001f, Mathf.Abs(scale.z)));
				}
				col = box;
			}
			var grab = handle.GetComponent<GrahamVRGrabData>();
			if (grab == null) grab = handle.gameObject.AddComponent<GrahamVRGrabData>();
			grab.canGrab = true;
			foreach (var other in GetComponentsInChildren<Collider>(true))
			{
				if (other != col) Physics.IgnoreCollision(col, other, true);
			}
			rb = handle.GetComponent<Rigidbody>();
			if (rb == null) rb = handle.gameObject.AddComponent<Rigidbody>();
			rb.mass = handleMass;
			rb.useGravity = false;
			rb.angularDamping = 6f;
			rb.linearDamping = 2f;
			rb.interpolation = RigidbodyInterpolation.Interpolate;
			SetAngle(throwAngle * 0.5f, true);
			var hinge = handle.gameObject.AddComponent<HingeJoint>();
			hinge.autoConfigureConnectedAnchor = true;
			hinge.anchor = Vector3.zero;
			hinge.axis = handle.InverseTransformDirection(axisW);
			hinge.useLimits = true;
			hinge.limits = new JointLimits { min = throwAngle * -0.5f, max = throwAngle * 0.5f, bounciness = 0f };
			hinge.enablePreprocessing = false;
			IsDown = startDown;
			var start = startDown ? throwAngle : 0f;
			lastAngle = start;
			angle = start;
			netAngle = start;
			SetAngle(start, true);
			rb.isKinematic = true;
			lastEnd = IsDown ? 1 : 0;
		}

		private AudioSource MakeSource(bool loop)
		{
			// Rebuilt from native code (token 0x06000227, RVA 0x310BDF8)
			var source = gameObject.AddComponent<AudioSource>();
			source.playOnAwake = false;
			source.loop = loop;
			source.spatialBlend = 1f;
			source.rolloffMode = AudioRolloffMode.Linear;
			source.minDistance = 1f;
			source.maxDistance = 18f;
			return source;
		}

		private void SetAngle(float a, bool teleport)
		{
			// Rebuilt from native code (token 0x06000228, RVA 0x310BEC0)
			var turn = Quaternion.AngleAxis(a, axisW);
			var pos = pivotW + turn * (upPosW - pivotW);
			var rot = turn * upRotW;
			if (!teleport && rb != null && rb.isKinematic)
			{
				rb.MovePosition(pos);
				rb.MoveRotation(rot);
				return;
			}
			handle.SetPositionAndRotation(pos, rot);
			if (rb == null) return;
			rb.position = pos;
			rb.rotation = rot;
		}

		private float MeasureAngle()
		{
			// Rebuilt from native code (token 0x06000229, RVA 0x310C148)
			return Vector3.SignedAngle(upDirW, handle.TransformPoint(tipLocal) - handle.position, axisW);
		}

		private GrahamVRGrabPhysics HeldBy()
		{
			// Rebuilt from native code (token 0x0600022A, RVA 0x310C1D0)
			if (Time.unscaledTime >= nextHandSearch)
			{
				nextHandSearch = Time.unscaledTime + 2f;
				var list = new System.Collections.Generic.List<GrahamVRGrabPhysics>();
				foreach (var h in Object.FindObjectsByType<GrahamVRGrabPhysics>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
				{
					if (h.GetComponentInParent<GrahamVR.Networking.GrahamVRNetworkPlayer>() == null) list.Add(h);
				}
				hands = list.ToArray();
			}
			foreach (var h in hands)
			{
				if (h != null && h.isGrabbing && h.fixedJoint != null && h.fixedJoint.connectedBody == rb) return h;
			}
			return null;
		}

		private void FixedUpdate()
		{
			// Rebuilt from native code (token 0x0600022B, RVA 0x310C4D8)
			if (handle == null) return;
			if (rb == null) return;
			var grabber = HeldBy();
			if (grabber != null && holder == null && Networked && !photonView.IsMine) photonView.RequestOwnership();
			if (grabber == null && holder != null) IsDown = angle > throwAngle * 0.5f;
			holder = grabber;
			if (holder == null)
			{
				rb.isKinematic = true;
				angle = InControl ? Mathf.MoveTowards(angle, IsDown ? throwAngle : 0f, snapSpeed * Time.fixedDeltaTime) : Mathf.SmoothDamp(angle, netAngle, ref angleVel, 0.06f, float.PositiveInfinity, Time.fixedDeltaTime);
				SetAngle(angle, false);
			}
			else
			{
				angle = Mathf.Clamp(MeasureAngle(), 0f, throwAngle);
				if (angle >= throwAngle * 0.97f) IsDown = true;
				else if (angle <= throwAngle * 0.03f) IsDown = false;
			}
			if (gate != null && (!gateSent || lastSentDown != IsDown))
			{
				lastSentDown = IsDown;
				gateSent = true;
				gate.Target = openWhenDown == IsDown ? 1f : 0f;
			}
			UpdateAudio();
		}

		private static void Buzz(GrahamVRGrabPhysics h, float a, float t)
		{
			// Rebuilt from native code (token 0x0600022C, RVA 0x310CB64)
			if (h == null) return;
			var device = UnityEngine.XR.InputDevices.GetDeviceAtXRNode(h.eh == easyInputs.EasyHand.LeftHand ? UnityEngine.XR.XRNode.LeftHand : UnityEngine.XR.XRNode.RightHand);
			if (!device.isValid) return;
			device.SendHapticImpulse(0u, a, t);
		}

		private void UpdateAudio()
		{
			// Rebuilt from native code (token 0x0600022D, RVA 0x310C858)
			var end = angle >= throwAngle * 0.97f ? 1 : angle <= throwAngle * 0.03f ? 0 : 2;
			if (end != 2 && lastEnd == 2)
			{
				var clip = end == 1 && clunkDown != null ? clunkDown : clunkUp;
				if (clip != null)
				{
					oneShots.pitch = UnityEngine.Random.Range(0.95f, 1.05f);
					oneShots.PlayOneShot(clip, volume);
				}
				Buzz(holder, 0.7f, 0.08f);
			}
			lastEnd = end;
			if (loopSource == null)
			{
				lastAngle = angle;
				return;
			}
			var speed = Mathf.Abs(angle - lastAngle) / Mathf.Max(Time.fixedDeltaTime, 0.0001f);
			var target = end == 2 ? Mathf.Clamp01(speed / 150f) * volume * 0.6f : 0f;
			loopSource.volume = Mathf.MoveTowards(loopSource.volume, target, Time.fixedDeltaTime * 5f);
			if (loopSource.volume > 0.01f && !loopSource.isPlaying) loopSource.Play();
			else if (loopSource.volume <= 0.01f && loopSource.isPlaying) loopSource.Stop();
			lastAngle = angle;
		}

		public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
		{
			// Rebuilt from native code (token 0x0600022E, RVA 0x310CC30)
			if (stream.IsWriting)
			{
				stream.SendNext((short)Mathf.RoundToInt(angle * 100f));
				stream.SendNext(IsDown);
				return;
			}
			netAngle = (short)stream.ReceiveNext() / 100f;
			var down = (bool)stream.ReceiveNext();
			if (holder != null) return;
			IsDown = down;
		}

		public GrahamVRLever()
		{
			// Rebuilt from native code (token 0x0600022F, RVA 0x310CE5C)
			throwAngle = 70f;
			axisLocal = Vector3.right;
			grabRadius = 0.1f;
			openWhenDown = true;
			volume = 0.9f;
			snapSpeed = 300f;
			tipLocal = Vector3.up;
			handleMass = 1.5f;
			hands = new GrahamVRGrabPhysics[0];
			lastEnd = -1;
		}
	}
}
