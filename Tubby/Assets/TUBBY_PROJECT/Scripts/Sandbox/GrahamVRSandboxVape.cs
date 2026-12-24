using Photon.Pun;
using UnityEngine;
using UnityEngine.XR;

namespace GrahamVR
{
	[RequireComponent(typeof(PhotonView))]
	public class GrahamVRSandboxVape : MonoBehaviourPun, IPunObservable
	{
		public Transform mouthpiece;

		public Material smokeMaterial;

		public AudioSource drawSound;

		public AudioSource exhaleSound;

		public float maxDraw;

		public float mouthReach;

		public int maxParticles;

		public Color smokeColour;

		private Rigidbody body;

		private GrahamVRGrabPhysics[] hands;

		private float nextHandSearch;

		private bool drawing;

		private bool atMouth;

		private float inhaled;

		private ParticleSystem smoke;

		private float exhaleUntil;

		private float exhaleRate;

		private int exhaleActor;

		private void Awake()
		{
			// Rebuilt from native code (token 0x06000538, RVA 0x316F718)
			body = GetComponent<Rigidbody>();
			BuildSmoke();
			if (drawSound == null) return;
			drawSound.loop = true;
			drawSound.playOnAwake = false;
			drawSound.volume = 0;
		}

		private void BuildSmoke()
		{
			// Rebuilt from native code (token 0x06000539, RVA 0x316F80C)
			var gameObject = new GameObject("Vape Smoke");
			gameObject.transform.SetParent(transform, false);
			smoke = gameObject.AddComponent<ParticleSystem>();
			smoke.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
			var main = smoke.main;
			main.playOnAwake = false;
			main.loop = true;
			main.simulationSpace = ParticleSystemSimulationSpace.World;
			main.maxParticles = maxParticles;
			main.startLifetime = new ParticleSystem.MinMaxCurve(2.2f, 3.8f);
			main.startSpeed = new ParticleSystem.MinMaxCurve(0.7f, 1.5f);
			main.startSize = new ParticleSystem.MinMaxCurve(0.035f, 0.07f);
			main.startRotation = new ParticleSystem.MinMaxCurve(0f, 6.2831855f);
			main.startColor = smokeColour;
			main.gravityModifier = -0.012f;
			var emission = smoke.emission;
			emission.rateOverTime = 0f;
			var shape = smoke.shape;
			shape.shapeType = ParticleSystemShapeType.Cone;
			shape.angle = 9f;
			shape.radius = 0.008f;
			var limitVelocity = smoke.limitVelocityOverLifetime;
			limitVelocity.enabled = true;
			limitVelocity.dampen = 0.09f;
			limitVelocity.limit = 0.06f;
			var sizeOverLifetime = smoke.sizeOverLifetime;
			sizeOverLifetime.enabled = true;
			sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe[]
			{
				new Keyframe(0f, 1f, 0f, 9f),
				new Keyframe(0.35f, 4.2f),
				new Keyframe(1f, 7.5f)
			}));
			var colorOverLifetime = smoke.colorOverLifetime;
			colorOverLifetime.enabled = true;
			var gradient = new Gradient();
			gradient.SetKeys(new GradientColorKey[]
			{
				new GradientColorKey(Color.white, 0f),
				new GradientColorKey(Color.white, 1f)
			}, new GradientAlphaKey[]
			{
				new GradientAlphaKey(0f, 0f),
				new GradientAlphaKey(1f, 0.06f),
				new GradientAlphaKey(0.55f, 0.4f),
				new GradientAlphaKey(0f, 1f)
			});
			colorOverLifetime.color = gradient;
			var noise = smoke.noise;
			noise.enabled = true;
			noise.strength = 0.07f;
			noise.frequency = 0.6f;
			noise.scrollSpeed = 0.25f;
			noise.quality = ParticleSystemNoiseQuality.Low;
			var rotationOverLifetime = smoke.rotationOverLifetime;
			rotationOverLifetime.enabled = true;
			rotationOverLifetime.z = new ParticleSystem.MinMaxCurve(-0.5f, 0.5f);
			var sheet = smoke.textureSheetAnimation;
			sheet.enabled = true;
			sheet.numTilesX = 2;
			sheet.numTilesY = 2;
			sheet.animation = ParticleSystemAnimationType.WholeSheet;
			sheet.frameOverTime = new ParticleSystem.MinMaxCurve(0f);
			sheet.startFrame = new ParticleSystem.MinMaxCurve(0f, 3.999f);
			var particleRenderer = gameObject.GetComponent<ParticleSystemRenderer>();
			particleRenderer.sharedMaterial = smokeMaterial;
			particleRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
			particleRenderer.receiveShadows = false;
			particleRenderer.sortMode = ParticleSystemSortMode.None;
		}

		private Color Lit()
		{
			// Rebuilt from native code (token 0x0600053A, RVA 0x31701D0)
			return new Color(smokeColour.r * ((GrahamVRSandboxDayNight.World.r > (GrahamVRSandboxDayNight.World.g > GrahamVRSandboxDayNight.World.b ? GrahamVRSandboxDayNight.World.g : GrahamVRSandboxDayNight.World.b) ? GrahamVRSandboxDayNight.World.r : (GrahamVRSandboxDayNight.World.g > GrahamVRSandboxDayNight.World.b ? GrahamVRSandboxDayNight.World.g : GrahamVRSandboxDayNight.World.b)) < 0 ? 0 : ((GrahamVRSandboxDayNight.World.r > (GrahamVRSandboxDayNight.World.g > GrahamVRSandboxDayNight.World.b ? GrahamVRSandboxDayNight.World.g : GrahamVRSandboxDayNight.World.b) ? GrahamVRSandboxDayNight.World.r : (GrahamVRSandboxDayNight.World.g > GrahamVRSandboxDayNight.World.b ? GrahamVRSandboxDayNight.World.g : GrahamVRSandboxDayNight.World.b)) > 1f ? 1f : (GrahamVRSandboxDayNight.World.r > (GrahamVRSandboxDayNight.World.g > GrahamVRSandboxDayNight.World.b ? GrahamVRSandboxDayNight.World.g : GrahamVRSandboxDayNight.World.b) ? GrahamVRSandboxDayNight.World.r : (GrahamVRSandboxDayNight.World.g > GrahamVRSandboxDayNight.World.b ? GrahamVRSandboxDayNight.World.g : GrahamVRSandboxDayNight.World.b)))), smokeColour.g * ((GrahamVRSandboxDayNight.World.r > (GrahamVRSandboxDayNight.World.g > GrahamVRSandboxDayNight.World.b ? GrahamVRSandboxDayNight.World.g : GrahamVRSandboxDayNight.World.b) ? GrahamVRSandboxDayNight.World.r : (GrahamVRSandboxDayNight.World.g > GrahamVRSandboxDayNight.World.b ? GrahamVRSandboxDayNight.World.g : GrahamVRSandboxDayNight.World.b)) < 0 ? 0 : ((GrahamVRSandboxDayNight.World.r > (GrahamVRSandboxDayNight.World.g > GrahamVRSandboxDayNight.World.b ? GrahamVRSandboxDayNight.World.g : GrahamVRSandboxDayNight.World.b) ? GrahamVRSandboxDayNight.World.r : (GrahamVRSandboxDayNight.World.g > GrahamVRSandboxDayNight.World.b ? GrahamVRSandboxDayNight.World.g : GrahamVRSandboxDayNight.World.b)) > 1f ? 1f : (GrahamVRSandboxDayNight.World.r > (GrahamVRSandboxDayNight.World.g > GrahamVRSandboxDayNight.World.b ? GrahamVRSandboxDayNight.World.g : GrahamVRSandboxDayNight.World.b) ? GrahamVRSandboxDayNight.World.r : (GrahamVRSandboxDayNight.World.g > GrahamVRSandboxDayNight.World.b ? GrahamVRSandboxDayNight.World.g : GrahamVRSandboxDayNight.World.b)))), smokeColour.b * ((GrahamVRSandboxDayNight.World.r > (GrahamVRSandboxDayNight.World.g > GrahamVRSandboxDayNight.World.b ? GrahamVRSandboxDayNight.World.g : GrahamVRSandboxDayNight.World.b) ? GrahamVRSandboxDayNight.World.r : (GrahamVRSandboxDayNight.World.g > GrahamVRSandboxDayNight.World.b ? GrahamVRSandboxDayNight.World.g : GrahamVRSandboxDayNight.World.b)) < 0 ? 0 : ((GrahamVRSandboxDayNight.World.r > (GrahamVRSandboxDayNight.World.g > GrahamVRSandboxDayNight.World.b ? GrahamVRSandboxDayNight.World.g : GrahamVRSandboxDayNight.World.b) ? GrahamVRSandboxDayNight.World.r : (GrahamVRSandboxDayNight.World.g > GrahamVRSandboxDayNight.World.b ? GrahamVRSandboxDayNight.World.g : GrahamVRSandboxDayNight.World.b)) > 1f ? 1f : (GrahamVRSandboxDayNight.World.r > (GrahamVRSandboxDayNight.World.g > GrahamVRSandboxDayNight.World.b ? GrahamVRSandboxDayNight.World.g : GrahamVRSandboxDayNight.World.b) ? GrahamVRSandboxDayNight.World.r : (GrahamVRSandboxDayNight.World.g > GrahamVRSandboxDayNight.World.b ? GrahamVRSandboxDayNight.World.g : GrahamVRSandboxDayNight.World.b)))), smokeColour.a);
		}

		private bool HeldByMe(out float trigger, out XRNode node)
		{
			// Rebuilt from native code (token 0x0600053B, RVA 0x317026C)
			trigger = 0f;
			node = XRNode.RightHand;
			if (hands == null || !(!(Time.unscaledTime >= nextHandSearch))) {
				nextHandSearch = Time.unscaledTime + 1f;
				hands = Object.FindObjectsByType<GrahamVRGrabPhysics>(FindObjectsSortMode.None);
			}
			var grahamVRGrabPhysicsArray = hands;
			bool num;
			bool flag;
			if (grahamVRGrabPhysicsArray.Length < 1) {
				flag = false;
			} else {
				var local = 0;
				var local2 = false;
				var num2 = grahamVRGrabPhysicsArray.Length & 0xFFFFFFFF;
				while (true) {
					var grahamVRGrabPhysics = grahamVRGrabPhysicsArray[local];
					if (grahamVRGrabPhysics == null) {
						num = local2;
					} else if (!grahamVRGrabPhysics.isGrabbing) {
						num = local2;
					} else if (grahamVRGrabPhysics.fixedJoint == null) {
						num = local2;
					} else if (grahamVRGrabPhysics.fixedJoint.connectedBody != body) {
						num = local2;
					} else {
						var local3 = (grahamVRGrabPhysics.eh != easyInputs.EasyHand.LeftHand ? 5 : 4);
						var num3 = GrahamVRPCInput.Trigger((XRNode)local3);
						if (!local2 || !(!(num3 > trigger))) {
							trigger = num3;
							node = (XRNode)local3;
							num = true;
						} else {
							num = true;
						}
					}
					if (local + 1 < (int)grahamVRGrabPhysicsArray.Length) {
						local++;
						local2 = num;
						num2 = grahamVRGrabPhysicsArray.Length;
						continue;
					}
					break;
				}
				flag = num;
			}
			return flag;
		}

		private static Vector3 MouthOf(Transform head)
		{
			// Rebuilt from native code (token 0x0600053C, RVA 0x31704A4)
			var position = head.position;
			var forward = head.forward;
			var up = head.up;
			return new Vector3(position.x + forward.x * 0.085f - up.x * 0.075f, position.y + forward.y * 0.085f - up.y * 0.075f, position.z + forward.z * 0.085f - up.z * 0.075f);
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x0600053D, RVA 0x3170538)
			bool num = false;
			float num2;
			bool flag;
			XRNode xrNode = default;
			if (!HeldByMe(out var num3, out xrNode)) {
				if (!(!drawing || !(!PhotonNetwork.InRoom || this.photonView.IsMine))) {
					Finish();
				}
			} else {
				var head = GrahamVR.Company.GrahamVRLocalPlayer.Head;
				flag = false;
				if (head == null) {
					num = false;
					flag = true;
				} else if (mouthpiece == null) {
					atMouth = false;
					if (drawing) {
						Finish();
					}
				} else {
					var position = mouthpiece.position;
					var vector3 = GrahamVRSandboxVape.MouthOf(head);
					num = (position.z - vector3.z) * (position.z - vector3.z) + ((position.x - vector3.x) * (position.x - vector3.x) + (position.y - vector3.y) * (position.y - vector3.y)) < mouthReach * mouthReach;
					flag = true;
				}
				if (flag) {
					var local = num3;
					atMouth = num;
					if (!(local > 0.5f) || !num) {
						if (drawing) {
							Finish();
						}
					} else {
						if (!drawing) {
							inhaled = 0f;
							drawing = true;
							num2 = 0;
						} else {
							num2 = inhaled;
						}
						var deltaTime = Time.deltaTime;
						inhaled = (maxDraw < num2 + deltaTime ? maxDraw : num2 + deltaTime);
						var deviceAtXRNode = InputDevices.GetDeviceAtXRNode(xrNode);
						if (deviceAtXRNode.isValid) {
							deviceAtXRNode.SendHapticImpulse(0, 0.18f, 0.05f);
						}
					}
				}
			}
			if (drawSound == null) {
				Breathe();
				return;
			}
			var volume = drawSound.volume;
			var deltaTime2 = Time.deltaTime;
			drawSound.volume = (!(Mathf.Abs((!drawing ? 0 : 0.55f) - volume) <= deltaTime2 * 4f) ? volume + (!((!drawing ? 0 : 0.55f) - volume >= 0) ? -(deltaTime2 * 4f) : deltaTime2 * 4f) : (!drawing ? 0 : 0.55f));
			if (drawing) {
				if (!drawSound.isPlaying) {
					drawSound.Play();
					Breathe();
					return;
				}
				if (drawing) {
					Breathe();
					return;
				}
			}
			if (!drawSound.isPlaying || !(drawSound.volume <= 0.001f)) {
				Breathe();
				return;
			}
			drawSound.Stop();
			Breathe();
		}

		private void Finish()
		{
			// Rebuilt from native code (token 0x0600053E, RVA 0x317088C)
			var num2 = inhaled;
			var num3 = maxDraw;
			drawing = false;
			atMouth = false;
			inhaled = 0f;
			if (!(num2 > 0.25f)) return;
			int num;
			if (PhotonNetwork.LocalPlayer == null) {
				num = -1;
			} else {
				num = PhotonNetwork.LocalPlayer.ActorNumber;
			}
			if (!PhotonNetwork.InRoom) {
				RPC_Exhale(((num2 / num3) < 0 ? 0 : (num2 / num3 > 1f ? 1f : num2 / num3)), num);
				return;
			}
			var photonView = this.photonView;
			var array = new object[] { ((num2 / num3) < 0 ? 0 : (num2 / num3 > 1f ? 1f : num2 / num3)), num };
			photonView.RPC("RPC_Exhale", RpcTarget.All, array);
		}

		[PunRPC]
		private void RPC_Exhale(float amount, int actor)
		{
			// Rebuilt from native code (token 0x0600053F, RVA 0x3170D3C)
			exhaleActor = actor;
			var time = Time.time;
			var particleSystem = smoke;
			exhaleUntil = (amount < 0 ? 0 : (amount > 1f ? 1f : amount)) * 1.6f + (time + 0.7f); exhaleRate = ((amount < 0 ? 0 : (amount > 1f ? 1f : amount)) < 0 ? 0 : (amount < 0 ? 0 : (amount > 1f ? 1f : amount))) * 36f + 22f;
			if (!(particleSystem == null || smoke.isPlaying)) {
				smoke.Play();
			}
			if (exhaleSound == null) return;
			exhaleSound.pitch = UnityEngine.Random.Range(0.94f, 1.06f);
			exhaleSound.volume = ((amount < 0 ? 0 : (amount > 1f ? 1f : amount)) < 0 ? 0 : (amount < 0 ? 0 : (amount > 1f ? 1f : amount))) * 0.45000002f + 0.35f;
			exhaleSound.Play();
		}

		private bool Source(out Vector3 pos, out Vector3 dir)
		{
			// Rebuilt from native code (token 0x06000540, RVA 0x3170EEC)
			pos = Vector3.zero;
			dir = Vector3.forward;
			GrahamVR.Networking.GrahamVRNetworkPlayer playerByActorId;
			Transform head;
			if (PhotonNetwork.LocalPlayer == null || exhaleActor == PhotonNetwork.LocalPlayer.ActorNumber || exhaleActor < 0) {
				head = GrahamVR.Company.GrahamVRLocalPlayer.Head;
			} else {
				var manager = GrahamVR.Networking.GrahamVRNetworkManager.Manager;
				if (manager == null) {
					playerByActorId = null;
				} else {
					playerByActorId = manager.GetPlayerByActorId(exhaleActor);
				}
				if (playerByActorId == null) {
					head = null;
				} else {
					head = playerByActorId.Head;
				}
			}
			var flag = head == null;
			float x;
			float y;
			float z;
			if (!flag) {
				var vector3 = GrahamVRSandboxVape.MouthOf(head);
				pos = vector3;
				var forward = head.forward;
				var up = head.up;
				var local = (forward.x - up.x * 0.12f) * (forward.x - up.x * 0.12f) + (forward.y - up.y * 0.12f) * (forward.y - up.y * 0.12f);
				if (!(Mathf.Sqrt((forward.z - up.z * 0.12f) * (forward.z - up.z * 0.12f) + local) > 1e-05f)) {
					x = Vector3.zero.x;
					y = Vector3.zero.y;
					z = Vector3.zero.z;
				} else {
					var local2 = (forward.x - up.x * 0.12f) / Mathf.Sqrt((forward.z - up.z * 0.12f) * (forward.z - up.z * 0.12f) + local);
					var local3 = (forward.y - up.y * 0.12f) / Mathf.Sqrt((forward.z - up.z * 0.12f) * (forward.z - up.z * 0.12f) + local);
					var local4 = (forward.z - up.z * 0.12f) / Mathf.Sqrt((forward.z - up.z * 0.12f) * (forward.z - up.z * 0.12f) + local);
					x = local2;
					y = local3;
					z = local4;
				}
				dir = new Vector3(x, y, z);
			}
			return !flag;
		}

		private void Breathe()
		{
			// Rebuilt from native code (token 0x06000541, RVA 0x3170AA8)
			if (smoke == null) return;
			var emission = smoke.emission;
			if (Time.time < exhaleUntil && Source(out var pos, out var dir))
			{
				smoke.transform.SetPositionAndRotation(pos, Quaternion.LookRotation(dir));
				emission.rateOverTime = exhaleRate * Mathf.Lerp(0.25f, 1f, Mathf.Clamp01((exhaleUntil - Time.time) / 0.6f));
				var main = smoke.main;
				main.startColor = Lit();
				return;
			}
			emission.rateOverTime = 0f;
			if (!smoke.isPlaying) return;
			if (smoke.particleCount != 0) return;
			if (!(Time.time > exhaleUntil + 0.5f)) return;
			smoke.Stop();
		}

		public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
		{
			// Rebuilt from native code (token 0x06000542, RVA 0x3171254)
			if (!stream.IsWriting) {
				drawing = (bool)stream.ReceiveNext();
				return;
			}
			stream.SendNext((object)drawing);
		}

		public void TestExhale(float amount)
		{
			// Rebuilt from native code (token 0x06000543, RVA 0x31712F0)
			RPC_Exhale(amount, -1);
		}

		public GrahamVRSandboxVape()
		{
			// Rebuilt from native code (token 0x06000544, RVA 0x31712F8)
			maxParticles = 140;
			maxDraw = 4f; mouthReach = 0.16f;
			smokeColour = new Color(1f, 1f, 1f, 0.34f);
		}
	}
}
