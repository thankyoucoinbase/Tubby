using System.Collections.Generic;
using ExitGames.Client.Photon;
using GrahamVR.BTM;
using Photon.Pun;
using Photon.Realtime;
using TMPro;
using UnityEngine;
using UnityEngine.AI;

namespace GrahamVR.Bots
{
	[DefaultExecutionOrder(200)]
	public class GrahamVRMonsterGore : MonoBehaviourPunCallbacks, GrahamVRDamageable
	{
		private class Limb
		{
			public int part;

			public float side;

			public Transform root;

			public Transform mid;

			public Transform end;

			public GrahamVRMonsterGoreData.Cut cut;

			public SkinnedMeshRenderer skin;

			public SkinnedMeshRenderer cover;

			public readonly List<GameObject> hits;

			public float damage;

			public bool severed;

			public Transform stump;

			public float regrow;

			public float regrowAt;

			public object skeleton;

			public bool fleshSound;

			public float nextDrip;

			public bool announced;

			public Vector3 stumpScale;

			public Limb()
			{
				// Rebuilt from native code (token 0x0600082F, RVA 0x2F9534C)
				hits = new List<GameObject>();
				regrow = -1f; regrowAt = -1f;
			}
		}

		private struct Pose
		{
			public float pitch;

			public float roll;

			public float legs;

			public float arms;

			public float spine;

			public float head;

			public Vector3 thigh;

			public Vector3 calf;

			public Vector3 upper;

			public Vector3 fore;

			public static Pose Lerp(Pose a, Pose b, float t)
			{
				// Rebuilt from native code (token 0x06000830, RVA 0x2F90C7C)
				GrahamVRMonsterGore.Pose result = default;
				var local = a.upper.x + (b.upper.x - a.upper.x) * (t < 0 ? 0 : (t > 1f ? 1f : t));
				var local2 = a.upper.y + (b.upper.y - a.upper.y) * (t < 0 ? 0 : (t > 1f ? 1f : t));
				var local3 = a.upper.z + (b.upper.z - a.upper.z) * (t < 0 ? 0 : (t > 1f ? 1f : t));
				var local4 = a.fore.x + (b.fore.x - a.fore.x) * (t < 0 ? 0 : (t > 1f ? 1f : t));
				var local5 = a.thigh.z + (b.thigh.z - a.thigh.z) * (t < 0 ? 0 : (t > 1f ? 1f : t));
				var local6 = a.calf.x + (b.calf.x - a.calf.x) * (t < 0 ? 0 : (t > 1f ? 1f : t));
				var local7 = a.calf.y + (b.calf.y - a.calf.y) * (t < 0 ? 0 : (t > 1f ? 1f : t));
				var local8 = a.calf.z + (b.calf.z - a.calf.z) * (t < 0 ? 0 : (t > 1f ? 1f : t));
				var local9 = a.fore.y + (t < 0 ? 0 : (t > 1f ? 1f : t)) * (b.fore.y - a.fore.y);
				var local10 = a.fore.z + (t < 0 ? 0 : (t > 1f ? 1f : t)) * (b.fore.z - a.fore.z);
				result.pitch = a.pitch + (b.pitch - a.pitch) * (t < 0 ? 0 : (t > 1f ? 1f : t)); result.roll = a.roll + (b.roll - a.roll) * (t < 0 ? 0 : (t > 1f ? 1f : t)); result.legs = a.legs + (b.legs - a.legs) * (t < 0 ? 0 : (t > 1f ? 1f : t)); result.arms = a.arms + (b.arms - a.arms) * (t < 0 ? 0 : (t > 1f ? 1f : t)); result.spine = a.spine + (b.spine - a.spine) * (t < 0 ? 0 : (t > 1f ? 1f : t)); result.head = a.head + (b.head - a.head) * (t < 0 ? 0 : (t > 1f ? 1f : t)); result.thigh = new Vector3(a.thigh.x + (b.thigh.x - a.thigh.x) * (t < 0 ? 0 : (t > 1f ? 1f : t)), a.thigh.y + (b.thigh.y - a.thigh.y) * (t < 0 ? 0 : (t > 1f ? 1f : t)), local5);
				result.calf = new Vector3(local6, local7, local8); result.upper = new Vector3(local, local2, local3); result.fore = new Vector3(local4, local9, local10);
				return result;
			}
		}

		public const byte HitEvent = 183;

		public GrahamVRMonsterGoreData cut;

		[Header("Health")]
		public float maxHealth;

		public float limbHealth;

		public float downTime;

		public float regenPerSecond;

		public float regrowSeconds;

		[Header("Angry after getting up")]
		public float angrySeconds;

		public float angryFollowDistance;

		public float angrySpeedBoost;

		[Header("Melee")]
		public float meleeMinSpeed;

		public float meleeDamagePerSpeed;

		[Header("Guns, grenades, rockets")]
		public float weaponDamage;

		[Header("Sounds (filled from GrahamKill if empty)")]
		public AudioClip[] moans;

		public AudioClip scream;

		public AudioClip slam;

		[Header("Live (read only)")]
		public float health;

		public bool downed;

		private const int ArmL = 0;

		private const int ArmR = 1;

		private const int LegL = 2;

		private const int LegR = 3;

		private const float BoneShare = 0.38f;

		private const float GrowEnd = 0.7f;

		private const float HealStart = 0.72f;

		private static readonly Dictionary<string, GrahamVRMonsterGore> all;

		private static readonly int RegrowA;

		private static readonly int RegrowM;

		private static readonly int RegrowB;

		private static readonly int RegrowHeal;

		private static readonly int RegrowDense;

		private static Material healMat;

		private static GrahamVRBtmDismember bones;

		private GrahamVRAi ai;

		private GrahamVRKill kill;

		private NavMeshAgent agent;

		private GrahamVRAnimSpeed animSpeed;

		private Animator animator;

		private Transform model;

		private SkinnedMeshRenderer skin;

		private Transform head;

		private Transform hips;

		private readonly List<Transform> spine;

		private readonly List<Limb> limbs;

		private readonly List<Collider> bodyHits;

		private readonly List<GameObject> holes;

		private AudioSource voice;

		private int seed;

		private GrahamVRMonsterSoak soak;

		private readonly List<Vector3> holeScales;

		private Vector3 modelRestPos;

		private Quaternion modelRestRot;

		private float baseFollowDistance;

		private float baseFollowSpeed;

		private float basePatrolSpeed;

		private float lastHit;

		private float angryUntil;

		private Vector3 flinchAxis;

		private float flinch;

		private float stateTime;

		private int state;

		private float nextMoan;

		private float lastPush;

		private float floorY;

		private float standLow;

		private bool downAnnounced;

		private float nextSync;

		private float sentHealth;

		private const byte KHit = 0;

		private const byte KSever = 1;

		private const byte KDown = 2;

		private const byte KHealth = 3;

		private const byte KState = 4;

		private const byte KUp = 5;

		private MaterialPropertyBlock block;

		private Transform bar;

		private Transform barFill;

		private SpriteRenderer fillSprite;

		private static Sprite white;

		private float nextBodyIgnore;

		private static readonly List<Collider> rigColliders;

		private float lastMelee;

		private readonly List<SkinnedMeshRenderer> skinList;

		private const float FallTime = 1.7f;

		private const float UpTime = 2.6f;

		private const float RoarTime = 1.3f;

		private const float MaxRegrowWait = 40f;

		private static readonly Vector3 Dn;

		private static readonly Pose Stand;

		private static readonly Pose Recoil;

		private static readonly Pose Kneel;

		private static readonly Pose Prone;

		private static readonly Pose PushUp;

		private static readonly Pose Roar;

		private TextMeshPro barName;

		private TextMeshPro barValue;

		private float shownFill;

		public float barSeconds;

		private float barUntil;

		private static bool Authority
		{
			get
			{
				// Rebuilt from native code (token 0x060007F0, RVA 0x2F851F8)
				bool flag;
				if (!PhotonNetwork.IsMasterClient) {
					flag = !PhotonNetwork.InRoom;
				} else {
					flag = true;
				}
				return flag;
			}
		}

		private void Awake()
		{
			// Rebuilt from native code (token 0x060007F1, RVA 0x2F85278)
			GrahamVRMonsterGore.all[this.name] = this;
			var hashCode = this.name.GetHashCode();
			seed = (hashCode < 0 ? -hashCode : hashCode) % 1000;
			ai = GetComponent<GrahamVRAi>();
			kill = GetComponent<GrahamVRKill>();
			agent = GetComponent<NavMeshAgent>();
			animSpeed = GetComponent<GrahamVRAnimSpeed>();
			animator = GetComponentInChildren<Animator>();
			UnityEngine.Behaviour behaviour;
			Transform transform;
			if (ai == null || ai.model == null) {
				if (animator == null) {
					behaviour = this;
				} else {
					behaviour = animator;
				}
				transform = behaviour.transform;
			} else {
				transform = ai.model.transform;
			}
			model = transform;
			skin = GetComponentInChildren<SkinnedMeshRenderer>();
			modelRestPos = model.localPosition;
			modelRestRot = model.localRotation;
			health = maxHealth;
			if (kill != null) {
				if (moans == null || moans.Length == 0) {
					moans = kill.growls;
				}
				if (scream == null) {
					scream = kill.roarSound;
				}
				if (slam == null) {
					slam = kill.slamSound;
				}
			}
			voice = this.gameObject.AddComponent<AudioSource>();
			GrahamVRGoreFX.Near(voice, 1.5f, 28f);
			voice.dopplerLevel = 0;
			FindBones();
			BuildHitColliders();
			BuildBar();
		}

		private void Start()
		{
			// Rebuilt from native code (token 0x060007F2, RVA 0x2F86CBC)
			if (ai != null) {
				var grahamVRAi = ai;
				baseFollowDistance = ai.followDistance;
				baseFollowSpeed = ai.followSpeed;
				basePatrolSpeed = grahamVRAi.patrolSpeed;
			}
			GrahamVRGoreRagdoll grahamVRGoreRagdoll;
			if (GrahamVRGoreFX.A == null) {
				var gameObject = UnityEngine.Resources.Load<GameObject>("Gore/GoreTubby");
				if (gameObject == null) {
					grahamVRGoreRagdoll = null;
				} else {
					grahamVRGoreRagdoll = gameObject.GetComponent<GrahamVRGoreRagdoll>();
				}
				if (grahamVRGoreRagdoll != null) {
					if (grahamVRGoreRagdoll.assets != null) {
						GrahamVRGoreFX.A = grahamVRGoreRagdoll.assets;
					}
				}
			}
			UseCutBody();
		}

		private void OnDestroy()
		{
			// Rebuilt from native code (token 0x060007F3, RVA 0x2F87528)
			GrahamVRMonsterGore grahamVRMonsterGore = default;
			if (!GrahamVRMonsterGore.all.TryGetValue(this.name, out grahamVRMonsterGore)) return;
			if (grahamVRMonsterGore != this) return;
			GrahamVRMonsterGore.all.Remove(this.name);
		}

