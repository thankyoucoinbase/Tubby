using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Photon.Pun;
using UnityEngine;
using UnityEngine.XR;

namespace GrahamVR
{
	[RequireComponent(typeof(Rigidbody))]
	public class GrahamVRForklift : MonoBehaviourPun, IPunObservable, GrahamVRDamageable
	{
		[Header("Parts (set by Tools > Tubby > Build Forklift)")]
		public WheelCollider frontLeft;

		[Header("Parts (set by Tools > Tubby > Build Forklift)")]
		public WheelCollider frontRight;

		[Header("Parts (set by Tools > Tubby > Build Forklift)")]
		public WheelCollider rearLeft;

		[Header("Parts (set by Tools > Tubby > Build Forklift)")]
		public WheelCollider rearRight;

		public Transform frontLeftMesh;

		public Transform frontRightMesh;

		public Transform rearLeftMesh;

		public Transform rearRightMesh;

		public Transform steeringWheel;

		public Vector3 steeringAxisLocal;

		public float steeringRadius;

		public Transform forks;

		public float forkMaxLift;

		public Transform driverSeat;

		public float roofHeightLocal;

		public Vector3 centerOfMassLocal;

		[Header("Driving")]
		public float maxSpeed;

		public float maxReverseSpeed;

		public float motorTorque;

		public float brakeTorque;

		public float idleBrakeTorque;

		public float parkBrakeTorque;

		public float maxSteerAngle;

		[Range(0.1f, 1f)]
		public float highSpeedSteer;

		public float steerRate;

		[Header("Stability")]
		public float antiRoll;

		public float uprightAssist;

		public float steeringWheelLock;

		public float forkSpeed;

		public float forkMaxTilt;

		public float forkTiltSpeed;

		public float forkMaxShift;

		public float forkShiftSpeed;

		[Header("Steering wheel (physics)")]
		public float steeringLockDegrees;

		public float steeringWheelMass;

		[Header("Engine")]
		public float engineIdleShutoff;

		[Header("Health")]
		public float maxHealth;

		public float despawnDelay;

		[Header("Respawn (forklifts placed in the scene)")]
		public bool respawnAtStart;

		public float respawnDelay;

		[Header("Tail light (the red strip at the back)")]
		public string tailLightMaterial;

		[ColorUsage(false, true)]
		public Color tailLightOff;

		[ColorUsage(false, true)]
		public Color tailLightOn;

		[ColorUsage(false, true)]
		public Color tailLightReverse;

		public Color tailLightLens;

		public float reverseFlashOffset;

		public float reverseFlashPeriod;

		public float reverseFlashOn;

		[Header("Audio (CC0 recordings in Audio/Forklift)")]
		public AudioClip engineIdle;

		public AudioClip engineRev;

		public AudioClip hydraulics;

		public AudioClip reverseBeep;

		public AudioClip horn;

		[Range(0f, 1f)]
		public float volume;

		private float steer;

		private float rearSteerAngle;

		private bool playerWasKinematic;

		private float throttle;

		private float forkLift;

		private float forkTilt;

		private float forkShift;

		[NonSerialized]
		public float leverLift;

		[NonSerialized]
		public float leverTilt;

		[NonSerialized]
		public float leverShift;

		private bool hornOn;

		private int driverActor;

		private Rigidbody body;

		private float scale;

		private float wheelAngle;

		private Quaternion steeringRest;

		private Quaternion forksRestRot;

		private Vector3 forksRest;

		private float netForkLift;

		private float forkVel;

		private float netSteer;

		private float steerVel;

		private float netForkTilt;

		private float tiltVel;

		private float netForkShift;

		private float shiftVel;

		private float remoteSpeed;

		private Vector3 lastPos;

		private float[] spin;

		private AudioSource idleSrc;

		private AudioSource revSrc;

		private AudioSource hydSrc;

		private AudioSource beepSrc;

		private AudioSource hornSrc;

		private readonly List<Collider> myColliders;

		private Rigidbody wheelBody;

		private GrahamVRGrabData wheelGrab;

		private HingeJoint wheelHinge;

		private float hingeSign;

		private bool wheelWasHeld;

		private Vector3 wheelRefLocal;

		private Vector3 wheelRefRestRoot;

		private Vector3 wheelHomePos;

		private Quaternion wheelHomeRot;

		private GameObject proxy;

		private Rigidbody proxyBody;

		private readonly List<(Transform src, Transform dst)> proxyParts;

		private readonly List<Collider> boxColliders;

		private UnityEngine.Object ignoredRig;

		private float lastActiveTime;

		private float health;

		private bool dead;

		private float lastHitTime;

		private bool placedInScene;

		private Vector3 homePos;

		private Quaternion homeRot;

		private float deadSince;

		private bool hidden;

		private byte life;

		private readonly Dictionary<Renderer, bool> hiddenRenderers;

		private readonly Dictionary<Collider, bool> hiddenColliders;

		private readonly Dictionary<Canvas, bool> hiddenCanvases;

		private Renderer tailRenderer;

		private int tailSlot;

		private MaterialPropertyBlock tailBlock;

		private Color tailGlow;

		private bool tailApplied;

		private bool reversingNow;

		private static readonly int EmissionId;

		private static readonly int ColorId;

		private static GrahamVRForklift localDriving;

		public static Func<bool> LocalMayDrive;

		private bool iDrive;

		private Rigidbody playerBody;

		private GrahamVRContinuousMovementPhysics playerMove;

		private GrahamVRTurn playerTurn;

		private Transform playerHead;

		private Vector3 seatOffsetLocal;

		private Quaternion seatRotOffset;

		[Header("Getting in / out")]
		public float climbTime;

		public float climbArc;

		private bool climbing;

		private bool climbingOut;

		private float climbT;

		private Vector3 climbFrom;

		private Vector3 climbTo;

		private Quaternion climbFromRot;

		private Quaternion climbToRot;

		private bool stepBuzzed;

		private readonly List<Collider> playerColliders;

		private GrahamVRGrabPhysics[] hands;

		private readonly Dictionary<GrahamVRGrabPhysics, float> handAngle;

		private float nextHandSearch;

		private float exitBlockUntil;

		private bool hornWasDown;

		[Header("Seated driver")]
		public float seatedEyeHeight;

		public float seatRaise;

		private static PhysicsMaterial slippery;

		private static readonly List<GrahamVRForklift> allForklifts;

		[Header("Destroyed look")]
		public Texture2D[] destroyedTextures;

		public Color burntTint;

		private float respawnBlockedSince;

		private Quaternion[] meshFix;

		public float enterHoldTime;

		private int lastTick;

		private float hydVol;

		private float prevFork;

		private float prevTilt;

		private float prevShift;

		public bool LocalDriving
		{
			get
			{
				// Rebuilt from native code (token 0x0600059E, RVA 0x3177048)
				return iDrive;
			}
		}

		public bool Occupied
		{
			get
			{
				// Rebuilt from native code (token 0x0600059F, RVA 0x3177050)
				return driverActor != -1;
			}
		}

		public int DriverActor
		{
			get
			{
				// Rebuilt from native code (token 0x060005A0, RVA 0x3177060)
				return driverActor;
			}
		}

		public bool Climbing
		{
			get
			{
				// Rebuilt from native code (token 0x060005A1, RVA 0x3177068)
				return climbing;
			}
		}

		public float Speed
		{
			get
			{
				// Rebuilt from native code (token 0x060005A2, RVA 0x3177070)
				float num;
				if (!this.InControl || body.isKinematic) {
					num = remoteSpeed;
				} else {
					var linearVelocity = body.linearVelocity;
					var forward = this.transform.forward;
					num = linearVelocity.z * forward.z + (linearVelocity.x * forward.x + linearVelocity.y * forward.y);
				}
				return num;
			}
		}

		public float ForkLift
		{
			get
			{
				// Rebuilt from native code (token 0x060005A3, RVA 0x3177140)
				return forkLift;
			}
		}

		public float ForkTilt
		{
			get
			{
				// Rebuilt from native code (token 0x060005A4, RVA 0x3177148)
				return forkTilt;
			}
		}

		public float ForkShift
		{
			get
			{
				// Rebuilt from native code (token 0x060005A5, RVA 0x3177150)
				return forkShift;
			}
		}

		public float Health01
		{
			get
			{
				// Rebuilt from native code (token 0x060005A6, RVA 0x3177158)
				return ((health / (maxHealth < 1f ? 1f : maxHealth)) < 0 ? 0 : ((health / (maxHealth < 1f ? 1f : maxHealth)) > 1f ? 1f : health / (maxHealth < 1f ? 1f : maxHealth)));
			}
		}

		public float LastHitTime
		{
			get
			{
				// Rebuilt from native code (token 0x060005A7, RVA 0x3177188)
				return lastHitTime;
			}
		}

		public bool Dead
		{
			get
			{
				// Rebuilt from native code (token 0x060005A8, RVA 0x3177190)
				return dead;
			}
		}

		public bool EngineOn
		{
			get
			{
				// Rebuilt from native code (token 0x060005A9, RVA 0x3177198)
				if (!dead) {
					return Time.time - lastActiveTime < engineIdleShutoff;
				}
				return false;
			}
		}

		public bool Reversing
		{
			get
			{
				// Rebuilt from native code (token 0x060005AA, RVA 0x31771D4)
				return reversingNow;
			}
		}

		public float Throttle
		{
			get
			{
				// Rebuilt from native code (token 0x060005AB, RVA 0x31771DC)
				return throttle;
			}
		}

		private bool Networked
		{
			get
			{
				// Rebuilt from native code (token 0x060005AD, RVA 0x3177714)
				bool flag;
				if (PhotonNetwork.InRoom) {
					if (this.photonView != null) {
						flag = this.photonView.ViewID != 0;
						return flag;
					}
				}
				flag = false;
				return flag;
			}
		}

		private bool InControl
		{
			get
			{
				// Rebuilt from native code (token 0x060005AE, RVA 0x3177100)
				bool flag;
				if (!this.Networked) {
					flag = true;
				} else {
					flag = this.photonView.IsMine;
				}
				return flag;
			}
		}

		private static PhysicsMaterial Slippery
		{
			get
			{
				// Rebuilt from native code (token 0x060005B1, RVA 0x317901C)
				if (GrahamVRForklift.slippery == null) {
					GrahamVRForklift.slippery = new PhysicsMaterial("Forklift Body (no friction)") { dynamicFriction = 0, staticFriction = 0, bounciness = 0, frictionCombine = PhysicsMaterialCombine.Minimum, bounceCombine = PhysicsMaterialCombine.Minimum };
				}
				return GrahamVRForklift.slippery;
			}
		}

		private bool Respawns
		{
			get
			{
				// Rebuilt from native code (token 0x060005C1, RVA 0x317CD48)
				if (!placedInScene) {
					return false;
				}
				return respawnAtStart;
			}
		}

		public float EnterProgress { get; private set; }

		public static event Action<GrahamVRForklift, Vector3> Exploded;

		private static byte PackSigned(float v)
		{
			// Rebuilt from native code (token 0x0600059A, RVA 0x31768C0)
			double local;
			double num;
			var num2 = (double)(v * 127f);
			var num3 = System.Math.Truncate(num2);
			var num4 = num2 - System.Math.Truncate(num2);
			if (v * 127f >= 0) {
				if (num4 != 0.5) {
					num = System.Math.Floor((double)(v * 127f) + 0.5);
					return (byte)(num != double.PositiveInfinity ? ((((int)num < 127 ? (int)num : 127) > -127 ? ((int)num < 127 ? (int)num : 127) : -127) ^ 0xFFFFFF80) : 1);
				}
				local = 1.0;
			} else {
				if (num4 != -0.5) {
					num = System.Math.Ceiling((double)(v * 127f) + -0.5);
					return (byte)(num != double.PositiveInfinity ? ((((int)num < 127 ? (int)num : 127) > -127 ? ((int)num < 127 ? (int)num : 127) : -127) ^ 0xFFFFFF80) : 1);
				}
				local = -1.0;
			}
			num = (((long)num3 & 1) == 0 ? num3 : num3 + local);
			return (byte)(num != double.PositiveInfinity ? ((((int)num < 127 ? (int)num : 127) > -127 ? ((int)num < 127 ? (int)num : 127) : -127) ^ 0xFFFFFF80) : 1);
		}

		private static float UnpackSigned(object o)
		{
			// Rebuilt from native code (token 0x0600059B, RVA 0x31769C0)
			return (float)(((byte)o) - 0x80) / 127f;
		}

		private static bool MayDrive()
		{
			// Rebuilt from native code (token 0x0600059C, RVA 0x3176A14)
			bool num;
			try {
				if ((object)GrahamVRForklift.LocalMayDrive != null) {
					num = GrahamVRForklift.LocalMayDrive.Invoke();
					return num;
				}
			} catch {
			}
			num = true;
			return num;
		}

		public static void ForceLocalExit()
		{
			// Rebuilt from native code (token 0x0600059D, RVA 0x3176B20)
			if (GrahamVRForklift.localDriving == null) return;
			GrahamVRForklift.localDriving.FinishExit();
		}

		public bool LocalHandNearWheel(float extra = 0.12f)
		{
			// Rebuilt from native code (token 0x060005AC, RVA 0x31771E4)
			float x;
			float y;
			float z;
			bool flag;
			if (!(steeringWheel == null)) {
				FindHands();
				var vector3 = this.transform.TransformDirection(steeringAxisLocal);
				if (!(Mathf.Sqrt(vector3.z * vector3.z + (vector3.x * vector3.x + vector3.y * vector3.y)) > 1e-05f)) {
					x = Vector3.zero.x;
					y = Vector3.zero.y;
					z = Vector3.zero.z;
				} else {
					x = vector3.x / Mathf.Sqrt(vector3.z * vector3.z + (vector3.x * vector3.x + vector3.y * vector3.y));
					y = vector3.y / Mathf.Sqrt(vector3.z * vector3.z + (vector3.x * vector3.x + vector3.y * vector3.y));
					z = vector3.z / Mathf.Sqrt(vector3.z * vector3.z + (vector3.x * vector3.x + vector3.y * vector3.y));
				}
				var grahamVRGrabPhysicsArray = hands;
				if (!(grahamVRGrabPhysicsArray.Length < 1)) {
					var local = 0;
					var num = grahamVRGrabPhysicsArray.Length & 0xFFFFFFFF;
					while (true) {
						var grahamVRGrabPhysics = grahamVRGrabPhysicsArray[local];
						if (!(grahamVRGrabPhysics == null)) {
							var position = grahamVRGrabPhysics.transform.position;
							var position2 = steeringWheel.position;
							var local2 = z * (position.z - position2.z) + (x * (position.x - position2.x) + y * (position.y - position2.y));
							if (!(!(Mathf.Abs(local2) < extra + 0.14f))) {
								if (Mathf.Sqrt((position.z - position2.z - z * local2) * (position.z - position2.z - z * local2) + ((position.x - position2.x - x * local2) * (position.x - position2.x - x * local2) + (position.y - position2.y - y * local2) * (position.y - position2.y - y * local2))) < steeringRadius * scale + 0.14f + extra) {
									flag = true;
									return flag;
								}
							}
						}
						if (local + 1 < (int)grahamVRGrabPhysicsArray.Length) {
							local++;
							num = grahamVRGrabPhysicsArray.Length;
							continue;
						}
						break;
					}
				}
			}
			flag = false;
			return flag;
		}

