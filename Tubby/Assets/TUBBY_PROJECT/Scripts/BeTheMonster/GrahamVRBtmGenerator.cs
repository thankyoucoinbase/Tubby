using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace GrahamVR.BTM
{
	public class GrahamVRBtmGenerator : MonoBehaviour
	{
		public string mapId;

		public int index;

		[Header("Parts (set by Tools > Tubby > BTM > Place Generators)")]
		public Transform wheel;

		public Renderer statusLight;

		public TMP_Text label;

		[Header("Crank")]
		public float degreesToFinish;

		public float wheelMass;

		public float turnsToStart;

		public int catchPercent;

		public float autoSeconds;

		public float assistTorque;

		public bool anyDirection;

		[Header("Audio")]
		public AudioClip crankLoop;

		public AudioClip startUp;

		public AudioClip runLoop;

		[Range(0f, 1f)]
		public float volume;

		public static readonly List<GrahamVRBtmGenerator> All;

		private Rigidbody rb;

		private Vector3 axisLocal;

		private Vector3 centreLocal;

		private Vector3 axisW;

		private Vector3 centreW;

		private Vector3 refDirW;

		private float lastMeasured;

		private float localDegrees;

		private float spinVisual;

		private float crankSpeed;

		private float nextWrite;

		private float nextHandSearch;

		private int shownPercent;

		private int lastSentPercent;

		private bool wasDone;

		private bool held;

		private int lastShared;

		private double localAutoStart;

		private Vector3 wheelLocalPos;

		private Quaternion wheelLocalRot;

		private new HingeJoint hingeJoint;

		private GrahamVRGrabPhysics[] hands;

		private GrahamVRGrabPhysics holder;

		private AudioSource crankSrc;

		private AudioSource runSrc;

		private AudioSource oneShot;

		private MaterialPropertyBlock lightBlock;

		private static readonly Color Red;

		private static readonly Color Green;

		private static readonly Color Amber;

		public string Key
		{
			get
			{
				// Rebuilt from native code (token 0x06000D29, RVA 0x2FFBCB0)
				return "gen_" + mapId + "_" + index.ToString();
			}
		}

		public int Percent { get; private set; }

		public bool Done
		{
			get
			{
				// Rebuilt from native code (token 0x06000D2C, RVA 0x2FFBD44)
				return Percent > 99;
			}
		}

		private double Now
		{
			get
			{
				// Rebuilt from native code (token 0x06000D33, RVA 0x2FFD638)
				if (!Photon.Pun.PhotonNetwork.InRoom) {
					return Time.timeAsDouble;
				}
				return Photon.Pun.PhotonNetwork.Time;
			}
		}

		private double AutoStart
		{
			get
			{
				// Rebuilt from native code (token 0x06000D34, RVA 0x2FFD6B4)
				if (!Photon.Pun.PhotonNetwork.InRoom) {
					return localAutoStart;
				}
				return GrahamVRBtmRoundProps.GenAutoStart(this.Key);
			}
		}

		public bool Running
		{
			get
			{
				// Rebuilt from native code (token 0x06000D35, RVA 0x2FFD75C)
				bool flag;
				if (!(this.AutoStart > 0)) {
					flag = false;
				} else {
					flag = Percent < 100;
				}
				return flag;
			}
		}

		private void OnEnable()
		{
			// Rebuilt from native code (token 0x06000D2D, RVA 0x2FFBD54)
			if (!GrahamVRBtmGenerator.All.Contains(this)) {
				GrahamVRBtmGenerator.All.Add(this);
			}
		}

		private void OnDisable()
		{
			// Rebuilt from native code (token 0x06000D2E, RVA 0x2FFBE78)
			GrahamVRBtmGenerator.All.Remove(this);
		}

		public static bool AllDone(string map)
		{
			// Rebuilt from native code (token 0x06000D2F, RVA 0x2FFA438)
			int count = 0;
			foreach (GrahamVRBtmGenerator g in All) {
				if (g == null || g.mapId != map) {
					continue;
				}
				if (!g.Done) {
					return false;
				}
				count++;
			}
			return count > 0;
		}

		public static int CountDone(string map, out int total)
		{
			// Rebuilt from native code (token 0x06000D30, RVA 0x2FFBEF8)
			total = 0;
			var local = 0;
			foreach (var current in GrahamVRBtmGenerator.All) {
				if (current == null) {
					continue;
				}
				if (current.mapId != map) {
					continue;
				}
				total = total + 1;
				local = (current.Percent > 99 ? local + 1 : local);
			}
			return local;
		}

		private void Awake()
		{
			// Rebuilt from native code (token 0x06000D31, RVA 0x2FFC0D8)
			crankSrc = Source(true, 8f);
			crankSrc.clip = crankLoop;
			runSrc = Source(true, 14f);
			runSrc.clip = runLoop;
			oneShot = Source(false, 25f);
			lightBlock = new MaterialPropertyBlock();
			if (wheel == null) {
				return;
			}
			HingeJoint existing = wheel.GetComponent<HingeJoint>();
			MeshFilter mf = wheel.GetComponent<MeshFilter>();
			Bounds bounds = (mf != null && mf.sharedMesh != null) ? mf.sharedMesh.bounds : new Bounds(Vector3.zero, Vector3.one * 0.5f);
			if (existing != null) {
				centreLocal = existing.anchor;
				axisLocal = existing.axis.normalized;
			} else {
				centreLocal = bounds.center;
				Vector3 size = bounds.size;
				axisLocal = (size.x <= size.y && size.x <= size.z) ? Vector3.right : (size.y <= size.z ? Vector3.up : Vector3.forward);
			}
			axisW = wheel.TransformDirection(axisLocal).normalized;
			centreW = wheel.TransformPoint(centreLocal);
			refDirW = Vector3.ProjectOnPlane(wheel.TransformDirection(Perp(axisLocal)), axisW).normalized;
			Collider wheelCol = wheel.GetComponent<Collider>();
			if (wheelCol == null) {
				BoxCollider box = wheel.gameObject.AddComponent<BoxCollider>();
				box.center = bounds.center;
				box.size = bounds.size;
				wheelCol = box;
			}
			foreach (Collider c in GetComponentsInChildren<Collider>(true)) {
				if (c != wheelCol) {
					Physics.IgnoreCollision(wheelCol, c, true);
				}
			}
			if (wheel.GetComponent<GrahamVRGrabData>() == null) {
				wheel.gameObject.AddComponent<GrahamVRGrabData>().canGrab = true;
			}
			rb = wheel.GetComponent<Rigidbody>();
			if (rb == null) {
				rb = wheel.gameObject.AddComponent<Rigidbody>();
				rb.useGravity = false;
				rb.mass = wheelMass;
			}
			rb.maxAngularVelocity = 30f;
			rb.mass = wheelMass;
			rb.linearDamping = 0f;
			rb.angularDamping = 0.05f;
			if (existing == null) {
				existing = wheel.gameObject.AddComponent<HingeJoint>();
				existing.anchor = centreLocal;
				existing.axis = axisLocal;
				existing.useLimits = false;
				existing.enablePreprocessing = false;
			}
			hingeJoint = existing;
			wheelLocalPos = transform.InverseTransformPoint(wheel.position);
			wheelLocalRot = Quaternion.Inverse(transform.rotation) * wheel.rotation;
			lastMeasured = Measure();
		}

		private void Start()
		{
			// Rebuilt from native code (token 0x06000D32, RVA 0x2FFCFD4)
			if (wheel == null) return;
			if (rb == null) return;
			var transform = wheel;
			var vector3 = this.transform.TransformPoint(wheelLocalPos);
			var rotation = this.transform.rotation;
			transform.SetPositionAndRotation(vector3, new Quaternion(rotation.x * wheelLocalRot.w + rotation.w * wheelLocalRot.x + rotation.y * wheelLocalRot.z - rotation.z * wheelLocalRot.y, rotation.z * wheelLocalRot.x + (rotation.y * wheelLocalRot.w + rotation.w * wheelLocalRot.y) - rotation.x * wheelLocalRot.z, rotation.x * wheelLocalRot.y + (rotation.z * wheelLocalRot.w + rotation.w * wheelLocalRot.z) - rotation.y * wheelLocalRot.x, rotation.w * wheelLocalRot.w - rotation.x * wheelLocalRot.x - rotation.y * wheelLocalRot.y - rotation.z * wheelLocalRot.z));
			rb.position = wheel.position;
			rb.rotation = wheel.rotation;
			rb.linearVelocity = Vector3.zero;
			rb.angularVelocity = Vector3.zero;
			Rigidbody connectedBody;
			if (hingeJoint == null) {
				connectedBody = null;
			} else {
				connectedBody = hingeJoint.connectedBody;
			}
			if (hingeJoint != null) {
				Object.DestroyImmediate(hingeJoint);
			}
			Physics.SyncTransforms();
			hingeJoint = wheel.gameObject.AddComponent<HingeJoint>();
			hingeJoint.connectedBody = connectedBody;
			hingeJoint.anchor = centreLocal;
			hingeJoint.axis = axisLocal;
			hingeJoint.useLimits = false;
			hingeJoint.enablePreprocessing = false;
			var vector32 = wheel.TransformDirection(axisLocal);
			float z;
			float x;
			float y;
			if (!(Mathf.Sqrt(vector32.z * vector32.z + (vector32.x * vector32.x + vector32.y * vector32.y)) > 1e-05f)) {
				z = Vector3.zero.z;
				x = Vector3.zero.x;
				y = Vector3.zero.y;
			} else {
				z = vector32.z / Mathf.Sqrt(vector32.z * vector32.z + (vector32.x * vector32.x + vector32.y * vector32.y));
				x = vector32.x / Mathf.Sqrt(vector32.z * vector32.z + (vector32.x * vector32.x + vector32.y * vector32.y));
				y = vector32.y / Mathf.Sqrt(vector32.z * vector32.z + (vector32.x * vector32.x + vector32.y * vector32.y));
			}
			var transform2 = wheel;
			axisW = new Vector3(x, y, z);
			var vector33 = transform2.TransformPoint(centreLocal);
			centreW.x = vector33.x;
			centreW.y = vector33.y;
			var transform3 = wheel;
			centreW.z = vector33.z;
			var vector34 = transform3.TransformDirection(GrahamVRBtmGenerator.Perp(axisLocal));
			float x_2;
			float y_2;
			float z_2;
			if (axisW.z * axisW.z + (axisW.x * axisW.x + axisW.y * axisW.y) < Mathf.Epsilon) {
				x_2 = vector34.x;
				y_2 = vector34.y;
				z_2 = vector34.z;
			} else {
				x_2 = vector34.x - axisW.x * (vector34.z * axisW.z + (vector34.x * axisW.x + vector34.y * axisW.y)) / (axisW.z * axisW.z + (axisW.x * axisW.x + axisW.y * axisW.y));
				y_2 = vector34.y - axisW.y * (vector34.z * axisW.z + (vector34.x * axisW.x + vector34.y * axisW.y)) / (axisW.z * axisW.z + (axisW.x * axisW.x + axisW.y * axisW.y));
				z_2 = vector34.z - axisW.z * (vector34.z * axisW.z + (vector34.x * axisW.x + vector34.y * axisW.y)) / (axisW.z * axisW.z + (axisW.x * axisW.x + axisW.y * axisW.y));
			}
			float x_3;
			float y_3;
			float z_3;
			if (!(Mathf.Sqrt(z_2 * z_2 + (x_2 * x_2 + y_2 * y_2)) > 1e-05f)) {
				x_3 = Vector3.zero.x;
				y_3 = Vector3.zero.y;
				z_3 = Vector3.zero.z;
			} else {
				x_3 = x_2 / Mathf.Sqrt(z_2 * z_2 + (x_2 * x_2 + y_2 * y_2));
				y_3 = y_2 / Mathf.Sqrt(z_2 * z_2 + (x_2 * x_2 + y_2 * y_2));
				z_3 = z_2 / Mathf.Sqrt(z_2 * z_2 + (x_2 * x_2 + y_2 * y_2));
			}
			refDirW = new Vector3(x_3, y_3, z_3);
			lastMeasured = Measure();
		}

		private static Vector3 Perp(Vector3 a)
		{
			// Rebuilt from native code (token 0x06000D36, RVA 0x2FFCDC8)
			float z;
			float x;
			float y;
			if (!(Mathf.Abs(a.x) > 0.5f)) {
				z = Vector3.right.z;
				x = Vector3.right.x;
				y = Vector3.right.y;
			} else {
				z = Vector3.up.z;
				x = Vector3.up.x;
				y = Vector3.up.y;
			}
			return new Vector3(x, y, z);
		}

		private AudioSource Source(bool loop, float maxDist)
		{
			// Rebuilt from native code (token 0x06000D37, RVA 0x2FFCCE4)
			var audioSource = this.gameObject.AddComponent<AudioSource>();
			audioSource.playOnAwake = false;
			audioSource.loop = loop;
			audioSource.spatialBlend = 1f;
			audioSource.dopplerLevel = 0;
			audioSource.rolloffMode = AudioRolloffMode.Linear;
			audioSource.minDistance = 1.5f;
			audioSource.maxDistance = maxDist;
			return audioSource;
		}

		private float Measure()
		{
			// Rebuilt from native code (token 0x06000D38, RVA 0x2FFCE6C)
			float z;
			float x;
			float y;
			var vector3 = wheel.TransformDirection(GrahamVRBtmGenerator.Perp(axisLocal));
			if (axisW.z * axisW.z + (axisW.x * axisW.x + axisW.y * axisW.y) < Mathf.Epsilon) {
				z = vector3.z;
				x = vector3.x;
				y = vector3.y;
			} else {
				z = vector3.z - axisW.z * (vector3.z * axisW.z + (vector3.x * axisW.x + vector3.y * axisW.y)) / (axisW.z * axisW.z + (axisW.x * axisW.x + axisW.y * axisW.y));
				x = vector3.x - axisW.x * (vector3.z * axisW.z + (vector3.x * axisW.x + vector3.y * axisW.y)) / (axisW.z * axisW.z + (axisW.x * axisW.x + axisW.y * axisW.y));
				y = vector3.y - axisW.y * (vector3.z * axisW.z + (vector3.x * axisW.x + vector3.y * axisW.y)) / (axisW.z * axisW.z + (axisW.x * axisW.x + axisW.y * axisW.y));
			}
			return Vector3.SignedAngle(refDirW, new Vector3(x, y, z), axisW);
		}

		private GrahamVRGrabPhysics HeldBy()
		{
			// Rebuilt from native code (token 0x06000D39, RVA 0x2FFD78C)
			GrahamVRGrabPhysics grahamVRGrabPhysics = default;
			if (!(!(Time.unscaledTime >= nextHandSearch))) {
				nextHandSearch = Time.unscaledTime + 2f;
				var list = new List<GrahamVRGrabPhysics>();
				var objectsByType = Object.FindObjectsByType<GrahamVRGrabPhysics>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
				for (int local = 0; local < objectsByType.Length; local++) {
					var grahamVRGrabPhysics2 = objectsByType[(int)local];
					if (grahamVRGrabPhysics2.GetComponentInParent<GrahamVR.Networking.GrahamVRNetworkPlayer>() == null) {
						list.Add(grahamVRGrabPhysics2);
					}
				}
				hands = list.ToArray();
			}
			var grahamVRGrabPhysicsArray = hands;
			if (!(grahamVRGrabPhysicsArray.Length < 1)) {
				var local2 = 0;
				var num = grahamVRGrabPhysicsArray.Length & 0xFFFFFFFF;
				while (true) {
					var grahamVRGrabPhysics3 = grahamVRGrabPhysicsArray[local2];
					if (!(grahamVRGrabPhysics3 == null || !grahamVRGrabPhysics3.isGrabbing)) {
						if (grahamVRGrabPhysics3.fixedJoint != null) {
							if (grahamVRGrabPhysics3.fixedJoint.connectedBody == rb) {
								grahamVRGrabPhysics = grahamVRGrabPhysics3;
								return grahamVRGrabPhysics;
							}
						}
					}
					if (local2 + 1 < (int)grahamVRGrabPhysicsArray.Length) {
						local2 = local2 + 1; num = grahamVRGrabPhysicsArray.Length;
						continue;
					}
					break;
				}
			}
			grahamVRGrabPhysics = null;
			return grahamVRGrabPhysics;
		}

		private static bool LocalMayCrank()
		{
			// Rebuilt from native code (token 0x06000D3A, RVA 0x2FFDA90)
			bool flag;
			if (!Photon.Pun.PhotonNetwork.InRoom) {
				flag = true;
				return flag;
			}
			var instance = GrahamVRBtmRoundManager.Instance;
			if (instance == null || !instance.round.active) {
				flag = false;
				return flag;
			}
			return instance.LocalIsSurvivor;
		}

		private void FixedUpdate()
		{
			// Rebuilt from native code (token 0x06000D3B, RVA 0x2FFDB84)
			if (wheel == null) return;
			float num;
			if (rb != null) {
				holder = HeldBy();
				var flag = holder != null;
				if (!(!flag || held)) {
					lastMeasured = Measure();
				}
				held = flag;
				var num2 = Measure();
				var local = num2 - lastMeasured;
				lastMeasured = num2;
				var local2 = ((local + Mathf.Floor(local / 360f) * -360f) < 0 ? 0 : (local + Mathf.Floor(local / 360f) * -360f > 360f ? 360f : local + Mathf.Floor(local / 360f) * -360f)) + -360f;
				var local3 = Mathf.Abs((((local + Mathf.Floor(local / 360f) * -360f) < 0 ? 0 : (local + Mathf.Floor(local / 360f) * -360f > 360f ? 360f : local + Mathf.Floor(local / 360f) * -360f)) > 180f ? local2 : ((local + Mathf.Floor(local / 360f) * -360f) < 0 ? 0 : (local + Mathf.Floor(local / 360f) * -360f > 360f ? 360f : local + Mathf.Floor(local / 360f) * -360f)))) / Time.fixedDeltaTime;
				crankSpeed = crankSpeed + (local3 - crankSpeed) * 0.2f;
				var autoStart = this.AutoStart;
				if (held) {
					if (Percent > 99 || autoStart > 0) {
						return;
					}
					if (GrahamVRBtmGenerator.LocalMayCrank()) {
						var local4 = (!anyDirection ? ((((local + Mathf.Floor(local / 360f) * -360f) < 0 ? 0 : (local + Mathf.Floor(local / 360f) * -360f > 360f ? 360f : local + Mathf.Floor(local / 360f) * -360f)) > 180f ? local2 : ((local + Mathf.Floor(local / 360f) * -360f) < 0 ? 0 : (local + Mathf.Floor(local / 360f) * -360f > 360f ? 360f : local + Mathf.Floor(local / 360f) * -360f))) < 0 ? 0 : (((local + Mathf.Floor(local / 360f) * -360f) < 0 ? 0 : (local + Mathf.Floor(local / 360f) * -360f > 360f ? 360f : local + Mathf.Floor(local / 360f) * -360f)) > 180f ? local2 : ((local + Mathf.Floor(local / 360f) * -360f) < 0 ? 0 : (local + Mathf.Floor(local / 360f) * -360f > 360f ? 360f : local + Mathf.Floor(local / 360f) * -360f)))) : Mathf.Abs((((local + Mathf.Floor(local / 360f) * -360f) < 0 ? 0 : (local + Mathf.Floor(local / 360f) * -360f > 360f ? 360f : local + Mathf.Floor(local / 360f) * -360f)) > 180f ? local2 : ((local + Mathf.Floor(local / 360f) * -360f) < 0 ? 0 : (local + Mathf.Floor(local / 360f) * -360f > 360f ? 360f : local + Mathf.Floor(local / 360f) * -360f)))));
						localDegrees = localDegrees + local4;
						if (!(!(Mathf.Abs((((local + Mathf.Floor(local / 360f) * -360f) < 0 ? 0 : (local + Mathf.Floor(local / 360f) * -360f > 360f ? 360f : local + Mathf.Floor(local / 360f) * -360f)) > 180f ? local2 : ((local + Mathf.Floor(local / 360f) * -360f) < 0 ? 0 : (local + Mathf.Floor(local / 360f) * -360f > 360f ? 360f : local + Mathf.Floor(local / 360f) * -360f)))) > 0.2f))) {
							var local5 = axisW.x * (!((((local + Mathf.Floor(local / 360f) * -360f) < 0 ? 0 : (local + Mathf.Floor(local / 360f) * -360f > 360f ? 360f : local + Mathf.Floor(local / 360f) * -360f)) > 180f ? local2 : ((local + Mathf.Floor(local / 360f) * -360f) < 0 ? 0 : (local + Mathf.Floor(local / 360f) * -360f > 360f ? 360f : local + Mathf.Floor(local / 360f) * -360f))) >= 0) ? -1f : 1f);
							var local6 = axisW.y * (!((((local + Mathf.Floor(local / 360f) * -360f) < 0 ? 0 : (local + Mathf.Floor(local / 360f) * -360f > 360f ? 360f : local + Mathf.Floor(local / 360f) * -360f)) > 180f ? local2 : ((local + Mathf.Floor(local / 360f) * -360f) < 0 ? 0 : (local + Mathf.Floor(local / 360f) * -360f > 360f ? 360f : local + Mathf.Floor(local / 360f) * -360f))) >= 0) ? -1f : 1f);
							var local7 = (!((((local + Mathf.Floor(local / 360f) * -360f) < 0 ? 0 : (local + Mathf.Floor(local / 360f) * -360f > 360f ? 360f : local + Mathf.Floor(local / 360f) * -360f)) > 180f ? local2 : ((local + Mathf.Floor(local / 360f) * -360f) < 0 ? 0 : (local + Mathf.Floor(local / 360f) * -360f > 360f ? 360f : local + Mathf.Floor(local / 360f) * -360f))) >= 0) ? -1f : 1f) * axisW.z;
							rb.AddTorque(new Vector3(local5 * assistTorque, local6 * assistTorque, local7 * assistTorque), ForceMode.Force);
						}
						if (!(local4 > 0.5f) || !(UnityEngine.Random.value < 0.15f)) {
							return;
						}
						GrahamVRBtmGenerator.Buzz(holder, 0.25f, 0.03f);
						return;
					}
				}
				if (!(autoStart > 0) || held) {
					if (held) {
						return;
					}
				} else if (!(Percent > 99)) {
					if (!rb.isKinematic) {
						rb.angularVelocity = new Vector3(axisW.x * 7f, axisW.y * 7f, axisW.z * 7f);
						num = System.Math.Max(crankSpeed, 300f);
						crankSpeed = num;
						return;
					}
					if (held) {
						return;
					}
				}
				if (!(Mathf.Abs(spinVisual) > 0.01f)) {
					return;
				}
				var fixedDeltaTime = Time.fixedDeltaTime;
				var fixedDeltaTime2 = Time.fixedDeltaTime;
				var local8 = (spinVisual < (fixedDeltaTime * -720f) ? fixedDeltaTime * -720f : (spinVisual > (fixedDeltaTime2 * 720f) ? fixedDeltaTime2 * 720f : spinVisual));
				spinVisual = spinVisual - local8;
				if (!rb.isKinematic) {
					var fixedDeltaTime3 = Time.fixedDeltaTime;
					rb.angularVelocity = new Vector3(axisW.x * (local8 / fixedDeltaTime3 * 0.017453292f), axisW.y * (local8 / fixedDeltaTime3 * 0.017453292f), axisW.z * (local8 / fixedDeltaTime3 * 0.017453292f));
					var fixedDeltaTime4 = Time.fixedDeltaTime;
					num = (crankSpeed > (Mathf.Abs(local8) / fixedDeltaTime4) ? crankSpeed : Mathf.Abs(local8) / fixedDeltaTime4);
					crankSpeed = num;
					return;
				}
				var quaternion = Quaternion.AngleAxis(local8, axisW);
				var y = centreW.y;
				var z = centreW.z;
				var rigidbody = rb;
				var x = centreW.x;
				var position = wheel.position;
				var vector3 = quaternion * new Vector3(position.x - centreW.x, position.y - centreW.y, position.z - centreW.z);
				rigidbody.MovePosition(new Vector3(x + vector3.x, y + vector3.y, z + vector3.z));
				rb.MoveRotation(quaternion * wheel.rotation);
				var fixedDeltaTime5 = Time.fixedDeltaTime;
				num = (crankSpeed > (Mathf.Abs(local8) / fixedDeltaTime5) ? crankSpeed : Mathf.Abs(local8) / fixedDeltaTime5);
				crankSpeed = num;
			}
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x06000D3C, RVA 0x2FFE138)
			int progress = GrahamVRBtmRoundProps.GenProgress(Key);
			int shared = Photon.Pun.PhotonNetwork.InRoom ? progress : lastSentPercent;
			if (shared < lastShared) {
				localDegrees = 0f;
				lastSentPercent = shared;
				localAutoStart = 0.0;
			}
			lastShared = shared;
			double autoStart = AutoStart;
			int startAt = catchPercent > 0 ? Mathf.Min(catchPercent, 100) : Mathf.Clamp(Mathf.RoundToInt(turnsToStart * 360f / degreesToFinish * 100f), 1, 100);
			int percent;
			if (autoStart > 0.0) {
				localDegrees = 0f;
				if (shared >= 100) {
					percent = shared;
				} else {
					float t = (float)((Now - autoStart) / Mathf.Max(1f, autoSeconds));
					percent = Mathf.Min(shared + Mathf.FloorToInt((100 - shared) * t), 100);
				}
			} else {
				int steps = Mathf.FloorToInt(localDegrees / degreesToFinish * 100f);
				if (steps < 1 || Time.unscaledTime < nextWrite) {
					percent = shared;
				} else {
					float used = degreesToFinish * steps;
					percent = Mathf.Min(shared + steps, 100);
					lastSentPercent = percent;
					nextWrite = Time.unscaledTime + 0.25f;
					localDegrees -= used / 100f;
					if (percent >= startAt) {
						if (Photon.Pun.PhotonNetwork.InRoom) {
							GrahamVRBtmRoundProps.SetGenAutoStart(Key, percent);
						} else {
							localAutoStart = Time.timeAsDouble;
						}
						GrahamVR.Quests.GrahamVRQuests.Report("generator");
						localDegrees = 0f;
						Buzz(holder, 0.7f, 0.15f);
					} else if (Photon.Pun.PhotonNetwork.InRoom) {
						GrahamVRBtmRoundProps.SetGenProgress(Key, percent);
					}
					lastShared = percent;
				}
			}
			if (percent > Percent && !held && autoStart <= 0.0) {
				spinVisual += degreesToFinish * (percent - Percent) / 100f * 0.25f;
			}
			Percent = percent;
			if (percent != shownPercent) {
				shownPercent = percent;
				if (label != null) {
					label.text = Done ? "<color=#33FF55>100%</color>\n<size=60%>ON</size>" : Percent.ToString() + "%";
					label.color = Done ? Color.white : Color.Lerp(Red, Amber, Percent / 100f);
				}
			}
			if (Done != wasDone) {
				TurnOn(Done);
			}
			wasDone = Done;
			if (statusLight != null) {
				Color c = Done ? Green : ((crankSpeed > 20f && Mathf.Repeat(Time.time * 6f, 1f) < 0.5f) ? Amber : Red);
				lightBlock.SetColor("_Color", c);
				lightBlock.SetColor("_EmissionColor", c * 3f);
				statusLight.SetPropertyBlock(lightBlock);
			}
			if (label != null && Camera.main != null) {
				Vector3 d = label.transform.position - Camera.main.transform.position;
				d.y = 0f;
				if (d.sqrMagnitude > 0.0001f) {
					label.transform.rotation = Quaternion.LookRotation(d);
				}
			}
			if (crankSrc.clip == null) {
				return;
			}
			float k = Done ? 0f : Mathf.Clamp01(crankSpeed / 400f);
			crankSrc.volume = Mathf.MoveTowards(crankSrc.volume, k * volume * 0.7f, Time.deltaTime * 4f);
			crankSrc.pitch = Mathf.Lerp(0.85f, 1.15f, k);
			if (crankSrc.volume > 0.01f && !crankSrc.isPlaying) {
				crankSrc.Play();
			} else if (crankSrc.volume <= 0.01f && crankSrc.isPlaying) {
				crankSrc.Stop();
			}
		}

		private void TurnOn(bool on)
		{
			// Rebuilt from native code (token 0x06000D3D, RVA 0x2FFEC28)
			if (!on) {
				runSrc.Stop();
				return;
			}
			if (startUp != null) {
				oneShot.PlayOneShot(startUp, volume);
			}
			float num;
			if (runSrc.clip != null) {
				runSrc.volume = volume * 0.55f;
				var audioSource = runSrc;
				if (startUp == null) {
					num = 0;
				} else {
					num = System.Math.Min(startUp.length * 0.6f, 1.5f);
				}
				audioSource.PlayDelayed(num);
			}
			GrahamVRBtmGenerator.Buzz(holder, 0.9f, 0.25f);
		}

		private static void Buzz(GrahamVRGrabPhysics h, float a, float t)
		{
			// Rebuilt from native code (token 0x06000D3E, RVA 0x2FFE06C)
			if (h == null) return;
			var deviceAtXRNode = UnityEngine.XR.InputDevices.GetDeviceAtXRNode((h.eh != easyInputs.EasyHand.LeftHand ? UnityEngine.XR.XRNode.RightHand : UnityEngine.XR.XRNode.LeftHand));
			if (!deviceAtXRNode.isValid) return;
			deviceAtXRNode.SendHapticImpulse(0, a, t);
		}

		[ContextMenu("Test: finish this generator")]
		private void TestFinish()
		{
			// Rebuilt from native code (token 0x06000D3F, RVA 0x2FFEDC4)
			localDegrees = degreesToFinish * 1.01f;
		}

		public GrahamVRBtmGenerator()
		{
			// Rebuilt from native code (token 0x06000D40, RVA 0x2FFEDDC)
			mapId = "facility";
			volume = 0.9f;
			turnsToStart = 2f; catchPercent = 15;
			anyDirection = true;
			degreesToFinish = 3600f; wheelMass = 0.5f;
			autoSeconds = 20f; assistTorque = 0.12f;
			shownPercent = -1;
			hands = new GrahamVRGrabPhysics[0];
		}

		static GrahamVRBtmGenerator()
		{
			// Rebuilt from native code (token 0x06000D41, RVA 0x2FFEEAC)
			GrahamVRBtmGenerator.All = new List<GrahamVRBtmGenerator>();
			GrahamVRBtmGenerator.Red = new Color(1f, 0.12f, 0.08f, 1f);
			GrahamVRBtmGenerator.Green = new Color(0.15f, 1f, 0.3f, 1f);
			GrahamVRBtmGenerator.Amber = new Color(1f, 0.7f, 0.1f, 1f);
		}
	}
}