		private void FindBones()
		{
			// Rebuilt from native code (token 0x060007F4, RVA 0x2F85774)
			var list = skin == null ? model.GetComponentsInChildren<Transform>() : skin.bones;
			head = Find(n => n == "head");
			hips = skin == null || skin.rootBone == null ? Find(n => n == "hip" || n == "spine") : skin.rootBone;
			for (var t = head == null ? null : head.parent; t != null && t != model; t = t.parent) {
				spine.Insert(0, t);
				if (t == hips) break;
			}
			AddLimb(ArmL, Find(n => n == "upperarm.l"));
			AddLimb(ArmR, Find(n => n == "upperarm.r"));
			AddLimb(LegL, Find(n => n.StartsWith("thigh") && n.EndsWith(".l")));
			AddLimb(LegR, Find(n => n.StartsWith("thigh") && n.EndsWith(".r")));
			var center = (hips == null ? this.transform : hips).position;
			foreach (var l in limbs) {
				var d = Vector3.Dot((l.mid == null ? l.root.position : l.mid.position) - center, model.right);
				if (Mathf.Abs(d) > 0.02f) {
					l.side = d >= 0 ? 1f : -1f;
				}
			}

			Transform Find(System.Func<string, bool> match)
			{
				foreach (var b in list) {
					if (b != null && match(b.name.ToLowerInvariant())) return b;
				}
				return null;
			}

			void AddLimb(int p, Transform root)
			{
				if (root == null) return;
				var mid = Longest(root);
				var end = mid == null ? null : Longest(mid);
				limbs.Add(new Limb { part = p, root = root, mid = mid, end = end, side = p == ArmL || p == LegL ? -1f : 1f });
			}
		}

		public static Transform Longest(Transform t)
		{
			// Rebuilt from native code (token 0x060007F5, RVA 0x2F87958)
			var best = 1e-06f;
			Transform pick = null;
			foreach (Transform c in t) {
				if (c.name.ToLowerInvariant().Contains("twist") || c.name.StartsWith("Hit ")) continue;
				var d = c.localPosition.sqrMagnitude;
				if (d > best && c.childCount >= 1) {
					best = d;
					pick = c;
				}
			}
			if (pick != null) return pick;
			foreach (Transform c in t) {
				if (c.name.StartsWith("Hit ")) continue;
				var d = c.localPosition.sqrMagnitude;
				if (d > best) {
					best = d;
					pick = c;
				}
			}
			return pick;
		}

		private void UseCutBody()
		{
			// Rebuilt from native code (token 0x060007F6, RVA 0x2F86EB4)
			if (cut == null || cut.body == null || skin == null) return;
			var cap = GrahamVRGoreInsides.CapMaterial;
			if (cap == null && GrahamVRGoreFX.A != null) {
				cap = GrahamVRGoreFX.A.cutCap != null ? GrahamVRGoreFX.A.cutCap : GrahamVRGoreFX.A.meat;
			}
			var mats = new List<Material>(new List<Material>(skin.sharedMaterials));
			mats.Add(cap);
			skin.sharedMesh = cut.body;
			skin.sharedMaterials = mats.ToArray();
			skin.updateWhenOffscreen = true;
			soak = this.gameObject.AddComponent<GrahamVRMonsterSoak>();
			soak.Cover(skin);
			foreach (var l in limbs) {
				foreach (var c in cut.cuts) {
					if (c != null && c.limb != null && c.rootBone == l.root.name) {
						l.cut = c;
					}
				}
				if (l.cut == null) continue;
				l.skin = MakeSkin("Limb " + l.part, l.cut.limb, mats.ToArray());
				soak.Cover(l.skin);
			}
		}

		private SkinnedMeshRenderer MakeSkin(string n, Mesh mesh, Material[] mats)
		{
			// Rebuilt from native code (token 0x060007F7, RVA 0x2F87FB8)
			var gameObject = new GameObject(n) { layer = skin.gameObject.layer };
			gameObject.transform.SetParent(skin.transform.parent, false);
			gameObject.transform.localPosition = skin.transform.localPosition;
			gameObject.transform.localRotation = skin.transform.localRotation;
			gameObject.transform.localScale = skin.transform.localScale;
			var skinnedMeshRenderer = gameObject.AddComponent<SkinnedMeshRenderer>();
			skinnedMeshRenderer.sharedMesh = mesh;
			skinnedMeshRenderer.bones = skin.bones;
			skinnedMeshRenderer.rootBone = skin.rootBone;
			skinnedMeshRenderer.localBounds = skin.localBounds;
			skinnedMeshRenderer.updateWhenOffscreen = true;
			skinnedMeshRenderer.quality = skin.quality;
			skinnedMeshRenderer.sharedMaterials = mats;
			skinnedMeshRenderer.shadowCastingMode = skin.shadowCastingMode;
			skinnedMeshRenderer.receiveShadows = skin.receiveShadows;
			skinnedMeshRenderer.lightProbeUsage = skin.lightProbeUsage;
			skinnedMeshRenderer.probeAnchor = skin.probeAnchor;
			return skinnedMeshRenderer;
		}

		private void BuildHitColliders()
		{
			// Rebuilt from native code (token 0x060007F8, RVA 0x2F86010)
			var s = this.transform.lossyScale.x;
			foreach (var l in limbs) {
				var upper = Capsule(l.root, l.mid, l.part < 2 ? 0.09f : 0.12f);
				if (upper != null) l.hits.Add(upper);
				var lower = Capsule(l.mid, l.end, l.part < 2 ? 0.08f : 0.1f);
				if (lower != null) l.hits.Add(lower);
			}
			if (hips != null && head != null) {
				var body = Capsule(hips, head, 0.3f);
				if (body != null) bodyHits.Add(body.GetComponent<Collider>());
			}
			if (head != null) {
				var go = new GameObject("Hit head") { layer = 2 };
				go.transform.SetParent(head, false);
				go.AddComponent<Rigidbody>().isKinematic = true;
				var sphere = go.AddComponent<SphereCollider>();
				sphere.radius = s * 0.24f / Mathf.Max(head.lossyScale.x, 1e-04f);
				sphere.center = Vector3.up * sphere.radius * 0.6f;
				go.AddComponent<GrahamMonsterHitbox>().owner = this;
				bodyHits.Add(sphere);
			}
			foreach (var c in GetComponents<Collider>()) {
				bodyHits.Add(c);
			}

			GameObject Capsule(Transform a, Transform b, float radius)
			{
				if (a == null || b == null) return null;
				var go = new GameObject("Hit " + a.name) { layer = 2 };
				go.transform.SetParent(a, false);
				var rb = go.AddComponent<Rigidbody>();
				rb.isKinematic = true;
				rb.useGravity = false;
				var capsule = go.AddComponent<CapsuleCollider>();
				var local = a.InverseTransformPoint(b.position);
				capsule.center = local * 0.5f;
				capsule.direction = Mathf.Abs(local.x) > Mathf.Abs(local.y) ? (Mathf.Abs(local.x) > Mathf.Abs(local.z) ? 0 : 2) : (Mathf.Abs(local.y) > Mathf.Abs(local.z) ? 1 : 2);
				capsule.radius = s * radius / Mathf.Max(a.lossyScale.x, 1e-04f);
				capsule.height = local.magnitude + capsule.radius * 2f;
				go.AddComponent<GrahamMonsterHitbox>().owner = this;
				return go;
			}
		}

		private void KeepHitboxesOffPlayer()
		{
			// Rebuilt from native code (token 0x060007F9, RVA 0x2F88608)
			if (Time.time < nextBodyIgnore) return;
			nextBodyIgnore = Time.time + 2f;
			var movement = GrahamVR.Company.GrahamVRLocalPlayer.Movement;
			var root = movement == null ? null : movement.transform.root;
			if (root == null) return;
			root.GetComponentsInChildren(true, rigColliders);
			foreach (var c in rigColliders) {
				if (c == null || c.isTrigger) continue;
				var rb = c.attachedRigidbody;
				if (rb != null && rb.name.ToLowerInvariant().Contains("hand")) continue;
				foreach (var l in limbs) {
					foreach (var h in l.hits) {
						var hc = h == null ? null : h.GetComponent<Collider>();
						if (hc == null || !hc.gameObject.activeInHierarchy || !c.gameObject.activeInHierarchy) continue;
						Physics.IgnoreCollision(c, hc, true);
					}
				}
				foreach (var b in bodyHits) {
					if (b == null) continue;
					if (b.transform == this.transform || !b.gameObject.activeInHierarchy || !c.gameObject.activeInHierarchy) continue;
					Physics.IgnoreCollision(c, b, true);
				}
			}
		}

		public void TakeDamage(float amount, Vector3 point)
		{
			// Rebuilt from native code (token 0x060007FA, RVA 0x2F88ED8)
			Send(weaponDamage * amount, point);
		}

		private void Send(float amount, Vector3 point)
		{
			// Rebuilt from native code (token 0x060007FB, RVA 0x2F88EE4)
			if (amount <= 0) return;
			int num;
			if (!PhotonNetwork.InRoom) {
				num = -1;
			} else {
				num = PhotonNetwork.LocalPlayer.ActorNumber;
			}
			var vector3 = this.transform.InverseTransformPoint(point);
			if (!PhotonNetwork.InRoom) {
				Apply(amount, point, num);
				return;
			}
			var array = new object[] { this.name, (byte)0, amount, vector3, num };
			PhotonNetwork.RaiseEvent((byte)0xB7, array, new RaiseEventOptions { Receivers = ReceiverGroup.All }, SendOptions.SendReliable);
		}

		internal void Melee(Collision c)
		{
			// Rebuilt from native code (token 0x060007FC, RVA 0x2F89F14)
			var rigidbody = c.rigidbody;
			if (rigidbody == null) return;
			if (rigidbody.transform.IsChildOf(this.transform)) return;
			var relativeVelocity = c.relativeVelocity;
			if (Mathf.Sqrt(relativeVelocity.z * relativeVelocity.z + (relativeVelocity.x * relativeVelocity.x + relativeVelocity.y * relativeVelocity.y)) < meleeMinSpeed) return;
			if (!GrahamVRMonsterGore.SwungByMe(rigidbody)) return;
			if (Time.time - lastMelee < 0.15f) return;
			lastMelee = Time.time;
			var mass = rigidbody.mass;
			var local = meleeDamagePerSpeed * (Mathf.Sqrt(relativeVelocity.z * relativeVelocity.z + (relativeVelocity.x * relativeVelocity.x + relativeVelocity.y * relativeVelocity.y)) - meleeMinSpeed + 1f);
			float x;
			float y;
			float z;
			if (c.contactCount <= 0) {
				var position = rigidbody.position;
				x = position.x;
				y = position.y;
				z = position.z;
			} else {
				var vector3 = c.GetContact(0).point;
				x = vector3.x;
				y = vector3.y;
				z = vector3.z;
			}
			Send(((local * (mass < 0.5f ? 0.5f : (mass > 3f ? 3f : mass))) < 4f ? 4f : ((local * (mass < 0.5f ? 0.5f : (mass > 3f ? 3f : mass))) > 45f ? 45f : local * (mass < 0.5f ? 0.5f : (mass > 3f ? 3f : mass)))), new Vector3(x, y, z));
		}