		private void Awake()
		{
			// Rebuilt from native code (token 0x060005AF, RVA 0x31777E4)
			if (GetComponent<GrahamVRForkliftSeat>() == null) {
				gameObject.AddComponent<GrahamVRForkliftSeat>();
			}
			if (GetComponent<GrahamVRForkliftLevers>() == null) {
				gameObject.AddComponent<GrahamVRForkliftLevers>();
			}
			Vector3 localScale = transform.localScale;
			float even = Mathf.Min(localScale.x, Mathf.Min(localScale.y, localScale.z));
			if (Mathf.Abs(localScale.x - localScale.y) > 0.001f || Mathf.Abs(localScale.y - localScale.z) > 0.001f) {
				UnityEngine.Debug.LogWarning("[Forklift] " + name + " had an uneven scale " + localScale.ToString("F2") + "; using " + even.ToString("F2") + " on every axis (set it evenly in the scene).", this);
				transform.localScale = even * Vector3.one;
			}
			scale = transform.lossyScale.y;
			body = GetComponent<Rigidbody>();
			body.interpolation = RigidbodyInterpolation.Interpolate;
			body.centerOfMass = scale * centerOfMassLocal;
			if (steeringWheel != null) {
				steeringRest = steeringWheel.localRotation;
			}
			if (forks != null) {
				forksRest = forks.localPosition;
				forksRestRot = forks.localRotation;
			}
			health = maxHealth;
			PhotonView view = GetComponent<PhotonView>();
			placedInScene = view != null && view.sceneViewId != 0;
			homePos = transform.position;
			homeRot = transform.rotation;
			TuneWheels();
			AddWheelGuards();
			GetComponentsInChildren(true, boxColliders);
			boxColliders.RemoveAll(c => c is WheelCollider);
			foreach (Collider c in boxColliders) {
				if (c == null || c.isTrigger) continue;
				c.sharedMaterial = Slippery;
			}
			SetupSteeringWheel();
			GetComponentsInChildren(true, myColliders);
			if (steeringWheel != null) {
				Collider wheelCollider = steeringWheel.GetComponent<Collider>();
				if (wheelCollider != null && !myColliders.Contains(wheelCollider)) {
					myColliders.Add(wheelCollider);
				}
			}
			BuildCollisionProxy();
			foreach (var (_, part) in proxyParts) {
				Collider partCollider = part.GetComponent<Collider>();
				foreach (Collider c in myColliders) {
					if (c == null) continue;
					Physics.IgnoreCollision(partCollider, c, true);
				}
			}
			foreach (var (_, part) in proxyParts) {
				myColliders.Add(part.GetComponent<Collider>());
			}
			lastPos = transform.position;
			idleSrc = Src(engineIdle, true, 3f, 40f);
			revSrc = Src(engineRev, true, 3f, 40f);
			hydSrc = Src(hydraulics, true, 1.5f, 20f);
			beepSrc = Src(reverseBeep, true, 2f, 35f);
			hornSrc = Src(horn, false, 3f, 50f);
			idleSrc.volume = 0f;
			revSrc.volume = 0f;
			FindTailLight();
		}

		private void TuneWheels()
		{
			// Rebuilt from native code (token 0x060005B0, RVA 0x3178654)
			var inertiaTensor = body.inertiaTensor;
			body.inertiaTensor = new Vector3(inertiaTensor.x * 1.4f, inertiaTensor.y * 1.4f, inertiaTensor.z * 1.4f);
			var wheelColliderArray = new WheelCollider[] { frontLeft, frontRight, rearLeft, rearRight };
			if (!(wheelColliderArray.Length < 1)) {
				var local = 0;
				var num = wheelColliderArray.Length & 0xFFFFFFFF;
				while (true) {
					var wheelCollider = wheelColliderArray[local];
					if (!(wheelCollider == null)) {
						wheelCollider.suspensionDistance = 0.1f;
						wheelCollider.suspensionSpring = new JointSpring { spring = 75000f, damper = 7500f, targetPosition = 0.45f };
						wheelCollider.forceAppPointDistance = 0.05f;
						var forwardFriction = wheelCollider.forwardFriction;
						forwardFriction.stiffness = 2f;
						wheelCollider.forwardFriction = forwardFriction;
						var sidewaysFriction = wheelCollider.sidewaysFriction;
						sidewaysFriction.stiffness = 1.55f;
						wheelCollider.sidewaysFriction = sidewaysFriction;
					}
					if (local + 1 < (int)wheelColliderArray.Length) {
						local++;
						num = wheelColliderArray.Length;
						continue;
					}
					break;
				}
			}
			if (frontLeft == null) return;
			frontLeft.ConfigureVehicleSubsteps(5f, 12, 15);
		}

		private void AddWheelGuards()
		{
			// Rebuilt from native code (token 0x060005B2, RVA 0x31789CC)
			if (this.transform.Find("WheelGuard L") != null) return;
			var transformArray = new Transform[] { frontLeftMesh, frontRightMesh, rearLeftMesh, rearRightMesh };
			if (transformArray.Length < 1) return;
			float num6 = 0f;
			float num7 = 0f;
			var local = 0;
			var local2 = 0;
			var num8 = transformArray.Length & 0xFFFFFFFF;
			Renderer renderer;
			float num;
			float num2;
			int num3;
			float num4 = 0f;
			float z = 0f;
			float num5 = 0f;
			float y = 0f;
			while (true) {
				var transform = transformArray[local];
				if (transform == null) {
					renderer = null;
				} else {
					renderer = transform.GetComponentInChildren<Renderer>();
				}
				if (renderer == null) {
					num = num6;
					num2 = num7;
					num3 = local2;
				} else {
					var bounds = renderer.bounds;
					var vector3 = this.transform.InverseTransformPoint(new Vector3(bounds.center.x, bounds.center.y, bounds.center.z));
					bounds = renderer.bounds;
					var vector32 = this.transform.InverseTransformVector(new Vector3(bounds.extents.x, bounds.extents.y, bounds.extents.z));
					if ((local2 & (1L << 0)) == 0) {
						num4 = (Mathf.Abs(vector32.z) + Mathf.Abs(vector32.z)) * 0.5f;
						num5 = (Mathf.Abs(vector32.y) + Mathf.Abs(vector32.y)) * 0.5f;
						z = vector3.z;
						y = vector3.y;
						num = (Mathf.Abs(vector32.x) + Mathf.Abs(vector32.x)) * 0.5f;
						num2 = vector3.x;
						num3 = 1;
					} else {
						var local3 = (vector3.z - (Mathf.Abs(vector32.z) + Mathf.Abs(vector32.z)) * 0.5f > (z - num4) ? z - num4 : vector3.z - (Mathf.Abs(vector32.z) + Mathf.Abs(vector32.z)) * 0.5f);
						var local4 = (vector3.y - (Mathf.Abs(vector32.y) + Mathf.Abs(vector32.y)) * 0.5f > (y - num5) ? y - num5 : vector3.y - (Mathf.Abs(vector32.y) + Mathf.Abs(vector32.y)) * 0.5f);
						var local5 = (num4 + z > (vector3.z - (Mathf.Abs(vector32.z) + Mathf.Abs(vector32.z)) * 0.5f) ? num4 + z : vector3.z - (Mathf.Abs(vector32.z) + Mathf.Abs(vector32.z)) * 0.5f);
						var local6 = (num5 + y > (vector3.y - (Mathf.Abs(vector32.y) + Mathf.Abs(vector32.y)) * 0.5f) ? num5 + y : vector3.y - (Mathf.Abs(vector32.y) + Mathf.Abs(vector32.y)) * 0.5f);
						var local7 = (num6 + num7 > (vector3.x - (Mathf.Abs(vector32.x) + Mathf.Abs(vector32.x)) * 0.5f) ? num6 + num7 : vector3.x - (Mathf.Abs(vector32.x) + Mathf.Abs(vector32.x)) * 0.5f) - (num7 - num6 < vector3.x - (Mathf.Abs(vector32.x) + Mathf.Abs(vector32.x)) * 0.5f ? num7 - num6 : vector3.x - (Mathf.Abs(vector32.x) + Mathf.Abs(vector32.x)) * 0.5f);
						var local8 = (num7 - num6 < vector3.x - (Mathf.Abs(vector32.x) + Mathf.Abs(vector32.x)) * 0.5f ? num7 - num6 : vector3.x - (Mathf.Abs(vector32.x) + Mathf.Abs(vector32.x)) * 0.5f) + local7 * 0.5f;
						var local9 = (local7 * 0.5f + local8 > (vector3.x + (Mathf.Abs(vector32.x) + Mathf.Abs(vector32.x)) * 0.5f) ? local7 * 0.5f + local8 : vector3.x + (Mathf.Abs(vector32.x) + Mathf.Abs(vector32.x)) * 0.5f) - (local8 - local7 * 0.5f < vector3.x + (Mathf.Abs(vector32.x) + Mathf.Abs(vector32.x)) * 0.5f ? local8 - local7 * 0.5f : vector3.x + (Mathf.Abs(vector32.x) + Mathf.Abs(vector32.x)) * 0.5f);
						var local10 = (vector3.z + (Mathf.Abs(vector32.z) + Mathf.Abs(vector32.z)) * 0.5f > (local3 + (local5 - local3) * 0.5f - (local5 - local3) * 0.5f) ? local3 + (local5 - local3) * 0.5f - (local5 - local3) * 0.5f : vector3.z + (Mathf.Abs(vector32.z) + Mathf.Abs(vector32.z)) * 0.5f);
						var local11 = (vector3.y + (Mathf.Abs(vector32.y) + Mathf.Abs(vector32.y)) * 0.5f > (local4 + (local6 - local4) * 0.5f - (local6 - local4) * 0.5f) ? local4 + (local6 - local4) * 0.5f - (local6 - local4) * 0.5f : vector3.y + (Mathf.Abs(vector32.y) + Mathf.Abs(vector32.y)) * 0.5f);
						var local12 = ((local5 - local3) * 0.5f + (local3 + (local5 - local3) * 0.5f) > (vector3.z + (Mathf.Abs(vector32.z) + Mathf.Abs(vector32.z)) * 0.5f) ? (local5 - local3) * 0.5f + (local3 + (local5 - local3) * 0.5f) : vector3.z + (Mathf.Abs(vector32.z) + Mathf.Abs(vector32.z)) * 0.5f);
						var local13 = ((local6 - local4) * 0.5f + (local4 + (local6 - local4) * 0.5f) > (vector3.y + (Mathf.Abs(vector32.y) + Mathf.Abs(vector32.y)) * 0.5f) ? (local6 - local4) * 0.5f + (local4 + (local6 - local4) * 0.5f) : vector3.y + (Mathf.Abs(vector32.y) + Mathf.Abs(vector32.y)) * 0.5f);
						var local14 = (local8 - local7 * 0.5f < vector3.x + (Mathf.Abs(vector32.x) + Mathf.Abs(vector32.x)) * 0.5f ? local8 - local7 * 0.5f : vector3.x + (Mathf.Abs(vector32.x) + Mathf.Abs(vector32.x)) * 0.5f) + local9 * 0.5f;
						num4 = (local12 - local10) * 0.5f;
						num5 = (local13 - local11) * 0.5f;
						z = local10 + (local12 - local10) * 0.5f;
						y = local11 + (local13 - local11) * 0.5f;
						num = local9 * 0.5f;
						num2 = local14;
						num3 = 1;
					}
				}
				if (local + 1 < (int)transformArray.Length) {
					num6 = num;
					num7 = num2;
					local++;
					local2 = num3;
					num8 = transformArray.Length;
					continue;
				}
				break;
			}
			if ((num3 & (1L << 0)) == 0) return;
			var array = new int[2];
			var length = array.Length;
			array[0] = -1;
			array[1] = 1;
			if (length < 1) return;
			var local15 = num4 + num4;
			var local16 = num5 + y - (y - num5 + (y - (y - num5)) * 0.6f);
			var local17 = num5 + y + (y - num5 + (y - (y - num5)) * 0.6f);
			var local18 = 0;
			var num9 = length & 0xFFFFFFFF;
			while (true) {
				var num10 = array[local18];
				var local19 = (num10 < 0 ? "WheelGuard L" : "WheelGuard R");
				var gameObject = new GameObject(local19) { layer = this.gameObject.layer };
				gameObject.transform.SetParent(this.transform, false);
				var boxCollider = gameObject.AddComponent<BoxCollider>();
				boxCollider.center = new Vector3(((num10 < 0 ? -(num2 - num) : num + num2) + ((num10 < 0 ? -(num2 - num) : num + num2) * 0.35f < 0.08f ? 0.08f : (num10 < 0 ? -(num2 - num) : num + num2) * 0.35f) * -0.5f) * (float)num10, local17 * 0.5f, z);
				boxCollider.size = new Vector3(((num10 < 0 ? -(num2 - num) : num + num2) * 0.35f < 0.08f ? 0.08f : (num10 < 0 ? -(num2 - num) : num + num2) * 0.35f), (local16 < 0.05f ? 0.05f : local16), local15);
				if (local18 + 1 < (int)array.Length) {
					local18++;
					num9 = array.Length;
					continue;
				}
				break;
			}
		}

		private void SetupSteeringWheel()
		{
			// Rebuilt from native code (token 0x060005B3, RVA 0x3179188)
			if (steeringWheel == null) return;
			Vector3 axisWorld = transform.TransformDirection(steeringAxisLocal).normalized;
			Vector3 axisWheel = steeringWheel.InverseTransformDirection(axisWorld).normalized;
			Vector3 side = Mathf.Abs(Vector3.Dot(axisWheel, Vector3.right)) < 0.9f ? Vector3.right : Vector3.up;
			wheelRefLocal = Vector3.Cross(axisWheel, side).normalized;
			wheelRefRestRoot = transform.InverseTransformDirection(steeringWheel.TransformDirection(wheelRefLocal));
			wheelHomePos = transform.InverseTransformPoint(steeringWheel.position);
			wheelHomeRot = Quaternion.Inverse(transform.rotation) * steeringWheel.rotation;
			steeringWheel.SetParent(null, true);
			Collider grabCollider = steeringWheel.GetComponent<Collider>();
			if (grabCollider == null) {
				BoxCollider box = steeringWheel.gameObject.AddComponent<BoxCollider>();
				MeshFilter filter = steeringWheel.GetComponent<MeshFilter>();
				if (filter != null && filter.sharedMesh != null) {
					Bounds bounds = filter.sharedMesh.bounds;
					box.center = bounds.center;
					box.size = new Vector3(Mathf.Max(bounds.size.x, 0.06f), Mathf.Max(bounds.size.y, 0.06f), Mathf.Max(bounds.size.z, 0.06f));
				}
				grabCollider = box;
			}
			wheelGrab = steeringWheel.GetComponent<GrahamVRGrabData>();
			if (wheelGrab == null) {
				wheelGrab = steeringWheel.gameObject.AddComponent<GrahamVRGrabData>();
			}
			wheelGrab.canGrab = true;
			wheelGrab.allowTwoHanded = true;
			wheelBody = steeringWheel.GetComponent<Rigidbody>();
			if (wheelBody == null) {
				wheelBody = steeringWheel.gameObject.AddComponent<Rigidbody>();
			}
			wheelBody.mass = steeringWheelMass;
			wheelBody.useGravity = false;
			wheelBody.angularDamping = 4f;
			wheelBody.linearDamping = 1f;
			wheelBody.interpolation = RigidbodyInterpolation.Interpolate;
			wheelBody.maxAngularVelocity = 20f;
			HingeJoint hinge = steeringWheel.GetComponent<HingeJoint>();
			if (hinge == null) {
				hinge = steeringWheel.gameObject.AddComponent<HingeJoint>();
			}
			hinge.connectedBody = body;
			hinge.anchor = Vector3.zero;
			hinge.axis = axisWheel;
			hinge.useLimits = true;
			hinge.limits = new JointLimits { min = -steeringLockDegrees, max = steeringLockDegrees, bounciness = 0f };
			hinge.enablePreprocessing = false;
			wheelHinge = hinge;
			foreach (Collider c in GetComponentsInChildren<Collider>(true)) {
				if (c != grabCollider) {
					Physics.IgnoreCollision(grabCollider, c, true);
				}
			}
		}

		private float WheelAngle()
		{
			// Rebuilt from native code (token 0x060005B4, RVA 0x317A47C)
			float x;
			float y;
			float z;
			float num;
			if (steeringWheel != null) {
				var vector3 = this.transform.TransformDirection(steeringAxisLocal);
				if (!(Mathf.Sqrt(vector3.z * vector3.z + (vector3.x * vector3.x + vector3.y * vector3.y)) > 1e-05f)) {
					x = Vector3.zero.x;
					y = Vector3.zero.y;
					z = Vector3.zero.z;
				} else {
					x = vector3.x / Mathf.Sqrt(vector3.z * vector3.z + (vector3.x * vector3.x + vector3.y * vector3.y));
					y = vector3.y / Mathf.Sqrt(vector3.z * vector3.z + (vector3.x * vector3.x + vector3.y * vector3.y));
					z = vector3.z / Mathf.Sqrt(vector3.z * vector3.z + (vector3.x * vector3.x + vector3.y * vector3.y));
				}
				num = Vector3.SignedAngle(this.transform.TransformDirection(wheelRefRestRoot), steeringWheel.TransformDirection(wheelRefLocal), new Vector3(x, y, z));
			} else {
				num = 0;
			}
			return num;
		}

