using System;
using System.Runtime.CompilerServices;
using Photon.Pun;
using UnityEngine;

namespace GrahamVR.Company
{
	[RequireComponent(typeof(Rigidbody))]
	public class GrahamVRGun : GrahamVRGrabData
	{
		public enum FireMode
		{
			Automatic = 0,
			SemiAutomatic = 1
		}

		public enum Surface : byte
		{
			Default = 0,
			Concrete = 1,
			Metal = 2,
			Wood = 3,
			Ground = 4,
			Carpet = 5
		}

		[Serializable]
		public class SurfaceEffect
		{
			public Surface surface;

			public AudioClip[] impactSounds;

			public bool sparks;

			public bool dust;

			public Color dustColor;

			public bool bulletHole;

			public SurfaceEffect()
			{
				// Rebuilt from native code (token 0x0600164B, RVA 0x30E2CF4)
				dust = true;
				bulletHole = true;
				dustColor = new Color(0.75f, 0.74f, 0.7f, 0.55f);
			}
		}

		private struct Streak
		{
			public LineRenderer line;

			public Vector3 start;

			public Vector3 direction;

			public float distance;

			public float startTime;

			public bool active;
		}

		[Header("Fire")]
		public FireMode fireMode;

		public float shotsPerSecond;

		[Range(0.05f, 1f)]
		public float triggerThreshold;

		public float spreadDegrees;

		public float range;

		public float bulletDamage;

		public LayerMask hitMask;

		[Header("Cooldown (automatic reload)")]
		public int shotsBeforeCooldown;

		public float cooldownSeconds;

		[Header("Force")]
		public float hitForce;

		public float recoilForce;

		[Range(0f, 1f)]
		public float hapticAmplitude;

		public float hapticDuration;

		[Header("Muzzle")]
		public Transform shootPoint;

		public ParticleSystem muzzleFlash;

		public ParticleSystem muzzleFire;

		public ParticleSystem muzzleSmoke;

		public ParticleSystem muzzleSparks;

		public ParticleSystem shellEject;

		public Light muzzleLight;

		public float muzzleLightIntensity;

		public float muzzleLightRange;

		public float muzzleLightSeconds;

		[Header("Recoil (look only)")]
		public Transform recoilVisual;

		public float recoilBack;

		public float recoilPitch;

		public float recoilReturnSpeed;

		[Header("Bullet Streaks")]
		public LineRenderer tracerTemplate;

		public int tracerEvery;

		public float tracerSpeed;

		public float tracerLength;

		[Header("Impact")]
		public Material bulletHoleMaterial;

		public float bulletHoleSize;

		public ParticleSystem hitSparks;

		public ParticleSystem hitDust;

		public SurfaceEffect[] surfaces;

		[Header("Sound")]
		public AudioSource audioSource;

		public AudioClip[] shotSounds;

		[Range(0f, 1f)]
		public float shotVolume;

		[Range(0.5f, 2f)]
		public float shotPitch;

		[Range(0f, 0.3f)]
		public float pitchVariation;

		public AudioClip[] tailSounds;

		[Range(0f, 1f)]
		public float tailVolume;

		public bool distanceMuffling;

		public AudioClip cooldownSound;

		public AudioClip readySound;

		public AudioClip[] dropSounds;

		[Header("Testing in Unity (no headset needed, editor only)")]
		public KeyCode editorFireKey;

		private Rigidbody body;

		private PhotonView view;

		private GrahamVRGrabPhysics[] hands;

		private float nextHandSearch;

		private readonly RaycastHit[] hitBuffer;

		private static readonly Collider[] nearBuffer;

		private float nextShotTime;

		private int shotsInMagazine;

		private float cooldownEndsAt;

		private bool coolingDown;

		private bool triggerWasDown;

		private float nextOwnershipRequest;

		private float nextDropSound;

		private float lightPeak;

		private float lightStart;

		private Vector3 recoilRestPosition;

		private Quaternion recoilRestRotation;

		private float recoilAmount;

		private Streak[] streaks;

		private int nextStreak;

		private int streakCounter;

		private AudioLowPassFilter lowPass;

		private AudioSource tailSource;

		private AudioLowPassFilter tailLowPass;

		private AudioListener listener;

		private float nextListenerSearch;

		private int queuedTestShots;

		private bool testHoldFire;

		private bool guiFireHeld;

		private const float MuzzleLightMaxDistance = 18f;

		private const int MaxMuzzleLights = 3;

		private static int muzzleLightsOn;

		private bool muzzleLightCounted;

		public bool IsCoolingDown
		{
			get
			{
				// Rebuilt from native code (token 0x06001625, RVA 0x30DE984)
				return coolingDown;
			}
		}

		public bool TestHoldFire
		{
			get
			{
				// Rebuilt from native code (token 0x06001626, RVA 0x30DE98C)
				return testHoldFire;
			}
			set
			{
				// Rebuilt from native code (token 0x06001627, RVA 0x30DE994)
				testHoldFire = value;
			}
		}

		public static event Action<GrahamVRGun, RaycastHit> BulletHit;