		private static bool SwungByMe(Rigidbody rb)
		{
			// Rebuilt from native code (token 0x060007FD, RVA 0x2F8A19C)
			bool flag;
			var movement = GrahamVR.Company.GrahamVRLocalPlayer.Movement;
			if (movement == null || !(rb.transform.root == movement.transform.root)) {
				var grahamVRGrabData = rb.GetComponentInParent<GrahamVRGrabData>();
				if (grahamVRGrabData == null || !grahamVRGrabData.IsHeld) {
					flag = false;
					return flag;
				}
				var photonView = rb.GetComponentInParent<PhotonView>();
				if (photonView != null) {
					flag = photonView.IsMine != false;
					return flag;
				}
			}
			flag = true;
			return flag;
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetStatics()
		{
			// Rebuilt from native code (token 0x060007FE, RVA 0x2F8A350)
			GrahamVRMonsterGore.all.Clear();
			GrahamVRMonsterGore.bones = null;
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
		private static void Listen()
		{
			// Rebuilt from native code (token 0x060007FF, RVA 0x2F8A3DC)
			PhotonNetwork.NetworkingClient.EventReceived -= GrahamVRMonsterGore.OnEvent;
			PhotonNetwork.NetworkingClient.EventReceived += GrahamVRMonsterGore.OnEvent;
		}

		private static void OnEvent(EventData e)
		{
			// Rebuilt from native code (token 0x06000800, RVA 0x2F8A4D0)
			if (e.Code != HitEvent) return;
			if (!(e.CustomData is object[] d) || d.Length < 2) return;
			if (!(d[0] is string n) || !(d[1] is byte k)) return;
			if (!all.TryGetValue(n, out var g) || g == null) return;
			var fromMaster = PhotonNetwork.MasterClient != null && e.Sender == PhotonNetwork.MasterClient.ActorNumber;
			try {
				switch (k) {
					case KHit:
						if (d.Length < 5) return;
						var point = g.transform.TransformPoint((Vector3)d[3]);
						g.Apply((float)d[2], point, (int)d[4]);
						break;
					case KSever:
						if (!fromMaster || d.Length < 4) return;
						g.SeverPart((int)d[2], g.transform.TransformPoint((Vector3)d[3]), false);
						break;
					case KDown:
						if (!fromMaster) return;
						g.DownFromMaster();
						break;
					case KHealth:
						if (!fromMaster || d.Length < 3 || g.downed) return;
						g.health = (float)d[2];
						break;
					case KState:
						if (!fromMaster || d.Length < 6) return;
						g.TakeState((float)d[2], (int)d[3], (float)d[4], (int)d[5]);
						break;
					case KUp:
						if (!fromMaster) return;
						g.UpFromMaster();
						break;
				}
			} catch (System.Exception exception) {
				Debug.LogException(exception);
			}
		}

		private void Announce(params object[] data)
		{
			// Rebuilt from native code (token 0x06000801, RVA 0x2F8AF3C)
			if (!PhotonNetwork.InRoom) return;
			PhotonNetwork.RaiseEvent((byte)0xB7, data, new RaiseEventOptions { Receivers = ReceiverGroup.All }, SendOptions.SendReliable);
		}

		private void SeverPart(int part, Vector3 hit, bool quiet)
		{
			// Rebuilt from native code (token 0x06000802, RVA 0x2F8AA44)
			foreach (var current in limbs) {
				if (current.part != part) {
					continue;
				}
				Sever(current, hit, quiet);
			}
		}

		private void DecideSever(Limb l, Vector3 hit)
		{
			// Rebuilt from native code (token 0x06000803, RVA 0x2F8BC54)
			if (!GrahamVRMonsterGore.Authority) return;
			if (l.announced) return;
			if (l.severed) return;
			l.announced = true;
			if (!PhotonNetwork.InRoom) {
				Sever(l, hit, false);
				return;
			}
			Announce(new object[] { this.name, (byte)1, l.part, this.transform.InverseTransformPoint(hit) });
		}

		public override void OnPlayerEnteredRoom(Player newPlayer)
		{
			// Rebuilt from native code (token 0x06000804, RVA 0x2F8BF04)
			if (newPlayer == null) return;
			if (!PhotonNetwork.IsMasterClient) return;
			var local = 0;
			foreach (var current in limbs) {
				if (!current.severed) {
					continue;
				}
				local = (1 << current.part) | local;
			}
			if (!(downed || local != 0)) {
				if (health >= maxHealth + -0.5f) return;
			}
			var array = new object[6];
			var name = this.name;
			array[0] = name;
			var obj = (object)(byte)4;
			array[1] = obj;
			var obj2 = (object)health;
			array[2] = obj2;
			var obj3 = (object)state;
			array[3] = obj3;
			var obj4 = (object)stateTime;
			array[4] = obj4;
			var obj5 = (object)(int)local;
			array[5] = obj5;
			var raiseEventOptions = new RaiseEventOptions();
			raiseEventOptions.TargetActors = new int[] { newPlayer.ActorNumber };
			PhotonNetwork.RaiseEvent((byte)0xB7, array, raiseEventOptions, SendOptions.SendReliable);
		}

		public override void OnMasterClientSwitched(Player newMasterClient)
		{
			// Rebuilt from native code (token 0x06000805, RVA 0x2F8C38C)
			if (!PhotonNetwork.IsMasterClient) return;
			foreach (var current in limbs) {
				if (current.severed) {
					continue;
				}
				if (current.root == null || !(current.damage >= limbHealth)) {
					continue;
				}
				DecideSever(current, current.root.position);
			}
			if (downed) return;
			object[] array;
			int num;
			if (!(health <= 0) || downAnnounced) {
				var array2 = new object[2];
				var name = this.name;
				array2[0] = name;
				array = array2;
				num = 5;
			} else {
				downAnnounced = true;
				var array3 = new object[2];
				var name2 = this.name;
				array3[0] = name2;
				array = array3;
				num = 2;
			}
			var obj = (object)(byte)num;
			array[1] = obj;
			Announce(array);
		}

		private void DownFromMaster()
		{
			// Rebuilt from native code (token 0x06000806, RVA 0x2F8ABC4)
			if (!downed) {
				GoDown(); return;
			}
			if (state >= 3) {
				stateTime = 0f; state = 1;
				return;
			}
			if (state != 2) return;
			stateTime = 0f;
		}

		private void UpFromMaster()
		{
			// Rebuilt from native code (token 0x06000807, RVA 0x2F8ABF8)
			if (!downed) return;
			if (state > 2) return;
			foreach (var current in limbs) {
				if (!current.severed) {
					continue;
				}
				FinishLimb(current);
			}
			stateTime = 0f; state = 3;
		}

		private void TakeState(float hp, int st, float stTime, int mask)
		{
			// Rebuilt from native code (token 0x06000808, RVA 0x2F8AD54)
			foreach (var current in limbs) {
				if (((int)((uint)mask >> current.part) & (1L << 0)) == 0 || current.severed) {
					continue;
				}
				Sever(current, current.root.position, true);
			}
			if (st != 0) {
				if (!downed) {
					GoDown();
				}
				state = (System.Math.Min(st, 4) > 1 ? System.Math.Min(st, 4) : 1);
				stateTime = (stTime < 0 ? 0 : stTime);
			}
			if (downed) return;
			health = hp;
		}

		private void Apply(float amount, Vector3 point, int attacker)
		{
			// Rebuilt from native code (token 0x06000809, RVA 0x2F89280)
			if (kill != null && kill.Playing) return;
			if (downed || state != 0) {
				ShowBar();
				return;
			}
			lastHit = Time.time;
			ShowBar();
			var dir = point - (hips == null ? this.transform : hips).position;
			dir = dir.sqrMagnitude > 1e-06f ? dir.normalized : Vector3.up;
			if (GrahamVRGoreFX.A != null) {
				GrahamVRGoreFX.Burst(point, dir, amount >= 25f ? 40 : 12, 0.9f, null);
				GrahamVRGoreFX.Sound(GrahamVRGoreFX.A.squelch, point, 0.7f, 0.08f, 14f);
			}
			var flat = Vector3.ProjectOnPlane(dir, Vector3.up);
			flinchAxis = flat.sqrMagnitude > 1e-04f ? Vector3.Cross(flat.normalized, Vector3.up) : this.transform.right;
			flinch = Mathf.Min(1f, flinch + Mathf.Clamp(amount / 20f, 0.25f, 1f));
			if (amount < 25f) {
				Hole(point);
			}
			Limb nearest = null;
			var best = float.MaxValue;
			foreach (var l in limbs) {
				if (l.severed || l.root == null) continue;
				var d = SegDist(point, l.root.position, l.mid ? l.mid.position : l.root.position);
				if (l.mid && l.end) {
					d = Mathf.Min(d, SegDist(point, l.mid.position, l.end.position));
				}
				if (d < best) {
					best = d;
					nearest = l;
				}
			}
			if (amount >= 25f) {
				foreach (var l in limbs) {
					if (l.severed || l.root == null) continue;
					l.damage += Mathf.Clamp01(1.6f - Vector3.Distance(point, l.root.position) / 1.5f) * amount * 1.4f;
					if (l.damage >= limbHealth) {
						DecideSever(l, point);
					}
				}
			} else if (nearest != null && best < this.transform.lossyScale.x * 0.45f) {
				nearest.damage += amount;
				if (nearest.damage >= limbHealth) {
					DecideSever(nearest, point);
				}
			}
			health = Mathf.Max(0f, health - amount);
			ShowBar();
			if (health <= 0) {
				if (!Authority || downAnnounced) return;
				downAnnounced = true;
				if (!PhotonNetwork.InRoom) {
					GoDown();
					return;
				}
				Announce(this.name, KDown);
				return;
			}
			if (Random.value < 0.35f) {
				Voice(moans, 0.9f, Random.Range(1.05f, 1.25f));
			}
		}

		private static float SegDist(Vector3 p, Vector3 a, Vector3 b)
		{
			// Rebuilt from native code (token 0x0600080A, RVA 0x2F8D8D8)
			float num;
			if (!((b.z - a.z) * (b.z - a.z) + ((b.x - a.x) * (b.x - a.x) + (b.y - a.y) * (b.y - a.y)) > 1e-06f)) {
				num = 0;
			} else {
				var local = ((p.z - a.z) * (b.z - a.z) + ((p.x - a.x) * (b.x - a.x) + (p.y - a.y) * (b.y - a.y))) / ((b.z - a.z) * (b.z - a.z) + ((b.x - a.x) * (b.x - a.x) + (b.y - a.y) * (b.y - a.y)));
				num = (local < 0 ? 0 : (local > 1f ? 1f : local));
			}
			return Mathf.Sqrt((p.z - (a.z + (b.z - a.z) * num)) * (p.z - (a.z + (b.z - a.z) * num)) + ((p.x - (a.x + (b.x - a.x) * num)) * (p.x - (a.x + (b.x - a.x) * num)) + (p.y - (a.y + (b.y - a.y) * num)) * (p.y - (a.y + (b.y - a.y) * num))));
		}

		private void Hole(Vector3 point)
		{
			// Rebuilt from native code (token 0x0600080B, RVA 0x2F8D1E4)
			var count = skinList.Count;
			skinList.Clear();
			if (!(count < 1)) {
			}
			if (skin != null) {
				skinList.Add(skin);
			}
			foreach (var current in limbs) {
				if (current.skin == null) {
					continue;
				}
				skinList.Add(current.skin);
			}
			Vector3 vector3 = default;
			Vector3 vector32 = default;
			Transform transform = default;
			if (!GrahamVRGoreFX.SkinPoint(skinList, point, this.transform.lossyScale.x * 0.6f, out vector32, out vector3, out transform)) return;
			if (transform == null) return;
			if (!(holes.Count < 24)) {
				if ((bool)holes[0]) {
					Object.Destroy(holes[0]);
				}
				holes.RemoveAt(0);
				holeScales.RemoveAt(0);
			}
			var x = vector32.x;
			var y = vector32.y;
			var x_2 = vector3.x;
			var y_2 = vector3.y;
			var z = vector32.z;
			var z_2 = vector3.z;
			var num = UnityEngine.Random.Range(0.019f, 0.027f);
			var transform2 = GrahamVRGoreFX.BulletHole(transform, new Vector3(x, y, z), new Vector3(x_2, y_2, z_2), num * this.transform.lossyScale.x, Time.frameCount + seed - holes.Count + (holes.Count << 3));
			if (transform2 == null) return;
			if (soak != null) {
				soak.Bleed(transform2, UnityEngine.Random.Range(0.09f, 0.15f) * this.transform.lossyScale.x);
			}
			holes.Add(transform2.gameObject);
			var localScale = transform2.localScale;
			holeScales.Add(localScale);
		}

		private void Sever(Limb l, Vector3 hit, bool quiet)
		{
			// Rebuilt from native code (token 0x0600080C, RVA 0x2F8B040)
			if (l.severed) return;
			if (l.root == null) return;
			l.fleshSound = false;
			l.severed = true;
			l.regrow = -1f;
			l.regrowAt = Time.time + (!downed ? 18f : 3f);
			var a = GrahamVRGoreFX.A;
			var lossyScale = this.transform.lossyScale;
			var parent = l.root.parent;
			float num;
			float num2;
			float num3;
			if (!(bool)l.mid) {
				var position = l.root.position;
				num = position.z + Vector3.down.z;
				num2 = position.x + Vector3.down.x;
				num3 = position.y + Vector3.down.y;
			} else {
				var position2 = l.mid.position;
				num = position2.z;
				num2 = position2.x;
				num3 = position2.y;
			}
			var x_3 = lossyScale.x;
			var position3 = l.root.position;
			var local = (num - position3.z) * (num - position3.z) + ((num2 - position3.x) * (num2 - position3.x) + (num3 - position3.y) * (num3 - position3.y));
			float z;
			float y;
			float x;
			if (!(Mathf.Sqrt(local) > 1e-05f)) {
				z = Vector3.zero.z;
				y = Vector3.zero.y;
				x = Vector3.zero.x;
			} else {
				z = (num - position3.z) / Mathf.Sqrt(local);
				y = (num3 - position3.y) / Mathf.Sqrt(local);
				x = (num2 - position3.x) / Mathf.Sqrt(local);
			}
			var position4 = l.root.position;
			float z_2;
			float y_2;
			float x_2;
			float z_3;
			float num4;
			float num5;
			float num6;
			float num7;
			float y_3;
			Transform transform;
			if (l.cut == null) {
				x_3 = position4.x;
				z_3 = position4.z;
				num4 = z;
				num5 = y;
				num6 = lossyScale.x * (l.part < 2 ? 0.1f : 0.13f);
				num7 = x;
				y_3 = position4.y;
				transform = null;
			} else {
				var vector3 = parent.TransformPoint(l.cut.stumpPos);
				var vector32 = parent.TransformDirection(l.cut.stumpDir);
				if (!(Mathf.Sqrt(vector32.z * vector32.z + (vector32.x * vector32.x + vector32.y * vector32.y)) > 1e-05f)) {
					z_2 = Vector3.zero.z;
					y_2 = Vector3.zero.y;
					x_2 = Vector3.zero.x;
				} else {
					z_2 = vector32.z / Mathf.Sqrt(vector32.z * vector32.z + (vector32.x * vector32.x + vector32.y * vector32.y));
					y_2 = vector32.y / Mathf.Sqrt(vector32.z * vector32.z + (vector32.x * vector32.x + vector32.y * vector32.y));
					x_2 = vector32.x / Mathf.Sqrt(vector32.z * vector32.z + (vector32.x * vector32.x + vector32.y * vector32.y));
				}
				var local2 = l.cut.stumpRadius * parent.lossyScale.x;
				x_3 = vector3.x;
				if (l.cut == null) {
					z_3 = vector3.z;
					num4 = z_2;
					num5 = y_2;
					num6 = local2;
					num7 = x_2;
					y_3 = vector3.y;
					transform = null;
				} else if (quiet) {
					z_3 = vector3.z;
					num4 = z_2;
					num5 = y_2;
					num6 = local2;
					num7 = x_2;
					y_3 = vector3.y;
					transform = null;
				} else {
					var piece = BuildPiece(l, hit, local2);
					z_3 = vector3.z;
					num4 = z_2;
					num5 = y_2;
					num6 = local2;
					num7 = x_2;
					y_3 = vector3.y;
					transform = piece;
				}
			}
			if (l.skin == null) {
				l.root.localScale = new Vector3(Vector3.one.x * 1e-04f, Vector3.one.y * 1e-04f, Vector3.one.z * 1e-04f);
			} else {
				l.skin.enabled = false;
			}
			foreach (var current in l.hits) {
				if (!(bool)current) {
					continue;
				}
				current.SetActive(false);
			}
			var gameObject = new GameObject("Monster Stump").transform;
			gameObject.SetParent(parent, false);
			var quaternion = Quaternion.LookRotation(new Vector3(num7, num5, num4));
			gameObject.SetPositionAndRotation(new Vector3(x_3, y_3, z_3), quaternion);
			l.stump = gameObject;
			var localScale = gameObject.localScale;
			l.stumpScale = localScale;
			if (soak != null) {
				soak.Bleed(gameObject, num6 * 3.4f);
			}
			var local3 = seed + (l.part << 1);
			if (GrahamVRGoreInsides.Stump(gameObject, ((num6 * 0.92f) < 0.025f ? 0.025f : (num6 * 0.92f > 0.3f ? 0.3f : num6 * 0.92f)), local3 + 11, false, 1f) == null) {
				GrahamVRGoreFX.Wound3D(gameObject, num6, true);
			}
			GrahamVRGoreFX.BoneStub(gameObject, new Vector3(x_3, y_3, z_3), num6 * 0.3f);
			if (!quiet) {
				var local4 = x_3;
				GrahamVRGoreFX.Burst(new Vector3(local4, y_3, z_3), new Vector3(num7, num5, num4), 110, 1.3f, null);
				GrahamVRGoreFX.Spurt(gameObject, 16f, 1.4f);
				GrahamVRGoreFX.Pool(gameObject, 14f);
				GrahamVRGoreFX.Meat(new Vector3(local4, y_3, z_3), new Vector3(num7, num5, num4), 3, null);
				if (transform != null) {
					if (GrahamVRGoreInsides.Stump(transform, ((num6 * 0.92f) < 0.025f ? 0.025f : (num6 * 0.92f > 0.3f ? 0.3f : num6 * 0.92f)), local3 + 12, false, 1f) == null) {
						GrahamVRGoreFX.Wound3D(transform, num6, true);
					}
					GrahamVRGoreFX.BoneStub(transform, transform.position, num6 * 0.3f);
					GrahamVRGoreFX.Burst(transform.position, transform.forward, 25, 0.8f, null);
					GrahamVRGoreFX.Spurt(transform, 9f, 1f);
					GrahamVRGoreFX.Pool(transform, 12f);
					GrahamVRGoreFX.Strands(gameObject, transform, 11, null, num6, 3);
				}
				if (a != null) {
					var local5 = x_3;
					GrahamVRGoreFX.Sound(a.tear, new Vector3(local5, y_3, z_3), 1f, 0.08f, 14f);
					GrahamVRGoreFX.Sound(a.bone_, new Vector3(local5, y_3, z_3), 0.9f, 0.08f, 14f);
					GrahamVRGoreFX.Sound(a.blood, new Vector3(local5, y_3, z_3), 0.7f, 0.08f, 14f);
				}
				Voice(new UnityEngine.AudioClip[] { scream }, 1f, UnityEngine.Random.Range(1.25f, 1.45f));
				flinch = 1f;
			}
			UpdateSpeeds();
			NoLegs();
		}

		private void NoLegs()
		{
			// Rebuilt from native code (token 0x0600080D, RVA 0x2F8EFA4)
			if (downed) return;
			var local = 0;
			var local2 = 0;
			foreach (var current in limbs) {
				if (current.part < 2) {
					continue;
				}
				if (!current.severed) {
					local2++;
					continue;
				}
				if (!(current.regrow < 0.72f)) {
					local2++;
					continue;
				}
				local++;
				local2++;
			}
			if (local2 < 1) return;
			if (local < local2) return;
			GoDown();
		}

		private Transform BuildPiece(Limb l, Vector3 hit, float radius)
		{
			// Rebuilt from native code (token 0x0600080E, RVA 0x2F8DB3C)
			var source = l.root.GetComponentsInChildren<Transform>(true);
			var piece = Instantiate(l.root.gameObject, l.root.position, l.root.rotation);
			piece.name = this.name + " limb " + l.part + " (torn off)";
			piece.transform.localScale = l.root.lossyScale;
			var copies = piece.GetComponentsInChildren<Transform>(true);
			var map = new Dictionary<Transform, Transform>();
			for (var i = 0; i < source.Length; i++) {
				map[source[i]] = copies[i];
			}
			foreach (var hitbox in piece.GetComponentsInChildren<GrahamMonsterHitbox>(true)) {
				var go = hitbox.gameObject;
				var rb = go.GetComponent<Rigidbody>();
				DestroyImmediate(hitbox);
				if (rb != null) {
					DestroyImmediate(rb);
				}
				go.SetActive(true);
			}
			foreach (var t in copies) {
				if (t != null) {
					t.gameObject.layer = 0;
				}
			}
			foreach (var t in copies) {
				if (t != null && t != piece.transform && (t.name == "Monster Stump" || t.name == "Bullet Hole")) {
					Destroy(t.gameObject);
				}
			}
			var skinBones = skin.bones;
			var mapped = new Transform[skinBones.Length];
			for (var i = 0; i < skinBones.Length; i++) {
				var b = skinBones[i];
				if (b == null) continue;
				if (map.TryGetValue(b, out var m)) {
					mapped[i] = m;
					continue;
				}
				var still = new GameObject("still " + b.name).transform;
				still.SetParent(piece.transform, false);
				still.SetPositionAndRotation(b.position, b.rotation);
				var scale = b.lossyScale;
				var parentScale = piece.transform.lossyScale;
				still.localScale = new Vector3(scale.x / Mathf.Max(parentScale.x, 1e-05f), scale.y / Mathf.Max(parentScale.y, 1e-05f), scale.z / Mathf.Max(parentScale.z, 1e-05f));
				mapped[i] = still;
			}
			var skinObject = new GameObject("Skin");
			skinObject.transform.SetParent(piece.transform, false);
			var pieceSkin = skinObject.AddComponent<SkinnedMeshRenderer>();
			pieceSkin.sharedMesh = l.cut.limb;
			pieceSkin.bones = mapped;
			pieceSkin.rootBone = piece.transform;
			pieceSkin.updateWhenOffscreen = true;
			pieceSkin.sharedMaterials = (l.skin == null ? skin : l.skin).sharedMaterials;
			var body = piece.AddComponent<Rigidbody>();
			body.mass = l.part < 2 ? 4f : 6f;
			Setup(body);
			if (l.mid != null && map.TryGetValue(l.mid, out var lower)) {
				var lowerBody = lower.gameObject.AddComponent<Rigidbody>();
				lowerBody.mass = l.part < 2 ? 3f : 4f;
				Setup(lowerBody);
				GrahamVRGoreRagdoll.Joint(lower.gameObject.AddComponent<ConfigurableJoint>(), body, 100f, 12f, 12f);
			}
			foreach (var c in piece.GetComponentsInChildren<Collider>()) {
				foreach (var b in bodyHits) {
					if (b == null) continue;
					Physics.IgnoreCollision(c, b, true);
				}
			}
			var along = ((l.mid ? l.mid.position : l.root.position + Vector3.down) - l.root.position).normalized;
			var away = (l.root.position - hit).normalized;
			var fling = (along + away * 0.6f + Vector3.up * 0.5f).normalized;
			Physics.SyncTransforms();
			foreach (var rb in piece.GetComponentsInChildren<Rigidbody>()) {
				rb.linearVelocity = fling * Random.Range(2.2f, 3.8f);
				rb.angularVelocity = Random.insideUnitSphere * 4f;
			}
			piece.AddComponent<GrahamGoreDebris>().life = 40f;
			piece.AddComponent<GrahamMonsterPiece>().life = 20f;
			var end = new GameObject("End").transform;
			end.SetParent(piece.transform, false);
			end.localPosition = l.cut.endPos;
			end.localRotation = Quaternion.LookRotation(l.cut.endDir);
			var pieceSoak = piece.AddComponent<GrahamVRMonsterSoak>();
			pieceSoak.Cover(pieceSkin);
			pieceSoak.Bleed(end, radius * 2.8f);
			return end;
		}

		private static void Setup(Rigidbody rb)
		{
			// Rebuilt from native code (token 0x0600080F, RVA 0x2F8F138)
			rb.interpolation = RigidbodyInterpolation.Interpolate;
			rb.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
			rb.maxDepenetrationVelocity = 2f;
			rb.linearDamping = 0.05f;
			rb.angularDamping = 0.4f;
			var grahamVRGrabData = rb.gameObject.AddComponent<GrahamVRGrabData>();
			grahamVRGrabData.canGrab = true;
			grahamVRGrabData.allowTwoHanded = true;
		}

		private void GoDown()
		{
			// Rebuilt from native code (token 0x06000810, RVA 0x2F8C6E8)
			if (downed) return;
			health = 0f;
			downed = true;
			stateTime = 0f;
			state = 1;
			var position = this.transform.position;
			float y;
			if (!GrahamVRGoreFX.Floor(new Vector3(position.x + Vector3.up.x, position.y + Vector3.up.y, position.z + Vector3.up.z), out var raycastHit)) {
				y = this.transform.position.y;
			} else {
				y = raycastHit.point.y;
			}
			floorY = y;
			var num = LowestBone();
			standLow = ((num - floorY) < 0 ? 0 : (num - floorY > 0.4f ? 0.4f : num - floorY));
			if (kill != null) {
				kill.enabled = false;
			}
			if (animSpeed != null) {
				animSpeed.enabled = false;
			}
			if (animator != null) {
				animator.SetFloat("Speed", 0);
				animator.speed = 0.4f;
			}
			if (ai != null) {
				ai.enabled = false;
			}
			if (!(agent == null || !agent.enabled || !agent.isOnNavMesh)) {
				agent.isStopped = true;
				agent.velocity = Vector3.zero;
			}
			Voice(new UnityEngine.AudioClip[] { scream }, 1f, UnityEngine.Random.Range(0.85f, 0.95f));
			var num2 = Time.time + 1.7f + downTime * 0.12f;
			foreach (var current in limbs) {
				if (!current.severed || !(current.regrow < 0)) {
					continue;
				}
				current.regrowAt = num2;
				num2 = num2 + 1.6f;
			}
		}

		private void StoodUp()
		{
			// Rebuilt from native code (token 0x06000811, RVA 0x2F8F52C)
			downed = false;
			stateTime = 0f;
			state = 0;
			downAnnounced = false;
			health = maxHealth;
			foreach (var l in limbs) {
				l.damage = 0f;
			}
			foreach (var h in holes) {
				if (h) {
					Destroy(h);
				}
			}
			holes.Clear();
			holeScales.Clear();
			model.localPosition = modelRestPos;
			model.localRotation = modelRestRot;
			if (kill != null) {
				kill.enabled = true;
			}
			if (animSpeed != null) {
				animSpeed.enabled = true;
			}
			if (animator != null) {
				animator.speed = 1f;
			}
			if (ai != null) {
				ai.enabled = true;
			}
			if (agent != null && agent.enabled && agent.isOnNavMesh) {
				agent.isStopped = false;
			}
			angryUntil = Time.time + angrySeconds;
			UpdateSpeeds();
			if (!PhotonNetwork.InRoom || !PhotonNetwork.IsMasterClient) return;
			Announce(this.name, KUp);
		}

		private void UpdateSpeeds()
		{
			// Rebuilt from native code (token 0x06000812, RVA 0x2F8ED78)
			if (ai == null) return;
			if (baseFollowSpeed <= 0) return;
			var local = 0;
			foreach (var current in limbs) {
				if (!current.severed) {
					continue;
				}
				local = (current.part > 1 ? local + 1 : local);
			}
			var time = Time.time;
			float num;
			float num2;
			if (!(time < angryUntil)) {
				num = (local == 0 ? 1f : (local == 1 ? 0.65f : 0.4f)) * baseFollowSpeed;
				num2 = 1f;
			} else {
				num = (local == 0 ? 1f : (local == 1 ? 0.65f : 0.4f)) * baseFollowSpeed * angrySpeedBoost;
				num2 = 1.6f;
			}
			ai.followSpeed = num;
			ai.patrolSpeed = num2 * ((local == 0 ? 1f : (local == 1 ? 0.65f : 0.4f)) * basePatrolSpeed);
			ai.followDistance = (time < angryUntil ? angryFollowDistance : baseFollowDistance);
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x06000813, RVA 0x2F8FAF4)
			KeepHitboxesOffPlayer();
			stateTime += Time.deltaTime;
			flinch = Mathf.MoveTowards(flinch, 0f, Time.deltaTime * 3f);
			if (state == 0 && angryUntil > 0 && Time.time >= angryUntil) {
				angryUntil = 0f;
				UpdateSpeeds();
			}
			var anySevered = false;
			foreach (var l in limbs) {
				anySevered |= l.severed;
			}
			switch (state) {
				case 0:
					if (Authority) {
						if (health < maxHealth && Time.time - lastHit > 6f) {
							health = Mathf.Min(maxHealth, health + regenPerSecond * Time.deltaTime);
						}
						if (PhotonNetwork.InRoom && Time.time >= nextSync && Mathf.Abs(health - sentHealth) > 0.5f) {
							sentHealth = health;
							nextSync = Time.time + 0.5f;
							PhotonNetwork.RaiseEvent(HitEvent, new object[] { this.name, KHealth, health }, new RaiseEventOptions { Receivers = ReceiverGroup.Others }, SendOptions.SendReliable);
						}
					}
					break;
				case 1:
					if (stateTime >= FallTime) {
						stateTime = 0f;
						state = 2;
						nextMoan = Time.time + 1f;
					}
					break;
				case 2:
					health = maxHealth * Mathf.Clamp01(stateTime / downTime);
					if (Time.time >= nextMoan) {
						nextMoan = Time.time + Random.Range(1.8f, 3.6f);
						Voice(moans, 1f, Random.Range(0.6f, 0.8f));
						flinch = Mathf.Max(flinch, 0.35f);
					}
					if (!anySevered) {
						if (stateTime >= downTime) {
							stateTime = 0f;
							state = 3;
						}
					} else if (stateTime >= downTime + MaxRegrowWait) {
						foreach (var l in limbs) {
							if (l.severed) {
								FinishLimb(l);
							}
						}
						if (stateTime >= downTime) {
							stateTime = 0f;
							state = 3;
						}
					}
					break;
				case 3:
					for (var i = 0; i < holes.Count && i < holeScales.Count; i++) {
						if (!holes[i]) continue;
						holes[i].transform.localScale = holeScales[i] * Mathf.Max(0.001f, 1f - stateTime / 2.08f);
					}
					if (stateTime >= UpTime) {
						stateTime = 0f;
						state = 4;
						Voice(new AudioClip[] { scream }, 1f, Random.Range(0.75f, 0.85f));
					}
					break;
				case 4:
					if (stateTime >= RoarTime) {
						StoodUp();
					}
					break;
			}
			if (downed && agent != null && agent.enabled && agent.isOnNavMesh) {
				agent.isStopped = true;
				agent.velocity = Vector3.zero;
			}
			foreach (var l in limbs) {
				if (l.severed && l.regrow < 0 && l.regrowAt > 0 && Time.time >= l.regrowAt) {
					BeginRegrow(l);
				}
			}
			if (Time.time >= barUntil) {
				HideBar();
			}
		}

		private static float Ease(float t)
		{
			// Rebuilt from native code (token 0x06000814, RVA 0x2F90AC8)
			return t * t * (3f - (t + t));
		}

		private static Pose Keys(float t, params (float at, Pose p)[] keys)
		{
			// Rebuilt from native code (token 0x06000815, RVA 0x2F90AE0)
			if (t <= keys[0].at) return keys[0].p;
			for (var i = 0; i < keys.Length - 1; i++) {
				if (t <= keys[i + 1].at) {
					var a = keys[i];
					var b = keys[i + 1];
					var k = a.at == b.at ? 0f : Mathf.Clamp01((t - a.at) / (b.at - a.at));
					return Pose.Lerp(a.p, b.p, Ease(k));
				}
			}
			return keys[keys.Length - 1].p;
		}

		private int ArmsUsable()
		{
			// Rebuilt from native code (token 0x06000816, RVA 0x2F90CFC)
			var local = 0;
			foreach (var current in limbs) {
				if (current.part > 1 || !(!current.severed || !(!(current.regrow >= 0.72f)))) {
					continue;
				}
				local++;
			}
			return local;
		}

		private void LateUpdate()
		{
			// Rebuilt from native code (token 0x06000817, RVA 0x2F90E64)
			if (model == null) return;
			var time = Time.time;
			if (state != 0) {
				Pose p;
				float ground;
				float tremble;
				switch (state) {
					case 1:
						p = Keys(stateTime, (0f, Stand), (0.22f, Recoil), (0.85f, Kneel), (1.08f, Kneel), (1.55f, Prone));
						if (stateTime > 1.08f) {
							var fall = Mathf.Clamp01((stateTime - 1.08f) / (1.55f - 1.08f));
							p = Pose.Lerp(Kneel, Prone, fall * fall);
						}
						if (stateTime >= 1.5f && stateTime - Time.deltaTime < 1.5f) {
							Slam(1f);
						}
						ground = Mathf.Clamp01(stateTime * 4f);
						tremble = 0f;
						break;
					case 2: {
						var c = Mathf.Repeat(stateTime, 5.2f);
						float push;
						if (c < 2.2f) {
							push = 0f;
						} else if (c < 3f) {
							push = Ease((c - 2.2f) / 0.8f);
						} else if (c < 3.9f) {
							push = 1f;
						} else if (c < 4.15f) {
							var drop = (c - 3.9f) * 4f;
							push = 1f - drop * drop;
						} else {
							push = 0f;
						}
						var arms = ArmsUsable();
						var strength = arms == 2 ? 1f : (arms == 1 ? 0.55f : 0f);
						p = Pose.Lerp(Prone, PushUp, push * strength);
						if (arms == 1) {
							foreach (var l in limbs) {
								if (l.part > 1 || !l.severed || !(l.regrow < HealStart)) continue;
								p.roll = push * (l.side * -14f);
							}
						}
						if (arms == 0) {
							p.roll = Mathf.Sin(time * 2.1f) * 13f + (Mathf.PerlinNoise(time * 0.9f, seed) - 0.5f) * 14f;
						}
						if (push >= 1f && strength > 0 && lastPush < 1f) {
							Voice(new AudioClip[] { scream }, 0.9f, Random.Range(1.15f, 1.35f));
							flinch = Mathf.Max(flinch, 0.7f);
						}
						if (push <= 0 && strength > 0 && lastPush > 0) {
							Slam(0.45f);
						}
						lastPush = push;
						p.spine += Mathf.Sin(time * 3.2f) * 3.5f;
						ground = 1f;
						tremble = push * strength;
						break;
					}
					case 3:
						p = Keys(stateTime, (0f, Prone), (0.75f, PushUp), (1.6f, Kneel), (2.5f, Stand));
						ground = Mathf.Clamp01((UpTime - stateTime) * 2f);
						tremble = Mathf.Clamp01(1f - stateTime / 1.6f) * 0.6f;
						break;
					default: {
						var roar = Mathf.Min(Mathf.Clamp01(stateTime * 4f), Mathf.Clamp01((RoarTime - stateTime) / 0.3f));
						p = Pose.Lerp(Stand, Roar, Ease(roar));
						ground = 0f;
						tremble = roar * 0.8f;
						break;
					}
				}
				ApplyPose(p, time, tremble);
				if (ground > 0) {
					Ground(ground, Mathf.Clamp01(p.pitch / 80f));
				}
			}
			foreach (var l in limbs) {
				if (!l.severed || l.cut == null || l.root == null) continue;
				var w = l.regrow < 0 ? 0f : Mathf.SmoothStep(0f, 1f, l.regrow / 0.3f);
				l.root.localRotation = Quaternion.Slerp(l.cut.bindLocalRotation, l.root.localRotation, w);
			}
			if (flinch > 0.001f && spine.Count >= 1) {
				var angle = flinch * flinch * 22f / spine.Count;
				foreach (var s in spine) {
					s.rotation = Quaternion.AngleAxis(angle, flinchAxis) * s.rotation;
				}
				if (head != null) {
					head.rotation = Quaternion.AngleAxis(Mathf.Sin(time * 40f) * (flinch * 14f), model.forward) * head.rotation;
				}
			}
			foreach (var l in limbs) {
				if (!l.severed || !(l.regrow >= 0)) continue;
				try {
					Regrow(l);
				} catch (System.Exception exception) {
					Debug.LogException(exception);
					FinishLimb(l);
				}
			}
			UpdateBar();
		}

		private void ApplyPose(Pose p, float t, float tremble)
		{
			// Rebuilt from native code (token 0x06000818, RVA 0x2F925F0)
			model.localPosition = modelRestPos;
			model.localRotation = modelRestRot * Quaternion.Euler(p.pitch, 0f, p.roll);
			var R = model.right;
			var U = model.up;
			var F = model.forward;
			if (spine.Count >= 1) {
				var n = Mathf.PerlinNoise(t * 14f, seed);
				foreach (var s in spine) {
					s.rotation = Quaternion.AngleAxis(((n - 0.5f) * tremble * 5f + p.spine) / spine.Count, R) * s.rotation;
				}
			}
			if (head != null) {
				head.rotation = Quaternion.AngleAxis(p.head, R) * Quaternion.AngleAxis(Mathf.Sin(t * 31f) * tremble * 4f, F) * head.rotation;
			}
			foreach (var l in limbs) {
				var arm = l.part < 2;
				var w = arm ? p.arms : p.legs;
				if (w <= 0 || l.mid == null) continue;
				var a = arm ? p.upper : p.thigh;
				var b = arm ? p.fore : p.calf;
				if (state == 2) {
					var n1 = Mathf.PerlinNoise((arm ? 1.5f : 1.1f) * t, l.part * 7.3f + seed);
					var n2 = Mathf.PerlinNoise(l.part * 3.1f + seed, t * 1.3f);
					if (arm) {
						a += (1f - tremble) * new Vector3((n1 - 0.5f) * 0.5f, (n2 - 0.5f) * 0.5f, 0f);
						b += (1f - tremble) * new Vector3((n2 - 0.5f) * 0.6f, 0f, (n1 - 0.5f) * 0.3f);
					} else {
						a += new Vector3((n1 - 0.5f) * 0.35f, 0f, 0f);
						b += new Vector3(0f, 0f, Mathf.Max(0f, (n2 - 0.5f) * 2f) * -0.9f);
					}
				}
				if (tremble > 0 && arm) {
					a += new Vector3(Mathf.Sin(t * 37f + l.part) * 0.05f, 0f, 0f) * tremble;
				}
				Aim(l.root, l.mid, W(a, l.side), w);
				if (l.end == null) continue;
				Aim(l.mid, l.end, W(b, l.side), w);
			}

			Vector3 W(Vector3 v, float side) => (R * (v.x * side) + U * v.y + F * v.z).normalized;
		}

		private static void Aim(Transform a, Transform b, Vector3 dir, float w)
		{
			// Rebuilt from native code (token 0x06000819, RVA 0x2F94430)
			var position = b.position;
			var position2 = a.position;
			if (!((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y)) < 1e-08f)) {
				var x = Quaternion.identity.x;
				var y = Quaternion.identity.y;
				var z = Quaternion.identity.z;
				var w_2 = Quaternion.identity.w;
				var quaternion = Quaternion.FromToRotation(new Vector3(position.x - position2.x, position.y - position2.y, position.z - position2.z), dir);
				var quaternion2 = Quaternion.Slerp(new Quaternion(x, y, z, w_2), quaternion, w);
				var rotation = a.rotation;
				a.rotation = new Quaternion(quaternion2.y * rotation.z + (quaternion2.w * rotation.x + quaternion2.x * rotation.w) - quaternion2.z * rotation.y, quaternion2.z * rotation.x + (quaternion2.w * rotation.y + quaternion2.y * rotation.w) - quaternion2.x * rotation.z, quaternion2.x * rotation.y + (quaternion2.w * rotation.z + quaternion2.z * rotation.w) - quaternion2.y * rotation.x, quaternion2.w * rotation.w - quaternion2.x * rotation.x - quaternion2.y * rotation.y - quaternion2.z * rotation.z);
			}
		}