		private void BuildCollisionProxy()
		{
			// Rebuilt from native code (token 0x060005B5, RVA 0x3179C04)
			proxy = new GameObject(name + " (Mesh Collision)");
			proxy.layer = 2;
			proxy.transform.SetPositionAndRotation(transform.position, transform.rotation);
			proxyBody = proxy.AddComponent<Rigidbody>();
			proxyBody.isKinematic = true;
			proxyBody.interpolation = RigidbodyInterpolation.Interpolate;
			proxy.AddComponent<GrahamDamageLink>().target = this;
			HashSet<Transform> skip = new HashSet<Transform> { frontLeftMesh, frontRightMesh, rearLeftMesh, rearRightMesh, steeringWheel };
			foreach (MeshFilter filter in GetComponentsInChildren<MeshFilter>(true)) {
				if (filter.sharedMesh == null || !filter.sharedMesh.isReadable) continue;
				if (skip.Contains(filter.transform)) continue;
				if (filter.GetComponent<Renderer>() == null) continue;
				GameObject part = new GameObject(filter.name) { layer = 2 };
				part.transform.SetParent(proxy.transform, false);
				part.AddComponent<MeshCollider>().sharedMesh = filter.sharedMesh;
				proxyParts.Add((filter.transform, part.transform));
			}
			SyncProxy(true);
		}

		private void SyncProxy(bool snap)
		{
			// Rebuilt from native code (token 0x060005B6, RVA 0x317A658)
			if (proxy == null) return;
			foreach ((Transform source, Transform part) in proxyParts) {
				if (source == null) continue;
				part.localPosition = transform.InverseTransformPoint(source.position);
				part.localRotation = Quaternion.Inverse(transform.rotation) * source.rotation;
				part.localScale = source.lossyScale;
			}
			if (snap) {
				proxy.transform.SetPositionAndRotation(transform.position, transform.rotation);
				return;
			}
			proxyBody.MovePosition(body.position);
			proxyBody.MoveRotation(body.rotation);
		}

		private void OnDestroy()
		{
			// Rebuilt from native code (token 0x060005B7, RVA 0x317AA44)
			if (proxy != null) {
				UnityEngine.Object.Destroy(proxy);
			}
			if (steeringWheel == null) return;
			if (steeringWheel.parent != null) return;
			Destroy(steeringWheel.gameObject);
		}

		public static bool IsDriver(int actor)
		{
			// Rebuilt from native code (token 0x060005B8, RVA 0x317AB70)
			foreach (GrahamVRForklift forklift in allForklifts) {
				if (forklift != null && forklift.driverActor == actor) {
					return true;
				}
			}
			return false;
		}

		private void OnEnable()
		{
			// Rebuilt from native code (token 0x060005B9, RVA 0x317AD28)
			if (!GrahamVRForklift.allForklifts.Contains(this)) {
				GrahamVRForklift.allForklifts.Add(this);
			}
			if (steeringWheel != null) {
				steeringWheel.gameObject.SetActive(true);
			}
			if (proxy == null) return;
			proxy.SetActive(true);
		}

		private void PoseWheelFromSteer()
		{
			// Rebuilt from native code (token 0x060005BA, RVA 0x317AEE0)
			float x;
			float y;
			float z;
			if (steeringWheel != null) {
				if (!(Mathf.Sqrt(steeringAxisLocal.z * steeringAxisLocal.z + (steeringAxisLocal.x * steeringAxisLocal.x + steeringAxisLocal.y * steeringAxisLocal.y)) > 1e-05f)) {
					x = Vector3.zero.x;
					y = Vector3.zero.y;
					z = Vector3.zero.z;
				} else {
					x = steeringAxisLocal.x / Mathf.Sqrt(steeringAxisLocal.z * steeringAxisLocal.z + (steeringAxisLocal.x * steeringAxisLocal.x + steeringAxisLocal.y * steeringAxisLocal.y));
					y = steeringAxisLocal.y / Mathf.Sqrt(steeringAxisLocal.z * steeringAxisLocal.z + (steeringAxisLocal.x * steeringAxisLocal.x + steeringAxisLocal.y * steeringAxisLocal.y));
					z = steeringAxisLocal.z / Mathf.Sqrt(steeringAxisLocal.z * steeringAxisLocal.z + (steeringAxisLocal.x * steeringAxisLocal.x + steeringAxisLocal.y * steeringAxisLocal.y));
				}
				var quaternion = Quaternion.AngleAxis(steer * steeringLockDegrees, new Vector3(x, y, z));
				var transform = steeringWheel;
				var vector3 = this.transform.TransformPoint(wheelHomePos);
				var rotation = this.transform.rotation;
				var local = (quaternion.w * rotation.w - quaternion.x * rotation.x - quaternion.y * rotation.y - quaternion.z * rotation.z) * wheelHomeRot.w;
				var local2 = (quaternion.w * rotation.w - quaternion.x * rotation.x - quaternion.y * rotation.y - quaternion.z * rotation.z) * wheelHomeRot.y;
				var local3 = (quaternion.z * rotation.y + (quaternion.x * rotation.w + quaternion.w * rotation.x) - quaternion.y * rotation.z) * wheelHomeRot.x;
				var local4 = (quaternion.w * rotation.w - quaternion.x * rotation.x - quaternion.y * rotation.y - quaternion.z * rotation.z) * wheelHomeRot.x;
				var local5 = (quaternion.x * rotation.z + (quaternion.y * rotation.w + quaternion.w * rotation.y) - quaternion.z * rotation.x) * wheelHomeRot.w;
				var local6 = (quaternion.z * rotation.y + (quaternion.x * rotation.w + quaternion.w * rotation.x) - quaternion.y * rotation.z) * wheelHomeRot.w;
				var local7 = (quaternion.w * rotation.w - quaternion.x * rotation.x - quaternion.y * rotation.y - quaternion.z * rotation.z) * wheelHomeRot.z;
				var local8 = (quaternion.y * rotation.x + (quaternion.z * rotation.w + quaternion.w * rotation.z) - quaternion.x * rotation.y) * wheelHomeRot.w;
				var local9 = (quaternion.x * rotation.z + (quaternion.y * rotation.w + quaternion.w * rotation.y) - quaternion.z * rotation.x) * wheelHomeRot.y;
				var local10 = (quaternion.y * rotation.x + (quaternion.z * rotation.w + quaternion.w * rotation.z) - quaternion.x * rotation.y) * wheelHomeRot.x;
				var local11 = (quaternion.x * rotation.z + (quaternion.y * rotation.w + quaternion.w * rotation.y) - quaternion.z * rotation.x) * wheelHomeRot.z;
				var local12 = (quaternion.z * rotation.y + (quaternion.x * rotation.w + quaternion.w * rotation.x) - quaternion.y * rotation.z) * wheelHomeRot.y;
				var local13 = (quaternion.y * rotation.x + (quaternion.z * rotation.w + quaternion.w * rotation.z) - quaternion.x * rotation.y) * wheelHomeRot.z;
				var local14 = (quaternion.z * rotation.y + (quaternion.x * rotation.w + quaternion.w * rotation.x) - quaternion.y * rotation.z) * wheelHomeRot.z;
				var local15 = (quaternion.y * rotation.x + (quaternion.z * rotation.w + quaternion.w * rotation.z) - quaternion.x * rotation.y) * wheelHomeRot.y;
				var local16 = (quaternion.x * rotation.z + (quaternion.y * rotation.w + quaternion.w * rotation.y) - quaternion.z * rotation.x) * wheelHomeRot.x;
				transform.SetPositionAndRotation(vector3, new Quaternion(local6 + local4 + local11 - local15, local10 + (local5 + local2) - local14, local12 + (local8 + local7) - local16, local - local3 - local9 - local13));
			}
		}

		private void LateUpdate()
		{
			// Rebuilt from native code (token 0x060005BB, RVA 0x317B1B0)
			if (iDrive) {
				CarryPlayer(Time.deltaTime);
			}
			if (steeringWheel == null) return;
			if (!this.InControl) return;
			var position = steeringWheel.position;
			var vector3 = this.transform.TransformPoint(wheelHomePos);
			if (!((position.z - vector3.z) * (position.z - vector3.z) + ((position.x - vector3.x) * (position.x - vector3.x) + (position.y - vector3.y) * (position.y - vector3.y)) > 0.04f)) return;
			if (wheelBody != null) {
				wheelBody.linearVelocity = Vector3.zero;
				wheelBody.angularVelocity = Vector3.zero;
			}
			PoseWheelFromSteer();
		}

		private void IgnoreBoxesForLocalPlayer()
		{
			// Rebuilt from native code (token 0x060005BC, RVA 0x317BD28)
			if (proxyParts.Count == 0) return;
			var localMove = FindLocalMove();
			if (localMove == null) return;
			if (localMove == ignoredRig) return;
			ignoredRig = localMove;
			var componentsInChildren = localMove.transform.root.GetComponentsInChildren<Collider>(true);
			if (componentsInChildren.Length < 1) return;
			var local = 0;
			var num = componentsInChildren.Length & 0xFFFFFFFF;
			while (true) {
				var collider = componentsInChildren[local];
				var local2 = local;
				foreach (var current in boxColliders) {
					if (collider == null) {
						continue;
					}
					if (current == null) {
						continue;
					}
					Physics.IgnoreCollision(collider, current, true);
				}
				if (local2 + 1 < (int)componentsInChildren.Length) {
					local = local2 + 1; num = componentsInChildren.Length;
					continue;
				}
				break;
			}
		}

		public void TakeDamage(float amount, Vector3 point)
		{
			// Rebuilt from native code (token 0x060005BD, RVA 0x317C138)
			if (amount <= 0) return;
			if (dead) return;
			if (!this.Networked) {
				RPC_Damage(amount); return;
			}
			var photonView = this.photonView;
			var array = new object[] { amount };
			photonView.RPC("RPC_Damage", RpcTarget.All, array);
		}

		[PunRPC]
		private void RPC_Damage(float amount)
		{
			// Rebuilt from native code (token 0x060005BE, RVA 0x317C270)
			if (dead) return;
			health = (health - amount < 0 ? 0 : health - amount);
			lastHitTime = Time.time;
			if (health <= 0) {
				Explode(true);
			}
		}

		private Texture BurntFor(Material m)
		{
			// Rebuilt from native code (token 0x060005BF, RVA 0x317CBA8)
			Texture2D texture2D;
			if (m == null) {
				texture2D = null;
				return texture2D;
			}
			if (destroyedTextures != null) {
				if (!m.HasProperty("_MainTex")) {
					texture2D = null;
					return texture2D;
				}
				var texture = m.GetTexture("_MainTex");
				if (texture == null) {
					texture2D = null;
					return texture2D;
				}
				var texture2DArray = destroyedTextures;
				if (!(texture2DArray.Length < 1)) {
					var local = 0;
					var num = texture2DArray.Length & 0xFFFFFFFF;
					while (true) {
						var texture2D2 = texture2DArray[local];
						if (texture2D2 != null) {
							if (String.Equals(texture2D2.name, texture.name, StringComparison.OrdinalIgnoreCase)) {
								texture2D = texture2D2;
								return texture2D;
							}
						}
						if (local + 1 < (int)texture2DArray.Length) {
							local++;
							num = texture2DArray.Length;
							continue;
						}
						break;
					}
				}
			}
			texture2D = null;
			return texture2D;
		}

		private void Explode(bool withEffects)
		{
			// Rebuilt from native code (token 0x060005C0, RVA 0x317C2C8)
			if (dead) return;
			health = 0f;
			dead = true;
			deadSince = Time.time;
			if (iDrive) {
				FinishExit();
			}
			throttle = 0f;
			hornOn = false;
			driverActor = -1;
			if (wheelGrab != null) {
				wheelGrab.canGrab = false;
			}
			MaterialPropertyBlock block = new MaterialPropertyBlock();
			foreach (Renderer renderer in GetComponentsInChildren<Renderer>(true)) {
				if (renderer is ParticleSystemRenderer) continue;
				if (renderer.GetComponentInParent<Canvas>() != null) continue;
				Material[] materials = renderer.sharedMaterials;
				for (int i = 0; i < materials.Length; i++) {
					renderer.GetPropertyBlock(block, i);
					Texture burnt = BurntFor(materials[i]);
					if (burnt != null) {
						block.SetTexture("_MainTex", burnt);
					}
					block.SetColor("_Color", burnt != null ? burntTint : new Color(0.12f, 0.11f, 0.1f, 1f));
					renderer.SetPropertyBlock(block, i);
				}
			}
			foreach (AudioSource source in new AudioSource[] { idleSrc, revSrc, hydSrc, beepSrc, hornSrc }) {
				if (source != null) {
					source.Stop();
				}
			}
			if (!withEffects) return;
			try {
				Exploded?.Invoke(this, transform.position + transform.up * 0.9f);
			} catch (Exception exception) {
				UnityEngine.Debug.LogException(exception);
			}
			if (!InControl) return;
			Vector3 blast = transform.position + transform.up * 0.9f;
			if (Networked) {
				PhotonNetwork.Instantiate("Weapons/IGexplosion", blast, Quaternion.identity, 0);
			} else {
				GameObject explosion = Resources.Load<GameObject>("Weapons/IGexplosion");
				if (explosion != null) {
					Instantiate(explosion, blast, Quaternion.identity);
				}
			}
			body.AddForce(Vector3.up * 6f + UnityEngine.Random.insideUnitSphere * 1.5f, ForceMode.VelocityChange);
			body.AddTorque(UnityEngine.Random.insideUnitSphere * 2.5f, ForceMode.VelocityChange);
			if (!placedInScene || !respawnAtStart) {
				StartCoroutine(RemoveWreck());
			}
		}

		private void UpdateRespawn()
		{
			// Rebuilt from native code (token 0x060005C2, RVA 0x317CDDC)
			var local = Time.time - deadSince;
			if (!hidden) {
				if (!(!(local >= despawnDelay))) {
					SetHidden(true);
					if (this.Networked) {
						this.photonView.RPC("RPC_Hide", RpcTarget.Others, System.Array.Empty<object>());
					}
				}
				if (!hidden) return;
			}
			if (local >= despawnDelay + respawnDelay) {
				if (!HomeBlocked()) {
					respawnBlockedSince = -1f;
					Respawn();
					return;
				}
				if (!(respawnBlockedSince < 0)) {
					if (!(Time.time - respawnBlockedSince < 10f)) {
						respawnBlockedSince = -1f;
						Respawn();
						return;
					}
				}
				if (!(respawnBlockedSince < 0)) {
					return;
				}
				respawnBlockedSince = Time.time;
			}
		}

		private bool HomeBlocked()
		{
			// Rebuilt from native code (token 0x060005C3, RVA 0x317D77C)
			int num;
			var vector3 = homeRot * Vector3.up;
			var colliderArray = Physics.OverlapSphere(new Vector3(homePos.x + vector3.x * 1.2f, homePos.y + vector3.y * 1.2f, homePos.z + vector3.z * 1.2f), 1.8f, -1, QueryTriggerInteraction.Ignore);
			var local = (colliderArray.Length > 0 ? 1 : 0);
			if (colliderArray.Length < 1) {
				num = local;
			} else {
				var local2 = local;
				var local3 = 0;
				while (true) {
					var collider = colliderArray[(int)local3];
					if (!(collider.transform.IsChildOf(this.transform) || !(!(proxy != null) || !collider.transform.IsChildOf(proxy.transform)))) {
						var attachedRigidbody = collider.attachedRigidbody;
						if (attachedRigidbody != null && attachedRigidbody != body) {
							num = local2;
							break;
						}
					}
					var local4 = (local3 + 1 < colliderArray.Length ? 1 : 0);
					if (local3 + 1 < colliderArray.Length) {
						local2 = local4;
						local3++;
						continue;
					}
					num = local4;
					break;
				}
			}
			return (num & 1) != 0;
		}