		public void TestFire(int shots = 1)
		{
			// Rebuilt from native code (token 0x06001628, RVA 0x30DE99C)
			queuedTestShots = System.Math.Max((int)((queuedTestShots + (shots > 1 ? shots : 1)) < 500 ? queuedTestShots + (shots > 1 ? shots : 1) : 500), 0);
		}

		private void Awake()
		{
			// Rebuilt from native code (token 0x06001629, RVA 0x30DE9C4)
			body = GetComponent<Rigidbody>();
			view = GetComponent<PhotonView>();
			if (audioSource == null) {
				audioSource = GetComponent<AudioSource>();
			}
			if (audioSource != null) {
				audioSource.playOnAwake = false;
				lowPass = audioSource.GetComponent<AudioLowPassFilter>();
			}
			if (muzzleLight != null) {
				muzzleLight.enabled = false;
			}
			GrahamVRGun.KeepRunning(muzzleFlash);
			GrahamVRGun.KeepRunning(muzzleFire);
			GrahamVRGun.KeepRunning(muzzleSmoke);
			GrahamVRGun.KeepRunning(muzzleSparks);
			GrahamVRGun.KeepRunning(shellEject);
			GrahamVRGun.KeepRunning(hitSparks);
			GrahamVRGun.KeepRunning(hitDust);
			if (recoilVisual != null) {
				recoilRestPosition = recoilVisual.localPosition;
				recoilRestRotation = recoilVisual.localRotation;
			}
			BuildTracerPool();
			BuildTailSource();
		}

		private static void KeepRunning(ParticleSystem system)
		{
			// Rebuilt from native code (token 0x0600162A, RVA 0x30DEC44)
			if (system == null) return;
			if (!system.isPlaying) {
				system.Play(true);
			}
		}

		private void OnEnable()
		{
			// Rebuilt from native code (token 0x0600162B, RVA 0x30DF1A4)
			coolingDown = false; triggerWasDown = false;
			shotsInMagazine = 0;
			IsHeld = false;
		}

		private void OnDisable()
		{
			// Rebuilt from native code (token 0x0600162C, RVA 0x30DF1B4)
			IsHeld = false;
			queuedTestShots = 0;
			testHoldFire = false;
			MuzzleLightOff();
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x0600162D, RVA 0x30DF28C)
			UpdateEffects();
			if (!(!coolingDown || !(Time.time >= cooldownEndsAt))) {
				coolingDown = false;
				shotsInMagazine = 0;
				PlayClip(readySound, 0.6f, 1f);
			}
			if (!(queuedTestShots < 1 || coolingDown || !(Time.time >= nextShotTime))) {
				queuedTestShots = queuedTestShots - 1;
				Fire();
			}
			float num;
			float num2;
			bool flag;
			bool num3;
			if (!testHoldFire) {
				var flag2 = guiFireHeld;
				guiFireHeld = false;
				if (!flag2) {
					if (!UnityEngine.Application.isEditor || editorFireKey == KeyCode.None) {
						flag = false;
					} else {
						flag = GrahamVRGun.EditorKeyHeld(editorFireKey);
					}
					if (flag || IsHeld) {
						if (IsHeld) {
							num = (flag ? 1f : 0);
							if (view == null || !PhotonNetwork.InRoom || view.IsMine || !(Time.time >= nextOwnershipRequest)) {
								var num4 = ReadTrigger();
								num2 = (num > num4 ? num : num4);
							} else {
								nextOwnershipRequest = Time.time + 1f;
								view.RequestOwnership();
								var num5 = ReadTrigger();
								num2 = (num > num5 ? num : num5);
							}
						} else {
							num2 = (flag ? 1f : 0);
						}
					} else {
						num3 = false;
						triggerWasDown = num3;
						return;
					}
				} else if (!IsHeld) {
					num2 = 1f;
				} else {
					num = 1f;
					if (view == null || !PhotonNetwork.InRoom || view.IsMine || !(Time.time >= nextOwnershipRequest)) {
						var num6 = ReadTrigger();
						num2 = (num > num6 ? num : num6);
					} else {
						nextOwnershipRequest = Time.time + 1f;
						view.RequestOwnership();
						var num7 = ReadTrigger();
						num2 = (num > num7 ? num : num7);
					}
				}
			} else {
				guiFireHeld = false;
				if (!IsHeld) {
					num2 = 1f;
				} else {
					num = 1f;
					if (view == null || !PhotonNetwork.InRoom || view.IsMine || !(Time.time >= nextOwnershipRequest)) {
						var num8 = ReadTrigger();
						num2 = (num > num8 ? num : num8);
					} else {
						nextOwnershipRequest = Time.time + 1f;
						view.RequestOwnership();
						var num9 = ReadTrigger();
						num2 = (num > num9 ? num : num9);
					}
				}
			}
			var local = num2 >= triggerThreshold;
			if (!(num2 >= triggerThreshold)) {
				num3 = local;
				triggerWasDown = num3;
				return;
			}
			if (coolingDown) {
				num3 = local;
				triggerWasDown = num3;
				return;
			}
			if (!(Time.time >= nextShotTime)) {
				num3 = local;
				triggerWasDown = num3;
				return;
			}
			if (fireMode != FireMode.Automatic && triggerWasDown) {
				num3 = local;
				triggerWasDown = num3;
				return;
			}
			Fire();
			num3 = local;
			triggerWasDown = num3;
		}