		private float LowestBone()
		{
			// Rebuilt from native code (token 0x0600081A, RVA 0x2F8F200)
			float num = default;
			float low = 0x7F7FFFFF;
			Check(hips);
			Check(head);
			foreach (var current2 in spine) {
				Check(current2);
			}
			foreach (var current in limbs) {
				if (!current.severed || !(!(current.regrow >= 0.72f))) {
					Check(current.root);
					Check(current.mid);
					Check(current.end);
					continue;
				}
			}
			if (low != float.MaxValue) {
				num = low;
			} else {
				num = this.transform.position.y;
			}
			return num;
			void Check(Transform b) {
				if (b == null) return;
				var position = b.position;
				low = (low < position.y ? low : position.y);
			}
		}

		private void Ground(float k, float lying)
		{
			// Rebuilt from native code (token 0x0600081B, RVA 0x2F92FE0)
			var transform = model;
			var position = transform.position;
			var z = Vector3.up.z;
			var local = floorY + (standLow + (lying < 0 ? 0 : (lying > 1f ? 1f : lying)) * (this.transform.lossyScale.x * 0.15f - standLow));
			var x = Vector3.up.x;
			var y = Vector3.up.y;
			var num = LowestBone();
			transform.position = new Vector3(position.x + x * (local - num) * k, position.y + y * (local - num) * k, position.z + z * (local - num) * k);
		}