		private void Respawn()
		{
			// Rebuilt from native code (token 0x060005C4, RVA 0x317DA0C)
			life = (byte)(life + 1);
			body.linearVelocity = Vector3.zero;
			body.angularVelocity = Vector3.zero;
			PutHome();
			Revive();
			if (!this.Networked) return;
			var smoothSyncPUN2 = GetComponent<Smooth.SmoothSyncPUN2>();
			if (smoothSyncPUN2 != null) {
				smoothSyncPUN2.teleportOwnedObjectFromOwner();
			}
			var photonView = this.photonView;
			var array = new object[] { life };
			photonView.RPC("RPC_Respawn", RpcTarget.Others, array);
		}

		private void PutHome()
		{
			// Rebuilt from native code (token 0x060005C5, RVA 0x317DC34)
			body.position = homePos;
			body.rotation = homeRot;
			this.transform.SetPositionAndRotation(homePos, homeRot);
			SyncProxy(true);
			PoseWheelFromSteer();
		}

		[PunRPC]
		private void RPC_Hide()
		{
			// Rebuilt from native code (token 0x060005C6, RVA 0x317DEB4)
			if (!dead) {
				Explode(false);
			}
			SetHidden(true);
		}

		[PunRPC]
		private void RPC_Respawn(byte newLife)
		{
			// Rebuilt from native code (token 0x060005C7, RVA 0x317DEE0)
			if (life != (byte)newLife) {
				life = newLife;
				PutHome();
				Revive();
			}
		}

		private void SetHidden(bool h)
		{
			// Rebuilt from native code (token 0x060005C8, RVA 0x317CF7C)
			if (hidden == h) return;
			hidden = h;
			if (h) {
				hiddenRenderers.Clear();
				hiddenColliders.Clear();
				hiddenCanvases.Clear();
				foreach (Renderer renderer in GetComponentsInChildren<Renderer>(true)) {
					hiddenRenderers[renderer] = renderer.enabled;
					renderer.enabled = false;
				}
				foreach (Collider collider in GetComponentsInChildren<Collider>(true)) {
					hiddenColliders[collider] = collider.enabled;
					collider.enabled = false;
				}
				foreach (Canvas canvas in GetComponentsInChildren<Canvas>(true)) {
					hiddenCanvases[canvas] = canvas.enabled;
					canvas.enabled = false;
				}
				body.isKinematic = true;
			} else {
				foreach (KeyValuePair<Renderer, bool> pair in hiddenRenderers) {
					if (pair.Key == null) continue;
					pair.Key.enabled = pair.Value;
				}
				foreach (KeyValuePair<Collider, bool> pair in hiddenColliders) {
					if (pair.Key == null) continue;
					pair.Key.enabled = pair.Value;
				}
				foreach (KeyValuePair<Canvas, bool> pair in hiddenCanvases) {
					if (pair.Key == null) continue;
					pair.Key.enabled = pair.Value;
				}
			}
			if (proxy != null) {
				proxy.SetActive(!h);
			}
			if (steeringWheel == null) return;
			if (steeringWheel.parent != null) return;
			steeringWheel.gameObject.SetActive(!h);
		}

		private void Revive()
		{
			// Rebuilt from native code (token 0x060005C9, RVA 0x317DCC8)
			SetHidden(false);
			dead = false;
			lastHitTime = -999f;
			driverActor = -1;
			health = maxHealth;
			steer = 0f;
			hornOn = false;
			throttle = 0f;
			forkLift = 0f;
			forkTilt = 0f;
			forkShift = 0f;
			lastActiveTime = -9999f;
			var materialPropertyBlock = new MaterialPropertyBlock();
			var componentsInChildren = GetComponentsInChildren<Renderer>(true);
			int num;
			if (!(componentsInChildren.Length < 1)) {
				var local = 0;
				while (true) {
					var renderer = componentsInChildren[(int)local];
					if (renderer.GetType() == typeof(ParticleSystemRenderer)) {
						num = local;
					} else if (renderer.GetComponentInParent<Canvas>() == null) {
						var sharedMaterials = renderer.sharedMaterials;
						var local2 = 0;
						var local3 = local;
						while (true) {
							if (local2 >= sharedMaterials.Length) {
								num = local3;
								break;
							}
							renderer.SetPropertyBlock(materialPropertyBlock, local2);
							sharedMaterials = renderer.sharedMaterials;
							local2++;
						}
					} else {
						num = local;
					}
					if (num + 1 < componentsInChildren.Length) {
						local = num + 1;
						continue;
					}
					break;
				}
			}
			tailApplied = false;
		}

		private IEnumerator RemoveWreck()
		{
			// Rebuilt from native code (token 0x060005CA, RVA 0x317CD68)
			// Iterator rebuilt from _RemoveWreck_d__225.MoveNext.
			yield return new WaitForSeconds(this.despawnDelay);
			if (!this.Networked) {
				UnityEngine.Object.Destroy(this.gameObject);
			} else if (this.photonView.IsMine) {
				PhotonNetwork.Destroy(this.gameObject);
			}
		}

		private AudioSource Src(AudioClip clip, bool loop, float min, float max)
		{
			// Rebuilt from native code (token 0x060005CB, RVA 0x317A1A0)
			var audioSource = this.gameObject.AddComponent<AudioSource>();
			audioSource.clip = clip;
			audioSource.loop = loop;
			audioSource.playOnAwake = false;
			audioSource.spatialBlend = 1f;
			audioSource.rolloffMode = AudioRolloffMode.Linear;
			audioSource.minDistance = min;
			audioSource.maxDistance = max;
			audioSource.dopplerLevel = 0.3f;
			return audioSource;
		}

		private void OnDisable()
		{
			// Rebuilt from native code (token 0x060005CC, RVA 0x317DF0C)
			GrahamVRForklift.allForklifts.Remove(this);
			if (iDrive) {
				FinishExit();
			}
			if (steeringWheel != null) {
				if (steeringWheel.parent == null) {
					steeringWheel.gameObject.SetActive(false);
				}
			}
			if (proxy == null) return;
			proxy.SetActive(false);
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x060005CD, RVA 0x317E07C)
			var inControl = this.InControl;
			body.isKinematic = !inControl;
			if (!(!dead || !placedInScene || (!respawnAtStart) | !inControl)) {
				UpdateRespawn();
			}
			bool num;
			if (!hidden) {
				if (!iDrive) {
					if (!GrahamVRForklift.MayDrive()) {
						EnterProgress = 0f;
					} else {
						TryEnter();
					}
				} else {
					if (!GrahamVRForklift.MayDrive()) {
						FinishExit();
					}
					if (!iDrive) {
						if (!GrahamVRForklift.MayDrive()) {
							EnterProgress = 0f;
						} else {
							TryEnter();
						}
					} else {
						DriverInput();
					}
				}
				if (driverActor != -1 || !(!(Mathf.Abs(this.Speed) > 0.3f))) {
					lastActiveTime = Time.time;
				}
				if (!((ulong)((int)(((uint)(0x8888888 + Time.frameCount * 0xEEEEEEEF) >> 3) | ((uint)(0x8888888 + Time.frameCount * 0xEEEEEEEF) << 29))) > (ulong)(0x2222222))) {
					IgnoreBoxesForLocalPlayer();
				}
				if (wheelGrab != null) {
					if (!dead) {
						if (driverActor == -1) {
							num = true;
							wheelGrab.canGrab = num;
						} else {
							num = iDrive;
							wheelGrab.canGrab = num;
						}
					} else {
						num = false;
						wheelGrab.canGrab = num;
					}
				}
				if (!inControl) {
					forkLift = Mathf.SmoothDamp(forkLift, netForkLift, ref forkVel, 0.12f, float.PositiveInfinity, Time.deltaTime);
					forkTilt = Mathf.SmoothDamp(forkTilt, netForkTilt, ref tiltVel, 0.12f, float.PositiveInfinity, Time.deltaTime);
					forkShift = Mathf.SmoothDamp(forkShift, netForkShift, ref shiftVel, 0.12f, float.PositiveInfinity, Time.deltaTime);
					steer = Mathf.SmoothDamp(steer, netSteer, ref steerVel, 0.08f, float.PositiveInfinity, Time.deltaTime);
					if (wheelBody == null) {
						PoseWheelFromSteer();
					} else {
						wheelBody.isKinematic = true;
						PoseWheelFromSteer();
					}
				} else {
					HoldWheelStill();
				}
				if (forks == null) {
					UpdateWheelMeshes(inControl);
					UpdateAudio();
					UpdateTailLight();
					return;
				}
				var transform = forks;
				var x = forksRest.x;
				var y = forksRest.y;
				var z = forksRest.z;
				var vector3 = transform.parent.InverseTransformDirection(this.transform.up);
				var local = x + vector3.x * (forkLift * forkMaxLift);
				var local2 = y + vector3.y * (forkLift * forkMaxLift);
				var local3 = z + vector3.z * (forkLift * forkMaxLift);
				var vector32 = forks.parent.InverseTransformDirection(this.transform.right);
				transform.localPosition = new Vector3(local + vector32.x * (forkShift * forkMaxShift), local2 + vector32.y * (forkShift * forkMaxShift), local3 + vector32.z * (forkShift * forkMaxShift));
				var transform2 = forks;
				var quaternion = Quaternion.AngleAxis(-(forkTilt * forkMaxTilt), transform2.parent.InverseTransformDirection(this.transform.right));
				transform2.localRotation = new Quaternion(forksRestRot.x * quaternion.w + quaternion.x * forksRestRot.w + quaternion.y * forksRestRot.z - quaternion.z * forksRestRot.y, forksRestRot.y * quaternion.w + quaternion.y * forksRestRot.w + quaternion.z * forksRestRot.x - quaternion.x * forksRestRot.z, forksRestRot.z * quaternion.w + quaternion.z * forksRestRot.w + quaternion.x * forksRestRot.y - quaternion.y * forksRestRot.x, forksRestRot.w * quaternion.w - quaternion.x * forksRestRot.x - quaternion.y * forksRestRot.y - quaternion.z * forksRestRot.z);
				UpdateWheelMeshes(inControl);
				UpdateAudio();
				UpdateTailLight();
				return;
			}
			body.isKinematic = true;
		}

		private void HoldWheelStill()
		{
			// Rebuilt from native code (token 0x060005CE, RVA 0x317ED88)
			if (wheelBody == null) return;
			if (wheelBody.isKinematic) {
				if (!IsWheelHeld()) {
					wheelBody.isKinematic = false;
				}
			}
			var isWheelHeld = IsWheelHeld();
			if (wheelHinge == null) {
				if (isWheelHeld) {
					wheelWasHeld = isWheelHeld;
					return;
				}
			} else if (!isWheelHeld) {
				wheelHinge.spring = new JointSpring { spring = 60f, damper = 3f, targetPosition = hingeSign * steer * steeringLockDegrees };
				wheelHinge.useSpring = true;
			} else {
				wheelHinge.useSpring = false;
				var num = WheelAngle();
				if (!(Mathf.Abs(num) > 8f)) {
					wheelWasHeld = isWheelHeld;
					return;
				}
				if (!(Mathf.Abs(wheelHinge.angle) > 8f)) {
					wheelWasHeld = isWheelHeld;
					return;
				}
				hingeSign = (!(num * wheelHinge.angle >= 0) ? -1f : 1f);
				wheelWasHeld = isWheelHeld;
				return;
			}
			if (!wheelWasHeld) {
				wheelWasHeld = isWheelHeld;
				return;
			}
			wheelBody.angularVelocity = Vector3.zero;
			wheelWasHeld = isWheelHeld;
		}

		private bool IsWheelHeld()
		{
			// Rebuilt from native code (token 0x060005CF, RVA 0x3180564)
			FindHands();
			var grahamVRGrabPhysicsArray = hands;
			var local = (grahamVRGrabPhysicsArray.Length > 0 ? 1 : 0);
			int num;
			if (grahamVRGrabPhysicsArray.Length < 1) {
				num = local;
			} else {
				var local2 = local;
				var local3 = 0;
				var num2 = grahamVRGrabPhysicsArray.Length & 0xFFFFFFFF;
				while (true) {
					var grahamVRGrabPhysics = grahamVRGrabPhysicsArray[local3];
					if (!(grahamVRGrabPhysics == null || !grahamVRGrabPhysics.isGrabbing)) {
						if (grahamVRGrabPhysics.fixedJoint != null) {
							if (grahamVRGrabPhysics.fixedJoint.connectedBody == wheelBody) {
								num = local2;
								break;
							}
						}
					}
					var local4 = (local3 + 1 < (int)grahamVRGrabPhysicsArray.Length ? 1 : 0);
					if (local3 + 1 < (int)grahamVRGrabPhysicsArray.Length) {
						local2 = local4;
						local3++;
						num2 = grahamVRGrabPhysicsArray.Length;
						continue;
					}
					num = local4;
					break;
				}
			}
			return (num & 1) != 0;
		}

		private void FixedUpdate()
		{
			// Rebuilt from native code (token 0x060005D0, RVA 0x31806B0)
			SyncProxy(false);
			if (dead) return;
			if (!this.InControl) return;
			Drive();
		}