		private void LateUpdate()
		{
			// Rebuilt from native code (token 0x0600162E, RVA 0x30E0370)
			if (recoilVisual == null) return;
			if (recoilAmount > 5e-04f) {
				recoilAmount = Mathf.Lerp(recoilAmount, 0f, 1f - Mathf.Exp(-recoilReturnSpeed * Time.deltaTime));
				if (recoilAmount < 5e-04f) {
					recoilAmount = 0f;
				}
			}
			recoilVisual.localPosition = recoilRestPosition + Vector3.back * (recoilBack * recoilAmount);
			recoilVisual.localRotation = recoilRestRotation * Quaternion.Euler(-(recoilAmount * recoilPitch), 0f, 0f);
		}

		private float ReadTrigger()
		{
			// Rebuilt from native code (token 0x0600162F, RVA 0x30E0180)
			GrahamVRGrabPhysics[] grahamVRGrabPhysicsArray;
			float num2;
			if (hands != null && hands.Length != 0) {
				grahamVRGrabPhysicsArray = hands;
			} else {
				if (Time.unscaledTime < nextHandSearch) {
					num2 = 0;
					return num2;
				}
				nextHandSearch = Time.unscaledTime + 1f;
				hands = UnityEngine.Object.FindObjectsByType<GrahamVRGrabPhysics>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
				var grahamVRGrabPhysicsArray2 = hands;
				if (grahamVRGrabPhysicsArray2.Length == 0) {
					num2 = 0;
					return num2;
				}
				grahamVRGrabPhysicsArray = grahamVRGrabPhysicsArray2;
			}
			if (grahamVRGrabPhysicsArray.Length < 1) {
				num2 = 0;
				return num2;
			}
			float num3 = 0f;
			var local = 0;
			var num4 = grahamVRGrabPhysicsArray.Length & 0xFFFFFFFF;
			float num;
			while (true) {
				var grahamVRGrabPhysics = grahamVRGrabPhysicsArray[local];
				if (grahamVRGrabPhysics == null) {
					num = num3;
				} else if (!grahamVRGrabPhysics.isGrabbing) {
					num = num3;
				} else if (grahamVRGrabPhysics.fixedJoint == null) {
					num = num3;
				} else if (grahamVRGrabPhysics.fixedJoint.connectedBody != body) {
					num = num3;
				} else {
					var triggerButtonFloat = easyInputs.EasyInputs.GetTriggerButtonFloat(grahamVRGrabPhysics.eh);
					num = (num3 > triggerButtonFloat ? num3 : triggerButtonFloat);
				}
				if (local + 1 < (int)grahamVRGrabPhysicsArray.Length) {
					num3 = num;
					local++;
					num4 = grahamVRGrabPhysicsArray.Length;
					continue;
				}
				break;
			}
			num2 = num;
			return num2;
		}

		private void Fire()
		{
			// Rebuilt from native code (token 0x06001630, RVA 0x30DF888)
			nextShotTime = Time.time + (shotsPerSecond > 0.01f ? 1f / shotsPerSecond : 0.1f);
			var muzzle = shootPoint == null ? this.transform : shootPoint;
			var origin = muzzle.position;
			var direction = Spread(muzzle.forward, spreadDegrees);
			var hit = FindHit(origin, direction, out var info);
			Vector3 endPoint;
			Vector3 normal;
			var surface = Surface.Default;
			Transform decalParent = null;
			if (!hit) {
				endPoint = origin + direction * range;
				normal = -direction;
			} else {
				endPoint = info.point;
				normal = info.normal;
				surface = SurfaceOf(info.collider);
				var target = info.rigidbody;
				if (target != null && target != body) {
					decalParent = info.collider.transform;
					PushBody(target, direction * hitForce, info.point);
				}
				BulletHit?.Invoke(this, info);
				var damageable = GrahamDamage.Find(info.collider);
				if (damageable != null) {
					damageable.TakeDamage(bulletDamage, info.point);
				}
			}
			shotsInMagazine++;
			var startsCooldown = shotsBeforeCooldown > 0 && shotsInMagazine >= shotsBeforeCooldown;
			if (startsCooldown) {
				BeginCooldown();
			}
			ShotEffects(origin, endPoint, normal, hit, startsCooldown, surface, decalParent, false);
			if (PhotonNetwork.InRoom && view != null) {
				view.RPC("RPC_Shot", RpcTarget.Others, endPoint, normal, hit, startsCooldown, (byte)surface);
			}
			if (body != null && recoilForce > 0) {
				body.AddForce(-(muzzle.forward * recoilForce), ForceMode.Impulse);
			}
			Haptics();
		}

		private void BeginCooldown()
		{
			// Rebuilt from native code (token 0x06001631, RVA 0x30E1034)
			coolingDown = true;
			cooldownEndsAt = Time.time + (cooldownSeconds < 0.05f ? 0.05f : cooldownSeconds);
		}