		private void Slam(float strength)
		{
			// Rebuilt from native code (token 0x0600081C, RVA 0x2F92174)
			Transform transform;
			if (hips == null) {
				transform = this.transform;
			} else {
				transform = hips;
			}
			var position = transform.position;
			if (slam != null) {
				GrahamVRGoreFX.Sound(new UnityEngine.AudioClip[] { slam }, position, strength, 0.05f, 20f);
			}
			if (!GrahamVRGoreFX.Floor(new Vector3(position.x + Vector3.up.x * 0.5f, position.y + Vector3.up.y * 0.5f, position.z + Vector3.up.z * 0.5f), out var raycastHit)) return;
			if (!(!(strength > 0.9f))) {
				var point = raycastHit.point;
				var normal = raycastHit.normal;
				GrahamVRGoreBlood.Pool(new Vector3(point.x + Vector3.up.x * 0.01f, point.y + Vector3.up.y * 0.01f, point.z + Vector3.up.z * 0.01f), normal, this.transform.lossyScale.x * 0.9f);
			}
			var point2 = raycastHit.point;
			var num2 = (double)(strength * 34f);
			var num3 = System.Math.Truncate(num2);
			var num4 = num2 - System.Math.Truncate(num2);
			double local;
			double num;
			if (strength * 34f >= 0) {
				if (num4 != 0.5) {
					num = System.Math.Floor((double)(strength * 34f) + 0.5);
					GrahamVRGoreFX.Burst(new Vector3(point2.x + Vector3.up.x * 0.1f, point2.y + Vector3.up.y * 0.1f, point2.z + Vector3.up.z * 0.1f), Vector3.up, (num == double.PositiveInfinity ? -0x80000000 : (int)num), 0.8f, null);
					return;
				}
				local = 1.0;
			} else {
				if (num4 != -0.5) {
					num = System.Math.Ceiling((double)(strength * 34f) + -0.5);
					GrahamVRGoreFX.Burst(new Vector3(point2.x + Vector3.up.x * 0.1f, point2.y + Vector3.up.y * 0.1f, point2.z + Vector3.up.z * 0.1f), Vector3.up, (num == double.PositiveInfinity ? -0x80000000 : (int)num), 0.8f, null);
					return;
				}
				local = -1.0;
			}
			num = (((long)num3 & 1) == 0 ? num3 : num3 + local);
			GrahamVRGoreFX.Burst(new Vector3(point2.x + Vector3.up.x * 0.1f, point2.y + Vector3.up.y * 0.1f, point2.z + Vector3.up.z * 0.1f), Vector3.up, (num == double.PositiveInfinity ? -0x80000000 : (int)num), 0.8f, null);
		}