		private void Drive()
		{
			// Rebuilt from native code (token 0x060005D1, RVA 0x31806E8)
			float num;
			float num2;
			float num3;
			var linearVelocity = body.linearVelocity;
			var forward = this.transform.forward;
			if (driverActor == -1) {
				if (!(Mathf.Abs(linearVelocity.z * forward.z + (linearVelocity.x * forward.x + linearVelocity.y * forward.y)) > 0.6f)) {
					num2 = parkBrakeTorque;
					num3 = 0;
				} else {
					num2 = idleBrakeTorque;
					num3 = 0;
				}
			} else {
				var num6 = idleBrakeTorque;
				if (!(throttle > 0.02f)) {
					if (!(throttle < -0.02f)) {
						num2 = num6;
						num3 = 0;
					} else if (!(linearVelocity.z * forward.z + (linearVelocity.x * forward.x + linearVelocity.y * forward.y) > 0.5f)) {
						if (!(linearVelocity.z * forward.z + (linearVelocity.x * forward.x + linearVelocity.y * forward.y) > -maxReverseSpeed)) {
							num2 = num6;
							num3 = 0;
						} else {
							num = motorTorque * 0.7f;
							num2 = 0;
							num3 = throttle * num;
						}
					} else {
						num2 = -(throttle * brakeTorque);
						num3 = 0;
					}
				} else if (!(linearVelocity.z * forward.z + (linearVelocity.x * forward.x + linearVelocity.y * forward.y) < -0.5f)) {
					if (!(linearVelocity.z * forward.z + (linearVelocity.x * forward.x + linearVelocity.y * forward.y) < maxSpeed)) {
						num2 = num6;
						num3 = 0;
					} else {
						num = motorTorque;
						num2 = 0;
						num3 = throttle * num;
					}
				} else {
					num2 = throttle * brakeTorque;
					num3 = 0;
				}
			}
			var wheelColliderArray = new WheelCollider[] { frontLeft, frontRight };
			if (!(wheelColliderArray.Length < 1)) {
				var local = 0;
				var num7 = wheelColliderArray.Length & 0xFFFFFFFF;
				while (true) {
					var wheelCollider = wheelColliderArray[local];
					if (wheelCollider != null) {
						wheelCollider.motorTorque = num3 * 0.5f;
						wheelCollider.brakeTorque = num2;
					}
					if (local + 1 < (int)wheelColliderArray.Length) {
						local++;
						num7 = wheelColliderArray.Length;
						continue;
					}
					break;
				}
			}
			float num4;
			float num5;
			if (maxSpeed == 1.5f) {
				num4 = 0;
				num5 = maxSpeed;
			} else {
				num4 = (((Mathf.Abs(linearVelocity.z * forward.z + (linearVelocity.x * forward.x + linearVelocity.y * forward.y)) + -1.5f) / (maxSpeed + -1.5f)) < 0 ? 0 : ((Mathf.Abs(linearVelocity.z * forward.z + (linearVelocity.x * forward.x + linearVelocity.y * forward.y)) + -1.5f) / (maxSpeed + -1.5f) > 1f ? 1f : (Mathf.Abs(linearVelocity.z * forward.z + (linearVelocity.x * forward.x + linearVelocity.y * forward.y)) + -1.5f) / (maxSpeed + -1.5f)));
				num5 = ((Mathf.Abs(linearVelocity.z * forward.z + (linearVelocity.x * forward.x + linearVelocity.y * forward.y)) + -1.5f) / (maxSpeed + -1.5f) > 1f ? 1f : (Mathf.Abs(linearVelocity.z * forward.z + (linearVelocity.x * forward.x + linearVelocity.y * forward.y)) + -1.5f) / (maxSpeed + -1.5f));
			}
			var fixedDeltaTime = Time.fixedDeltaTime;
			var local2 = rearSteerAngle + (!(-(steer * maxSteerAngle) * ((highSpeedSteer + -1f) * (num4 < 0 ? 0 : num4) + 1f) - rearSteerAngle >= 0) ? -(steerRate * fixedDeltaTime) : steerRate * fixedDeltaTime);
			rearSteerAngle = (!(Mathf.Abs(-(steer * maxSteerAngle) * ((highSpeedSteer + -1f) * (num4 < 0 ? 0 : num4) + 1f) - rearSteerAngle) <= steerRate * fixedDeltaTime) ? local2 : -(steer * maxSteerAngle) * ((highSpeedSteer + -1f) * (num4 < 0 ? 0 : num4) + 1f));
			var wheelColliderArray2 = new WheelCollider[] { rearLeft, rearRight };
			if (!(wheelColliderArray2.Length < 1)) {
				var local3 = 0;
				var num8 = wheelColliderArray2.Length & 0xFFFFFFFF;
				while (true) {
					var wheelCollider2 = wheelColliderArray2[local3];
					if (wheelCollider2 != null) {
						wheelCollider2.motorTorque = 0;
						wheelCollider2.brakeTorque = num2 * 0.4f;
						wheelCollider2.steerAngle = rearSteerAngle;
					}
					if (local3 + 1 < (int)wheelColliderArray2.Length) {
						local3++;
						num8 = wheelColliderArray2.Length;
						continue;
					}
					break;
				}
			}
			var up = this.transform.up;
			body.AddForce(new Vector3(-(up.x * Mathf.Abs(linearVelocity.z * forward.z + (linearVelocity.x * forward.x + linearVelocity.y * forward.y))) * 60f, -(up.y * Mathf.Abs(linearVelocity.z * forward.z + (linearVelocity.x * forward.x + linearVelocity.y * forward.y))) * 60f, -(up.z * Mathf.Abs(linearVelocity.z * forward.z + (linearVelocity.x * forward.x + linearVelocity.y * forward.y))) * 60f));
			AntiRoll(frontLeft, frontRight);
			AntiRoll(rearLeft, rearRight);
			var up2 = this.transform.up;
			var x_2 = Vector3.up.x;
			var y_2 = Vector3.up.y;
			var z_2 = Vector3.up.z;
			var angularVelocity = body.angularVelocity;
			var up3 = this.transform.up;
			float x;
			float y;
			float z;
			if (up3.z * up3.z + (up3.x * up3.x + up3.y * up3.y) < Mathf.Epsilon) {
				x = angularVelocity.x;
				y = angularVelocity.y;
				z = angularVelocity.z;
			} else {
				x = angularVelocity.x - up3.x * (angularVelocity.z * up3.z + (angularVelocity.x * up3.x + angularVelocity.y * up3.y)) / (up3.z * up3.z + (up3.x * up3.x + up3.y * up3.y));
				y = angularVelocity.y - up3.y * (angularVelocity.z * up3.z + (angularVelocity.x * up3.x + angularVelocity.y * up3.y)) / (up3.z * up3.z + (up3.x * up3.x + up3.y * up3.y));
				z = angularVelocity.z - up3.z * (angularVelocity.z * up3.z + (angularVelocity.x * up3.x + angularVelocity.y * up3.y)) / (up3.z * up3.z + (up3.x * up3.x + up3.y * up3.y));
			}
			var num9 = uprightAssist;
			var mass = body.mass;
			body.AddTorque(new Vector3(((up2.y * z_2 - up2.z * y_2) * num9 + x * num9 * -0.35f) * mass, ((up2.z * x_2 - up2.x * z_2) * num9 + y * num9 * -0.35f) * mass, mass * ((up2.x * y_2 - up2.y * x_2) * uprightAssist + z * uprightAssist * -0.35f)), ForceMode.Force);
		}

		private void AntiRoll(WheelCollider l, WheelCollider r)
		{
			// Rebuilt from native code (token 0x060005D2, RVA 0x3180DB0)
			if (l == null) return;
			if (r == null) return;
			var groundHit = l.GetGroundHit(out var slot_50);
			var groundHit2 = r.GetGroundHit(out var slot_0);
			float num;
			float num2;
			float num3;
			if (!groundHit) {
				if (!groundHit2) return;
				num = 1f;
			} else {
				var vector3 = l.transform.InverseTransformPoint(slot_50.point);
				var radius = l.radius;
				var suspensionDistance = l.suspensionDistance;
				if (groundHit2) {
					num = (-vector3.y - radius) / (suspensionDistance < 0.01f ? 0.01f : suspensionDistance);
				} else {
					num2 = ((-vector3.y - radius) / (suspensionDistance < 0.01f ? 0.01f : suspensionDistance) + -1f) * antiRoll;
					var up = l.transform.up;
					body.AddForceAtPosition(new Vector3(-(num2 * up.x), -(num2 * up.y), -(num2 * up.z)), l.transform.position);
					if (!groundHit2) return;
					num3 = num2;
					var up2 = r.transform.up;
					body.AddForceAtPosition(new Vector3(num3 * up2.x, num3 * up2.y, num3 * up2.z), r.transform.position);
					return;
				}
			}
			var vector32 = r.transform.InverseTransformPoint(slot_0.point);
			var suspensionDistance2 = r.suspensionDistance;
			var local = antiRoll * (num - (-vector32.y - r.radius) / (suspensionDistance2 < 0.01f ? 0.01f : suspensionDistance2));
			if (!groundHit) {
				num3 = local;
				var up3 = r.transform.up;
				body.AddForceAtPosition(new Vector3(num3 * up3.x, num3 * up3.y, num3 * up3.z), r.transform.position);
				return;
			}
			num2 = local;
			var up4 = l.transform.up;
			body.AddForceAtPosition(new Vector3(-(num2 * up4.x), -(num2 * up4.y), -(num2 * up4.z)), l.transform.position);
			if (!groundHit2) return;
			num3 = num2;
			var up5 = r.transform.up;
			body.AddForceAtPosition(new Vector3(num3 * up5.x, num3 * up5.y, num3 * up5.z), r.transform.position);
		}

		private void UpdateWheelMeshes(bool control)
		{
			// Rebuilt from native code (token 0x060005D3, RVA 0x317EF90)
			float num = default;
			float num2 = default;
			float num3 = default;
			float num4 = default;
			float num5 = default;
			float num6 = default;
			float num7 = default;
			float num8 = default;
			float num9 = default;
			Quaternion quaternion = default;
			Vector3 vector3 = default;
			var wheelColliderArray = new WheelCollider[] { frontLeft, frontRight, rearLeft, rearRight };
			var transformArray = new Transform[] { frontLeftMesh, frontRightMesh, rearLeftMesh, rearRightMesh };
			var position = this.transform.position;
			var position2 = this.transform.position;
			var x = lastPos.x;
			lastPos.x = position2.x;
			var y = lastPos.y;
			lastPos.y = position2.y;
			var z = lastPos.z;
			lastPos.z = position2.z;
			if (!(Time.deltaTime > 0)) {
				num = 0;
			} else {
				var forward = this.transform.forward;
				num = ((position.z - z) * forward.z + ((position.x - x) * forward.x + (position.y - y) * forward.y)) / Time.deltaTime;
			}
			remoteSpeed = remoteSpeed + (num - remoteSpeed) * 0.2f;
			for (int local = 0; local < 4; local++) {
				var wheelCollider = wheelColliderArray[local];
				var transform = transformArray[local];
				if (!(wheelCollider == null)) {
					if (!(transform == null)) {
						if (!control || body.isKinematic) {
							var radius = wheelCollider.radius;
							spin[local] = spin[local] + Time.deltaTime * (remoteSpeed / (radius < 0.05f ? 0.05f : radius) * 57.29578f);
							if ((ulong)local < (ulong)2) {
								num2 = 0;
							} else {
								num2 = -(steer * maxSteerAngle);
							}
							var rotation = this.transform.rotation;
							var quaternion2 = Quaternion.Euler(0f, num2, 0f);
							var quaternion3 = Quaternion.Euler(spin[local], 0f, 0f);
							var position3 = wheelCollider.transform.position;
							var up = this.transform.up;
							var suspensionDistance = wheelCollider.suspensionDistance;
							var quaternion4 = MeshFix(local);
							var local2 = (rotation.w * quaternion2.w - rotation.x * quaternion2.x - rotation.y * quaternion2.y - rotation.z * quaternion2.z) * quaternion3.x;
							var local3 = (rotation.y * quaternion2.z + (rotation.w * quaternion2.x + rotation.x * quaternion2.w) - rotation.z * quaternion2.y) * quaternion3.w;
							var local4 = (rotation.w * quaternion2.w - rotation.x * quaternion2.x - rotation.y * quaternion2.y - rotation.z * quaternion2.z) * quaternion3.w;
							var local5 = (rotation.y * quaternion2.z + (rotation.w * quaternion2.x + rotation.x * quaternion2.w) - rotation.z * quaternion2.y) * quaternion3.x;
							var local6 = (rotation.w * quaternion2.w - rotation.x * quaternion2.x - rotation.y * quaternion2.y - rotation.z * quaternion2.z) * quaternion3.z;
							var local7 = (rotation.x * quaternion2.y + (rotation.w * quaternion2.z + rotation.z * quaternion2.w) - rotation.y * quaternion2.x) * quaternion3.w;
							var local8 = (rotation.w * quaternion2.w - rotation.x * quaternion2.x - rotation.y * quaternion2.y - rotation.z * quaternion2.z) * quaternion3.y;
							var local9 = (rotation.z * quaternion2.x + (rotation.w * quaternion2.y + rotation.y * quaternion2.w) - rotation.x * quaternion2.z) * quaternion3.w;
							var local10 = (rotation.z * quaternion2.x + (rotation.w * quaternion2.y + rotation.y * quaternion2.w) - rotation.x * quaternion2.z) * quaternion3.z;
							var local11 = (rotation.z * quaternion2.x + (rotation.w * quaternion2.y + rotation.y * quaternion2.w) - rotation.x * quaternion2.z) * quaternion3.y;
							var local12 = (rotation.y * quaternion2.z + (rotation.w * quaternion2.x + rotation.x * quaternion2.w) - rotation.z * quaternion2.y) * quaternion3.y;
							var local13 = (rotation.z * quaternion2.x + (rotation.w * quaternion2.y + rotation.y * quaternion2.w) - rotation.x * quaternion2.z) * quaternion3.x;
							var local14 = (rotation.x * quaternion2.y + (rotation.w * quaternion2.z + rotation.z * quaternion2.w) - rotation.y * quaternion2.x) * quaternion3.x;
							var local15 = (rotation.x * quaternion2.y + (rotation.w * quaternion2.z + rotation.z * quaternion2.w) - rotation.y * quaternion2.x) * quaternion3.y;
							var local16 = (rotation.x * quaternion2.y + (rotation.w * quaternion2.z + rotation.z * quaternion2.w) - rotation.y * quaternion2.x) * quaternion3.z;
							var local17 = (rotation.y * quaternion2.z + (rotation.w * quaternion2.x + rotation.x * quaternion2.w) - rotation.z * quaternion2.y) * quaternion3.z;
							num3 = position3.x - up.x * (suspensionDistance * 0.5f);
							num4 = (local14 + (local8 + local9) - local17) * quaternion4.z + ((local4 - local5 - local11 - local16) * quaternion4.x + (local10 + (local2 + local3) - local15) * quaternion4.w) - (local12 + (local6 + local7) - local13) * quaternion4.y;
							num5 = (local12 + (local6 + local7) - local13) * quaternion4.x + ((local4 - local5 - local11 - local16) * quaternion4.y + (local14 + (local8 + local9) - local17) * quaternion4.w) - (local10 + (local2 + local3) - local15) * quaternion4.z;
							num6 = (local10 + (local2 + local3) - local15) * quaternion4.y + ((local4 - local5 - local11 - local16) * quaternion4.z + (local12 + (local6 + local7) - local13) * quaternion4.w) - (local14 + (local8 + local9) - local17) * quaternion4.x;
							num7 = (local4 - local5 - local11 - local16) * quaternion4.w - (local10 + (local2 + local3) - local15) * quaternion4.x - (local14 + (local8 + local9) - local17) * quaternion4.y - (local12 + (local6 + local7) - local13) * quaternion4.z;
							num8 = position3.z - up.z * (suspensionDistance * 0.5f);
							num9 = position3.y - up.y * (suspensionDistance * 0.5f);
						} else {
							wheelCollider.GetWorldPose(out vector3, out quaternion);
							var x_2 = vector3.x;
							var y_2 = vector3.y;
							var x_3 = quaternion.x;
							var y_3 = quaternion.y;
							var z_2 = quaternion.z;
							var w = quaternion.w;
							var z_3 = vector3.z;
							var quaternion5 = MeshFix(local);
							num3 = x_2;
							num4 = y_3 * quaternion5.z + (w * quaternion5.x + x_3 * quaternion5.w) - z_2 * quaternion5.y;
							num5 = z_2 * quaternion5.x + (w * quaternion5.y + y_3 * quaternion5.w) - x_3 * quaternion5.z;
							num6 = x_3 * quaternion5.y + (w * quaternion5.z + z_2 * quaternion5.w) - y_3 * quaternion5.x;
							num7 = w * quaternion5.w - x_3 * quaternion5.x - y_3 * quaternion5.y - z_2 * quaternion5.z;
							num8 = z_3;
							num9 = y_2;
						}
						transform.SetPositionAndRotation(new Vector3(num3, num9, num8), new Quaternion(num4, num5, num6, num7));
					}
				}
			}
		}

		private Quaternion MeshFix(int i)
		{
			// Rebuilt from native code (token 0x060005D4, RVA 0x3181090)
			if (meshFix == null) {
				meshFix = new Quaternion[4];
				Transform[] meshes = new Transform[] { frontLeftMesh, frontRightMesh, rearLeftMesh, rearRightMesh };
				for (int k = 0; k < 4; k++) {
					meshFix[k] = meshes[k] == null ? Quaternion.identity : Quaternion.Inverse(transform.rotation) * meshes[k].rotation;
				}
			}
			return meshFix[i];
		}

		private void FindHands()
		{
			// Rebuilt from native code (token 0x060005D5, RVA 0x31774D4)
			if (!(Time.unscaledTime < nextHandSearch)) {
				nextHandSearch = Time.unscaledTime + 2f;
				var objectsByType = UnityEngine.Object.FindObjectsByType<GrahamVRGrabPhysics>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
				var list = new List<GrahamVRGrabPhysics>();
				for (int local = 0; local < objectsByType.Length; local++) {
					var grahamVRGrabPhysics = objectsByType[(int)local];
					if (grahamVRGrabPhysics.GetComponentInParent<GrahamVR.Networking.GrahamVRNetworkPlayer>() == null) {
						list.Add(grahamVRGrabPhysics);
					}
				}
				hands = list.ToArray();
				return;
			}
		}

		private static InputDevice Dev(bool left)
		{
			// Rebuilt from native code (token 0x060005D6, RVA 0x31813EC)
			return InputDevices.GetDeviceAtXRNode((!left ? XRNode.RightHand : XRNode.LeftHand));
		}

		private static float Axis1(bool left, InputFeatureUsage<float> u)
		{
			// Rebuilt from native code (token 0x060005D7, RVA 0x3181400)
			float num;
			var num2 = 0f;
			var deviceAtXRNode = InputDevices.GetDeviceAtXRNode((!left ? XRNode.RightHand : XRNode.LeftHand));
			if (!deviceAtXRNode.isValid) {
				num = 0;
			} else {
				num = (deviceAtXRNode.TryGetFeatureValue(u, out num2) ? num2 : 0);
			}
			return num;
		}