		private bool FindHit(Vector3 origin, Vector3 direction, out RaycastHit best)
		{
			// Rebuilt from native code (token 0x06001632, RVA 0x30E06D8)
			var count = Physics.RaycastNonAlloc(origin, direction, hitBuffer, range, hitMask, QueryTriggerInteraction.Ignore);
			best = default;
			var found = false;
			var closest = float.MaxValue;
			for (var i = 0; i < count; i++) {
				var h = hitBuffer[i];
				var col = h.collider;
				if (col == null || h.distance <= 0 || col.transform.IsChildOf(this.transform) || IsPartOfHoldingHand(col)) continue;
				if (h.distance < closest) {
					closest = h.distance;
					best = h;
					found = true;
				}
			}
			var near = Physics.OverlapSphereNonAlloc(origin, 0.04f, nearBuffer, hitMask, QueryTriggerInteraction.Ignore);
			for (var i = 0; i < near; i++) {
				var col = nearBuffer[i];
				if (col == null || col.transform.IsChildOf(this.transform) || IsPartOfHoldingHand(col)) continue;
				var damageable = GrahamDamage.Find(col);
				if (damageable == null || damageable is GrahamVRSandboxSelfHit) continue;
				if (col.Raycast(new Ray(origin - direction * 1.2f, direction), out var inside, 1.4f)) {
					inside.point = origin;
					best = inside;
					return true;
				}
			}
			return found;
		}