		private void BeginRegrow(Limb l)
		{
			// Rebuilt from native code (token 0x0600081D, RVA 0x2F904EC)
			l.regrow = 0f;
			l.fleshSound = false;
			if (GrahamVRMonsterGore.bones == null) {
				GrahamVRMonsterGore.bones = Object.FindAnyObjectByType<GrahamVRBtmDismember>();
			}
			float x;
			float y;
			float z;
			float num;
			if (GrahamVRMonsterGore.bones != null) {
				if (l.mid != null) {
					if (l.cut == null) {
						num = 0;
					} else if (l.stump == null) {
						num = 0;
					} else {
						var position = l.stump.position;
						var position2 = l.root.position;
						var position3 = l.mid.position;
						var position4 = l.root.position;
						var local = (position3.z - position4.z) * (position3.z - position4.z) + ((position3.x - position4.x) * (position3.x - position4.x) + (position3.y - position4.y) * (position3.y - position4.y));
						if (!(Mathf.Sqrt(local) > 1e-05f)) {
							x = Vector3.zero.x;
							y = Vector3.zero.y;
							z = Vector3.zero.z;
						} else {
							x = (position3.x - position4.x) / Mathf.Sqrt(local);
							y = (position3.y - position4.y) / Mathf.Sqrt(local);
							z = (position3.z - position4.z) / Mathf.Sqrt(local);
						}
						num = ((position.z - position2.z) * z + ((position.x - position2.x) * x + (position.y - position2.y) * y) < 0 ? 0 : (position.z - position2.z) * z + ((position.x - position2.x) * x + (position.y - position2.y) * y));
					}
					try {
						l.skeleton = GrahamVRMonsterGore.bones.MonsterRegrowBegin(l.part, num);
					} catch (System.Exception exception) {
						Debug.LogException(exception);
						l.skeleton = null;
					}
				}
			}
			var a = GrahamVRGoreFX.A;
			if (a == null) return;
			GrahamVRGoreFX.Sound(a.bone_, l.root.position, 0.8f, 0.08f, 14f);
			GrahamVRGoreFX.Sound(a.squelch, l.root.position, 0.7f, 0.08f, 14f);
		}