		private static bool Button(bool left, InputFeatureUsage<bool> u)
		{
			// Rebuilt from native code (token 0x060005D8, RVA 0x31814BC)
			bool flag;
			bool flag2 = false;
			var deviceAtXRNode = InputDevices.GetDeviceAtXRNode((!left ? XRNode.RightHand : XRNode.LeftHand));
			if (!deviceAtXRNode.isValid) {
				flag = false;
			} else {
				flag = deviceAtXRNode.TryGetFeatureValue(u, out flag2) & flag2;
			}
			return flag;
		}

		private static Vector2 Stick(bool left)
		{
			// Rebuilt from native code (token 0x060005D9, RVA 0x318157C)
			InputDevice device = InputDevices.GetDeviceAtXRNode(left ? XRNode.LeftHand : XRNode.RightHand);
			if (device.isValid && device.TryGetFeatureValue(UnityEngine.XR.CommonUsages.primary2DAxis, out Vector2 value)) {
				return value;
			}
			return Vector2.zero;
		}

		private bool HandOnWheel(GrahamVRGrabPhysics h, out float angle)
		{
			// Rebuilt from native code (token 0x060005DA, RVA 0x3181680)
			angle = 0f;
			if (steeringWheel == null || h == null) return false;
			if (Axis1(h.eh == easyInputs.EasyHand.LeftHand, UnityEngine.XR.CommonUsages.grip) < 0.55f) return false;
			Vector3 axis = transform.TransformDirection(steeringAxisLocal).normalized;
			Vector3 offset = h.transform.position - steeringWheel.position;
			float along = Vector3.Dot(axis, offset);
			if (Mathf.Abs(along) > 0.14f) return false;
			Vector3 inPlane = offset - axis * along;
			if (inPlane.magnitude > steeringRadius * scale + 0.14f) return false;
			Vector3 reference = Vector3.ProjectOnPlane(transform.forward, axis).normalized;
			angle = Vector3.SignedAngle(reference, inPlane, axis);
			return true;
		}

		private void TryEnter()
		{
			// Rebuilt from native code (token 0x060005DD, RVA 0x317EA98)
			var num = 0f;
			if (dead || GrahamVRForklift.localDriving != null || !(Time.unscaledTime >= exitBlockUntil)) {
				var deltaTime = Time.deltaTime;
				lastTick = 0;
				EnterProgress = (!(Mathf.Abs(0 - EnterProgress) <= deltaTime * 3f) ? EnterProgress + (!(0 - EnterProgress >= 0) ? -(deltaTime * 3f) : deltaTime * 3f) : 0);
				return;
			}
			if (!(driverActor == -1 || !this.Networked)) {
				var currentRoom = PhotonNetwork.CurrentRoom;
				if (!(currentRoom == null || currentRoom.GetPlayer(driverActor, false) == null)) {
					var deltaTime2 = Time.deltaTime;
					lastTick = 0;
					EnterProgress = (!(Mathf.Abs(0 - EnterProgress) <= deltaTime2 * 3f) ? EnterProgress + (!(0 - EnterProgress >= 0) ? -(deltaTime2 * 3f) : deltaTime2 * 3f) : 0);
					return;
				}
			}
			FindHands();
			var grahamVRGrabPhysicsArray = hands;
			if (grahamVRGrabPhysicsArray.Length < 1) {
				var deltaTime3 = Time.deltaTime;
				lastTick = 0;
				EnterProgress = (!(Mathf.Abs(0 - EnterProgress) <= deltaTime3 * 3f) ? EnterProgress + (!(0 - EnterProgress >= 0) ? -(deltaTime3 * 3f) : deltaTime3 * 3f) : 0);
				return;
			}
			var local = 0;
			var num2 = grahamVRGrabPhysicsArray.Length & 0xFFFFFFFF;
			while (!HandOnWheel(grahamVRGrabPhysicsArray[local], out num)) {
				if (local + 1 < (int)grahamVRGrabPhysicsArray.Length) {
					local++;
					num2 = grahamVRGrabPhysicsArray.Length;
					continue;
				}
				var deltaTime4 = Time.deltaTime;
				lastTick = 0;
				EnterProgress = (!(Mathf.Abs(0 - EnterProgress) <= deltaTime4 * 3f) ? EnterProgress + (!(0 - EnterProgress >= 0) ? -(deltaTime4 * 3f) : deltaTime4 * 3f) : 0);
				return;
			}
			var deltaTime5 = Time.deltaTime;
			var local2 = EnterProgress + (!(1f - EnterProgress >= 0) ? -(deltaTime5 / (enterHoldTime < 0.05f ? 0.05f : enterHoldTime)) : deltaTime5 / (enterHoldTime < 0.05f ? 0.05f : enterHoldTime));
			var local3 = (!(Mathf.Abs(1f - EnterProgress) <= deltaTime5 / (enterHoldTime < 0.05f ? 0.05f : enterHoldTime)) ? local2 : 1f);
			EnterProgress = local3;
			if (!((Mathf.Floor(local3 * 4f) == float.PositiveInfinity ? -0x80000000 : Mathf.FloorToInt(local3 * 4f)) <= lastTick)) {
				lastTick = (Mathf.Floor(local3 * 4f) == float.PositiveInfinity ? -0x80000000 : Mathf.FloorToInt(local3 * 4f));
				GrahamVRForklift.Haptic((float)(Mathf.Floor(local3 * 4f) == float.PositiveInfinity ? -0x80000000 : Mathf.FloorToInt(local3 * 4f)) * 0.06f + 0.08f, 0.03f);
			}
			if (!(EnterProgress >= 1f)) {
				return;
			}
			EnterProgress = 0f;
			lastTick = 0;
			Enter();
		}

		private void Enter()
		{
			// Rebuilt from native code (token 0x060005DE, RVA 0x3181B38)
			GrahamVRContinuousMovementPhysics move = FindLocalMove();
			if (move == null) return;
			playerMove = move;
			playerBody = move.rb != null ? move.rb : move.GetComponent<Rigidbody>();
			if (playerBody == null) return;
			Camera camera = move.GetComponentInChildren<Camera>();
			playerHead = camera != null ? camera.transform : move.directionSource;
			playerTurn = move.GetComponent<GrahamVRTurn>();
			if (Networked && !photonView.IsMine) {
				photonView.RequestOwnership();
			}
			iDrive = true;
			localDriving = this;
			driverActor = Networked ? PhotonNetwork.LocalPlayer.ActorNumber : 0;
			handAngle.Clear();
			playerMove.enabled = false;
			if (playerTurn != null) {
				playerTurn.enabled = false;
			}
			playerWasKinematic = playerBody.isKinematic;
			playerBody.linearVelocity = Vector3.zero;
			playerBody.isKinematic = true;
			playerColliders.Clear();
			playerBody.transform.root.GetComponentsInChildren(true, playerColliders);
			foreach (Collider mine in playerColliders) {
				foreach (Collider other in myColliders) {
					if (mine == null || other == null) continue;
					Physics.IgnoreCollision(mine, other, true);
				}
			}
			Vector3 seatPos = (driverSeat != null ? driverSeat : transform).position;
			Transform look = playerHead != null ? playerHead : playerBody.transform;
			Quaternion turn = Quaternion.FromToRotation(Flat(look.forward), Flat(transform.forward));
			Vector3 head = playerHead != null ? playerHead.position : playerBody.position;
			Vector3 bodyAt = head + turn * (playerBody.position - head);
			Quaternion bodyRot = playerBody.rotation;
			Vector3 roof = transform.TransformPoint(0f, roofHeightLocal, 0f);
			float playerScale = Mathf.Max(playerBody.transform.lossyScale.y, 0.3f);
			Vector3 lift = seatPos - head;
			lift.y = seatPos.y - bodyAt.y;
			lift.y -= Mathf.Max(0f, seatPos.y + (head.y - bodyAt.y) - (roof.y - 0.2f));
			lift.y -= Mathf.Max(0f, head.y + lift.y - (seatPos.y + (seatedEyeHeight + seatRaise) * playerScale));
			seatOffsetLocal = transform.InverseTransformPoint(bodyAt + lift);
			seatRotOffset = Quaternion.Inverse(YawOnly(transform.rotation)) * (turn * bodyRot);
			StartClimb(transform.InverseTransformPoint(playerBody.position), Quaternion.Inverse(YawOnly(transform.rotation)) * playerBody.rotation, seatOffsetLocal, seatRotOffset, false);
			Haptic(0.35f, 0.1f);
		}

		private void Exit()
		{
			// Rebuilt from native code (token 0x060005DF, RVA 0x3182A30)
			if (!climbingOut) {
				throttle = 0f;
				hornOn = false;
				driverActor = -1;
				if (playerBody != null) {
					var num = OutsideHalfWidth();
					var z = seatOffsetLocal.z;
					var quaternion = Quaternion.AngleAxis(-35f, Vector3.up);
					var x = seatRotOffset.x;
					var y = seatRotOffset.y;
					var z_2 = seatRotOffset.z;
					var w = seatRotOffset.w;
					climbing = true;
					climbingOut = true;
					climbFromRot = new Quaternion(x, y, z_2, w);
					climbTo.x = -(num + 0.55f);
					climbFrom = seatOffsetLocal;
					climbTo.y = 0.03f;
					climbTo.z = z;
					climbT = 0f;
					stepBuzzed = false;
					climbToRot = new Quaternion(x * quaternion.w + quaternion.x * w + quaternion.y * z_2 - quaternion.z * y, y * quaternion.w + quaternion.y * w + quaternion.z * x - quaternion.x * z_2, z_2 * quaternion.w + quaternion.z * w + quaternion.x * y - quaternion.y * x, w * quaternion.w - quaternion.x * x - quaternion.y * y - quaternion.z * z_2);
					GrahamVRForklift.Haptic(0.25f, 0.08f);
					return;
				}
				FinishExit();
			}
		}

		private float OutsideHalfWidth()
		{
			// Rebuilt from native code (token 0x060005E0, RVA 0x3182C28)
			float half = 0.6f;
			foreach (Collider c in myColliders) {
				if (c == null || c is WheelCollider || c.isTrigger) continue;
				half = Mathf.Max(half, Mathf.Abs(transform.InverseTransformPoint(c.bounds.min).x), Mathf.Abs(transform.InverseTransformPoint(c.bounds.max).x));
			}
			return Mathf.Min(half, 1.6f);
		}

		private void StartClimb(Vector3 fromLocal, Quaternion fromRot, Vector3 toLocal, Quaternion toRot, bool outwards)
		{
			// Rebuilt from native code (token 0x060005E1, RVA 0x31829E0)
			climbing = true;
			climbingOut = outwards;
			climbT = 0f;
			stepBuzzed = false;
			climbFrom = fromLocal;
			climbTo = toLocal;
			climbFromRot = fromRot;
			climbToRot = toRot;
		}

		private void BeginExitForced()
		{
			// Rebuilt from native code (token 0x060005E2, RVA 0x317E620)
			FinishExit();
		}

		private void FinishExit()
		{
			// Rebuilt from native code (token 0x060005E3, RVA 0x3176BE4)
			iDrive = false;
			climbing = false; climbingOut = false;
			if (GrahamVRForklift.localDriving == this) {
				GrahamVRForklift.localDriving = null;
			}
			throttle = 0f;
			driverActor = -1;
			hornOn = false;
			exitBlockUntil = Time.unscaledTime + 1.5f;
			if (playerBody != null) {
				playerBody.isKinematic = playerWasKinematic;
				if (!playerBody.isKinematic) {
					playerBody.linearVelocity = Vector3.zero;
				}
			}
			foreach (var current in playerColliders) {
				foreach (var current2 in myColliders) {
					if (current == null) {
						continue;
					}
					if (current2 == null) {
						continue;
					}
					Physics.IgnoreCollision(current, current2, false);
				}
			}
			if (playerMove != null) {
				playerMove.enabled = true;
			}
			if (playerTurn == null) return;
			playerTurn.enabled = true;
		}

		private void SetBody(Vector3 pos, Quaternion rot)
		{
			// Rebuilt from native code (token 0x060005E4, RVA 0x3182F84)
			playerBody.position = pos;
			playerBody.rotation = rot;
			playerBody.transform.SetPositionAndRotation(pos, rot);
		}