		private bool IsPartOfHoldingHand(Collider col)
		{
			// Rebuilt from native code (token 0x06001633, RVA 0x30E14F4)
			bool flag;
			var grahamVRGrabPhysicsArray = hands;
			if (!(grahamVRGrabPhysicsArray == null || grahamVRGrabPhysicsArray.Length < 1)) {
				var local = 0;
				var num = grahamVRGrabPhysicsArray.Length & 0xFFFFFFFF;
				while (true) {
					var grahamVRGrabPhysics = grahamVRGrabPhysicsArray[local];
					if (grahamVRGrabPhysics != null) {
						if (col.transform.IsChildOf(grahamVRGrabPhysics.transform)) {
							flag = true;
							return flag;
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
			flag = false;
			return flag;
		}

		private static Vector3 Spread(Vector3 forward, float degrees)
		{
			// Rebuilt from native code (token 0x06001634, RVA 0x30E058C)
			float x;
			float z;
			float y;
			if (degrees <= 0) {
				x = forward.x;
				z = forward.z;
				y = forward.y;
			} else {
				var insideUnitCircle = UnityEngine.Random.insideUnitCircle;
				var num = Mathf.Tan(degrees * 0.017453292f);
				var vector3 = Quaternion.LookRotation(forward) * new Vector3(insideUnitCircle.x * num, insideUnitCircle.y * num, 1f);
				if (!(Mathf.Sqrt(vector3.z * vector3.z + (vector3.x * vector3.x + vector3.y * vector3.y)) > 1e-05f)) {
					x = Vector3.zero.x;
					z = Vector3.zero.z;
					y = Vector3.zero.y;
				} else {
					x = vector3.x / Mathf.Sqrt(vector3.z * vector3.z + (vector3.x * vector3.x + vector3.y * vector3.y));
					z = vector3.z / Mathf.Sqrt(vector3.z * vector3.z + (vector3.x * vector3.x + vector3.y * vector3.y));
					y = vector3.y / Mathf.Sqrt(vector3.z * vector3.z + (vector3.x * vector3.x + vector3.y * vector3.y));
				}
			}
			return new Vector3(x, y, z);
		}

		private static Surface SurfaceOf(Collider col)
		{
			// Rebuilt from native code (token 0x06001635, RVA 0x30E0C14)
			if (col == null) return Surface.Default;
			switch (col.tag) {
				case "Concrete": return Surface.Concrete;
				case "Metal": return Surface.Metal;
				case "Wood": return Surface.Wood;
				case "Ground": return Surface.Ground;
				case "Carpet": return Surface.Carpet;
				default: return Surface.Default;
			}
		}

		private SurfaceEffect EffectFor(Surface surface)
		{
			// Rebuilt from native code (token 0x06001636, RVA 0x30E15F8)
			if (surfaces == null || surfaces.Length < 1) return null;
			foreach (var effect in surfaces) {
				if (effect != null && effect.surface == surface) return effect;
			}
			foreach (var effect in surfaces) {
				if (effect != null && effect.surface == Surface.Default) return effect;
			}
			return null;
		}

		private void PushBody(Rigidbody target, Vector3 impulse, Vector3 point)
		{
			// Rebuilt from native code (token 0x06001637, RVA 0x30E0D84)
			var photonView = target.GetComponentInParent<PhotonView>();
			if (!(photonView == null)) {
				if (!(!PhotonNetwork.InRoom || photonView.IsMine)) {
					if (view == null || photonView.Owner == null) {
						return;
					}
					var array = new object[] { photonView.ViewID, impulse, point };
					view.RPC("RPC_PushBody", photonView.Owner, array);
					return;
				}
			}
			if (!target.isKinematic) {
				target.AddForceAtPosition(impulse, point, ForceMode.Impulse);
			}
		}

		[PunRPC]
		private void RPC_PushBody(int targetViewId, Vector3 impulse, Vector3 point, PhotonMessageInfo info)
		{
			// Rebuilt from native code (token 0x06001638, RVA 0x30E166C)
			var photonView = PhotonView.Find(targetViewId);
			if (photonView == null) return;
			if (!photonView.IsMine) return;
			var rigidbody2 = photonView.GetComponent<Rigidbody>();
			Rigidbody rigidbody;
			if (rigidbody2 != null) {
				rigidbody = rigidbody2;
			} else {
				rigidbody = photonView.GetComponentInChildren<Rigidbody>();
			}
			if (rigidbody == null) return;
			if (rigidbody.isKinematic) return;
			float z;
			float y;
			float x;
			if ((ulong)((BitConverter.SingleToInt32Bits(Mathf.Sqrt(impulse.z * impulse.z + (impulse.x * impulse.x + impulse.y * impulse.y))) >> 23) & 0xFF) <= (ulong)0xFE) {
				if (!(Mathf.Sqrt(impulse.z * impulse.z + (impulse.x * impulse.x + impulse.y * impulse.y)) > 25f)) {
					z = impulse.z;
					y = impulse.y;
					x = impulse.x;
				} else {
					z = impulse.z * (25f / Mathf.Sqrt(impulse.z * impulse.z + (impulse.x * impulse.x + impulse.y * impulse.y)));
					y = impulse.y * (25f / Mathf.Sqrt(impulse.z * impulse.z + (impulse.x * impulse.x + impulse.y * impulse.y)));
					x = impulse.x * (25f / Mathf.Sqrt(impulse.z * impulse.z + (impulse.x * impulse.x + impulse.y * impulse.y)));
				}
				rigidbody.AddForceAtPosition(new Vector3(x, y, z), point, ForceMode.Impulse);
			}
		}

		[PunRPC]
		private void RPC_Shot(Vector3 endPoint, Vector3 normal, bool hit, bool startsCooldown, byte surface)
		{
			// Rebuilt from native code (token 0x06001639, RVA 0x30E1884)
			Transform transform2;
			Transform transform4;
			Transform transform5;
			if (shootPoint == null) {
				var transform6 = this.transform;
				if (!hit) {
					transform4 = transform6;
					transform5 = null;
					var isDefined = Enum.IsDefined(typeof(Surface), (object)surface);
					ShotEffects(transform4.position, endPoint, normal, hit, startsCooldown, (Surface)(isDefined ? surface : 0), transform5, false);
					return;
				}
				transform2 = transform6;
			} else if (hit) {
				transform2 = shootPoint;
			} else {
				transform4 = shootPoint;
				transform5 = null;
				var isDefined2 = Enum.IsDefined(typeof(Surface), (object)surface);
				ShotEffects(transform4.position, endPoint, normal, hit, startsCooldown, (Surface)(isDefined2 ? surface : 0), transform5, false);
				return;
			}
			Transform transform3;
			if (!(normal.z * normal.z + (normal.x * normal.x + normal.y * normal.y) > 0.5f)) {
				transform3 = null;
			} else {
				var num = (int)hitMask;
				if (!Physics.Raycast(new Vector3(endPoint.x + normal.x * 0.05f, endPoint.y + normal.y * 0.05f, endPoint.z + normal.z * 0.05f), -normal, out var raycastHit, 0.15f, num, QueryTriggerInteraction.Ignore)) {
					transform3 = null;
				} else if (raycastHit.rigidbody == null) {
					transform3 = null;
				} else {
					transform3 = raycastHit.collider.transform;
				}
			}
			var num2 = Physics.OverlapSphereNonAlloc(endPoint, 0.07f, GrahamVRGun.nearBuffer, (int)hitMask, QueryTriggerInteraction.Ignore);
			if (num2 < 1) {
				transform4 = transform2;
				transform5 = transform3;
				var isDefined3 = Enum.IsDefined(typeof(Surface), (object)surface);
				ShotEffects(transform4.position, endPoint, normal, hit, startsCooldown, (Surface)(isDefined3 ? surface : 0), transform5, false);
				return;
			}
			var local = 0;
			do {
				var grahamVRGoreRagdoll = GrahamVRGun.nearBuffer[local].GetComponentInParent<GrahamVRGoreRagdoll>();
				if (grahamVRGoreRagdoll != null) {
					grahamVRGoreRagdoll.BulletHole(endPoint);
					transform4 = transform2;
					transform5 = transform3;
					var isDefined4 = Enum.IsDefined(typeof(Surface), (object)surface);
					ShotEffects(transform4.position, endPoint, normal, hit, startsCooldown, (Surface)(isDefined4 ? surface : 0), transform5, false);
					return;
				}
				local++;
			} while (num2 != local);
			transform4 = transform2;
			transform5 = transform3;
			var isDefined5 = Enum.IsDefined(typeof(Surface), (object)surface);
			ShotEffects(transform4.position, endPoint, normal, hit, startsCooldown, (Surface)(isDefined5 ? surface : 0), transform5, false);
		}

		private void ShotEffects(Vector3 origin, Vector3 endPoint, Vector3 normal, bool hit, bool startsCooldown, Surface surface, Transform decalParent, bool isShooter)
		{
			// Rebuilt from native code (token 0x0600163A, RVA 0x30E1070)
			PlayShot(origin, shotPitch + UnityEngine.Random.Range(-pitchVariation, pitchVariation));
			if (startsCooldown) {
				PlayClip(cooldownSound, 0.7f, 1f);
				if (muzzleSmoke != null) {
					muzzleSmoke.Emit(5);
				}
			}
			if (muzzleFlash != null) {
				muzzleFlash.Emit(1);
			}
			if (muzzleFire != null) {
				muzzleFire.Emit(1);
			}
			if (muzzleSmoke != null) {
				muzzleSmoke.Emit(1);
			}
			if (muzzleSparks != null) {
				muzzleSparks.Emit(UnityEngine.Random.Range(2, 5));
			}
			if (shellEject != null) {
				shellEject.Emit(1);
			}
			StartMuzzleLight();
			recoilAmount = System.Math.Min(recoilAmount + 1f, 1.6f);
			ShowTracer(origin, endPoint);
			if (!hit) return;
			Impact(endPoint, normal, surface, decalParent);
		}

		private void Impact(Vector3 point, Vector3 normal, Surface surface, Transform decalParent)
		{
			// Rebuilt from native code (token 0x0600163B, RVA 0x30E23C0)
			var effect = EffectFor(surface);
			if (effect == null || effect.bulletHole) {
				GrahamVRBulletEffects.Decal(bulletHoleMaterial, point, normal, bulletHoleSize, decalParent);
			}
			var rotation = normal.sqrMagnitude > 0.01f ? Quaternion.LookRotation(normal) : Quaternion.identity;
			if (hitSparks != null && (effect == null || effect.sparks)) {
				hitSparks.transform.SetPositionAndRotation(point + normal * 0.01f, rotation);
				hitSparks.Emit(UnityEngine.Random.Range(5, 9));
			}
			if (hitDust != null && (effect == null || effect.dust)) {
				hitDust.transform.SetPositionAndRotation(point + normal * 0.01f, rotation);
				var emit = new ParticleSystem.EmitParams { startColor = effect == null ? new Color(0.75f, 0.74f, 0.7f, 0.55f) : effect.dustColor };
				hitDust.Emit(emit, UnityEngine.Random.Range(2, 4));
			}
			if (effect == null) return;
			var sounds = effect.impactSounds;
			if (sounds == null || sounds.Length == 0) return;
			GrahamVRBulletEffects.Sound(sounds[UnityEngine.Random.Range(0, sounds.Length)], point, 0.8f, UnityEngine.Random.Range(0.92f, 1.08f));
		}

		private void PlayShot(Vector3 origin, float pitch)
		{
			// Rebuilt from native code (token 0x0600163C, RVA 0x30E1CE0)
			var num2 = 0f;
			if (audioSource == null) return;
			float num;
			if (!distanceMuffling) {
				num = 22000f;
			} else if (!TryListenerDistance(origin, out num2)) {
				num = 22000f;
			} else {
				num = ((((num2 + -8f) / 82f) < 0 ? 0 : ((num2 + -8f) / 82f > 1f ? 1f : (num2 + -8f) / 82f)) < 0 ? 0 : (((num2 + -8f) / 82f) < 0 ? 0 : ((num2 + -8f) / 82f > 1f ? 1f : (num2 + -8f) / 82f))) * -19800f + 22000f;
			}
			if (lowPass != null) {
				lowPass.cutoffFrequency = num;
			}
			if (tailLowPass != null) {
				tailLowPass.cutoffFrequency = num;
			}
			if (!(shotSounds == null || shotSounds.Length == 0)) {
				PlayClip(shotSounds[(int)UnityEngine.Random.Range(0, shotSounds.Length)], shotVolume, pitch);
			}
			if (tailSource == null) return;
			var audioClipArray = tailSounds;
			if (audioClipArray == null) return;
			if (audioClipArray.Length == 0) return;
			tailSource.clip = audioClipArray[(int)UnityEngine.Random.Range(0, audioClipArray.Length)];
			tailSource.volume = shotVolume * tailVolume;
			tailSource.pitch = pitch;
			tailSource.PlayDelayed(0.04f);
		}

		private bool TryListenerDistance(Vector3 point, out float distance)
		{
			// Rebuilt from native code (token 0x0600163D, RVA 0x30E27D0)
			distance = 0f;
			if (!(listener != null || !(Time.unscaledTime >= nextListenerSearch))) {
				nextListenerSearch = Time.unscaledTime + 2f;
				listener = UnityEngine.Object.FindAnyObjectByType<AudioListener>();
			}
			var flag = listener == null;
			if (!flag) {
				var position = listener.transform.position;
				distance = Mathf.Sqrt((position.z - point.z) * (position.z - point.z) + ((position.x - point.x) * (position.x - point.x) + (position.y - point.y) * (position.y - point.y)));
			}
			return !flag;
		}

		private void PlayClip(AudioClip clip, float volume, float pitch)
		{
			// Rebuilt from native code (token 0x0600163E, RVA 0x30DF7A0)
			if (clip == null) return;
			if (audioSource != null) {
				audioSource.pitch = pitch;
				audioSource.PlayOneShot(clip, volume);
			}
		}

		private void BuildTailSource()
		{
			// Rebuilt from native code (token 0x0600163F, RVA 0x30DEEDC)
			if (audioSource == null) return;
			if (tailSounds == null) return;
			if (tailSounds.Length == 0) return;
			var gameObject = new GameObject("Tail");
			gameObject.transform.SetParent(this.transform, false);
			tailSource = gameObject.AddComponent<AudioSource>();
			tailSource.playOnAwake = false;
			tailSource.loop = false;
			tailSource.spatialBlend = audioSource.spatialBlend;
			tailSource.dopplerLevel = 0;
			tailSource.rolloffMode = audioSource.rolloffMode;
			tailSource.minDistance = audioSource.minDistance;
			tailSource.maxDistance = audioSource.maxDistance;
			tailSource.priority = audioSource.priority + 8;
			tailSource.outputAudioMixerGroup = audioSource.outputAudioMixerGroup;
			if (lowPass == null) return;
			tailLowPass = gameObject.AddComponent<AudioLowPassFilter>();
			tailLowPass.cutoffFrequency = 22000f;
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetMuzzleLights()
		{
			// Rebuilt from native code (token 0x06001640, RVA 0x30E2990)
			GrahamVRGun.muzzleLightsOn = 0;
		}

		private void MuzzleLightOff()
		{
			// Rebuilt from native code (token 0x06001641, RVA 0x30DF1C4)
			if (muzzleLight != null) {
				muzzleLight.enabled = false;
			}
			if (!muzzleLightCounted) return;
			muzzleLightCounted = false;
			GrahamVRGun.muzzleLightsOn = System.Math.Max((int)(GrahamVRGun.muzzleLightsOn - 1), 0);
		}

		private void StartMuzzleLight()
		{
			// Rebuilt from native code (token 0x06001642, RVA 0x30E1F74)
			if (muzzleLight != null) {
				if (!muzzleLightCounted) {
					if (!(view == null || view.IsMine)) {
						if (GrahamVRGun.muzzleLightsOn > 2) {
							return;
						}
						var main = Camera.main;
						if (main != null) {
							var position = main.transform.position;
							var position2 = muzzleLight.transform.position;
							if ((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y)) > 324f) {
								return;
							}
						}
					}
					muzzleLightCounted = true;
					GrahamVRGun.muzzleLightsOn = GrahamVRGun.muzzleLightsOn + 1;
				}
				lightPeak = muzzleLightIntensity * UnityEngine.Random.Range(0.7f, 1.3f);
				lightStart = Time.time;
				muzzleLight.range = muzzleLightRange * UnityEngine.Random.Range(0.85f, 1.15f);
				muzzleLight.intensity = lightPeak;
				muzzleLight.color = new Color(1f, 0.92f, 0.75f, 1f);
				muzzleLight.enabled = true;
			}
		}

		private void BuildTracerPool()
		{
			// Rebuilt from native code (token 0x06001643, RVA 0x30DECD8)
			if (tracerTemplate == null) return;
			streaks = new Streak[8];
			tracerTemplate.gameObject.SetActive(false);
			for (var i = 0; i < 8; i++) {
				var line = Instantiate(tracerTemplate, tracerTemplate.transform.parent);
				line.name = "Tracer " + i;
				line.useWorldSpace = true;
				line.positionCount = 2;
				line.gameObject.SetActive(false);
				streaks[i].line = line;
			}
		}

		private void ShowTracer(Vector3 from, Vector3 to)
		{
			// Rebuilt from native code (token 0x06001644, RVA 0x30E2208)
			if (streaks == null) return;
			streakCounter++;
			if (tracerEvery >= 2 && streakCounter % tracerEvery != 0) return;
			var distance = Vector3.Distance(to, from);
			if (distance < 0.5f) return;
			var i = nextStreak;
			nextStreak = (nextStreak + 1) % streaks.Length;
			streaks[i].start = from;
			streaks[i].distance = distance;
			streaks[i].direction = (to - from) / distance;
			streaks[i].startTime = Time.time;
			streaks[i].active = true;
			streaks[i].line.SetPosition(0, from);
			streaks[i].line.SetPosition(1, from);
			streaks[i].line.gameObject.SetActive(true);
		}

		private void UpdateEffects()
		{
			// Rebuilt from native code (token 0x06001645, RVA 0x30DF510)
			if (muzzleLight != null && muzzleLight.enabled) {
				var t = (Time.time - lightStart) / Mathf.Max(muzzleLightSeconds, 0.01f);
				if (t >= 1f) {
					MuzzleLightOff();
				} else {
					var k = (1f - t) * (1f - t);
					muzzleLight.intensity = k * lightPeak;
					muzzleLight.color = Color.Lerp(new Color(1f, 0.55f, 0.2f, 1f), new Color(1f, 0.92f, 0.75f, 1f), k);
				}
			}
			if (streaks == null) return;
			for (var i = 0; i < streaks.Length; i++) {
				ref var s = ref streaks[i];
				if (!s.active) continue;
				var head = (Time.time - s.startTime) * tracerSpeed;
				if (head - tracerLength >= s.distance) {
					s.active = false;
					s.line.gameObject.SetActive(false);
					continue;
				}
				var tail = Mathf.Max(0f, head - tracerLength);
				s.line.SetPosition(0, s.start + s.direction * tail);
				s.line.SetPosition(1, s.start + s.direction * Mathf.Min(head, s.distance));
			}
		}

		private void Haptics()
		{
			// Rebuilt from native code (token 0x06001646, RVA 0x30E1368)
			if (hapticAmplitude <= 0) return;
			var grahamVRGrabPhysicsArray = hands;
			if (grahamVRGrabPhysicsArray == null) return;
			if (grahamVRGrabPhysicsArray.Length < 1) return;
			var local = 0;
			var num = grahamVRGrabPhysicsArray.Length & 0xFFFFFFFF;
			while (true) {
				var grahamVRGrabPhysics = grahamVRGrabPhysicsArray[local];
				if (!(grahamVRGrabPhysics == null || !grahamVRGrabPhysics.isGrabbing)) {
					if (!(grahamVRGrabPhysics.fixedJoint == null)) {
						if (!(grahamVRGrabPhysics.fixedJoint.connectedBody != body)) {
							var deviceAtXRNode = UnityEngine.XR.InputDevices.GetDeviceAtXRNode((grahamVRGrabPhysics.eh != easyInputs.EasyHand.LeftHand ? UnityEngine.XR.XRNode.RightHand : UnityEngine.XR.XRNode.LeftHand));
							if (deviceAtXRNode.isValid) {
								deviceAtXRNode.SendHapticImpulse(0, hapticAmplitude, hapticDuration);
							}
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

		private static bool EditorKeyHeld(KeyCode code)
		{
			// Rebuilt from native code (token 0x06001647, RVA 0x30E0004)
			string text;
			bool isPressed;
			UnityEngine.InputSystem.Key key = default;
			var current = UnityEngine.InputSystem.Keyboard.current;
			if (current != null) {
				var text2 = ((KeyCode)code).ToString();
				if (!text2.StartsWith("Alpha")) {
					text = text2;
				} else {
					text = "Digit" + text2.Substring(5);
				}
				if (!(!Enum.TryParse<UnityEngine.InputSystem.Key>(text, true, out key) || key == UnityEngine.InputSystem.Key.None)) {
					isPressed = current[key].isPressed;
					return isPressed;
				}
			}
			isPressed = false;
			return isPressed;
		}

		private void OnCollisionEnter(Collision collision)
		{
			// Rebuilt from native code (token 0x06001648, RVA 0x30E29E8)
			if (dropSounds == null) return;
			if (dropSounds.Length == 0) return;
			if (Time.time < nextDropSound) return;
			var relativeVelocity = collision.relativeVelocity;
			if (!(Mathf.Sqrt(relativeVelocity.z * relativeVelocity.z + (relativeVelocity.x * relativeVelocity.x + relativeVelocity.y * relativeVelocity.y)) < 1.5f)) {
				var audioClipArray = dropSounds;
				nextDropSound = Time.time + 0.15f;
				var num = UnityEngine.Random.Range(0, audioClipArray.Length);
				var local = (Mathf.Sqrt(relativeVelocity.z * relativeVelocity.z + (relativeVelocity.x * relativeVelocity.x + relativeVelocity.y * relativeVelocity.y)) / 6f > 1f ? 1f : Mathf.Sqrt(relativeVelocity.z * relativeVelocity.z + (relativeVelocity.x * relativeVelocity.x + relativeVelocity.y * relativeVelocity.y)) / 6f) * 0.8f;
				PlayClip(audioClipArray[(int)num], local, 1f);
			}
		}

		public GrahamVRGun()
		{
			// Rebuilt from native code (token 0x06001649, RVA 0x30E2B38)
			bulletDamage = 4f;
			shotsPerSecond = 10f;
			triggerThreshold = 0.5f;
			spreadDegrees = 1.5f;
			range = 80f;
			hitMask = (LayerMask)(-1);
			shotsBeforeCooldown = 30;
			cooldownSeconds = 1.4f;
			hitForce = 4f;
			recoilForce = 1.5f;
			hapticAmplitude = 0.55f;
			hapticDuration = 0.05f;
			muzzleLightSeconds = 0.06f;
			muzzleLightIntensity = 3.5f;
			muzzleLightRange = 3f;
			recoilReturnSpeed = 16f;
			recoilBack = 0.018f;
			recoilPitch = 4.5f;
			tracerEvery = 2;
			tracerSpeed = 280f;
			tracerLength = 3f;
			bulletHoleSize = 0.075f;
			surfaces = new SurfaceEffect[0];
			tailVolume = 0.5f;
			pitchVariation = 0.05f;
			distanceMuffling = true;
			shotVolume = 1f;
			shotPitch = 1f;
			editorFireKey = KeyCode.F;
			hitBuffer = new UnityEngine.RaycastHit[24];
		}

		static GrahamVRGun()
		{
			// Rebuilt from native code (token 0x0600164A, RVA 0x30E2C84)
			GrahamVRGun.nearBuffer = new Collider[8];
		}
	}
}