		private void Regrow(Limb l)
		{
			// Rebuilt from native code (token 0x0600081E, RVA 0x2F93108)
			l.regrow = Mathf.Min(1f, l.regrow + Time.deltaTime / Mathf.Max(0.5f, regrowSeconds));
			var s = this.transform.lossyScale;
			var tip = l.root.position;
			if (l.skeleton != null && bones != null) {
				tip = bones.MonsterRegrowPose(l.skeleton, l.root, Mathf.Clamp01(l.regrow / BoneShare), s.y);
			}
			var grow = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((l.regrow - BoneShare) / (GrowEnd - BoneShare)));
			if (grow > 0) {
				if (l.cover == null && l.cut != null) {
					if (healMat == null) {
						healMat = Resources.Load<Material>("Gore/GoreRegrow");
					}
					if (healMat != null) {
						var mats = new Material[l.cut.limb.subMeshCount];
						for (var i = 0; i < mats.Length; i++) {
							mats[i] = healMat;
						}
						l.cover = MakeSkin("Regrow " + l.part, l.cut.limb, mats);
						l.cover.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
						l.cover.receiveShadows = false;
					}
				}
				if (l.cover != null && l.mid != null) {
					var a = (l.stump == null ? l.root : l.stump).position;
					var m = l.mid.position;
					var e = l.end == null ? m : l.end.position;
					var dir = (e - m).normalized;
					var radius = Mathf.Max(s.y * 0.24f, l.cut.endRadius * l.root.lossyScale.x * 2.2f);
					if (block == null) {
						block = new MaterialPropertyBlock();
					}
					block.Clear();
					block.SetVector(RegrowA, a);
					var mid = Vector3.Lerp(a, m, grow);
					block.SetVector(RegrowM, mid);
					var end = mid + grow * (e - m + s.y * (dir * 0.45f));
					block.SetVector(RegrowB, new Vector4(end.x, end.y, end.z, Mathf.Max(grow, 0.35f) * radius));
					block.SetFloat(RegrowHeal, Mathf.Clamp01((l.regrow - HealStart) / (1f - HealStart)));
					block.SetFloat(RegrowDense, grow * grow);
					l.cover.SetPropertyBlock(block);
				}
				if (l.stump != null) {
					l.stump.localScale = l.stumpScale * Mathf.Max(0.001f, 1f - grow);
				}
				if (!l.fleshSound) {
					l.fleshSound = true;
					if (GrahamVRGoreFX.A != null) {
						GrahamVRGoreFX.Sound(GrahamVRGoreFX.A.squelch, l.root.position, 0.9f, 0.08f, 14f);
					}
				}
			}
			if (l.regrow >= HealStart) {
				if (l.skin != null && !l.skin.enabled) {
					l.skin.enabled = true;
				}
				if (l.cut == null) {
					l.root.localScale = Vector3.one;
				}
			}
			if (Time.time >= l.nextDrip) {
				l.nextDrip = Time.time + Random.Range(0.25f, 0.5f);
				GrahamVRGoreFX.Burst(tip, Vector3.down, 5, 0.25f, null);
			}
			if (l.regrow < 1f) return;
			FinishLimb(l);
			if (GrahamVRGoreFX.A == null) return;
			GrahamVRGoreFX.Sound(GrahamVRGoreFX.A.squelch, l.root.position, 0.8f, 0.08f, 14f);
		}

		private void FinishLimb(Limb l)
		{
			// Rebuilt from native code (token 0x0600081F, RVA 0x2F8CBEC)
			l.severed = false;
			l.damage = 0f;
			l.announced = false;
			var skeleton = l.skeleton;
			l.regrow = -1f; l.regrowAt = -1f;
			try {
				if (skeleton != null) {
					if (GrahamVRMonsterGore.bones != null) {
						GrahamVRMonsterGore.bones.MonsterRegrowEnd(l.skeleton);
					}
				}
			} catch (System.Exception exception) {
				Debug.LogException(exception);
			}
			l.skeleton = null;
			if (l.cover != null) {
				Object.Destroy(l.cover.gameObject);
			}
			if (l.stump != null) {
				Object.Destroy(l.stump.gameObject);
			}
			if (l.skin == null) {
				if (l.root != null) {
					l.root.localScale = Vector3.one;
				}
			} else {
				l.skin.enabled = true;
			}
			foreach (var current in l.hits) {
				if (!(bool)current) {
					continue;
				}
				current.SetActive(true);
			}
			UpdateSpeeds();
		}

		private void Voice(AudioClip[] set, float volume, float pitch)
		{
			// Rebuilt from native code (token 0x06000820, RVA 0x2F8DA1C)
			if (set == null) return;
			if (set.Length == 0) return;
			if (voice == null) return;
			var audioClip = set[(int)UnityEngine.Random.Range(0, set.Length)];
			if (audioClip != null) {
				voice.pitch = pitch;
				voice.PlayOneShot(audioClip, volume);
			}
		}

		private void BuildBar()
		{
			// Rebuilt from native code (token 0x06000821, RVA 0x2F86788)
			GrahamVRPurchaseNotice notice = null;
			if (GrahamVRMonsterGore.white == null) {
				var texture2D = new Texture2D(4, 4);
				var colorArray = new Color[16];
				for (int local = 0; local < 16; local++) {
					colorArray[local].r = 1f; colorArray[local].g = 1f; colorArray[local].b = 1f; colorArray[local].a = 1f;
				}
				texture2D.SetPixels(colorArray);
				texture2D.Apply();
				GrahamVRMonsterGore.white = Sprite.Create(texture2D, new Rect(0, 0, 4f, 4f), new Vector2(0.5f, 0.5f), 4f);
			}
			bar = new GameObject("Health Bar").transform;
			bar.SetParent(this.transform, false);
			var spriteRenderer = Quad("Card", bar, new Color(0, 0, 0, 0.96f), new Vector3(0.86f, 0.2f, 1f), 0);
			Quad("Track", bar, new Color(0.16f, 0.16f, 0.16f, 1f), new Vector3(0.76f, 0.028f, 1f), 1).transform.localPosition = new Vector3(0, -0.045f, 0);
			barFill = new GameObject("Fill").transform;
			barFill.SetParent(bar, false);
			barFill.localPosition = new Vector3(-0.38f, -0.045f, -0.001f);
			fillSprite = Quad("Fill Quad", barFill, new Color(1f, 1f, 1f, 1f), new Vector3(0.76f, 0.028f, 1f), 2);
			fillSprite.transform.localPosition = new Vector3(0.38f, 0, 0);
			notice = UnityEngine.Resources.Load<GrahamVRPurchaseNotice>("PurchaseNotice");
			barName = Text("Name", TextAlignmentOptions.MidlineLeft);
			barValue = Text("Value", TextAlignmentOptions.MidlineRight);
			barName.text = DisplayName();
			bar.gameObject.SetActive(false);
			SpriteRenderer Quad(string n, Transform parent, Color c, Vector3 size, int order) {
				var gameObject = new GameObject(n);
				gameObject.transform.SetParent(parent, false);
				gameObject.transform.localScale = size;
				var spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
				spriteRenderer.sprite = GrahamVRMonsterGore.white;
				spriteRenderer.color = c;
				spriteRenderer.sortingOrder = order;
				spriteRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
				return spriteRenderer;
			}
			TextMeshPro Text(string n, TextAlignmentOptions align) {
				var gameObject = new GameObject(n);
				gameObject.transform.SetParent(bar, false);
				gameObject.transform.localPosition = new Vector3(0, 0.04f, -0.002f);
				var textMeshPro = gameObject.AddComponent<TextMeshPro>();
				if (!(notice == null || notice.font == null)) {
					textMeshPro.font = notice.font;
				}
				textMeshPro.rectTransform.sizeDelta = new Vector2(0.76f, 0.09f);
				textMeshPro.fontSize = 0.62f;
				textMeshPro.alignment = align;
				textMeshPro.color = new Color(1f, 1f, 1f, 1f);
				textMeshPro.enableWordWrapping = false;
				textMeshPro.overflowMode = TextOverflowModes.Overflow;
				textMeshPro.raycastTarget = false;
				var meshRenderer = textMeshPro.GetComponent<MeshRenderer>();
				meshRenderer.sortingOrder = 3;
				meshRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
				return textMeshPro;
			}
		}

		private string DisplayName()
		{
			// Rebuilt from native code (token 0x06000822, RVA 0x2F94AC8)
			var text = this.name.Replace(" Monster", "").Replace("(Clone)", "").Trim();
			var stringBuilder = new System.Text.StringBuilder();
			for (int local = 0; local < text.Length; local++) {
				if (local != 0) {
					if (System.Char.IsUpper(text[local])) {
						if (System.Char.IsLower(text[local - 1])) {
							var stringBuilder2 = stringBuilder.Append(' ');
						}
					}
				}
				stringBuilder.Append(System.Char.ToUpperInvariant(text[local]));
			}
			return stringBuilder.ToString().Replace("LAA LAA", "LAALAA");
		}

		private void ShowBar()
		{
			// Rebuilt from native code (token 0x06000823, RVA 0x2F8D040)
			barUntil = Time.time + barSeconds;
			if (bar == null) return;
			if (bar.gameObject.activeSelf) return;
			bar.gameObject.SetActive(true);
			shownFill = ((health / maxHealth) < 0 ? 0 : (health / maxHealth > 1f ? 1f : health / maxHealth));
			if (head == null) return;
			var position = head.position;
			bar.position = new Vector3(position.x + Vector3.up.x, position.y + Vector3.up.y, position.z + Vector3.up.z);
		}

		private void HideBar()
		{
			// Rebuilt from native code (token 0x06000824, RVA 0x2F90A14)
			if (bar == null) return;
			if (!bar.gameObject.activeSelf) return;
			bar.gameObject.SetActive(false);
		}