		private void CarryPlayer(float dt)
		{
			// Rebuilt from native code (token 0x060005E5, RVA 0x317B398)
			float w;
			float y;
			float y_2;
			float z;
			float x;
			float x_2;
			float z_2;
			float z_3;
			float x_3;
			float y_3;
			if (playerBody != null) {
				if (!climbing) {
					w = seatRotOffset.w;
					y = seatRotOffset.y;
					y_2 = seatOffsetLocal.y;
					z = seatRotOffset.z;
					x = seatRotOffset.x;
					x_2 = seatOffsetLocal.x;
					z_2 = seatOffsetLocal.z;
				} else {
					var z_4 = climbFrom.z;
					var x_4 = climbFrom.x;
					var local = ((climbT + dt / (climbTime < 0.1f ? 0.1f : climbTime)) > 1f ? 1f : climbT + dt / (climbTime < 0.1f ? 0.1f : climbTime)) * 1.6f;
					var local2 = ((climbT + dt / (climbTime < 0.1f ? 0.1f : climbTime)) > 1f ? 1f : climbT + dt / (climbTime < 0.1f ? 0.1f : climbTime));
					climbT = local2;
					var local3 = (((!climbingOut ? local + -0.6f : local) < 0 ? 0 : ((!climbingOut ? local + -0.6f : local) > 1f ? 1f : (!climbingOut ? local + -0.6f : local))) < 0 ? 0 : ((!climbingOut ? local + -0.6f : local) < 0 ? 0 : ((!climbingOut ? local + -0.6f : local) > 1f ? 1f : (!climbingOut ? local + -0.6f : local)))) * ((((!climbingOut ? local + -0.6f : local) < 0 ? 0 : ((!climbingOut ? local + -0.6f : local) > 1f ? 1f : (!climbingOut ? local + -0.6f : local))) < 0 ? 0 : ((!climbingOut ? local + -0.6f : local) < 0 ? 0 : ((!climbingOut ? local + -0.6f : local) > 1f ? 1f : (!climbingOut ? local + -0.6f : local)))) * ((((!climbingOut ? local + -0.6f : local) < 0 ? 0 : ((!climbingOut ? local + -0.6f : local) > 1f ? 1f : (!climbingOut ? local + -0.6f : local))) < 0 ? 0 : ((!climbingOut ? local + -0.6f : local) < 0 ? 0 : ((!climbingOut ? local + -0.6f : local) > 1f ? 1f : (!climbingOut ? local + -0.6f : local)))) + (((!climbingOut ? local + -0.6f : local) < 0 ? 0 : ((!climbingOut ? local + -0.6f : local) > 1f ? 1f : (!climbingOut ? local + -0.6f : local))) < 0 ? 0 : ((!climbingOut ? local + -0.6f : local) < 0 ? 0 : ((!climbingOut ? local + -0.6f : local) > 1f ? 1f : (!climbingOut ? local + -0.6f : local))))));
					var local4 = (((!climbingOut ? local + -0.6f : local) < 0 ? 0 : ((!climbingOut ? local + -0.6f : local) > 1f ? 1f : (!climbingOut ? local + -0.6f : local))) < 0 ? 0 : ((!climbingOut ? local + -0.6f : local) < 0 ? 0 : ((!climbingOut ? local + -0.6f : local) > 1f ? 1f : (!climbingOut ? local + -0.6f : local)))) * ((((!climbingOut ? local + -0.6f : local) < 0 ? 0 : ((!climbingOut ? local + -0.6f : local) > 1f ? 1f : (!climbingOut ? local + -0.6f : local))) < 0 ? 0 : ((!climbingOut ? local + -0.6f : local) < 0 ? 0 : ((!climbingOut ? local + -0.6f : local) > 1f ? 1f : (!climbingOut ? local + -0.6f : local)))) * 3f);
					var local5 = ((local4 - local3 + (1f - (local4 - local3)) * 0) < 0 ? 0 : (local4 - local3 + (1f - (local4 - local3)) * 0 > 1f ? 1f : local4 - local3 + (1f - (local4 - local3)) * 0)) * (climbTo.z - z_4);
					var local6 = ((local4 - local3 + (1f - (local4 - local3)) * 0) < 0 ? 0 : (local4 - local3 + (1f - (local4 - local3)) * 0 > 1f ? 1f : local4 - local3 + (1f - (local4 - local3)) * 0)) * (climbTo.x - x_4);
					var local7 = climbFrom.y + ((local2 * local2 * (3f - (local2 + local2))) < 0 ? 0 : (local2 * local2 * (3f - (local2 + local2)) > 1f ? 1f : local2 * local2 * (3f - (local2 + local2)))) * (climbTo.y - climbFrom.y);
					var local8 = Mathf.Sin(local2 * local2 * (3f - (local2 + local2)) * 3.1415927f) * climbArc;
					var quaternion = Quaternion.Slerp(climbFromRot, climbToRot, local2 * local2 * (3f - (local2 + local2)));
					if (!(stepBuzzed || !(climbT > 0.45f))) {
						stepBuzzed = true;
						GrahamVRForklift.Haptic(0.3f, 0.06f);
					}
					if (!(climbT >= 1f)) {
						w = quaternion.w;
						y = quaternion.y;
						y_2 = local8 + local7;
						z = quaternion.z;
						x = quaternion.x;
						x_2 = x_4 + local6;
						z_2 = z_4 + local5;
					} else {
						climbing = false;
						if (!climbingOut) {
							w = quaternion.w;
							y = quaternion.y;
							y_2 = local8 + local7;
							z = quaternion.z;
							x = quaternion.x;
							x_2 = x_4 + local6;
							z_2 = z_4 + local5;
						} else {
							var vector3 = this.transform.TransformPoint(climbTo);
							var quaternion2 = GrahamVRForklift.YawOnly(this.transform.rotation);
							SetBody(vector3, new Quaternion(climbToRot.x * quaternion2.w + quaternion2.x * climbToRot.w + quaternion2.y * climbToRot.z - quaternion2.z * climbToRot.y, climbToRot.y * quaternion2.w + quaternion2.y * climbToRot.w + quaternion2.z * climbToRot.x - quaternion2.x * climbToRot.z, climbToRot.z * quaternion2.w + quaternion2.z * climbToRot.w + quaternion2.x * climbToRot.y - quaternion2.y * climbToRot.x, climbToRot.w * quaternion2.w - quaternion2.x * climbToRot.x - quaternion2.y * climbToRot.y - quaternion2.z * climbToRot.z));
							FinishExit();
							return;
						}
					}
				}
				var vector32 = this.transform.TransformPoint(new Vector3(x_2, y_2, z_2));
				var quaternion3 = GrahamVRForklift.YawOnly(this.transform.rotation);
				var position = playerBody.position;
				var rotation = playerBody.rotation;
				var linearVelocity = playerBody.linearVelocity;
				playerBody.position = vector32;
				playerBody.rotation = new Quaternion(z * quaternion3.y + (x * quaternion3.w + w * quaternion3.x) - y * quaternion3.z, x * quaternion3.z + (y * quaternion3.w + w * quaternion3.y) - z * quaternion3.x, y * quaternion3.x + (z * quaternion3.w + w * quaternion3.z) - x * quaternion3.y, w * quaternion3.w - x * quaternion3.x - y * quaternion3.y - z * quaternion3.z);
				playerBody.transform.SetPositionAndRotation(vector32, new Quaternion(z * quaternion3.y + (x * quaternion3.w + w * quaternion3.x) - y * quaternion3.z, x * quaternion3.z + (y * quaternion3.w + w * quaternion3.y) - z * quaternion3.x, y * quaternion3.x + (z * quaternion3.w + w * quaternion3.z) - x * quaternion3.y, w * quaternion3.w - x * quaternion3.x - y * quaternion3.y - z * quaternion3.z));
				if (!body.isKinematic) {
					var pointVelocity = body.GetPointVelocity(vector32);
					z_3 = pointVelocity.z;
					x_3 = pointVelocity.x;
					y_3 = pointVelocity.y;
				} else {
					z_3 = Vector3.zero.z;
					x_3 = Vector3.zero.x;
					y_3 = Vector3.zero.y;
				}
				if (!playerBody.isKinematic) {
					playerBody.linearVelocity = new Vector3(x_3, y_3, z_3);
					playerBody.angularVelocity = Vector3.zero;
				}
				var quaternion4 = Quaternion.Inverse(rotation);
				FindHands();
				var grahamVRGrabPhysicsArray = hands;
				if (grahamVRGrabPhysicsArray.Length < 1) return;
				var local9 = (x * quaternion3.z + (y * quaternion3.w + w * quaternion3.y) - z * quaternion3.x) * quaternion4.z + ((w * quaternion3.w - x * quaternion3.x - y * quaternion3.y - z * quaternion3.z) * quaternion4.x + (z * quaternion3.y + (x * quaternion3.w + w * quaternion3.x) - y * quaternion3.z) * quaternion4.w) - (y * quaternion3.x + (z * quaternion3.w + w * quaternion3.z) - x * quaternion3.y) * quaternion4.y;
				var local10 = (y * quaternion3.x + (z * quaternion3.w + w * quaternion3.z) - x * quaternion3.y) * quaternion4.x + ((w * quaternion3.w - x * quaternion3.x - y * quaternion3.y - z * quaternion3.z) * quaternion4.y + (x * quaternion3.z + (y * quaternion3.w + w * quaternion3.y) - z * quaternion3.x) * quaternion4.w) - (z * quaternion3.y + (x * quaternion3.w + w * quaternion3.x) - y * quaternion3.z) * quaternion4.z;
				var local11 = (w * quaternion3.w - x * quaternion3.x - y * quaternion3.y - z * quaternion3.z) * quaternion4.w - (z * quaternion3.y + (x * quaternion3.w + w * quaternion3.x) - y * quaternion3.z) * quaternion4.x - (x * quaternion3.z + (y * quaternion3.w + w * quaternion3.y) - z * quaternion3.x) * quaternion4.y - (y * quaternion3.x + (z * quaternion3.w + w * quaternion3.z) - x * quaternion3.y) * quaternion4.z;
				var local12 = (z * quaternion3.y + (x * quaternion3.w + w * quaternion3.x) - y * quaternion3.z) * quaternion4.y + ((w * quaternion3.w - x * quaternion3.x - y * quaternion3.y - z * quaternion3.z) * quaternion4.z + (y * quaternion3.x + (z * quaternion3.w + w * quaternion3.z) - x * quaternion3.y) * quaternion4.w) - (x * quaternion3.z + (y * quaternion3.w + w * quaternion3.y) - z * quaternion3.x) * quaternion4.x;
				var local13 = 0;
				var num = grahamVRGrabPhysicsArray.Length & 0xFFFFFFFF;
				while (true) {
					var grahamVRGrabPhysics = grahamVRGrabPhysicsArray[local13];
					if (!(grahamVRGrabPhysics == null || grahamVRGrabPhysics.transform.IsChildOf(playerBody.transform))) {
						var rigidbody = grahamVRGrabPhysics.GetComponent<Rigidbody>();
						if (!(rigidbody == null || rigidbody.isKinematic)) {
							var position2 = rigidbody.position;
							var vector33 = new Quaternion(local9, local10, local12, local11) * new Vector3(position2.x - position.x, position2.y - position.y, position2.z - position.z);
							var rotation2 = rigidbody.rotation;
							rigidbody.position = new Vector3(vector32.x + vector33.x, vector32.y + vector33.y, vector32.z + vector33.z);
							rigidbody.rotation = new Quaternion(local10 * rotation2.z + (local11 * rotation2.x + local9 * rotation2.w) - local12 * rotation2.y, local12 * rotation2.x + (local11 * rotation2.y + local10 * rotation2.w) - local9 * rotation2.z, local9 * rotation2.y + (local11 * rotation2.z + local12 * rotation2.w) - local10 * rotation2.x, local11 * rotation2.w - local9 * rotation2.x - local10 * rotation2.y - local12 * rotation2.z);
							grahamVRGrabPhysics.transform.SetPositionAndRotation(new Vector3(vector32.x + vector33.x, vector32.y + vector33.y, vector32.z + vector33.z), new Quaternion(local10 * rotation2.z + (local11 * rotation2.x + local9 * rotation2.w) - local12 * rotation2.y, local12 * rotation2.x + (local11 * rotation2.y + local10 * rotation2.w) - local9 * rotation2.z, local9 * rotation2.y + (local11 * rotation2.z + local12 * rotation2.w) - local10 * rotation2.x, local11 * rotation2.w - local9 * rotation2.x - local10 * rotation2.y - local12 * rotation2.z));
						}
					}
					if (local13 + 1 < (int)grahamVRGrabPhysicsArray.Length) {
						local13++;
						num = grahamVRGrabPhysicsArray.Length;
						continue;
					}
					break;
				}
				return;
			}
			FinishExit();
		}

		private void DriverInput()
		{
			// Rebuilt from native code (token 0x060005E6, RVA 0x317E624)
			float num;
			if (!climbing) {
				if (!GrahamVRForklift.Button(true, UnityEngine.XR.CommonUsages.primaryButton) && (!this.Networked || this.photonView.IsMine || !(Time.unscaledTime > (exitBlockUntil + 3f)) || this.photonView.Owner == null || this.photonView.Owner.ActorNumber == PhotonNetwork.LocalPlayer.ActorNumber || !(driverActor != PhotonNetwork.LocalPlayer.ActorNumber))) {
					if (IsWheelHeld()) {
						var num2 = WheelAngle();
						var num3 = Mathf.Exp(Time.deltaTime * -20f);
						var local = (((Mathf.Abs(num2) < 2f ? 0 : num2 - (!(num2 >= 0) ? -2f : 2f)) / (steeringLockDegrees + -2f < 1f ? 1f : steeringLockDegrees + -2f)) < -1f ? -1f : (((Mathf.Abs(num2) < 2f ? 0 : num2 - (!(num2 >= 0) ? -2f : 2f)) / (steeringLockDegrees + -2f < 1f ? 1f : steeringLockDegrees + -2f)) > 1f ? 1f : (Mathf.Abs(num2) < 2f ? 0 : num2 - (!(num2 >= 0) ? -2f : 2f)) / (steeringLockDegrees + -2f < 1f ? 1f : steeringLockDegrees + -2f))) - steer;
						steer = steer + local * ((1f - num3) < 0 ? 0 : (1f - num3 > 1f ? 1f : 1f - num3));
					}
					var num4 = GrahamVRForklift.Axis1(false, UnityEngine.XR.CommonUsages.trigger);
					var num5 = GrahamVRForklift.Axis1(true, UnityEngine.XR.CommonUsages.trigger);
					throttle = (System.Math.Max(Mathf.Abs(num4), Mathf.Abs(num5)) > 0.05f ? num4 - num5 : 0);
					if (!(Mathf.Abs(leverLift) < 0.01f)) {
						num = leverLift;
						if (num != 0) {
							var deltaTime = Time.deltaTime;
							forkLift = ((forkLift + num * forkSpeed / forkMaxLift * deltaTime) < 0 ? 0 : (forkLift + num * forkSpeed / forkMaxLift * deltaTime > 1f ? 1f : forkLift + num * forkSpeed / forkMaxLift * deltaTime));
						}
					} else {
						var vector2 = GrahamVRForklift.Stick(false);
						if (!(Mathf.Abs(vector2.y) < 0.25f)) {
							num = vector2.y;
							if (num != 0) {
								var deltaTime2 = Time.deltaTime;
								forkLift = ((forkLift + num * forkSpeed / forkMaxLift * deltaTime2) < 0 ? 0 : (forkLift + num * forkSpeed / forkMaxLift * deltaTime2 > 1f ? 1f : forkLift + num * forkSpeed / forkMaxLift * deltaTime2));
							}
						}
					}
					if (leverTilt != 0) {
						var deltaTime3 = Time.deltaTime;
						forkTilt = ((forkTilt + leverTilt * forkTiltSpeed * deltaTime3) < -1f ? -1f : (forkTilt + leverTilt * forkTiltSpeed * deltaTime3 > 1f ? 1f : forkTilt + leverTilt * forkTiltSpeed * deltaTime3));
					}
					if (leverShift != 0) {
						var deltaTime4 = Time.deltaTime;
						forkShift = ((forkShift + deltaTime4 * (leverShift * forkShiftSpeed / (forkMaxShift < 0.01f ? 0.01f : forkMaxShift))) < -1f ? -1f : ((forkShift + deltaTime4 * (leverShift * forkShiftSpeed / (forkMaxShift < 0.01f ? 0.01f : forkMaxShift))) > 1f ? 1f : forkShift + deltaTime4 * (leverShift * forkShiftSpeed / (forkMaxShift < 0.01f ? 0.01f : forkMaxShift))));
					}
					var flag = GrahamVRForklift.Button(false, UnityEngine.XR.CommonUsages.primaryButton);
					if (!flag || hornWasDown) {
						hornWasDown = flag;
						hornOn = flag;
						return;
					}
					GrahamVRForklift.Haptic(0.2f, 0.05f);
					hornWasDown = flag;
					hornOn = flag;
					return;
				}
				Exit();
				return;
			}
			throttle = 0f;
		}

		private GrahamVRContinuousMovementPhysics FindLocalMove()
		{
			// Rebuilt from native code (token 0x060005E7, RVA 0x317C020)
			GrahamVRContinuousMovementPhysics grahamVRContinuousMovementPhysics = default;
			var objectsByType = UnityEngine.Object.FindObjectsByType<GrahamVRContinuousMovementPhysics>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
			for (int local = 0; local < objectsByType.Length; local++) {
				var grahamVRContinuousMovementPhysics2 = objectsByType[(int)local];
				if (grahamVRContinuousMovementPhysics2.GetComponentInParent<GrahamVR.Networking.GrahamVRNetworkPlayer>() == null) {
					grahamVRContinuousMovementPhysics = grahamVRContinuousMovementPhysics2;
					return grahamVRContinuousMovementPhysics;
				}
			}
			grahamVRContinuousMovementPhysics = null;
			return grahamVRContinuousMovementPhysics;
		}

		private static Vector3 Flat(Vector3 v)
		{
			// Rebuilt from native code (token 0x060005E8, RVA 0x3182794)
			float x;
			float y;
			float z;
			if (!(v.x * v.x + v.z * v.z < 1e-04f)) {
				if (!(Mathf.Sqrt(v.x * v.x + v.z * v.z) > 1e-05f)) {
					x = Vector3.zero.x;
					y = Vector3.zero.y;
					z = Vector3.zero.z;
				} else {
					x = v.x / Mathf.Sqrt(v.x * v.x + v.z * v.z);
					y = 0f / Mathf.Sqrt(v.x * v.x + v.z * v.z);
					z = v.z / Mathf.Sqrt(v.x * v.x + v.z * v.z);
				}
			} else {
				x = Vector3.forward.x;
				y = Vector3.forward.y;
				z = Vector3.forward.z;
			}
			return new Vector3(x, y, z);
		}

		private static Quaternion YawOnly(Quaternion q)
		{
			// Rebuilt from native code (token 0x060005E9, RVA 0x31828BC)
			return Quaternion.LookRotation(GrahamVRForklift.Flat(q * Vector3.forward), Vector3.up);
		}

		private static void Haptic(float a, float t)
		{
			// Rebuilt from native code (token 0x060005EA, RVA 0x3181A14)
			var array = new bool[2];
			var length = array.Length;
			array[0] = true;
			if (length < 1) return;
			var local = 0;
			var num = length;
			while (true) {
				var deviceAtXRNode = InputDevices.GetDeviceAtXRNode((!array[local] ? XRNode.RightHand : XRNode.LeftHand));
				if (deviceAtXRNode.isValid) {
					deviceAtXRNode.SendHapticImpulse(0, a, t);
				}
				if (local + 1 < (int)array.Length) {
					local++;
					num = array.Length;
					continue;
				}
				break;
			}
		}

		private void UpdateAudio()
		{
			// Rebuilt from native code (token 0x060005EB, RVA 0x317F788)
			float num;
			if (!this.InControl || body.isKinematic) {
				num = remoteSpeed;
			} else {
				var linearVelocity = body.linearVelocity;
				var forward = this.transform.forward;
				num = linearVelocity.z * forward.z + (linearVelocity.x * forward.x + linearVelocity.y * forward.y);
			}
			var num7 = driverActor;
			int num2;
			if (dead || !(Time.time - lastActiveTime < engineIdleShutoff)) {
				var volume2 = idleSrc.volume;
				var deltaTime = Time.deltaTime;
				idleSrc.volume = (!(Mathf.Abs(0 - volume2) <= deltaTime * 0.8f) ? volume2 + (!(0 - volume2 >= 0) ? -(deltaTime * 0.8f) : deltaTime * 0.8f) : 0);
				var volume3 = revSrc.volume;
				var deltaTime2 = Time.deltaTime;
				revSrc.volume = (!(Mathf.Abs(0 - volume3) <= deltaTime2 + deltaTime2) ? volume3 + (!(0 - volume3 >= 0) ? -(deltaTime2 + deltaTime2) : deltaTime2 + deltaTime2) : 0);
				if (!(!(idleSrc.volume <= 0.001f) || !idleSrc.isPlaying)) {
					idleSrc.Stop();
				}
				if (!(revSrc.volume <= 0.001f) || !revSrc.isPlaying) {
					num2 = 0;
				} else {
					revSrc.Stop();
					num2 = 0;
				}
			} else {
				if (!(idleSrc.clip == null || idleSrc.isPlaying)) {
					idleSrc.time = UnityEngine.Random.Range(0, idleSrc.clip.length * 0.5f);
					idleSrc.Play();
				}
				if (revSrc.clip == null || revSrc.isPlaying) {
					num2 = 1;
				} else {
					revSrc.time = UnityEngine.Random.Range(0, revSrc.clip.length * 0.5f);
					revSrc.Play();
					num2 = 1;
				}
			}
			var local = ((Mathf.Abs(throttle) * 0.7f + Mathf.Abs(num) / maxSpeed * 0.5f) < 0 ? 0 : (Mathf.Abs(throttle) * 0.7f + Mathf.Abs(num) / maxSpeed * 0.5f > 1f ? 1f : Mathf.Abs(throttle) * 0.7f + Mathf.Abs(num) / maxSpeed * 0.5f));
			if (!((num2 & (idleSrc.clip != null ? 1 : 0)) != 1)) {
				var volume4 = idleSrc.volume;
				var deltaTime3 = Time.deltaTime;
				idleSrc.volume = (!(Mathf.Abs((num7 == -1 ? 0.32f : 0.55f) * volume - volume4) <= deltaTime3) ? volume4 + (!((num7 == -1 ? 0.32f : 0.55f) * volume - volume4 >= 0) ? -deltaTime3 : deltaTime3) : (num7 == -1 ? 0.32f : 0.55f) * volume);
				var pitch = idleSrc.pitch;
				var deltaTime4 = Time.deltaTime;
				idleSrc.pitch = pitch + ((num7 == -1 ? 0.85f : 0.95f) + local * 0.55f - pitch) * ((deltaTime4 * 4f) < 0 ? 0 : (deltaTime4 * 4f > 1f ? 1f : deltaTime4 * 4f));
			}
			float num3;
			if (!((num2 & (revSrc.clip != null ? 1 : 0)) != 1)) {
				var volume5 = revSrc.volume;
				if (num7 == -1) {
					num3 = 0;
				} else {
					num3 = local * 0.75f * volume;
				}
				var deltaTime5 = Time.deltaTime;
				revSrc.volume = (!(Mathf.Abs(num3 - volume5) <= deltaTime5 * 1.5f) ? volume5 + (!(num3 - volume5 >= 0) ? -(deltaTime5 * 1.5f) : deltaTime5 * 1.5f) : num3);
				var pitch2 = revSrc.pitch;
				var deltaTime6 = Time.deltaTime;
				revSrc.pitch = pitch2 + (local * 0.4f + 0.85f - pitch2) * ((deltaTime6 * 4f) < 0 ? 0 : (deltaTime6 * 4f > 1f ? 1f : deltaTime6 * 4f));
			}
			float num4;
			int num5;
			bool flag;
			if (num7 == -1) {
				num5 = 1;
				flag = false;
				reversingNow = flag;
			} else if (throttle < -0.05f) {
				num5 = 0;
				flag = !dead;
				reversingNow = flag;
			} else {
				if (!this.InControl) {
					num4 = remoteSpeed;
				} else {
					var linearVelocity2 = body.linearVelocity;
					var forward2 = this.transform.forward;
					num4 = linearVelocity2.z * forward2.z + (linearVelocity2.x * forward2.x + linearVelocity2.y * forward2.y);
				}
				if (num4 < -0.3f) {
					num5 = 0;
					flag = !dead;
					reversingNow = flag;
				} else {
					num5 = 1;
					flag = false;
					reversingNow = flag;
				}
			}
			if (beepSrc.clip != null) {
				if ((num5 & (1L << 0)) == 0) {
					if (!beepSrc.isPlaying) {
						beepSrc.volume = volume * 0.6f;
						beepSrc.Play();
					}
				} else if (beepSrc.isPlaying) {
					beepSrc.Stop();
				}
			}
			var num8 = forkLift;
			var num9 = prevFork;
			var num10 = forkTilt;
			var num11 = prevTilt;
			var num12 = forkShift;
			var num13 = prevShift;
			var deltaTime7 = Time.deltaTime;
			var num14 = forkShift;
			var audioSource = hydSrc;
			prevFork = forkLift;
			prevTilt = forkTilt;
			prevShift = num14;
			float num6;
			if (audioSource.clip != null) {
				if (!((Mathf.Abs(num8 - num9) + Mathf.Abs(num10 - num11) * 0.3f + Mathf.Abs(num12 - num13) * 0.3f) / System.Math.Max(deltaTime7, 1e-04f) > 0.02f)) {
					num6 = 0;
				} else {
					num6 = volume * 0.7f;
				}
				var deltaTime8 = Time.deltaTime;
				var local2 = (!(Mathf.Abs(num6 - hydVol) <= deltaTime8 * 3f) ? hydVol + (!(num6 - hydVol >= 0) ? -(deltaTime8 * 3f) : deltaTime8 * 3f) : num6);
				hydVol = local2;
				hydSrc.volume = local2;
				if (!(hydVol > 0.01f) || hydSrc.isPlaying) {
					if (!(!(hydVol <= 0.01f) || !hydSrc.isPlaying)) {
						hydSrc.Stop();
					}
				} else {
					hydSrc.time = UnityEngine.Random.Range(0, hydSrc.clip.length * 0.8f);
					hydSrc.Play();
				}
			}
			if (hornSrc.clip == null) return;
			if (!hornOn) {
				if (!hornSrc.isPlaying) return;
				if (!(hornSrc.time > 0.25f)) return;
				hornSrc.Stop();
				return;
			}
			if (!hornSrc.isPlaying) {
				hornSrc.volume = volume;
				hornSrc.Play();
				return;
			}
			if (hornOn) return;
			if (!hornSrc.isPlaying) return;
			if (!(hornSrc.time > 0.25f)) return;
			hornSrc.Stop();
		}

		private void FindTailLight()
		{
			// Rebuilt from native code (token 0x060005EC, RVA 0x317A2A8)
			tailBlock = new MaterialPropertyBlock();
			var componentsInChildren = GetComponentsInChildren<Renderer>(true);
			if (componentsInChildren.Length < 1) return;
			var local = 0;
			int num;
			while (true) {
				var renderer = componentsInChildren[(int)local];
				if (renderer.GetType() == typeof(ParticleSystemRenderer)) {
					num = local;
				} else {
					var sharedMaterials = renderer.sharedMaterials;
					if (sharedMaterials.Length < 1) {
						num = local;
					} else {
						var local2 = local;
						var local3 = 0;
						var num2 = sharedMaterials.Length & 0xFFFFFFFF;
						while (true) {
							if (sharedMaterials[local3] != null) {
								if (sharedMaterials[local3].name == tailLightMaterial) {
									tailRenderer = renderer;
									tailSlot = local3;
									return;
								}
							}
							if (local3 + 1 < (int)sharedMaterials.Length) {
								local3++;
								num2 = sharedMaterials.Length;
								continue;
							}
							break;
						}
						num = local2;
					}
				}
				if (num + 1 < componentsInChildren.Length) {
					local = num + 1;
					continue;
				}
				break;
			}
		}

		private void UpdateTailLight()
		{
			// Rebuilt from native code (token 0x060005ED, RVA 0x31801B4)
			if (tailRenderer == null) return;
			Color target;
			if (dead) {
				target = Color.black;
			} else if (reversingNow) {
				float time = beepSrc != null && beepSrc.clip != null && beepSrc.isPlaying ? beepSrc.time : Time.time;
				target = Mathf.Repeat(time - reverseFlashOffset, reverseFlashPeriod) < reverseFlashOn ? tailLightReverse : tailLightOff;
			} else {
				target = Time.time - lastActiveTime < engineIdleShutoff ? tailLightOn : tailLightOff;
			}
			Color glow = dead ? target : Color.Lerp(tailGlow, target, 1f - Mathf.Exp(Time.deltaTime * -30f));
			float rise = Mathf.Max(Mathf.Max(glow.r - tailGlow.r, glow.g - tailGlow.g), glow.b - tailGlow.b);
			float fall = Mathf.Max(Mathf.Max(tailGlow.r - glow.r, tailGlow.g - glow.g), tailGlow.b - glow.b);
			if (tailApplied && rise < 0.002f && fall < 0.002f) return;
			tailGlow = glow;
			tailApplied = true;
			tailRenderer.GetPropertyBlock(tailBlock, tailSlot);
			tailBlock.SetColor(EmissionId, tailGlow);
			if (!dead) {
				tailBlock.SetColor(ColorId, tailLightLens);
			}
			tailRenderer.SetPropertyBlock(tailBlock, tailSlot);
		}

		public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
		{
			// Rebuilt from native code (token 0x060005EE, RVA 0x3183038)
			bool flag;
			if (!stream.IsWriting) {
				netSteer = GrahamVRForklift.UnpackSigned(stream.ReceiveNext());
				throttle = GrahamVRForklift.UnpackSigned(stream.ReceiveNext());
				netForkLift = (float)(uint)((byte)stream.ReceiveNext()) / 255f;
				hornOn = (bool)stream.ReceiveNext();
				var num2 = (int)stream.ReceiveNext();
				if (!iDrive) {
					driverActor = num2;
				}
				var obj = stream.ReceiveNext();
				var num3 = maxHealth;
				var num4 = (byte)obj;
				netForkTilt = GrahamVRForklift.UnpackSigned(stream.ReceiveNext());
				netForkShift = GrahamVRForklift.UnpackSigned(stream.ReceiveNext());
				var num5 = (byte)stream.ReceiveNext();
				var obj2 = stream.ReceiveNext();
				if (num5 != life) {
					var flag2 = (bool)obj2;
					life = num5;
					Revive();
					if (iDrive) {
						flag = flag2;
					} else {
						driverActor = num2;
						flag = flag2;
					}
				} else {
					flag = (bool)obj2;
				}
				if (!(!(num3 * ((float)(uint)num4 / 255f) < health))) {
					health = num3 * ((float)(uint)num4 / 255f);
					lastHitTime = Time.time;
				}
				if (!(health <= 0) || dead) {
					if (!flag) return;
					if (!dead) return;
					SetHidden(true);
					return;
				}
				Explode(false);
				if (flag) {
					if (!dead) return;
					SetHidden(true);
					return;
				}
				return;
			}
			stream.SendNext((object)GrahamVRForklift.PackSigned(steer));
			stream.SendNext((object)GrahamVRForklift.PackSigned(throttle));
			var num6 = (double)(forkLift * 255f);
			var num7 = System.Math.Truncate(num6);
			var num8 = num6 - System.Math.Truncate(num6);
			double local;
			double num;
			if (forkLift * 255f >= 0) {
				if (num8 != 0.5) {
					num = System.Math.Floor((double)(forkLift * 255f) + 0.5);
				} else {
					local = 1.0;
					num = (((long)num7 & 1) == 0 ? num7 : num7 + local);
				}
			} else if (num8 != -0.5) {
				num = System.Math.Ceiling((double)(forkLift * 255f) + -0.5);
			} else {
				local = -1.0;
				num = (((long)num7 & 1) == 0 ? num7 : num7 + local);
			}
			stream.SendNext((object)((byte)((num == double.PositiveInfinity ? 0 : (int)num))));
			stream.SendNext((object)hornOn);
			num7 = driverActor;
			stream.SendNext((object)driverActor);
			stream.SendNext((object)((byte)((Mathf.Ceil(((health / (maxHealth < 1f ? 1f : maxHealth)) < 0 ? 0 : ((health / (maxHealth < 1f ? 1f : maxHealth)) > 1f ? 1f : health / (maxHealth < 1f ? 1f : maxHealth)) * 255f)) == float.PositiveInfinity ? 0 : Mathf.CeilToInt(((health / (maxHealth < 1f ? 1f : maxHealth)) < 0 ? 0 : ((health / (maxHealth < 1f ? 1f : maxHealth)) > 1f ? 1f : health / (maxHealth < 1f ? 1f : maxHealth)) * 255f))))));
			stream.SendNext((object)GrahamVRForklift.PackSigned(forkTilt));
			stream.SendNext((object)GrahamVRForklift.PackSigned(forkShift));
			stream.SendNext((object)life);
			stream.SendNext((object)hidden);
		}

		public GrahamVRForklift()
		{
			// Rebuilt from native code (token 0x060005EF, RVA 0x3183634)
			var z = Vector3.up.z;
			var x = Vector3.up.x;
			var y = Vector3.up.y;
			maxSpeed = 13f; maxReverseSpeed = 6f; motorTorque = 4200f; brakeTorque = 6000f;
			roofHeightLocal = 2.2f; centerOfMassLocal = new Vector3(0f, 0.45f, -0.3f);
			steeringRadius = 0.13f;
			idleBrakeTorque = 120f; parkBrakeTorque = 8000f; maxSteerAngle = 48f; highSpeedSteer = 0.3f;
			forkMaxLift = 1.3f;
			steerRate = 120f; antiRoll = 26000f; uprightAssist = 6f; steeringWheelLock = 420f;
			forkSpeed = 0.5f; forkMaxTilt = 10f; forkTiltSpeed = 0.6f; forkMaxShift = 0.12f;
			respawnAtStart = true;
			steeringAxisLocal = new Vector3(x, y, z);
			forkShiftSpeed = 0.15f; steeringLockDegrees = 160f; steeringWheelMass = 4f; engineIdleShutoff = 30f;
			maxHealth = 100f; despawnDelay = 2.5f;
			respawnDelay = 20f;
			tailLightMaterial = "Red";
			tailLightOff = new Color(0.25f, 0f, 0f, 1f); tailLightOn = new Color(1.2f, 0f, 0f, 1f);
			reverseFlashOn = 0.56f;
			tailLightReverse = new Color(4f, 0.55f, 0.35f, 1f); tailLightLens = new Color(0.3f, 0.03f, 0.03f, 1f);
			reverseFlashOffset = 0.345f; reverseFlashPeriod = 0.9985f;
			volume = 0.85f;
			driverActor = -1;
			scale = 1f;
			spin = new float[4];
			myColliders = new List<Collider>();
			hingeSign = 1f;
			proxyParts = new List<System.ValueTuple<Transform, Transform>>();
			boxColliders = new List<Collider>();
			lastActiveTime = -9999f;
			lastHitTime = -999f;
			hiddenRenderers = new Dictionary<Renderer, bool>();
			hiddenColliders = new Dictionary<Collider, bool>();
			hiddenCanvases = new Dictionary<Canvas, bool>();
			tailSlot = -1;
			climbTime = 0.9f; climbArc = 0.35f;
			playerColliders = new List<Collider>();
			hands = new GrahamVRGrabPhysics[0];
			handAngle = new Dictionary<GrahamVRGrabPhysics, float>();
			seatedEyeHeight = 1.12f; seatRaise = 0.15f;
			destroyedTextures = new Texture2D[0];
			respawnBlockedSince = -1f;
			enterHoldTime = 0.8f;
			burntTint = new Color(0.45f, 0.42f, 0.4f, 1f);
		}

		static GrahamVRForklift()
		{
			// Rebuilt from native code (token 0x060005F0, RVA 0x3183AD8)
			GrahamVRForklift.EmissionId = Shader.PropertyToID("_EmissionColor");
			GrahamVRForklift.ColorId = Shader.PropertyToID("_Color");
			GrahamVRForklift.allForklifts = new List<GrahamVRForklift>();
		}
	}
}