		private void UpdateBar()
		{
			// Rebuilt from native code (token 0x06000825, RVA 0x2F93D60)
			if (bar == null) return;
			if (!bar.gameObject.activeSelf) return;
			Transform transform;
			float num;
			float num2;
			float num3;
			if (head == null || state != 0) {
				if (hips == null) {
					transform = this.transform;
				} else {
					transform = hips;
				}
				var position = transform.position;
				num = position.x + Vector3.up.x * 1.2f;
				num2 = position.y + Vector3.up.y * 1.2f;
				num3 = position.z + Vector3.up.z * 1.2f;
			} else {
				var position2 = head.position;
				var lossyScale = this.transform.lossyScale;
				num = position2.x + Vector3.up.x * 0.7f * lossyScale.x;
				num2 = position2.y + Vector3.up.y * 0.7f * lossyScale.x;
				num3 = position2.z + Vector3.up.z * 0.7f * lossyScale.x;
			}
			var position3 = bar.position;
			var num4 = Mathf.Exp(Time.deltaTime * -12f);
			bar.position = new Vector3(position3.x + (num - position3.x) * ((1f - num4) < 0 ? 0 : (1f - num4 > 1f ? 1f : 1f - num4)), position3.y + (num2 - position3.y) * ((1f - num4) < 0 ? 0 : (1f - num4 > 1f ? 1f : 1f - num4)), position3.z + (num3 - position3.z) * ((1f - num4) < 0 ? 0 : (1f - num4 > 1f ? 1f : 1f - num4)));
			var main = Camera.main;
			if (main != null) {
				var position4 = bar.position;
				var position5 = main.transform.position;
				bar.rotation = Quaternion.LookRotation(new Vector3(position4.x - position5.x, position4.y - position5.y, position4.z - position5.z), Vector3.up);
			}
			var y = Vector3.one.y;
			var lossyScale2 = this.transform.lossyScale;
			bar.localScale = new Vector3(Vector3.one.x / System.Math.Max(lossyScale2.x, 1e-04f), y / System.Math.Max(lossyScale2.x, 1e-04f), Vector3.one.z / System.Math.Max(lossyScale2.x, 1e-04f));
			var local = ((health / maxHealth) < 0 ? 0 : (health / maxHealth > 1f ? 1f : health / maxHealth));
			var num5 = Mathf.Exp(Time.deltaTime * -10f);
			var local2 = shownFill + (local - shownFill) * ((1f - num5) < 0 ? 0 : (1f - num5 > 1f ? 1f : 1f - num5));
			shownFill = local2;
			barFill.localScale = new Vector3(System.Math.Max(local2, 1e-04f), 1f, 1f);
			fillSprite.color = new Color((!downed ? 1f : 0.55f), (!downed ? 1f : 0.55f), (!downed ? 1f : 0.55f), 1f);
			if (barValue == null) return;
			string text;
			if (!downed) {
				var num6 = (Mathf.Ceil(local * 100f) == float.PositiveInfinity ? -0x80000000 : Mathf.CeilToInt(local * 100f));
				text = num6.ToString() + "%";
			} else {
				text = "DOWN";
			}
			if (barValue.text == text) return;
			barValue.text = text;
		}

		public GrahamVRMonsterGore()
		{
			// Rebuilt from native code (token 0x06000826, RVA 0x2F94CF4)
			maxHealth = 400f; limbHealth = 90f; downTime = 17f; regenPerSecond = 6f; regrowSeconds = 8f; angrySeconds = 30f; angryFollowDistance = 70f; angrySpeedBoost = 1.25f;
			meleeMinSpeed = 2.5f; meleeDamagePerSpeed = 6f;
			weaponDamage = 1.6f;
			spine = new List<Transform>();
			limbs = new List<Limb>();
			bodyHits = new List<Collider>();
			holes = new List<GameObject>();
			holeScales = new List<Vector3>();
			lastHit = -99f;
			sentHealth = -1f;
			skinList = new List<SkinnedMeshRenderer>();
			shownFill = 1f; barSeconds = 3f;
		}

		static GrahamVRMonsterGore()
		{
			// Rebuilt from native code (token 0x06000827, RVA 0x2F94F58)
			GrahamVRMonsterGore.all = new Dictionary<string, GrahamVRMonsterGore>();
			GrahamVRMonsterGore.RegrowA = Shader.PropertyToID("_RegrowA");
			GrahamVRMonsterGore.RegrowM = Shader.PropertyToID("_RegrowM");
			GrahamVRMonsterGore.RegrowB = Shader.PropertyToID("_RegrowB");
			GrahamVRMonsterGore.RegrowHeal = Shader.PropertyToID("_RegrowHeal");
			GrahamVRMonsterGore.RegrowDense = Shader.PropertyToID("_RegrowDense");
			GrahamVRMonsterGore.rigColliders = new List<Collider>();
			GrahamVRMonsterGore.Dn = Vector3.down;
			var x = GrahamVRMonsterGore.Dn.x;
			var y = GrahamVRMonsterGore.Dn.y;
			var z = GrahamVRMonsterGore.Dn.z;
			GrahamVRMonsterGore.Stand.legs = 0f; GrahamVRMonsterGore.Stand.arms = 0f;
			GrahamVRMonsterGore.Stand.spine = 0f; GrahamVRMonsterGore.Stand.head = 0f;
			GrahamVRMonsterGore.Stand.pitch = 0f; GrahamVRMonsterGore.Stand.roll = 0f;
			GrahamVRMonsterGore.Stand.upper.z = z;
			GrahamVRMonsterGore.Stand.fore.x = x; GrahamVRMonsterGore.Stand.fore.y = y;
			GrahamVRMonsterGore.Stand.fore.z = z;
			GrahamVRMonsterGore.Stand.thigh.x = x; GrahamVRMonsterGore.Stand.thigh.y = y; GrahamVRMonsterGore.Stand.thigh.z = z; GrahamVRMonsterGore.Stand.calf.x = x;
			GrahamVRMonsterGore.Stand.calf.y = y; GrahamVRMonsterGore.Stand.calf.z = z; GrahamVRMonsterGore.Stand.upper.x = x; GrahamVRMonsterGore.Stand.upper.y = y;
			var x_2 = GrahamVRMonsterGore.Dn.x;
			var y_2 = GrahamVRMonsterGore.Dn.y;
			var z_2 = GrahamVRMonsterGore.Dn.z;
			GrahamVRMonsterGore.Recoil.pitch = -13f; GrahamVRMonsterGore.Recoil.roll = 0f; GrahamVRMonsterGore.Recoil.legs = 0f; GrahamVRMonsterGore.Recoil.arms = 1f;
			GrahamVRMonsterGore.Recoil.spine = -14f; GrahamVRMonsterGore.Recoil.head = -28f;
			GrahamVRMonsterGore.Recoil.calf.y = y_2; GrahamVRMonsterGore.Recoil.calf.z = z_2;
			GrahamVRMonsterGore.Recoil.upper.x = 1f; GrahamVRMonsterGore.Recoil.upper.y = 0.25f; GrahamVRMonsterGore.Recoil.upper.z = -0.3f; GrahamVRMonsterGore.Recoil.fore.x = 1f;
			GrahamVRMonsterGore.Recoil.fore.y = 0.6f; GrahamVRMonsterGore.Recoil.fore.z = 0.2f;
			GrahamVRMonsterGore.Recoil.thigh.x = x_2; GrahamVRMonsterGore.Recoil.thigh.y = y_2; GrahamVRMonsterGore.Recoil.thigh.z = z_2; GrahamVRMonsterGore.Recoil.calf.x = x_2;
			GrahamVRMonsterGore.Kneel.pitch = 9f; GrahamVRMonsterGore.Kneel.roll = 0f; GrahamVRMonsterGore.Kneel.legs = 1f; GrahamVRMonsterGore.Kneel.arms = 0.85f;
			GrahamVRMonsterGore.Kneel.spine = 20f; GrahamVRMonsterGore.Kneel.head = 32f; GrahamVRMonsterGore.Kneel.thigh.x = 0.15f; GrahamVRMonsterGore.Kneel.thigh.y = -1f; GrahamVRMonsterGore.Kneel.thigh.z = 0.5f; GrahamVRMonsterGore.Kneel.calf.x = 0f; GrahamVRMonsterGore.Kneel.calf.y = -0.22f; GrahamVRMonsterGore.Kneel.calf.z = -1f;
			GrahamVRMonsterGore.Kneel.upper.x = 0.35f; GrahamVRMonsterGore.Kneel.upper.y = -1f; GrahamVRMonsterGore.Kneel.upper.z = 0.1f; GrahamVRMonsterGore.Kneel.fore.x = 0.1f;
			GrahamVRMonsterGore.Kneel.fore.y = -1f; GrahamVRMonsterGore.Kneel.fore.z = 0.3f;
			GrahamVRMonsterGore.Prone.pitch = 86f; GrahamVRMonsterGore.Prone.roll = 0f; GrahamVRMonsterGore.Prone.legs = 1f; GrahamVRMonsterGore.Prone.arms = 1f; GrahamVRMonsterGore.Prone.spine = 0f; GrahamVRMonsterGore.Prone.head = -12f; GrahamVRMonsterGore.Prone.thigh.x = 0.14f; GrahamVRMonsterGore.Prone.thigh.y = -1f;
			GrahamVRMonsterGore.Prone.thigh.z = 0f; GrahamVRMonsterGore.Prone.calf.x = 0.05f; GrahamVRMonsterGore.Prone.calf.y = -1f; GrahamVRMonsterGore.Prone.calf.z = -0.12f; GrahamVRMonsterGore.Prone.upper.x = 0.85f; GrahamVRMonsterGore.Prone.upper.y = 0.45f; GrahamVRMonsterGore.Prone.upper.z = 0.2f; GrahamVRMonsterGore.Prone.fore.x = -0.15f;
			GrahamVRMonsterGore.Prone.fore.y = 1f; GrahamVRMonsterGore.Prone.fore.z = 0.12f;
			GrahamVRMonsterGore.PushUp.pitch = 62f; GrahamVRMonsterGore.PushUp.roll = 0f; GrahamVRMonsterGore.PushUp.legs = 1f; GrahamVRMonsterGore.PushUp.arms = 1f; GrahamVRMonsterGore.PushUp.spine = -12f; GrahamVRMonsterGore.PushUp.head = -48f; GrahamVRMonsterGore.PushUp.thigh.x = 0.16f; GrahamVRMonsterGore.PushUp.thigh.y = -1f;
			GrahamVRMonsterGore.PushUp.thigh.z = 0.08f; GrahamVRMonsterGore.PushUp.calf.x = 0f; GrahamVRMonsterGore.PushUp.calf.y = -1f; GrahamVRMonsterGore.PushUp.calf.z = -0.1f; GrahamVRMonsterGore.PushUp.upper.x = 0.28f; GrahamVRMonsterGore.PushUp.upper.y = 0.1f; GrahamVRMonsterGore.PushUp.upper.z = 1f; GrahamVRMonsterGore.PushUp.fore.x = 0f;
			GrahamVRMonsterGore.PushUp.fore.y = 0.18f; GrahamVRMonsterGore.PushUp.fore.z = 1f;
			var x_3 = GrahamVRMonsterGore.Dn.x;
			var y_3 = GrahamVRMonsterGore.Dn.y;
			var z_3 = GrahamVRMonsterGore.Dn.z;
			GrahamVRMonsterGore.Roar.spine = -17f; GrahamVRMonsterGore.Roar.head = -32f;
			GrahamVRMonsterGore.Roar.pitch = -7f; GrahamVRMonsterGore.Roar.roll = 0f; GrahamVRMonsterGore.Roar.legs = 0f; GrahamVRMonsterGore.Roar.arms = 1f;
			GrahamVRMonsterGore.Roar.upper.x = 1f; GrahamVRMonsterGore.Roar.upper.y = -0.35f; GrahamVRMonsterGore.Roar.upper.z = 0.15f; GrahamVRMonsterGore.Roar.fore.x = 0.6f;
			GrahamVRMonsterGore.Roar.calf.y = y_3; GrahamVRMonsterGore.Roar.calf.z = z_3;
			GrahamVRMonsterGore.Roar.fore.y = -0.55f; GrahamVRMonsterGore.Roar.fore.z = 0.55f;
			GrahamVRMonsterGore.Roar.thigh.x = x_3; GrahamVRMonsterGore.Roar.thigh.y = y_3; GrahamVRMonsterGore.Roar.thigh.z = z_3; GrahamVRMonsterGore.Roar.calf.x = x_3;
		}
	}
}
