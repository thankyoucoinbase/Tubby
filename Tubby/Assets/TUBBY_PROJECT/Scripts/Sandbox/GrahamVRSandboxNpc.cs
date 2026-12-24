using System;
using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using TMPro;
using UnityEngine;
using UnityEngine.AI;

namespace GrahamVR
{
	[RequireComponent(typeof(PhotonView))]
	public class GrahamVRSandboxNpc : MonoBehaviourPun, IPunObservable, GrahamVRDamageable, GrahamVRSandboxMelee
	{
		[Serializable]
		public class Line
		{
			public string text;

			public AudioClip clip;
		}

		[Serializable]
		public class Voice
		{
			public string id;

			public bool female;

			public string[] names;

			public Line[] greet;

			public Line[] idle;

			public Line[] annoyed;

			public Line[] hurt;

			public Line[] attack;

			public Voice()
			{
				// Rebuilt from native code (token 0x0600047E, RVA 0x3157018)
				names = new string[0];
				greet = new GrahamVRSandboxNpc.Line[0];
				idle = new GrahamVRSandboxNpc.Line[0];
				annoyed = new GrahamVRSandboxNpc.Line[0];
				hurt = new GrahamVRSandboxNpc.Line[0];
				attack = new GrahamVRSandboxNpc.Line[0];
			}
		}

		private enum Move
		{
			None = 0,
			Wave = 1,
			Stretch = 2,
			Scratch = 3,
			Hips = 4,
			Shrug = 5,
			Point = 6,
			LookAbout = 7,
			Shake = 8
		}

		public bool hostile;

		public float maxHealth;

		public float walkSpeed;

		public float runSpeed;

		public float grudge;

		public float giveUpBelow;

		public float sightRange;

		public float attackRange;

		public float attackDamage;

		public float attackEvery;

		public float wanderRadius;

		public float followDistance;

		public float bulletScale;

		public float height;

		public float cardSeconds;

		public Color colour;

		public bool randomColour;

		public Animator animator;

		public NavMeshAgent agent;

		public Collider body;

		public SkinnedMeshRenderer fur;

		public SkinnedMeshRenderer[] skins;

		public AudioSource voice;

		public Transform head;

		public TMP_FontAsset font;

		public Sprite xrayBody;

		public Sprite[] xrayParts;

		public Voice[] voices;

		public float hearRange;

		public Renderer shirt;

		public Renderer hatAndBelt;

		public float shirtChance;

		public float hatChance;

		public Material[] eyes;

		private const byte CGreet = 0;

		private const byte CIdle = 1;

		private const byte CHurt = 2;

		private const byte CAttack = 3;

		private const byte CAnnoyed = 4;

		private const int PHead = 0;

		private const int PTorso = 1;

		private const int PArmL = 2;

		private const int PArmR = 3;

		private const int PLegL = 4;

		private const int PLegR = 5;

		private static readonly int SpeedId;

		private static readonly int StunnedId;

		private static readonly string[][] LimbBones;

		private static readonly string[] DefaultNames;

		private Voice my;

		private int hits;

		private float nextReply;

		private float heardSince;

		private float nextListen;

		private Vector3 home;

		private Vector3 lastPos;

		private float animSpeed;

		private float nextThink;

		private float nextAttack;

		private float nextLine;

		private float scaredUntil;

		private float lastHurtTime;

		private float stunnedUntil;

		private Vector3 scaredOf;

		private int mouthShape;

		private float mouth;

		private readonly Transform[] limbs;

		private readonly List<Transform> marks;

		private readonly float[] partDamage;

		private readonly float[] samples;

		private float backOffUntil;

		private float strafe;

		private float angryUntil;

		private int angryAt;

		private bool fighting;

		private const int MWander = 0;

		private const int MApproach = 1;

		private const int MLinger = 2;

		private int mode;

		private float modeUntil;

		private float nextGreetAt;

		private float pauseUntil;

		private bool saidMore;

		private GrahamVRSandboxNpc chat;

		private float chatUntil;

		private float nextChat;

		private int chatLines;

		private bool chatFirst;

		private int lastLine;

		private Vector3 shoveVelocity;

		private float beingShoved;

		private float frozenUntil;

		private const byte NoHand = 255;

		private int lost;

		private float nextGush;

		private float tornAt;

		private TextMeshPro nameTag;

		private Transform card;

		private TextMeshPro cardName;

		private TextMeshPro cardState;

		private TextMeshPro cardPulse;

		private TextMeshPro cardBloodPct;

		private SpriteRenderer bloodFill;

		private SpriteRenderer awakeFill;

		private SpriteRenderer beat;

		private readonly SpriteRenderer[] figure;

		private static Sprite white;

		private static Sprite round;

		private int cardBpm;

		private int cardPct;

		private bool cardNamed;

		private bool xray;

		private const float CW = 0.46f;

		private const float CH = 0.74f;

		private static readonly Color Fine;

		private static readonly Color Sore;

		private static readonly Color Bad;

		private Transform armUL;

		private Transform armLL;

		private Transform handL;

		private Transform armUR;

		private Transform armLR;

		private Transform handR;

		private Transform spineBone;

		private Transform chestBone;

		private float guard;

		private float talk;

		private float flinch;

		private float punchAt;

		private float moveAt;

		private float moveFor;

		private float nextFidget;

		private float seed;

		private bool punchLeft;

		private Move move;

		private Vector3 flinchAxis;

		private Vector3 lookPoint;

		private float lookWeight;

		private Quaternion lookNow;

		public float Health { get; private set; }

		public float Awake01 { get; private set; }

		public bool Dead { get; private set; }

		public string DisplayName { get; private set; }

		private bool Thinks
		{
			get
			{
				// Rebuilt from native code (token 0x0600041C, RVA 0x3148DC0)
				bool flag;
				if (!PhotonNetwork.InRoom) {
					flag = true;
				} else {
					flag = this.photonView.IsMine;
				}
				return flag;
			}
		}

		private bool brave
		{
			get
			{
				// Rebuilt from native code (token 0x0600044B, RVA 0x3151F48)
				return (this.photonView.ViewID & 1) == 0;
			}
		}

		public bool Frozen
		{
			get
			{
				// Rebuilt from native code (token 0x0600044F, RVA 0x314A470)
				return Time.time < frozenUntil;
			}
		}

		public int Lost
		{
			get
			{
				// Rebuilt from native code (token 0x06000455, RVA 0x315222C)
				return lost;
			}
		}

		private int LegsLost
		{
			get
			{
				// Rebuilt from native code (token 0x06000456, RVA 0x3152234)
				return ((lost >> 3) & 1) + ((lost >> 2) & 1);
			}
		}

		private float Pace
		{
			get
			{
				// Rebuilt from native code (token 0x06000457, RVA 0x314B240)
				return (((lost >> 3) & 1) == ((lost << 29) >> 31) ? (lost == 0 ? 1f : 0.8f) : 0.3f);
			}
		}

		private bool CardShown
		{
			get
			{
				// Rebuilt from native code (token 0x06000467, RVA 0x31532A4)
				return Time.time - lastHurtTime < cardSeconds;
			}
		}

		private void Awake()
		{
			// Rebuilt from native code (token 0x0600041D, RVA 0x3148E44)
			Awake01 = 1f;
			Health = maxHealth;
			if (agent == null) {
				agent = GetComponent<NavMeshAgent>();
			}
			if (animator == null) {
				animator = GetComponentInChildren<Animator>();
			}
			if (body == null) {
				body = GetComponent<Collider>();
			}
			if (fur != null && fur.sharedMesh != null) {
				mouthShape = fur.sharedMesh.GetBlendShapeIndex("Mouth");
			}
			foreach (var t in GetComponentsInChildren<Transform>(true)) {
				for (int i = 0; i < 4; i++) {
					if (limbs[i] == null && Array.IndexOf(LimbBones[i], t.name) >= 0) {
						limbs[i] = t;
					}
				}
			}
			FindBones();
		}

		private void OnEnable()
		{
			// Rebuilt from native code (token 0x0600041E, RVA 0x31495F8)
			if (!GrahamVRSandboxCombat.Melee.Contains(this)) {
				GrahamVRSandboxCombat.Melee.Add(this);
			}
		}

		private void OnDisable()
		{
			// Rebuilt from native code (token 0x0600041F, RVA 0x314971C)
			GrahamVRSandboxCombat.Melee.Remove(this);
			if (card != null) {
				UnityEngine.Object.Destroy(card.gameObject);
			}
			if (nameTag == null) return;
			Destroy(nameTag.gameObject);
		}

		private void Start()
		{
			// Rebuilt from native code (token 0x06000420, RVA 0x3149874)
			home = transform.position;
			lastPos = transform.position;
			var h = (uint)photonView.ViewID * 0x9E3779B1u;
			h = (h ^ (h >> 15)) * 0x85EBCA77u;
			h = (h ^ (h >> 13)) * 0xC2B2AE3Du;
			var rng = new System.Random((int)((h ^ (h >> 16)) & 0x7FFFFFFF));
			my = voices == null || voices.Length == 0 ? null : voices[(photonView.ViewID & 0x7FFFFFFF) % voices.Length];
			var names = my != null && my.names != null && my.names.Length != 0 ? my.names : DefaultNames;
			DisplayName = names[rng.Next(names.Length)];
			if (voice != null) {
				voice.pitch = 0.96f + (float)rng.NextDouble() * 0.08f;
			}
			if (randomColour) {
				var hue = rng.NextDouble();
				var sat = rng.NextDouble();
				colour = hostile
					? Color.HSVToRGB((float)hue, (float)sat * 0.4f + 0.55f, (float)rng.NextDouble() * 0.28f + 0.3f, true)
					: Color.HSVToRGB((float)hue, (float)sat * 0.3f + 0.45f, 0.95f, true);
			}
			if (fur != null) {
				var block = new MaterialPropertyBlock();
				fur.GetPropertyBlock(block, 0);
				block.SetColor("_Color", colour);
				fur.SetPropertyBlock(block, 0);
			}
			Dress(shirt, rng.NextDouble() < shirtChance, rng);
			Dress(hatAndBelt, rng.NextDouble() < hatChance, rng);
			if (fur != null && eyes != null && eyes.Length != 0) {
				var materials = fur.sharedMaterials;
				if (materials.Length >= 2) {
					materials[1] = eyes[rng.Next(eyes.Length)];
					fur.sharedMaterials = materials;
				}
			}
			nextLine = Time.time + UnityEngine.Random.Range(2f, 6f);
		}

		private static void Dress(Renderer r, bool worn, System.Random rng)
		{
			// Rebuilt from native code (token 0x06000421, RVA 0x3149DC0)
			var color = Color.HSVToRGB((float)rng.NextDouble(), (float)rng.NextDouble() * 0.6f + 0.25f, (float)rng.NextDouble() * 0.5f + 0.45f, true);
			if (r == null) return;
			r.gameObject.SetActive(worn);
			if (!worn) return;
			var materialPropertyBlock = new MaterialPropertyBlock();
			r.GetPropertyBlock(materialPropertyBlock);
			materialPropertyBlock.SetColor("_Color", color);
			r.SetPropertyBlock(materialPropertyBlock);
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x06000422, RVA 0x3149F8C)
			bool num;
			float num2;
			float num3;
			float num4;
			if (!Dead) {
				var thinks = this.Thinks;
				if (!(Time.time < stunnedUntil)) {
					num = Time.time < frozenUntil;
				} else {
					num = true;
				}
				if (!(agent == null || (thinks & !num) == agent.enabled)) {
					agent.enabled = thinks & !num;
				}
				if (!(!(Time.deltaTime > 0))) {
					var position = this.transform.position;
					var local = Vector3.up.z * Vector3.up.z + (Vector3.up.x * Vector3.up.x + Vector3.up.y * Vector3.up.y);
					if (local < Mathf.Epsilon) {
						num2 = position.x - lastPos.x;
						num3 = position.z - lastPos.z;
						num4 = position.y - lastPos.y;
					} else {
						var local2 = (position.z - lastPos.z) * Vector3.up.z + ((position.x - lastPos.x) * Vector3.up.x + (position.y - lastPos.y) * Vector3.up.y);
						num2 = position.x - lastPos.x - Vector3.up.x * local2 / local;
						num3 = position.z - lastPos.z - Vector3.up.z * local2 / local;
						num4 = position.y - lastPos.y - Vector3.up.y * local2 / local;
					}
					var deltaTime = Time.deltaTime;
					var num5 = Mathf.Exp(Time.deltaTime * -8f);
					var local3 = (Mathf.Sqrt(num2 * num2 + num4 * num4 + num3 * num3) / deltaTime - animSpeed) * ((1f - num5) < 0 ? 0 : (1f - num5 > 1f ? 1f : 1f - num5));
					animSpeed = animSpeed + local3;
					lastPos = this.transform.position;
				}
				if (animator != null) {
					animator.SetFloat(GrahamVRSandboxNpc.SpeedId, animSpeed);
					animator.speed = (Time.time < frozenUntil ? 0 : 1f);
				}
				if (!(!thinks || !(beingShoved > 0))) {
					Slide();
				}
				if (!num) {
					var deltaTime2 = Time.deltaTime;
					Awake01 = (Awake01 + deltaTime2 * 0.07f > 1f ? 1f : Awake01 + deltaTime2 * 0.07f);
					if (!(!thinks || !(Time.time >= nextThink))) {
						nextThink = Time.time + 0.2f;
						agent.speed = walkSpeed;
						Think();
						if (!Dead) {
							agent.speed = agent.speed * (((lost >> 3) & 1) == ((lost << 29) >> 31) ? (lost == 0 ? 1f : 0.8f) : 0.3f);
						}
					}
				}
				Bleed(thinks);
				Mouth();
				NameTag();
				Card();
				Listen();
			}
		}

		private void Listen()
		{
			// Rebuilt from native code (token 0x06000423, RVA 0x314CB68)
			if (hostile || fighting || Time.time < nextListen) return;
			var viewer = GrahamVR.Company.GrahamVRLocalPlayer.Head;
			if (viewer == null) return;
			var at = head != null ? head.position : transform.position + Vector3.up * height;
			var toMe = at - viewer.position;
			if (toMe.sqrMagnitude < hearRange * hearRange && Vector3.Dot(viewer.forward, toMe.normalized) > 0.75f && GrahamVRSandboxCombat.LocalSpeaking) {
				if (heardSince < 0f) {
					heardSince = Time.time;
				}
				if (Time.time - heardSince < 0.35f) return;
				heardSince = -1f;
				nextListen = Time.time + 6f;
				Call("RPC_Heard");
				return;
			}
			heardSince = -1f;
		}

		[PunRPC]
		private void RPC_Heard()
		{
			// Rebuilt from native code (token 0x06000424, RVA 0x314CEE8)
			HeardNow();
		}

		private void RPC_HeardLocal(object[] a)
		{
			// Rebuilt from native code (token 0x06000425, RVA 0x314D010)
			HeardNow();
		}

		private void HeardNow()
		{
			// Rebuilt from native code (token 0x06000426, RVA 0x314CEEC)
			if (!this.Thinks) return;
			if (Dead) return;
			if (Time.time < nextReply) return;
			if (Time.time < scaredUntil) return;
			if (Time.time < stunnedUntil) return;
			if (!fighting) {
				if (voice == null || !voice.isPlaying) {
					nextReply = Time.time + 5f;
					Say((byte)0);
					if (mode == 2) {
						return;
					}
					StartLinger(UnityEngine.Random.Range(3f, 5f));
				}
			}
		}

		private void Think()
		{
			// Rebuilt from native code (token 0x06000427, RVA 0x314A65C)
			if (agent == null || !agent.enabled) return;
			if (!agent.isOnNavMesh) {
				if (NavMesh.SamplePosition(transform.position, out var hit, 6f, -1)) {
					agent.Warp(hit.position);
				}
				return;
			}
			var found = NearestPlayer(out var actor, out var target, Time.time < angryUntil ? angryAt : 0);
			var dist = found ? Vector3.ProjectOnPlane(target - transform.position, Vector3.up).magnitude : float.MaxValue;
			if (GrahamVRSandboxSafeZone.Inside(transform.position)) {
				agent.speed = runSpeed;
				var position = transform.position;
				var away = position - ZoneCentre(transform.position);
				away.y = 0f;
				if (away.sqrMagnitude < 0.01f) {
					away = Vector3.forward;
				}
				Go(transform.position + away.normalized * 14f);
				return;
			}
			if (Time.time < scaredUntil) {
				Fighting(false);
				agent.speed = runSpeed;
				var flee = transform.position - scaredOf;
				flee.y = 0f;
				Go(transform.position + (flee.sqrMagnitude > 0.01f ? flee.normalized : transform.forward) * 10f);
				return;
			}
			if (found && (3 & ~lost) != 0 && (hostile || Time.time < angryUntil)) {
				var range = hostile ? sightRange : sightRange * 1.3f;
				Fighting(dist < range);
				if (dist < range) {
					mode = MWander;
					nextGreetAt = Time.time + 30f;
					agent.speed = runSpeed;
					agent.stoppingDistance = attackRange * 0.7f;
					if (Time.time < backOffUntil) {
						agent.speed = walkSpeed * 1.6f;
						agent.stoppingDistance = 0.1f;
						agent.updateRotation = false;
						Go(transform.position + (transform.position - target + transform.right * strafe).normalized * 2f);
						Face(target);
					} else {
						agent.updateRotation = dist > attackRange * 1.3f;
						Go(target);
						if (!agent.updateRotation) {
							Face(target);
						}
					}
					if (dist < attackRange && Mathf.Abs(target.y - transform.position.y) < 2.6f && Time.time >= nextAttack && Time.time >= backOffUntil) {
						nextAttack = Time.time + attackEvery * UnityEngine.Random.Range(0.55f, 1.15f);
						if (UnityEngine.Random.value < 0.22f) {
							backOffUntil = Time.time + 1f;
							strafe = UnityEngine.Random.Range(-2f, 2f);
						}
						var from = head != null ? head.position : transform.position + Vector3.up;
						Call("RPC_Attack", actor, (target - from).normalized);
						if (UnityEngine.Random.value < 0.3f && Time.time >= nextLine - 4f) {
							Say(CAttack);
						}
					} else if (Time.time >= nextLine) {
						Say(CAttack);
					}
					return;
				}
			} else {
				Fighting(false);
			}
			agent.updateRotation = true;
			if (!hostile) {
				Friendly(found, target, dist);
				return;
			}
			agent.speed = walkSpeed;
			agent.stoppingDistance = 0.3f;
			Stroll();
			if (dist < 14f && Time.time >= nextLine && found) {
				Say(CIdle);
			}
		}

		private void Fighting(bool on)
		{
			// Rebuilt from native code (token 0x06000428, RVA 0x314DCF8)
			if (fighting == on) return;
			fighting = on;
			if (!(agent == null || on)) {
				agent.updateRotation = true;
			}
			Call("RPC_Fighting", new object[] { on });
		}

		[PunRPC]
		private void RPC_Fighting(bool on)
		{
			// Rebuilt from native code (token 0x06000429, RVA 0x314E864)
			fighting = on;
		}

		private void RPC_FightingLocal(object[] a)
		{
			// Rebuilt from native code (token 0x0600042A, RVA 0x314E86C)
			fighting = (bool)a[0];
		}

		private void Friendly(bool seen, Vector3 playerHead, float dist)
		{
			// Rebuilt from native code (token 0x0600042B, RVA 0x314E0EC)
			if (mode == 0) {
				if (Chatting()) return;
			}
			bool flag;
			float z;
			float x;
			float x_2;
			float y;
			float z_2;
			bool flag2;
			if (mode == 2) {
				if (!(!(dist < 6f) || !seen)) {
					Face(playerHead);
				}
				if (voice != null) {
					var isPlaying = voice.isPlaying;
					if (!!isPlaying) {
						flag2 = !isPlaying;
					} else {
						flag = !isPlaying;
						if (saidMore) {
							flag2 = flag;
						} else if (!(Time.time > (modeUntil + -3f))) {
							flag2 = flag;
						} else {
							saidMore = true;
							if (!(UnityEngine.Random.value < 0.85f)) {
								flag2 = flag;
							} else {
								Say((byte)1);
								var time = Time.time;
								modeUntil = (modeUntil > (time + 3.5f) ? modeUntil : time + 3.5f);
								flag2 = flag;
							}
						}
					}
				} else {
					flag = true;
					if (saidMore) {
						flag2 = flag;
					} else if (!(Time.time > (modeUntil + -3f))) {
						flag2 = flag;
					} else {
						saidMore = true;
						if (!(UnityEngine.Random.value < 0.85f)) {
							flag2 = flag;
						} else {
							Say((byte)1);
							var time2 = Time.time;
							modeUntil = (modeUntil > (time2 + 3.5f) ? modeUntil : time2 + 3.5f);
							flag2 = flag;
						}
					}
				}
				if ((!(Time.time > modeUntil)) | !flag2) return;
				mode = 0;
				var time3 = Time.time;
				var num = UnityEngine.Random.Range(35f, 70f);
				pauseUntil = 0f;
				nextGreetAt = time3 + num;
				var position = this.transform.position;
				if (seen) {
					z = playerHead.z;
					x = playerHead.x;
				} else {
					var position2 = this.transform.position;
					var forward = this.transform.forward;
					z = position2.z - forward.z;
					x = position2.x - forward.x;
				}
				var quaternion = Quaternion.Euler(0f, UnityEngine.Random.Range(-50f, 50f), 0f);
				if (!((position.z - z) * (position.z - z) + (position.x - x) * (position.x - x) > 0.01f)) {
					var forward2 = this.transform.forward;
					x_2 = forward2.x;
					y = forward2.y;
					z_2 = forward2.z;
				} else if (!(Mathf.Sqrt((position.z - z) * (position.z - z) + (position.x - x) * (position.x - x)) > 1e-05f)) {
					x_2 = Vector3.zero.x;
					y = Vector3.zero.y;
					z_2 = Vector3.zero.z;
				} else {
					var local = (position.x - x) / Mathf.Sqrt((position.z - z) * (position.z - z) + (position.x - x) * (position.x - x));
					var local2 = (position.z - z) / Mathf.Sqrt((position.z - z) * (position.z - z) + (position.x - x) * (position.x - x));
					x_2 = local;
					y = 0 / Mathf.Sqrt((position.z - z) * (position.z - z) + (position.x - x) * (position.x - x));
					z_2 = local2;
				}
				var vector3 = quaternion * new Vector3(x_2, y, z_2);
				agent.speed = walkSpeed;
				agent.stoppingDistance = 0.3f;
				var position3 = this.transform.position;
				var num2 = UnityEngine.Random.Range(9f, 18f);
				if (!Go(new Vector3(position3.x + vector3.x * num2, position3.y + vector3.y * num2, position3.z + vector3.z * num2))) {
					Stroll();
					return;
				}
				return;
			}
			if (mode != 1) {
				agent.speed = walkSpeed;
				agent.stoppingDistance = 0.3f;
				if (!(!(dist < 7f) || !seen || !(Time.time >= nextGreetAt))) {
					if (!(UnityEngine.Random.value < 0.6f)) {
						if (!(!(dist < 4.5f))) {
							Say((byte)0);
						}
						nextGreetAt = Time.time + UnityEngine.Random.Range(25f, 50f);
					} else {
						mode = 1;
						modeUntil = Time.time + 9f;
						return;
					}
				}
				var time4 = Time.time;
				if (!(dist < 11f) || !(time4 >= nextLine) || !seen) {
					Stroll();
					return;
				}
				Say((byte)1);
				Stroll();
				return;
			}
			if (dist > 12f || !seen || !(!(Time.time > modeUntil))) {
				mode = 0;
				nextGreetAt = Time.time + 20f;
				return;
			}
			agent.speed = walkSpeed;
			agent.stoppingDistance = followDistance;
			Go(playerHead);
			if (!(followDistance + 0.5f > dist)) return;
			Face(playerHead);
			Say((byte)0);
			StartLinger(UnityEngine.Random.Range(3.5f, 7f));
		}

		private bool Chatting()
		{
			// Rebuilt from native code (token 0x0600042C, RVA 0x314E8C8)
			if (chat == null) {
				if (Time.time < nextChat) return false;
				nextChat = Time.time + 2f;
				for (int i = 0; i < GrahamVRSandboxCombat.Melee.Count; i++) {
					var other = GrahamVRSandboxCombat.Melee[i] as GrahamVRSandboxNpc;
					if (other == null || other == this || other.hostile || other.Dead || other.fighting) continue;
					if (other.chat != null || other.mode != MWander || Time.time < other.nextChat - 2f || !other.Thinks) continue;
					if ((other.transform.position - transform.position).sqrMagnitude > 81f || UnityEngine.Random.value > 0.6f) continue;
					chat = other;
					other.chat = this;
					other.chatLines = 0;
					chatFirst = true;
					other.chatFirst = false;
					chatLines = 0;
					chatUntil = other.chatUntil = Time.time + 28f;
					return true;
				}
				return false;
			}
			if (chat.Dead || chat.fighting || chat.chat != this || Time.time > chatUntil
				|| (chat.transform.position - transform.position).sqrMagnitude > 25f || Time.time < chat.scaredUntil) {
				chat = null;
				nextChat = Time.time + UnityEngine.Random.Range(20f, 45f);
				nextLine = Time.time + UnityEngine.Random.Range(4f, 9f);
				return false;
			}
			if (Vector3.ProjectOnPlane(chat.transform.position - transform.position, Vector3.up).magnitude > 1.9f) {
				agent.speed = walkSpeed;
				agent.stoppingDistance = 1.6f;
				Go(chat.transform.position);
				return true;
			}
			if (agent.hasPath) {
				agent.ResetPath();
			}
			Face(chat.transform.position);
			var talking = (voice != null && voice.isPlaying) || (chat.voice != null && chat.voice.isPlaying);
			if ((chat.chatLines + chatLines) % 2 == (chatFirst ? 0 : 1) && !talking && Time.time > nextReply && Time.time > chat.nextReply) {
				Say(chatLines != 0 ? CIdle : CGreet);
				chatLines++;
				nextReply = Time.time + 1.4f;
				if (chatLines >= 3) {
					chatUntil = Mathf.Min(chatUntil, Time.time + 5f);
				}
			}
			return true;
		}

		private void StartLinger(float seconds)
		{
			// Rebuilt from native code (token 0x0600042D, RVA 0x314D304)
			mode = 2;
			saidMore = false;
			modeUntil = Time.time + seconds;
			if (agent == null) return;
			if (!agent.enabled) return;
			if (!agent.isOnNavMesh) return;
			agent.ResetPath();
		}

		private void Stroll()
		{
			// Rebuilt from native code (token 0x0600042E, RVA 0x314E6EC)
			if (agent.pathPending) return;
			if (agent.hasPath) {
				if (agent.remainingDistance > 0.6f) return;
			}
			var time = Time.time;
			if (!(pauseUntil <= 0)) {
				if (time < pauseUntil) return;
				pauseUntil = 0f;
				var local = 0;
				while (true) {
					var insideUnitCircle = UnityEngine.Random.insideUnitCircle;
					var local2 = home.y + 0;
					var local3 = home.x + insideUnitCircle.x * wanderRadius;
					var local4 = insideUnitCircle.y * wanderRadius + home.z;
					if (GrahamVRSandboxSafeZone.Inside(new Vector3(local3, local2, local4))) {
						if ((ulong)local > (ulong)(4)) return;
						local++;
						continue;
					}
					if (Go(new Vector3(local3, local2, local4))) return;
					if ((ulong)local > (ulong)(4)) return;
					local++;
				}
			}
			pauseUntil = time + UnityEngine.Random.Range(1.5f, 6f);
		}

		private bool Go(Vector3 point)
		{
			// Rebuilt from native code (token 0x0600042F, RVA 0x314DC04)
			bool flag;
			if (!NavMesh.SamplePosition(point, out var navMeshHit, 4f, -1)) {
				flag = false;
			} else if (!GrahamVRSandboxSafeZone.Inside(new Vector3(navMeshHit.position.x, navMeshHit.position.y, navMeshHit.position.z))) {
				flag = agent.SetDestination(new Vector3(navMeshHit.position.x, navMeshHit.position.y, navMeshHit.position.z));
			} else {
				flag = false;
			}
			return flag;
		}

		private void Face(Vector3 point)
		{
			// Rebuilt from native code (token 0x06000430, RVA 0x314DE44)
			float num;
			float num2;
			float num3;
			var position = this.transform.position;
			var local = Vector3.up.z * Vector3.up.z + (Vector3.up.x * Vector3.up.x + Vector3.up.y * Vector3.up.y);
			if (local < Mathf.Epsilon) {
				num = point.y - position.y;
				num2 = point.z - position.z;
				num3 = point.x - position.x;
			} else {
				var local2 = (point.z - position.z) * Vector3.up.z + ((point.x - position.x) * Vector3.up.x + (point.y - position.y) * Vector3.up.y);
				num = point.y - position.y - Vector3.up.y * local2 / local;
				num2 = point.z - position.z - Vector3.up.z * local2 / local;
				num3 = point.x - position.x - Vector3.up.x * local2 / local;
			}
			float z;
			float w;
			float x;
			float y;
			if (!(num3 * num3 + num * num + num2 * num2 < 0.01f)) {
				var transform = this.transform;
				var rotation = this.transform.rotation;
				var quaternion = Quaternion.LookRotation(new Vector3(num3, num, num2));
				if (System.Math.Min(Mathf.Abs(rotation.w * quaternion.w + (rotation.z * quaternion.z + (rotation.x * quaternion.x + rotation.y * quaternion.y))), 1f) > 0.999999f) {
					z = quaternion.z;
					w = quaternion.w;
					x = quaternion.x;
					y = quaternion.y;
				} else {
					var num4 = Mathf.Acos(System.Math.Min(Mathf.Abs(rotation.w * quaternion.w + (rotation.z * quaternion.z + (rotation.x * quaternion.x + rotation.y * quaternion.y))), 1f));
					if ((num4 + num4) * 57.29578f == 0) {
						z = quaternion.z;
						w = quaternion.w;
						x = quaternion.x;
						y = quaternion.y;
					} else {
						var quaternion2 = Quaternion.SlerpUnclamped(rotation, quaternion, (80f / ((num4 + num4) * 57.29578f) > 1f ? 1f : 80f / ((num4 + num4) * 57.29578f)));
						z = quaternion2.z;
						w = quaternion2.w;
						x = quaternion2.x;
						y = quaternion2.y;
					}
				}
				transform.rotation = new Quaternion(x, y, z, w);
			}
		}

		private static Vector3 ZoneCentre(Vector3 from)
		{
			// Rebuilt from native code (token 0x06000431, RVA 0x314DA48)
			GrahamVRSandboxSafeZone grahamVRSandboxSafeZone;
			GrahamVRSandboxSafeZone grahamVRSandboxSafeZone2;
			var objectsByType = UnityEngine.Object.FindObjectsByType<GrahamVRSandboxSafeZone>(FindObjectsSortMode.None);
			if (objectsByType.Length < 1) {
				grahamVRSandboxSafeZone = null;
			} else {
				var num4 = float.MaxValue;
				GrahamVRSandboxSafeZone grahamVRSandboxSafeZone3 = null;
				var local = 0;
				while (true) {
					var position = objectsByType[local].transform.position;
					var local2 = (position.z - from.z) * (position.z - from.z) + ((position.x - from.x) * (position.x - from.x) + (position.y - from.y) * (position.y - from.y));
					grahamVRSandboxSafeZone2 = (local2 < num4 ? objectsByType[local] : grahamVRSandboxSafeZone3);
					if (local + 1 < objectsByType.Length) {
						num4 = (local2 < num4 ? local2 : num4);
						grahamVRSandboxSafeZone3 = grahamVRSandboxSafeZone2;
						local++;
						continue;
					}
					break;
				}
				grahamVRSandboxSafeZone = grahamVRSandboxSafeZone2;
			}
			float num;
			float num2;
			float num3;
			if (grahamVRSandboxSafeZone == null) {
				num = from.x + Vector3.forward.x;
				num2 = from.y + Vector3.forward.y;
				num3 = from.z + Vector3.forward.z;
			} else {
				var position2 = grahamVRSandboxSafeZone.transform.position;
				num = position2.x;
				num2 = position2.y;
				num3 = position2.z;
			}
			return new Vector3(num, num2, num3);
		}

		private bool NearestPlayer(out int actor, out Vector3 headPos, int only)
		{
			// Rebuilt from native code (token 0x06000432, RVA 0x314D3DC)
			actor = -1;
			headPos = Vector3.zero;
			var manager = GrahamVR.Networking.GrahamVRNetworkManager.Manager;
			float num;
			if (manager != null) {
				if (PhotonNetwork.InRoom) {
					var num2 = float.MaxValue;
					foreach (var current in manager.Players) {
						if (current == null) {
							continue;
						}
						if (current.Head == null) {
							continue;
						}
						if (current.photonView == null) {
							continue;
						}
						if (GrahamVRSandboxSafeZone.Inside(current.Head.position)) {
							continue;
						}
						if (GrahamVRSandboxCombat.Instance != null) {
							if (GrahamVRSandboxCombat.Instance.IsDead(current.photonView.OwnerActorNr)) {
								continue;
							}
						}
						if (only < 1 || !(current.photonView.OwnerActorNr != only)) {
							var position = current.Head.position;
							var position2 = this.transform.position;
							var local = (position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y));
							if (!(local < num2)) {
								continue;
							}
							actor = current.photonView.OwnerActorNr;
							var position3 = current.Head.position;
							headPos = position3;
							num2 = local;
						}
					}
					num = num2;
					return num < float.MaxValue;
				}
			}
			var head2 = GrahamVR.Company.GrahamVRLocalPlayer.Head;
			if (head2 == null) {
				num = float.MaxValue;
				return num < float.MaxValue;
			}
			if (GrahamVRSandboxSafeZone.Inside(head2.position)) {
				num = float.MaxValue;
				return num < float.MaxValue;
			}
			actor = -1;
			var position4 = head2.position;
			headPos = position4;
			num = 0;
			return num < float.MaxValue;
		}

		private Line[] Lines(byte category)
		{
			// Rebuilt from native code (token 0x06000433, RVA 0x314F0CC)
			if (my == null) {
				return null;
			}
			Line[] hurt;
			if ((category & 0xFF) > 1) {
				if ((category & 0xFF) == 2) {
					hurt = my.hurt;
				} else if ((category & 0xFF) != 3) {
					hurt = my.annoyed;
				} else {
					hurt = my.attack;
					return hurt;
				}
				return hurt;
			}
			if ((category & 0xFF) == 0) {
				hurt = my.greet;
				return hurt;
			}
			if ((category & 0xFF) != 1) {
				hurt = my.annoyed;
				return hurt;
			}
			hurt = my.idle;
			return hurt;
		}

		private void Say(byte category)
		{
			// Rebuilt from native code (token 0x06000434, RVA 0x314D014)
			var lines = Lines(category);
			nextLine = Time.time + UnityEngine.Random.Range(fighting ? 3.5f : 6f, fighting ? 7f : 13f);
			if (category == CAttack && (lines == null || lines.Length == 0)) {
				category = UnityEngine.Random.value < 0.5f ? CAnnoyed : CHurt;
				lines = Lines(category);
			}
			if (lines == null || lines.Length == 0) return;
			var start = UnityEngine.Random.Range(0, lines.Length);
			if (start == lastLine) {
				start = (start + 1) % lines.Length;
			}
			lastLine = start;
			for (int i = 0; i < lines.Length; i++) {
				var index = (start + i) % lines.Length;
				if (lines[index] != null && lines[index].clip != null) {
					Call("RPC_Say", category, (byte)index);
					return;
				}
			}
		}

		private void Call(string rpc, params object[] args)
		{
			// Rebuilt from native code (token 0x06000435, RVA 0x314CE10)
			if (!PhotonNetwork.InRoom) {
				SendMessage(rpc + "Local", args, SendMessageOptions.DontRequireReceiver);
				return;
			}
			this.photonView.RPC(rpc, RpcTarget.All, args);
		}

		[PunRPC]
		private void RPC_Say(byte category, byte index)
		{
			// Rebuilt from native code (token 0x06000436, RVA 0x314F130)
			SayNow(category, index);
		}

		private void RPC_SayLocal(object[] a)
		{
			// Rebuilt from native code (token 0x06000437, RVA 0x314F3C0)
			SayNow((byte)a[0], (byte)a[1]);
		}

		private void SayNow(byte category, byte index)
		{
			// Rebuilt from native code (token 0x06000438, RVA 0x314F134)
			var lines = Lines(category);
			if (lines == null || index >= lines.Length || Dead || voice == null) return;
			var line = lines[index];
			if (line == null || line.clip == null) return;
			var viewer = GrahamVR.Company.GrahamVRLocalPlayer.Head;
			if (viewer != null && (viewer.position - transform.position).sqrMagnitude > 484f) return;
			voice.Stop();
			voice.clip = line.clip;
			voice.Play();
			if (category == CGreet) {
				Play(Move.Wave, 1.7f);
			} else if (category == CIdle) {
				if (index % 3 == 0) {
					Play(Move.Shrug, 1.8f);
				}
			} else if (category == CAnnoyed) {
				Play(Move.Point, 1.3f);
			}
		}

		private void Mouth()
		{
			// Rebuilt from native code (token 0x06000439, RVA 0x314B604)
			if (fur == null || mouthShape < 0) return;
			var target = 0f;
			if (voice != null && voice.isPlaying) {
				voice.GetOutputData(samples, 0);
				var sum = 0f;
				for (int i = 0; i < samples.Length; i++) {
					sum += samples[i] * samples[i];
				}
				target = Mathf.Clamp01(Mathf.Sqrt(sum / samples.Length) * 9f) * 100f;
			}
			mouth = Mathf.Lerp(mouth, target, 1f - Mathf.Exp(Time.deltaTime * -22f));
			if (mouth > 0.5f || target > 0f) {
				fur.SetBlendShapeWeight(mouthShape, mouth);
			}
		}

		[PunRPC]
		private void RPC_Attack(int actor, Vector3 dir)
		{
			// Rebuilt from native code (token 0x0600043A, RVA 0x314F498)
			AttackNow(actor, dir);
		}

		private void RPC_AttackLocal(object[] a)
		{
			// Rebuilt from native code (token 0x0600043B, RVA 0x314F528)
			AttackNow(((int)a[0]), default(Vector3));
		}

		private void AttackNow(int actor, Vector3 dir)
		{
			// Rebuilt from native code (token 0x0600043C, RVA 0x314F49C)
			punchAt = Time.time;
			var local = !punchLeft;
			var flag = punchLeft;
			punchLeft = local;
			if ((3 & ~lost) == 0) return;
			if (((!local ? 2 : 1) & lost) != 0) {
				punchLeft = flag;
			}
			if (!this.Thinks) return;
			StartCoroutine(LandPunch(actor));
		}

		private IEnumerator LandPunch(int actor)
		{
			// Rebuilt from native code (token 0x0600043D, RVA 0x3157150)
			yield return new WaitForSeconds(0.2f);
			if (Dead || Frozen || Time.time < stunnedUntil) yield break;
			if (GrahamVRSandboxCombat.Instance == null) yield break;
			var manager = GrahamVR.Networking.GrahamVRNetworkManager.Manager;
			var player = manager == null ? null : manager.GetPlayerByActorId(actor);
			if (player == null || player.Head == null) yield break;
			var from = head != null ? head.position : transform.position + Vector3.up * 1.3f;
			var to = player.Head.position;
			if (Vector3.ProjectOnPlane(to - from, Vector3.up).magnitude > attackRange + 0.35f) yield break;
			var dir = Vector3.ProjectOnPlane(to - from, Vector3.up).normalized;
			var point = player.Head.position - dir * 0.12f + Vector3.down * (UnityEngine.Random.value < 0.35f ? 0.05f : 0.45f);
			GrahamVRSandboxCombat.Instance.HitPlayer(actor, attackDamage * UnityEngine.Random.Range(0.8f, 1.2f), point, dir, photonView.ViewID);
		}

		public void TakeDamage(float amount, Vector3 point)
		{
			// Rebuilt from native code (token 0x0600043E, RVA 0x314F6A0)
			float x;
			float y;
			float z;
			float x_2;
			float y_2;
			float z_2;
			var head2 = GrahamVR.Company.GrahamVRLocalPlayer.Head;
			if (head2 == null) {
				x_2 = Vector3.forward.x;
				y_2 = Vector3.forward.y;
				z_2 = Vector3.forward.z;
			} else {
				var position = head2.position;
				var local = (point.z - position.z) * (point.z - position.z) + ((point.x - position.x) * (point.x - position.x) + (point.y - position.y) * (point.y - position.y));
				if (!(Mathf.Sqrt(local) > 1e-05f)) {
					x = Vector3.zero.x;
					y = Vector3.zero.y;
					z = Vector3.zero.z;
				} else {
					x = (point.x - position.x) / Mathf.Sqrt(local);
					y = (point.y - position.y) / Mathf.Sqrt(local);
					z = (point.z - position.z) / Mathf.Sqrt(local);
				}
				x_2 = x;
				y_2 = y;
				z_2 = z;
			}
			float num;
			float num2;
			float num3;
			float x_3;
			float y_3;
			float z_3;
			float num4;
			float x_4;
			float y_4;
			float z_4;
			float num5;
			float num6;
			float num7;
			int num8;
			if (!GrahamVR.Company.GrahamVRExplosionForce.Applying) {
				num4 = bulletScale * amount;
				x_4 = point.x;
				y_4 = point.y;
				z_4 = point.z;
				num5 = x_2;
				num6 = y_2;
				num7 = z_2;
				num8 = 1;
			} else {
				var position2 = this.transform.position;
				var local2 = (position2.z + Vector3.up.z * (height * 0.55f) - point.z) * (position2.z + Vector3.up.z * (height * 0.55f) - point.z) + ((position2.x + Vector3.up.x * (height * 0.55f) - point.x) * (position2.x + Vector3.up.x * (height * 0.55f) - point.x) + (position2.y + Vector3.up.y * (height * 0.55f) - point.y) * (position2.y + Vector3.up.y * (height * 0.55f) - point.y));
				if (!(local2 > 0.040000003f)) {
					num = position2.x + Vector3.up.x * (height * 0.55f) - point.x;
					num2 = position2.y + Vector3.up.y * (height * 0.55f) - point.y;
					num3 = position2.z + Vector3.up.z * (height * 0.55f) - point.z;
				} else {
					num = (position2.x + Vector3.up.x * (height * 0.55f) - point.x) / Mathf.Sqrt(local2) * 0.2f;
					num2 = (position2.y + Vector3.up.y * (height * 0.55f) - point.y) / Mathf.Sqrt(local2) * 0.2f;
					num3 = (position2.z + Vector3.up.z * (height * 0.55f) - point.z) / Mathf.Sqrt(local2) * 0.2f;
				}
				if (!(local2 > 0.001f)) {
					x_3 = Vector3.up.x;
					y_3 = Vector3.up.y;
					z_3 = Vector3.up.z;
				} else if (!(Mathf.Sqrt(local2) > 1e-05f)) {
					x_3 = Vector3.zero.x;
					y_3 = Vector3.zero.y;
					z_3 = Vector3.zero.z;
				} else {
					x_3 = (position2.x + Vector3.up.x * (height * 0.55f) - point.x) / Mathf.Sqrt(local2);
					y_3 = (position2.y + Vector3.up.y * (height * 0.55f) - point.y) / Mathf.Sqrt(local2);
					z_3 = (position2.z + Vector3.up.z * (height * 0.55f) - point.z) / Mathf.Sqrt(local2);
				}
				num4 = amount * 2.2f;
				x_4 = position2.x + Vector3.up.x * (height * 0.55f) - num;
				y_4 = position2.y + Vector3.up.y * (height * 0.55f) - num2;
				z_4 = position2.z + Vector3.up.z * (height * 0.55f) - num3;
				num5 = x_3;
				num6 = y_3;
				num7 = z_3;
				num8 = 2;
			}
			SendHurt(num4, new Vector3(x_4, y_4, z_4), new Vector3(num5, num6, num7), (byte)num8, -1, new Vector3(0f, 0f, 0f));
		}

		private void OnCollisionEnter(Collision c)
		{
			// Rebuilt from native code (token 0x0600043F, RVA 0x314FF24)
			if (Dead) return;
			if (GrahamVRSandboxCombat.Instance == null) return;
			GrahamVRSandboxCombat.Instance.ObjectHit(c, 0, this, 0);
		}

		public bool Touches(Vector3 hand, out Vector3 point)
		{
			// Rebuilt from native code (token 0x06000440, RVA 0x3150074)
			point = hand;
			float num;
			float num2;
			float num3;
			bool flag;
			if (!Dead) {
				if (head == null) {
					var position = this.transform.position;
					num = position.x + Vector3.up.x * 1.4f;
					num2 = position.y + Vector3.up.y * 1.4f;
					num3 = position.z + Vector3.up.z * 1.4f;
				} else {
					var position2 = head.position;
					num = position2.x;
					num2 = position2.y;
					num3 = position2.z;
				}
				var position3 = this.transform.position;
				var local = (num - (position3.x + Vector3.up.x * 0.25f)) * (num - (position3.x + Vector3.up.x * 0.25f)) + (num2 - (position3.y + Vector3.up.y * 0.25f)) * (num2 - (position3.y + Vector3.up.y * 0.25f)) + (num3 - (position3.z + Vector3.up.z * 0.25f)) * (num3 - (position3.z + Vector3.up.z * 0.25f));
				var local2 = ((hand.z - (position3.z + Vector3.up.z * 0.25f)) * (num3 - (position3.z + Vector3.up.z * 0.25f)) + ((hand.x - (position3.x + Vector3.up.x * 0.25f)) * (num - (position3.x + Vector3.up.x * 0.25f)) + (hand.y - (position3.y + Vector3.up.y * 0.25f)) * (num2 - (position3.y + Vector3.up.y * 0.25f)))) / (local < 1e-04f ? 1e-04f : local);
				var local3 = position3.x + Vector3.up.x * 0.25f + (num - (position3.x + Vector3.up.x * 0.25f)) * (local2 < 0 ? 0 : (local2 > 1f ? 1f : local2));
				var local4 = position3.y + Vector3.up.y * 0.25f + (num2 - (position3.y + Vector3.up.y * 0.25f)) * (local2 < 0 ? 0 : (local2 > 1f ? 1f : local2));
				var local5 = position3.z + Vector3.up.z * 0.25f + (num3 - (position3.z + Vector3.up.z * 0.25f)) * (local2 < 0 ? 0 : (local2 > 1f ? 1f : local2));
				point = new Vector3(local3 + (hand.x - local3) * 0.6f, local4 + (hand.y - local4) * 0.6f, local5 + (hand.z - local5) * 0.6f);
				flag = (hand.z - local5) * (hand.z - local5) + ((hand.x - local3) * (hand.x - local3) + (hand.y - local4) * (hand.y - local4)) < 0.09f;
			} else {
				flag = false;
			}
			return flag;
		}

		public void Punched(float damage, Vector3 point, Vector3 dir)
		{
			// Rebuilt from native code (token 0x06000441, RVA 0x315031C)
			SendHurt(damage, point, dir, (byte)0, 0, Vector3.zero);
		}

		public void Struck(float damage, Vector3 point, Vector3 dir, PhotonView with)
		{
			// Rebuilt from native code (token 0x06000442, RVA 0x3147D78)
			float x;
			float y;
			float z;
			var num = GrahamVRSandboxCombat.IdOf(with);
			if (with == null) {
				x = Vector3.zero.x;
				y = Vector3.zero.y;
				z = Vector3.zero.z;
			} else {
				var vector3 = with.transform.InverseTransformPoint(point);
				x = vector3.x;
				y = vector3.y;
				z = vector3.z;
			}
			SendHurt(damage, point, dir, (byte)0, num, new Vector3(x, y, z));
		}

		public Transform Fist(Vector3 point)
		{
			// Rebuilt from native code (token 0x06000443, RVA 0x31503E4)
			Transform transform;
			if (handL == null) {
			} else if (handR != null) {
				var position = handL.position;
				var position2 = handR.position;
				transform = ((position.z - point.z) * (position.z - point.z) + ((position.x - point.x) * (position.x - point.x) + (position.y - point.y) * (position.y - point.y)) < (position2.z - point.z) * (position2.z - point.z) + ((position2.x - point.x) * (position2.x - point.x) + (position2.y - point.y) * (position2.y - point.y)) ? handL : handR);
				return transform;
			}
			transform = ((handL != null) ? handL : handR);
			return transform;
		}

		public Transform Limb(int part)
		{
			// Rebuilt from native code (token 0x06000444, RVA 0x3150544)
			if (part < 0 || part > 4 || Dead) return null;
			if (part == 4) return head;
			return ((lost >> part) & 1) == 0 ? limbs[part] : null;
		}

		public void Rip(int part, Vector3 dir, int hand)
		{
			// Rebuilt from native code (token 0x06000445, RVA 0x31505B4)
			if (Dead) return;
			if (GrahamVRSandboxSafeZone.Inside(this.transform.position)) return;
			var array = new object[4];
			array[0] = (object)(byte)part;
			array[1] = (object)dir;
			int num;
			if (PhotonNetwork.LocalPlayer == null) {
				num = -1;
			} else {
				num = PhotonNetwork.LocalPlayer.ActorNumber;
			}
			array[2] = (object)num;
			array[3] = (object)(byte)hand;
			Call("RPC_Rip", array);
		}

		private void SendHurt(float damage, Vector3 point, Vector3 dir, byte kind, int with = -1, Vector3 withAt = default(Vector3))
		{
			// Rebuilt from native code (token 0x06000446, RVA 0x314FAFC)
			if (Dead) return;
			if (GrahamVRSandboxSafeZone.Inside(this.transform.position)) return;
			int num;
			if (PhotonNetwork.LocalPlayer == null) {
				num = -1;
			} else {
				num = PhotonNetwork.LocalPlayer.ActorNumber;
			}
			Call("RPC_Hurt", new object[] { damage, this.transform.InverseTransformPoint(point), dir, kind, num, with, withAt });
		}

		private int PartAt(Vector3 local)
		{
			// Rebuilt from native code (token 0x06000447, RVA 0x3150884)
			int num;
			if (!((local.y / (height < 0.1f ? 0.1f : height)) > 0.8f)) {
				if (!(local.y / (height < 0.1f ? 0.1f : height) < 0.42f)) {
					if (!(Mathf.Abs(local.x) > 0.2f)) {
						return 1;
					}
					num = (local.x < 0 ? 2 : 3);
					return num;
				}
				num = (local.x < 0 ? 4 : 5);
				return num;
			}
			return 0;
		}

		[PunRPC]
		private void RPC_Hurt(float damage, Vector3 local, Vector3 dir, byte kind, int by, int with, Vector3 withAt)
		{
			// Rebuilt from native code (token 0x06000448, RVA 0x3150904)
			HurtNow(damage, local, dir, kind, by, with, withAt);
		}

		private void RPC_HurtLocal(object[] a)
		{
			// Rebuilt from native code (token 0x06000449, RVA 0x31514C8)
			HurtNow(((float)a[0]), ((Vector3)a[1]), ((Vector3)a[2]), ((byte)a[3]), ((int)a[4]), ((int)a[5]), ((Vector3)a[6]));
		}

		private void HurtNow(float damage, Vector3 local, Vector3 dir, byte kind, int by, int with, Vector3 withAt)
		{
			// Rebuilt from native code (token 0x0600044A, RVA 0x3150918)
			if (Dead || float.IsNaN(damage) || local.sqrMagnitude > 25f) return;
			var amount = Mathf.Clamp(damage, 0f, maxHealth);
			var at = transform.TransformPoint(local);
			lastHurtTime = Time.time;
			var h = local.y / Mathf.Max(height, 0.1f);
			int part;
			float scale;
			if (h > 0.8f) {
				scale = 1.6f;
				part = PHead;
			} else if (h < 0.42f) {
				scale = 0.75f;
				part = local.x < 0f ? PLegL : PLegR;
			} else if (Mathf.Abs(local.x) > 0.2f) {
				scale = 0.8f;
				part = local.x < 0f ? PArmL : PArmR;
			} else {
				scale = 1f;
				part = PTorso;
			}
			var hit = amount * scale;
			if (PhotonNetwork.LocalPlayer == null || PhotonNetwork.LocalPlayer.ActorNumber == by) {
				GrahamVRSandboxCombat.ShowDamage(at, hit, h > 0.8f);
			}
			partDamage[part] += part >= PArmL && kind == 0 ? hit * 0.5f : hit;
			Awake01 = Mathf.Max(0f, Awake01 - hit / (h > 0.8f ? 45f : 220f));
			if (kind == 1) {
				GrahamVRSandboxCombat.BloodOn(skins, marks, at, dir, true, 12, true);
			} else {
				GrahamVRSandboxCombat.Beaten(skins, 0, transform, at, dir, amount);
				if (kind == 0) {
					GrahamVRSandboxCombat.DoneWith(by, with, withAt, at, dir, amount);
				}
			}
			Flinch(dir, hit);
			if (!Thinks) return;
			Health = Mathf.Max(0f, Health - hit);
			if (Health <= 0f) {
				int torn;
				if (kind == 2) {
					torn = (hit > 60f ? 64 : 0) | (hit > 85f ? 16 : 0) | (1 << UnityEngine.Random.Range(0, 4));
				} else if (h > 0.8f && (hit >= 28f || kind == 1)) {
					torn = UnityEngine.Random.value < 0.5f ? 32 : 16;
				} else {
					torn = 0;
				}
				Kill(dir * (kind == 2 ? 3.2f : kind == 1 ? 0.9f : 1.5f), torn);
				return;
			}
			var tear = -1;
			if (part >= PArmL && partDamage[part] >= (kind == 1 ? 0.26f : 0.42f) * maxHealth) {
				tear = part - 2;
			} else if (kind == 2 && hit > 35f) {
				tear = UnityEngine.Random.Range(0, 4);
			}
			if (tear >= 0 && ((lost >> tear) & 1) == 0) {
				LoseLimb(tear, dir, by, NoHand);
				if (Dead) return;
			}
			Shoved(dir, kind == 2 ? 8f : kind == 1 ? 0.6f : Mathf.Lerp(1.5f, 6f, hit / 40f));
			if (Awake01 <= 0f && Time.time >= stunnedUntil) {
				Call("RPC_Stun");
				return;
			}
			if (hostile) {
				angryAt = by;
				angryUntil = Time.time + grudge;
				if (UnityEngine.Random.value < 0.5f) {
					Say(CHurt);
				}
				return;
			}
			chat = null;
			hits++;
			if (hit < 8f && hits <= 1) {
				Say(CAnnoyed);
				return;
			}
			if (Health < maxHealth * giveUpBelow && !brave) {
				var manager = GrahamVR.Networking.GrahamVRNetworkManager.Manager;
				var player = manager == null ? null : manager.GetPlayerByActorId(by);
				scaredOf = player == null || player.Head == null ? at - dir : player.Head.position;
				angryUntil = 0f;
				scaredUntil = Time.time + 6f;
				Say(CHurt);
				return;
			}
			if (by >= 1) {
				angryAt = by;
				angryUntil = Time.time + grudge;
			}
			nextAttack = Mathf.Max(nextAttack, Time.time + 0.35f);
			if (UnityEngine.Random.value < 0.6f) {
				Say(UnityEngine.Random.value < 0.5f ? CHurt : CAnnoyed);
			}
			for (int i = 0; i < GrahamVRSandboxCombat.Melee.Count; i++) {
				var other = GrahamVRSandboxCombat.Melee[i] as GrahamVRSandboxNpc;
				if (other == null || other == this || other.hostile || other.Dead || by < 1 || !other.brave || Time.time < other.angryUntil) continue;
				if ((other.transform.position - transform.position).sqrMagnitude >= 49f) continue;
				other.angryAt = by;
				other.chat = null;
				other.angryUntil = Time.time + 12f;
			}
		}

		private void Shoved(Vector3 dir, float speed)
		{
			// Rebuilt from native code (token 0x0600044C, RVA 0x3151CD8)
			float num;
			float num2;
			float x;
			float y;
			float z;
			var local = Vector3.up.z * Vector3.up.z + (Vector3.up.x * Vector3.up.x + Vector3.up.y * Vector3.up.y);
			if (local < Mathf.Epsilon) {
				num = Vector3.up.x * Vector3.up.x + Vector3.up.y * Vector3.up.y;
				x = dir.x;
				y = dir.y;
				z = dir.z;
			} else {
				num = Vector3.up.x * (dir.z * Vector3.up.z + (dir.x * Vector3.up.x + dir.y * Vector3.up.y));
				num2 = Vector3.up.y * (dir.z * Vector3.up.z + (dir.x * Vector3.up.x + dir.y * Vector3.up.y));
				x = dir.x - Vector3.up.x * (dir.z * Vector3.up.z + (dir.x * Vector3.up.x + dir.y * Vector3.up.y)) / local;
				y = dir.y - Vector3.up.y * (dir.z * Vector3.up.z + (dir.x * Vector3.up.x + dir.y * Vector3.up.y)) / local;
				z = dir.z - Vector3.up.z * (dir.z * Vector3.up.z + (dir.x * Vector3.up.x + dir.y * Vector3.up.y)) / local;
			}
			if (x * x + y * y + z * z < 0.01f) return;
			float x_2;
			float y_2;
			float z_2;
			if (!(Mathf.Sqrt(x * x + y * y + z * z) > 1e-05f)) {
				x_2 = Vector3.zero.x;
				y_2 = Vector3.zero.y;
				z_2 = Vector3.zero.z;
			} else {
				x_2 = x / Mathf.Sqrt(x * x + y * y + z * z);
				y_2 = y / Mathf.Sqrt(x * x + y * y + z * z);
				z_2 = z / Mathf.Sqrt(x * x + y * y + z * z);
			}
			var local2 = (shoveVelocity.z + z_2 * speed) * (shoveVelocity.z + z_2 * speed) + ((shoveVelocity.x + x_2 * speed) * (shoveVelocity.x + x_2 * speed) + (shoveVelocity.y + y_2 * speed) * (shoveVelocity.y + y_2 * speed));
			float num3;
			float num4;
			float num5;
			if (!(local2 > 81f)) {
				num3 = shoveVelocity.z + z_2 * speed;
				num4 = shoveVelocity.x + x_2 * speed;
				num5 = shoveVelocity.y + y_2 * speed;
			} else {
				num3 = (shoveVelocity.z + z_2 * speed) / Mathf.Sqrt(local2) * 9f;
				num4 = (shoveVelocity.x + x_2 * speed) / Mathf.Sqrt(local2) * 9f;
				num5 = (shoveVelocity.y + y_2 * speed) / Mathf.Sqrt(local2) * 9f;
			}
			shoveVelocity = new Vector3(num4, num5, num3);
			beingShoved = 0.5f;
		}

		public void Push(Vector3 dir, float speed)
		{
			// Rebuilt from native code (token 0x0600044D, RVA 0x3151F70)
			if (!this.Thinks) return;
			if (!Dead) {
				Shoved(dir, speed);
			}
		}

		private void Slide()
		{
			// Rebuilt from native code (token 0x0600044E, RVA 0x314A494)
			beingShoved = beingShoved - Time.deltaTime;
			if (!(agent == null || !agent.enabled || !agent.isOnNavMesh)) {
				var deltaTime = Time.deltaTime;
				agent.Move(new Vector3(shoveVelocity.x * deltaTime, shoveVelocity.y * deltaTime, shoveVelocity.z * deltaTime));
			}
			var num = Mathf.Exp(Time.deltaTime * -6f);
			var local = shoveVelocity.z + (Vector3.zero.z - shoveVelocity.z) * ((1f - num) < 0 ? 0 : (1f - num > 1f ? 1f : 1f - num));
			var num2 = beingShoved;
			shoveVelocity.x = shoveVelocity.x + (Vector3.zero.x - shoveVelocity.x) * ((1f - num) < 0 ? 0 : (1f - num > 1f ? 1f : 1f - num)); shoveVelocity.y = shoveVelocity.y + (Vector3.zero.y - shoveVelocity.y) * ((1f - num) < 0 ? 0 : (1f - num > 1f ? 1f : 1f - num));
			shoveVelocity.z = local;
			if (!(num2 <= 0)) return;
			shoveVelocity = Vector3.zero;
		}

		public void Freeze(float seconds)
		{
			// Rebuilt from native code (token 0x06000450, RVA 0x3151FD4)
			frozenUntil = Time.time + seconds;
			if (voice == null) return;
			voice.Stop();
		}

		[PunRPC]
		private void RPC_Stun()
		{
			// Rebuilt from native code (token 0x06000451, RVA 0x3152078)
			StunNow();
		}

		private void RPC_StunLocal(object[] a)
		{
			// Rebuilt from native code (token 0x06000452, RVA 0x31521B4)
			StunNow();
		}

		private void StunNow()
		{
			// Rebuilt from native code (token 0x06000453, RVA 0x315207C)
			if (!Dead) {
				Awake01 = 0f;
				stunnedUntil = Time.time + 4.6f;
				if (animator != null) {
					animator.SetTrigger(GrahamVRSandboxNpc.StunnedId);
				}
				if (voice != null) {
					voice.Stop();
				}
				StartCoroutine(WakeUp());
			}
		}

		private IEnumerator WakeUp()
		{
			// Rebuilt from native code (token 0x06000454, RVA 0x31521B8)
			// Iterator rebuilt from _WakeUp_d__169.MoveNext.
			yield return new WaitForSeconds(4.6f);
			this.Awake01 = System.Math.Max(this.Awake01, 0.5f);
		}

		[PunRPC]
		private void RPC_Rip(byte part, Vector3 dir, int by, byte hand)
		{
			// Rebuilt from native code (token 0x06000458, RVA 0x3152248)
			RipNow(part, dir, by, hand);
		}

		private void RPC_RipLocal(object[] a)
		{
			// Rebuilt from native code (token 0x06000459, RVA 0x3152308)
			RipNow(((byte)a[0]), ((Vector3)a[1]), ((int)a[2]), ((byte)a[3]));
		}

		private void RipNow(byte part, Vector3 dir, int by, byte hand)
		{
			// Rebuilt from native code (token 0x0600045A, RVA 0x315224C)
			if (!this.Thinks) return;
			if (Dead) return;
			if ((ulong)(part & 0xFF) > (ulong)(4)) return;
			if ((part & 0xFF) != 4) {
				LoseLimb((part & 0xFF), dir, by, hand); return;
			}
			Kill(dir, 0x80, by, hand);
		}

		private void LoseLimb(int part, Vector3 dir, int by, byte hand)
		{
			// Rebuilt from native code (token 0x0600045B, RVA 0x31519BC)
			if (((int)((uint)lost >> part) & (1L << 0)) != 0) return;
			int num;
			if (part >= 2) {
				num = (((lost >> 3) & 1) + ((lost >> 2) & 1) == 1 ? 1 : 0);
			} else {
				num = 0;
			}
			var array = new object[4];
			var obj = (object)(byte)part;
			array[0] = obj;
			var obj2 = (object)dir;
			array[1] = obj2;
			var obj3 = (object)by;
			array[2] = obj3;
			var obj4 = (object)hand;
			array[3] = obj4;
			Call("RPC_Tear", array);
			var local = Health + maxHealth * -0.18f;
			Health = Health + maxHealth * -0.18f;
			if ((!(local <= 0) ? num : 1) == 0) {
				chat = null;
				if ((3 & ~lost) != 0) {
					if (by < 1) {
						Say((byte)2);
						return;
					}
					angryAt = by;
					angryUntil = Time.time + grudge;
					Say((byte)2);
					return;
				}
				angryUntil = 0f;
				var position = this.transform.position;
				scaredOf = new Vector3(position.x - dir.x, position.y - dir.y, position.z - dir.z);
				scaredUntil = Time.time + 20f;
				Say((byte)2);
				return;
			}
			Kill(dir, 0, 0, (byte)0xFF);
		}

		[PunRPC]
		private void RPC_Tear(byte part, Vector3 dir, int by, byte hand)
		{
			// Rebuilt from native code (token 0x0600045C, RVA 0x31526A4)
			TearNow((part & 0xFF), dir, by, hand);
		}

		private void RPC_TearLocal(object[] a)
		{
			// Rebuilt from native code (token 0x0600045D, RVA 0x3152A78)
			TearNow(((byte)a[0]), ((Vector3)a[1]), ((int)a[2]), ((byte)a[3]));
		}

		private void TearNow(int part, Vector3 dir, int by, byte hand)
		{
			// Rebuilt from native code (token 0x0600045E, RVA 0x31526AC)
			if (part > 3 || Dead || (lost & (1 << part)) != 0) return;
			lost |= 1 << part;
			tornAt = Time.time;
			partDamage[part + 2] = maxHealth;
			lastHurtTime = Time.time;
			Flinch(dir, 40f);
			var figureRoot = animator != null ? animator.transform : transform;
			var piece = GrahamVRSandboxTear.Off(gameObject, figureRoot, part, colour, dir.normalized * 2.5f + Vector3.up * 1.8f);
			if (piece == null || hand > 1 || GrahamVRSandboxCombat.Instance == null) return;
			GrahamVRSandboxCombat.Instance.Took(piece, by, hand);
		}

		private void Bleed(bool thinks)
		{
			// Rebuilt from native code (token 0x0600045F, RVA 0x314B274)
			if (lost == 0 || Dead) return;
			if (thinks) {
				Health += maxHealth * -0.022f * Time.deltaTime * ((lost & 1) + ((lost >> 1) & 1) + ((lost >> 2) & 1) + ((lost >> 3) & 1));
				if (Health <= 0f) {
					Kill(Vector3.down * 0.2f, 0);
					return;
				}
			}
			if (Time.time < nextGush || GrahamVRGoreFX.A == null) return;
			nextGush = Time.time + UnityEngine.Random.Range(0.35f, 0.7f);
			if (!GrahamVRGoreFX.Floor(transform.position + Vector3.up * 0.6f + UnityEngine.Random.insideUnitSphere * 0.2f, out var hit)) return;
			GrahamVRGoreFX.Decal(hit.point, hit.normal, UnityEngine.Random.Range(0.07f, 0.18f), false, Vector3.down);
		}

		private void Kill(Vector3 dir, int torn)
		{
			// Rebuilt from native code (token 0x06000460, RVA 0x31519B0)
			Kill(dir, torn, 0, (byte)0xFF);
		}

		private void Kill(Vector3 dir, int torn, int by, byte hand)
		{
			// Rebuilt from native code (token 0x06000461, RVA 0x3152484)
			var array = new object[4];
			var obj = (object)dir;
			array[0] = obj;
			var obj2 = (object)torn;
			array[1] = obj2;
			var obj3 = (object)by;
			array[2] = obj3;
			var obj4 = (object)hand;
			array[3] = obj4;
			Call("RPC_Die", array);
			StartCoroutine(RemoveSoon());
		}

		private IEnumerator RemoveSoon()
		{
			// Rebuilt from native code (token 0x06000462, RVA 0x3152BF4)
			// Iterator rebuilt from _RemoveSoon_d__190.MoveNext.
			yield return new WaitForSeconds(0.4f);
			if (PhotonNetwork.InRoom) {
				if (this.photonView.ViewID != 0) {
					if (!this.photonView.IsMine) {
						yield break;
					}
					PhotonNetwork.Destroy(this.gameObject);
					yield break;
				}
			}
			UnityEngine.Object.Destroy(this.gameObject);
		}

		[PunRPC]
		private void RPC_Die(Vector3 dir, int torn, int by, byte hand)
		{
			// Rebuilt from native code (token 0x06000463, RVA 0x3152C68)
			DieNow(dir, torn, by, hand);
		}

		private void RPC_DieLocal(object[] a)
		{
			// Rebuilt from native code (token 0x06000464, RVA 0x3153130)
			DieNow(((Vector3)a[0]), ((int)a[1]), ((int)a[2]), ((byte)a[3]));
		}

		private void DieNow(Vector3 dir, int torn, int by, byte hand)
		{
			// Rebuilt from native code (token 0x06000465, RVA 0x3152C6C)
			Transform transform = default;
			if (Dead) return;
			Dead = true;
			Health = 0f;
			var grahamVRSandboxTear = GetComponent<GrahamVRSandboxTear>();
			if (grahamVRSandboxTear != null) {
				grahamVRSandboxTear.Clear();
			}
			var componentsInChildren = GetComponentsInChildren<Renderer>();
			for (int local = 0; local < componentsInChildren.Length; local++) {
				componentsInChildren[local].enabled = false;
			}
			if (body != null) {
				body.enabled = false;
			}
			if (agent != null) {
				agent.enabled = false;
			}
			if (voice != null) {
				voice.Stop();
			}
			if (card != null) {
				card.gameObject.SetActive(false);
			}
			if (nameTag != null) {
				nameTag.gameObject.SetActive(false);
			}
			if (GrahamVRSandboxCombat.Instance == null) return;
			var grahamVRGoreRagdoll = GrahamVRSandboxCombat.Instance.Corpse(this.transform.position, this.transform.eulerAngles.y, dir, colour, torn, -1f, lost, by, hand);
			var transform2 = this.transform;
			if (grahamVRGoreRagdoll == null) {
				transform = null;
			} else {
				transform = grahamVRGoreRagdoll.transform;
			}
			GrahamVRSandboxStains.Died(transform2, transform);
		}

		private void NameTag()
		{
			// Rebuilt from native code (token 0x06000466, RVA 0x314B7DC)
			var head2 = GrahamVR.Company.GrahamVRLocalPlayer.Head;
			if (head2 == null) return;
			var position = head2.position;
			var position2 = this.transform.position;
			if (!((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y)) < 196f) || !(!(Time.time - lastHurtTime < cardSeconds))) {
				if (nameTag == null) return;
				if (!nameTag.gameObject.activeSelf) return;
				nameTag.gameObject.SetActive(false);
				return;
			}
			if (nameTag == null) {
				nameTag = new GameObject("Npc Name").AddComponent<TextMeshPro>();
				if (font != null) {
					nameTag.font = font;
				}
				nameTag.fontSize = 1.1f;
				nameTag.fontStyle = FontStyles.Bold;
				nameTag.alignment = TextAlignmentOptions.Center;
				nameTag.enableWordWrapping = false;
				nameTag.rectTransform.sizeDelta = new Vector2(2f, 0.3f);
				nameTag.text = DisplayName;
				nameTag.color = new Color(1f, (!hostile ? 1f : 0.45f), (!hostile ? 1f : 0.4f), 1f);
			}
			if (!nameTag.gameObject.activeSelf) {
				nameTag.gameObject.SetActive(true);
			}
			float num;
			float num2;
			float num3;
			if (head == null) {
				var position3 = this.transform.position;
				num2 = position3.y + Vector3.up.y * height;
				num = position3.x + Vector3.up.x * height;
				num3 = position3.z + Vector3.up.z * height;
			} else {
				var position4 = head.position;
				num2 = position4.y;
				num = position4.x;
				num3 = position4.z;
			}
			var local = num3 + Vector3.up.z * 0.38f;
			var local2 = num2 + Vector3.up.y * 0.38f;
			var local3 = num + Vector3.up.x * 0.38f;
			var local4 = num2 + Vector3.up.y * 0.38f;
			nameTag.transform.position = new Vector3(num + Vector3.up.x * 0.38f, local2, local);
			var position5 = head2.position;
			nameTag.transform.rotation = Quaternion.LookRotation(new Vector3(local3 - position5.x, local2 - position5.y, local - position5.z), Vector3.up);
		}

		private static Sprite White()
		{
			// Rebuilt from native code (token 0x06000468, RVA 0x31532D0)
			if (GrahamVRSandboxNpc.white == null) {
				var width = Texture2D.whiteTexture.width;
				GrahamVRSandboxNpc.white = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, (float)Texture2D.whiteTexture.width, (float)Texture2D.whiteTexture.height), new Vector2(0.5f, 0.5f), (float)width);
			}
			return GrahamVRSandboxNpc.white;
		}

		private static Sprite Round()
		{
			// Rebuilt from native code (token 0x06000469, RVA 0x315344C)
			if (round == null) {
				var texture = new Texture2D(64, 64, TextureFormat.RGBA32, false) { name = "Npc Card Round", wrapMode = TextureWrapMode.Clamp };
				var pixels = new Color32[64 * 64];
				for (int y = 0; y < 64; y++) {
					var dy = Mathf.Max(0f, Mathf.Max(22f - (y + 0.5f), y + 0.5f - 42f));
					for (int x = 0; x < 64; x++) {
						var dx = Mathf.Max(0f, Mathf.Max(22f - (x + 0.5f), x + 0.5f - 42f));
						var alpha = Mathf.Clamp01(22f - Mathf.Sqrt(dy * dy + dx * dx) + 0.5f);
						pixels[y * 64 + x] = new Color32(255, 255, 255, (byte)(alpha * 255f));
					}
				}
				texture.SetPixels32(pixels);
				texture.Apply(false, true);
				round = Sprite.Create(texture, new Rect(0f, 0f, 64f, 64f), new Vector2(0.5f, 0.5f), 640f, 0, SpriteMeshType.FullRect, new Vector4(22f, 22f, 22f, 22f));
			}
			return round;
		}

		private SpriteRenderer Bar(string name, Vector3 pos, Vector2 size, Color c, int order)
		{
			// Rebuilt from native code (token 0x0600046A, RVA 0x315371C)
			var gameObject = new GameObject(name);
			gameObject.transform.SetParent(card, false);
			gameObject.transform.localPosition = pos;
			gameObject.transform.localScale = new Vector3(size.x, size.y, 1f);
			var spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
			spriteRenderer.sprite = GrahamVRSandboxNpc.White();
			spriteRenderer.color = c;
			spriteRenderer.sortingOrder = order;
			return spriteRenderer;
		}

		private SpriteRenderer Part(string name, Vector3 pos, Vector2 size, float tilt)
		{
			// Rebuilt from native code (token 0x0600046B, RVA 0x31538BC)
			var gameObject = new GameObject(name);
			gameObject.transform.SetParent(card, false);
			gameObject.transform.localPosition = pos;
			gameObject.transform.localRotation = Quaternion.Euler(0f, 0f, tilt);
			var spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
			spriteRenderer.sprite = GrahamVRSandboxNpc.Round();
			spriteRenderer.drawMode = SpriteDrawMode.Sliced;
			spriteRenderer.size = size;
			spriteRenderer.sortingOrder = 2;
			return spriteRenderer;
		}

		private SpriteRenderer Picture(string name, Sprite sprite, Vector3 pos, float scale, int order)
		{
			// Rebuilt from native code (token 0x0600046C, RVA 0x3153A74)
			var gameObject = new GameObject(name);
			gameObject.transform.SetParent(card, false);
			gameObject.transform.localPosition = pos;
			gameObject.transform.localScale = new Vector3(Vector3.one.x * scale, Vector3.one.y * scale, Vector3.one.z * scale);
			var spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
			spriteRenderer.sprite = sprite;
			spriteRenderer.sortingOrder = order;
			return spriteRenderer;
		}

		private TextMeshPro Text(string name, Vector3 pos, Vector2 box, float size, TextAlignmentOptions align)
		{
			// Rebuilt from native code (token 0x0600046D, RVA 0x3153C00)
			var gameObject = new GameObject(name);
			gameObject.transform.SetParent(card, false);
			gameObject.transform.localPosition = pos;
			var textMeshPro = gameObject.AddComponent<TextMeshPro>();
			if (font != null) {
				textMeshPro.font = font;
			}
			textMeshPro.fontSize = size;
			textMeshPro.alignment = align;
			textMeshPro.enableWordWrapping = false;
			textMeshPro.rectTransform.sizeDelta = box;
			textMeshPro.sortingOrder = 3;
			return textMeshPro;
		}

		private void BuildCard()
		{
			// Rebuilt from native code (token 0x0600046E, RVA 0x3153DC8)
			if (card != null) return;
			card = new GameObject("Npc Card").transform;
			var spriteRenderer = Bar("Back", Vector3.zero, new Vector2(0.46f, 0.74f), new Color(0f, 0f, 0f, 0.97f), 0);
			var spriteRenderer2 = Bar("Top", new Vector3(0, 0.367f, -0.001f), new Vector2(0.46f, 0.006f), new Color(1f, 1f, 1f, 1f), 1);
			var spriteRenderer3 = Bar("Bottom", new Vector3(0, -0.367f, -0.001f), new Vector2(0.46f, 0.006f), new Color(1f, 1f, 1f, 1f), 1);
			var spriteRenderer4 = Bar("Left", new Vector3(-0.227f, 0, -0.001f), new Vector2(0.006f, 0.74f), new Color(1f, 1f, 1f, 1f), 1);
			var spriteRenderer5 = Bar("Right", new Vector3(0.227f, 0, -0.001f), new Vector2(0.006f, 0.74f), new Color(1f, 1f, 1f, 1f), 1);
			cardName = Text("Name", new Vector3(0, 0.325f, -0.004f), new Vector2(0.41f, 0.07f), 0.55f, TextAlignmentOptions.Center);
			cardName.fontStyle = FontStyles.Bold;
			int num;
			if (xrayBody == null || xrayParts == null || !(xrayParts.Length >= 6)) {
				figure[0] = Part("Head", new Vector3(0, 0.25f, -0.002f), new Vector2(0.105f, 0.095f), 0);
				figure[1] = Part("Torso", new Vector3(0, 0.120000005f, -0.002f), new Vector2(0.13f, 0.15f), 0);
				figure[2] = Part("Arm L", new Vector3(0.098f, 0.105000004f, -0.002f), new Vector2(0.042f, 0.17f), 9f);
				figure[3] = Part("Arm R", new Vector3(-0.098f, 0.105000004f, -0.002f), new Vector2(0.042f, 0.17f), -9f);
				figure[4] = Part("Leg L", new Vector3(0.036f, -0.024999999f, -0.002f), new Vector2(0.052f, 0.12f), 0);
				figure[5] = Part("Leg R", new Vector3(-0.036f, -0.024999999f, -0.002f), new Vector2(0.052f, 0.12f), 0);
			} else {
				var bounds = xrayBody.bounds;
				var local = 0.37f / (bounds.extents.y + bounds.extents.y < 0.01f ? 0.01f : bounds.extents.y + bounds.extents.y);
				Picture("Xray", xrayBody, new Vector3(0, 0.11f, -0.002f), local, 2).color = new Color(1f, 1f, 1f, 1f);
				num = 0;
				var local2 = 0;
				while (true) {
					figure[(int)local2] = Picture("Xray Part " + num.ToString(), xrayParts[num], new Vector3(0, 0.11f, -0.0025000002f), local, 3);
					figure[num].enabled = false;
					var local3 = num + 1;
					num = local3;
					if (local3 < 6) {
						local2 = local3;
						continue;
					}
					break;
				}
				xray = true;
			}
			cardState = Text("State", new Vector3(0, -0.105f, -0.004f), new Vector2(0.41f, 0.07f), 0.44f, TextAlignmentOptions.Center);
			cardState.fontStyle = FontStyles.Bold;
			beat = Bar("Beat", new Vector3(-0.17f, -0.165f, -0.003f), new Vector2(0.02f, 0.02f), new Color(1f, 1f, 1f, 1f), 3);
			cardPulse = Text("Pulse", new Vector3(0.03f, -0.165f, -0.004f), new Vector2(0.32f, 0.05f), 0.38f, TextAlignmentOptions.Left);
			Text("Blood Label", new Vector3(-0.115f, -0.225f, -0.004f), new Vector2(0.16f, 0.05f), 0.34f, TextAlignmentOptions.Left).text = "BLOOD";
			var spriteRenderer6 = Bar("Blood Back", new Vector3(0.035f, -0.225f, -0.002f), new Vector2(0.2f, 0.02f), new Color(1f, 1f, 1f, 0.18f), 2);
			bloodFill = Bar("Blood", new Vector3(0.035f, -0.225f, -0.003f), new Vector2(0.2f, 0.02f), new Color(1f, 1f, 1f, 1f), 3);
			cardBloodPct = Text("Blood Pct", new Vector3(0.178f, -0.225f, -0.004f), new Vector2(0.075f, 0.05f), 0.28f, TextAlignmentOptions.Right);
			Text("Awake Label", new Vector3(-0.115f, -0.285f, -0.004f), new Vector2(0.16f, 0.05f), 0.34f, TextAlignmentOptions.Left).text = "AWAKE";
			var spriteRenderer7 = Bar("Awake Back", new Vector3(0.075f, -0.285f, -0.002f), new Vector2(0.28f, 0.02f), new Color(1f, 1f, 1f, 0.18f), 2);
			awakeFill = Bar("Awake", new Vector3(0.075f, -0.285f, -0.003f), new Vector2(0.28f, 0.02f), new Color(1f, 1f, 1f, 1f), 3);
		}

		private static void Fill(SpriteRenderer bar, float centreX, float y, float width, float amount)
		{
			// Rebuilt from native code (token 0x0600046F, RVA 0x31548E4)
			bar.transform.localScale = new Vector3((((amount < 0 ? 0 : (amount > 1f ? 1f : amount)) * width) < 1e-04f ? 1e-04f : (amount < 0 ? 0 : (amount > 1f ? 1f : amount)) * width), 0.02f, 1f);
			bar.transform.localPosition = new Vector3(centreX + width * -0.5f * (1f - (amount < 0 ? 0 : (amount > 1f ? 1f : amount))), y, -0.003f);
		}

		private void Card()
		{
			// Rebuilt from native code (token 0x06000470, RVA 0x314BD3C)
			var viewer = GrahamVR.Company.GrahamVRLocalPlayer.Head;
			if (viewer == null) return;
			var sqr = (viewer.position - transform.position).sqrMagnitude;
			if (!CardShown || sqr >= 625f) {
				if (card != null && card.gameObject.activeSelf) {
					card.gameObject.SetActive(false);
				}
				return;
			}
			BuildCard();
			if (!card.gameObject.activeSelf) {
				card.gameObject.SetActive(true);
			}
			var at = transform.position + Vector3.up * (height * 0.62f);
			var side = Vector3.Cross(Vector3.up, at - viewer.position).normalized;
			var scale = Mathf.Clamp(Mathf.Sqrt(sqr) * 0.33f, 1f, 5f);
			var pos = at + side * (scale * 0.23f + 0.42f);
			card.position = pos;
			card.rotation = Quaternion.LookRotation(pos - viewer.position, Vector3.up);
			card.localScale = Vector3.one * scale;
			var health = Mathf.Clamp01(Health / maxHealth);
			var knockedOut = Time.time < stunnedUntil;
			if (!cardNamed) {
				cardNamed = true;
				cardName.text = DisplayName;
			}
			var state = knockedOut ? "KNOCKED OUT" : health > 0.8f ? "HURT, UPRIGHT" : health > 0.45f ? "INJURED, UPRIGHT" : "BADLY INJURED";
			if (cardState.text != state) {
				cardState.text = state;
			}
			cardState.color = knockedOut || health <= 0.45f ? Bad : health > 0.8f ? Color.white : Sore;
			for (int i = 0; i < 6; i++) {
				var hurt = Mathf.Clamp01(partDamage[i] / (maxHealth * 0.5f));
				Color c;
				if (xray) {
					figure[i].enabled = hurt > 0f;
					var pulse = hurt > 0.6f ? Mathf.Sin(Time.time * 6f) * 0.2f + 0.8f : 1f;
					c = Color.Lerp(Sore, Bad, Mathf.Clamp01((hurt - 0.1f) * 2f));
					c.a = Mathf.Lerp(0.7f, 1f, hurt) * pulse;
				} else {
					c = hurt <= 0f ? Fine : Color.Lerp(Sore, Bad, Mathf.Clamp01((hurt - 0.15f) / 0.6f));
				}
				figure[i].color = c;
			}
			var bpm = Mathf.Lerp(155f, 76f, health) + (Time.time - lastHurtTime < 4f ? 20f : 0f);
			if (knockedOut) {
				bpm = 52f;
			}
			var bpmShown = Mathf.RoundToInt(bpm);
			if (bpmShown != cardBpm) {
				cardBpm = bpmShown;
				cardPulse.text = bpmShown.ToString() + " BPM";
			}
			var phase = Mathf.Repeat(bpm * Time.time / 60f, 1f);
			var pop = phase < 0.15f ? 1f - phase / 0.15f : 0f;
			beat.transform.localScale = Vector3.one * (0.016f + pop * 0.018f);
			beat.color = Color.Lerp(new Color(1f, 1f, 1f, 0.5f), Bad, pop);
			Fill(bloodFill, 0.035f, -0.225f, 0.2f, health);
			bloodFill.color = health > 0.45f ? Color.white : Bad;
			var pct = Mathf.RoundToInt(health * 100f);
			if (pct != cardPct) {
				cardPct = pct;
				cardBloodPct.text = pct.ToString() + "%";
			}
			Fill(awakeFill, 0.075f, -0.285f, 0.28f, Awake01);
			awakeFill.color = Awake01 > 0.3f ? Color.white : Sore;
		}

		public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
		{
			// Rebuilt from native code (token 0x06000471, RVA 0x31549A4)
			if (!stream.IsWriting) {
				var obj = stream.ReceiveNext();
				Health = maxHealth * ((float)(uint)((byte)obj) / 255f);
				return;
			}
			stream.SendNext((object)((byte)((Mathf.Ceil(((Health / maxHealth) < 0 ? 0 : (Health / maxHealth > 1f ? 1f : Health / maxHealth) * 255f)) == float.PositiveInfinity ? 0 : Mathf.CeilToInt(((Health / maxHealth) < 0 ? 0 : (Health / maxHealth > 1f ? 1f : Health / maxHealth) * 255f))))));
		}

		private void FindBones()
		{
			// Rebuilt from native code (token 0x06000472, RVA 0x31491E4)
			ref Transform grahamVRSandboxNpc = ref spineBone;
			int instanceID = default;
			var componentsInChildren = GetComponentsInChildren<Transform>(true);
			for (int local = 0; local < componentsInChildren.Length; local++) {
				var transform = componentsInChildren[(int)local];
				var name = transform.name;
				switch (name) {
					case "Bone.002":
						grahamVRSandboxNpc = ref spineBone;
						grahamVRSandboxNpc = transform;
						break;
					case "Bone.003":
						grahamVRSandboxNpc = ref chestBone;
						grahamVRSandboxNpc = transform;
						break;
					case "hand.L":
						grahamVRSandboxNpc = ref handL;
						grahamVRSandboxNpc = transform;
						break;
					case "hand.R":
						grahamVRSandboxNpc = ref handR;
						grahamVRSandboxNpc = transform;
						break;
					case "lowarm.L":
						grahamVRSandboxNpc = ref armLL;
						grahamVRSandboxNpc = transform;
						break;
					case "lowarm.R":
						grahamVRSandboxNpc = ref armLR;
						grahamVRSandboxNpc = transform;
						break;
					case "uparm.L":
						grahamVRSandboxNpc = ref armUL;
						grahamVRSandboxNpc = transform;
						break;
					case "uparm.R":
						grahamVRSandboxNpc = ref armUR;
						grahamVRSandboxNpc = transform;
						break;
				}
			}
			if (this.photonView == null) {
				instanceID = GetInstanceID();
			} else {
				instanceID = this.photonView.ViewID;
			}
			seed = (float)instanceID * 0.618f % 100f;
			nextFidget = Time.time + 3f + Mathf.Abs(seed) % 5f;
		}

		private void Play(Move m, float seconds)
		{
			// Rebuilt from native code (token 0x06000473, RVA 0x314F468)
			move = m;
			var time = Time.time;
			moveFor = seconds;
			moveAt = time;
		}

		private void Swing()
		{
			// Rebuilt from native code (token 0x06000474, RVA 0x314F5F4)
			punchAt = Time.time;
			punchLeft = !punchLeft;
		}

		private void Flinch(Vector3 dir, float damage)
		{
			// Rebuilt from native code (token 0x06000475, RVA 0x3151734)
			float y;
			float x;
			float z;
			var local = Vector3.up.z * Vector3.up.z + (Vector3.up.x * Vector3.up.x + Vector3.up.y * Vector3.up.y);
			if (local < Mathf.Epsilon) {
				y = dir.y;
				x = dir.x;
				z = dir.z;
			} else {
				y = dir.y - Vector3.up.y * (dir.z * Vector3.up.z + (dir.x * Vector3.up.x + dir.y * Vector3.up.y)) / local;
				x = dir.x - Vector3.up.x * (dir.z * Vector3.up.z + (dir.x * Vector3.up.x + dir.y * Vector3.up.y)) / local;
				z = dir.z - Vector3.up.z * (dir.z * Vector3.up.z + (dir.x * Vector3.up.x + dir.y * Vector3.up.y)) / local;
			}
			float x_2;
			float y_2;
			float z_2;
			float x_3;
			float y_3;
			float z_3;
			if (!(x * x + y * y + z * z > 0.001f)) {
				var right = this.transform.right;
				x_3 = right.x;
				y_3 = right.y;
				z_3 = right.z;
			} else {
				if (!(Mathf.Sqrt(x * x + y * y + z * z) > 1e-05f)) {
					x_2 = Vector3.zero.x;
					y_2 = Vector3.zero.y;
					z_2 = Vector3.zero.z;
				} else {
					x_2 = x / Mathf.Sqrt(x * x + y * y + z * z);
					y_2 = y / Mathf.Sqrt(x * x + y * y + z * z);
					z_2 = z / Mathf.Sqrt(x * x + y * y + z * z);
				}
				x_3 = Vector3.up.y * z_2 - Vector3.up.z * y_2;
				y_3 = Vector3.up.z * x_2 - Vector3.up.x * z_2;
				z_3 = Vector3.up.x * y_2 - Vector3.up.y * x_2;
			}
			flinchAxis = new Vector3(x_3, y_3, z_3);
			flinch = ((damage / 40f + (flinch + 0.35f)) < 0 ? 0 : (damage / 40f + (flinch + 0.35f) > 1f ? 1f : damage / 40f + (flinch + 0.35f)));
		}

		private void Aim(Transform bone, Transform end, Vector3 local, float weight)
		{
			// Rebuilt from native code (token 0x06000476, RVA 0x3154AE4)
			float x;
			float y;
			float z;
			if (bone != null) {
				var flag = end == null;
				if (weight <= 0.001f || flag) {
					return;
				}
				var position = end.position;
				var position2 = bone.position;
				var transform = this.transform;
				if (!(Mathf.Sqrt(local.z * local.z + (local.x * local.x + local.y * local.y)) > 1e-05f)) {
					x = Vector3.zero.x;
					y = Vector3.zero.y;
					z = Vector3.zero.z;
				} else {
					x = local.x / Mathf.Sqrt(local.z * local.z + (local.x * local.x + local.y * local.y));
					y = local.y / Mathf.Sqrt(local.z * local.z + (local.x * local.x + local.y * local.y));
					z = local.z / Mathf.Sqrt(local.z * local.z + (local.x * local.x + local.y * local.y));
				}
				var vector3 = transform.TransformDirection(new Vector3(x, y, z));
				if ((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y)) < 1e-06f) {
					return;
				}
				var rotation = bone.rotation;
				var quaternion = Quaternion.FromToRotation(new Vector3(position.x - position2.x, position.y - position2.y, position.z - position2.z), vector3);
				var rotation2 = bone.rotation;
				var quaternion2 = Quaternion.Slerp(rotation, new Quaternion(quaternion.y * rotation2.z + (quaternion.w * rotation2.x + quaternion.x * rotation2.w) - quaternion.z * rotation2.y, quaternion.z * rotation2.x + (quaternion.w * rotation2.y + quaternion.y * rotation2.w) - quaternion.x * rotation2.z, quaternion.x * rotation2.y + (quaternion.w * rotation2.z + quaternion.z * rotation2.w) - quaternion.y * rotation2.x, quaternion.w * rotation2.w - quaternion.x * rotation2.x - quaternion.y * rotation2.y - quaternion.z * rotation2.z), weight);
				bone.rotation = quaternion2;
			}
		}

		private void Arm(bool left, Vector3 upper, Vector3 fore, float weight)
		{
			// Rebuilt from native code (token 0x06000477, RVA 0x3154E0C)
			Aim((left ? armUL : armUR), (left ? armLL : armLR), new Vector3((left ? -upper.x : upper.x), upper.y, upper.z), weight);
			Aim((left ? armLL : armLR), (left ? handL : handR), new Vector3((left ? -fore.x : fore.x), fore.y, fore.z), weight);
		}

		private static float Bell(float t, float inTime, float outTime)
		{
			// Rebuilt from native code (token 0x06000478, RVA 0x3154EAC)
			var local = ((((1f - t) / outTime) < 0f ? 0f : ((1f - t) / outTime > 1f ? 1f : (1f - t) / outTime)) < 0f ? 0f : (((1f - t) / outTime) < 0f ? 0f : ((1f - t) / outTime > 1f ? 1f : (1f - t) / outTime)));
			var local2 = (((t / inTime) < 0f ? 0f : (t / inTime > 1f ? 1f : t / inTime)) < 0f ? 0f : ((t / inTime) < 0f ? 0f : (t / inTime > 1f ? 1f : t / inTime))) * ((((t / inTime) < 0f ? 0f : (t / inTime > 1f ? 1f : t / inTime)) < 0f ? 0f : ((t / inTime) < 0f ? 0f : (t / inTime > 1f ? 1f : t / inTime))) * ((((t / inTime) < 0f ? 0f : (t / inTime > 1f ? 1f : t / inTime)) < 0f ? 0f : ((t / inTime) < 0f ? 0f : (t / inTime > 1f ? 1f : t / inTime))) + (((t / inTime) < 0f ? 0f : (t / inTime > 1f ? 1f : t / inTime)) < 0f ? 0f : ((t / inTime) < 0f ? 0f : (t / inTime > 1f ? 1f : t / inTime)))));
			var local3 = (((t / inTime) < 0f ? 0f : (t / inTime > 1f ? 1f : t / inTime)) < 0f ? 0f : ((t / inTime) < 0f ? 0f : (t / inTime > 1f ? 1f : t / inTime))) * ((((t / inTime) < 0f ? 0f : (t / inTime > 1f ? 1f : t / inTime)) < 0f ? 0f : ((t / inTime) < 0f ? 0f : (t / inTime > 1f ? 1f : t / inTime))) * 3f);
			return (local3 - local2 + (1f - (local3 - local2)) * 0f) * (local * (local * 3f) - local * (local * (local + local)) + (1f - (local * (local * 3f) - local * (local * (local + local)))) * 0f);
		}

		private void LateUpdate()
		{
			// Rebuilt from native code (token 0x06000479, RVA 0x3154F10)
			if (Dead || armUL == null || armUR == null || Time.time < stunnedUntil || Time.time < frozenUntil) return;
			if (fur != null && !fur.isVisible) return;
			var viewer = GrahamVR.Company.GrahamVRLocalPlayer.Head;
			if (viewer != null && (viewer.position - transform.position).sqrMagnitude > 2025f) return;
			var dt = Time.deltaTime;
			var now = Time.time + seed;
			var speaking = voice != null && voice.isPlaying;
			guard = Mathf.MoveTowards(guard, fighting ? 1f : 0f, 4f * dt);
			talk = Mathf.MoveTowards(talk, speaking && !fighting ? 1f : 0f, 3f * dt);
			flinch = Mathf.MoveTowards(flinch, 0f, dt * 2.6f);
			if (move == Move.None && !fighting && !speaking && animSpeed < 0.3f && Time.time > nextFidget) {
				nextFidget = Time.time + UnityEngine.Random.Range(4f, 9f);
				switch (UnityEngine.Random.Range(0, 5)) {
					case 0:
						Play(Move.Stretch, 2.6f);
						break;
					case 1:
						Play(Move.Scratch, 2.2f);
						break;
					case 2:
						Play(Move.Hips, 3.5f);
						break;
					case 3:
						Play(Move.LookAbout, 3.2f);
						break;
					default:
						Play(Move.Shake, 1.4f);
						break;
				}
			}
			if (spineBone != null) {
				spineBone.Rotate(transform.right, Mathf.Sin(now * 1.7f) * 1.2f + guard * 9f, Space.World);
				if (flinch > 0f) {
					spineBone.Rotate(flinchAxis, flinch * flinch * 32f, Space.World);
				}
				if (talk > 0f) {
					spineBone.Rotate(Vector3.up, Mathf.Sin(now * 1.3f) * 6f * talk, Space.World);
				}
			}
			if (talk > 0f && move == Move.None) {
				var a = Mathf.PerlinNoise(now * 0.9f, 1.3f);
				var b = Mathf.PerlinNoise(now * 0.9f, 7.7f);
				Arm(false, new Vector3(0.35f, -0.85f, 0.25f), new Vector3(a * 0.5f + 0.15f, a * 0.9f - 0.1f, 0.9f), talk * Mathf.SmoothStep(0.15f, 1f, a));
				Arm(true, new Vector3(0.35f, -0.85f, 0.25f), new Vector3(b * 0.5f + 0.15f, b * 0.9f - 0.1f, 0.9f), talk * Mathf.SmoothStep(0.3f, 1f, b));
			}
			if (moveFor > 0f) {
				var t = (Time.time - moveAt) / moveFor;
				if (t >= 1f) {
					move = Move.None;
				} else {
					var w = Bell(t, 0.18f, 0.22f) * (1f - guard);
					var wave = Mathf.Sin((Time.time - moveAt) * 11f);
					switch (move) {
						case Move.Wave:
							Arm(false, new Vector3(0.9f, 0.25f, 0.2f), new Vector3(wave * 0.45f + 0.1f, 1f, 0.1f), w);
							break;
						case Move.Stretch:
							Arm(false, new Vector3(0.45f, 1f, -0.1f), new Vector3(-0.35f, 1f, -0.1f), w);
							Arm(true, new Vector3(0.45f, 1f, -0.1f), new Vector3(-0.35f, 1f, -0.1f), w);
							if (chestBone != null) {
								chestBone.Rotate(transform.right, w * -14f, Space.World);
							}
							break;
						case Move.Scratch:
							Arm(false, new Vector3(0.85f, 0.35f, 0.35f), new Vector3(wave * 0.06f - 0.75f, 0.75f, 0f), w);
							break;
						case Move.Hips:
							Arm(false, new Vector3(0.75f, -0.75f, -0.25f), new Vector3(-0.75f, -0.55f, 0.35f), w);
							Arm(true, new Vector3(0.75f, -0.75f, -0.25f), new Vector3(-0.75f, -0.55f, 0.35f), w);
							break;
						case Move.Shrug:
							Arm(false, new Vector3(0.45f, -0.85f, 0.1f), new Vector3(0.9f, 0.45f, 0.45f), w);
							Arm(true, new Vector3(0.45f, -0.85f, 0.1f), new Vector3(0.9f, 0.45f, 0.45f), w);
							break;
						case Move.Point:
							Arm(false, new Vector3(0.12f, -0.05f, 1f), new Vector3(0f, 0f, 1f), w);
							break;
						case Move.Shake:
							Arm(false, new Vector3(0.4f, -0.9f, 0.1f), new Vector3(wave * 0.3f + 0.3f, -0.9f, 0.2f), w);
							Arm(true, new Vector3(0.4f, -0.9f, 0.1f), new Vector3(0.3f - wave * 0.3f, -0.9f, 0.2f), w);
							break;
					}
				}
			} else {
				move = Move.None;
			}
			if (guard > 0f) {
				var sway = Mathf.Sin(now * 6f) * 0.06f;
				var since = Time.time - punchAt;
				var wind = since < 0.16f ? Mathf.Clamp01(since / 0.16f) : 0f;
				var strike = 0f;
				if (since >= 0.12f && since < 0.5f) {
					strike = since < 0.22f ? (since - 0.12f) / 0.1f : 1f - (since - 0.22f) / 0.28f;
				}
				for (int i = 0; i < 2; i++) {
					var left = i == 0;
					Arm(left, new Vector3(0.38f, sway - 0.8f, 0.42f), new Vector3(-0.28f, sway + 0.75f, 0.65f), guard);
					if (left != punchLeft) continue;
					Arm(left, new Vector3(0.6f, -0.35f, -0.7f), new Vector3(-0.1f, 0.35f, 0.9f), guard * wind * (1f - strike));
					Arm(left, new Vector3(-0.12f, 0.08f, 1f), new Vector3(-0.1f, 0.12f, 1f), guard * strike);
				}
				if (chestBone != null) {
					var twist = strike * 26f - wind * 14f;
					chestBone.Rotate(Vector3.up, punchLeft ? twist : -twist, Space.World);
				}
			}
			LookAt(viewer, speaking, dt, now);
		}

		private void LookAt(Transform viewer, bool speaking, float dt, float now)
		{
			// Rebuilt from native code (token 0x0600047A, RVA 0x3155B94)
			if (head == null) return;
			var found = false;
			if (chat != null && !chat.Dead && chat.head != null && (speaking || (chat.voice != null && chat.voice.isPlaying))) {
				lookPoint = chat.head.position;
				found = true;
			} else {
				var range = fighting ? 196f : 20.25f;
				var manager = GrahamVR.Networking.GrahamVRNetworkManager.Manager;
				if (manager != null) {
					var best = range;
					foreach (var player in manager.Players) {
						if (player == null || player.Head == null) continue;
						var d = (player.Head.position - head.position).sqrMagnitude;
						if (d < best) {
							lookPoint = player.Head.position;
							best = d;
							found = true;
						}
					}
				} else if (viewer != null && (viewer.position - head.position).sqrMagnitude < range) {
					lookPoint = viewer.position;
					found = true;
				}
			}
			var aim = Quaternion.identity;
			if (found) {
				var local = transform.InverseTransformDirection(lookPoint - head.position);
				var yaw = Mathf.Atan2(local.x, local.z) * Mathf.Rad2Deg;
				if (Mathf.Abs(yaw) < 110f) {
					var pitch = -Mathf.Atan2(local.y, Mathf.Sqrt(local.x * local.x + local.z * local.z)) * Mathf.Rad2Deg;
					aim = Quaternion.Euler(Mathf.Clamp(pitch, -35f, 35f), Mathf.Clamp(yaw, -65f, 65f), 0f);
				}
			} else if (move == Move.LookAbout) {
				aim = Quaternion.Euler(-4f, Mathf.Sin((Time.time - moveAt) * 2f) * 50f, 0f);
			}
			if (speaking) {
				aim *= Quaternion.Euler(Mathf.Sin(now * 5.3f) * 4f, Mathf.Sin(now * 2.1f) * 5f, Mathf.Sin(now * 3.1f) * 4f);
			}
			if (move == Move.Shrug) {
				aim *= Quaternion.Euler(0f, 0f, 10f);
			}
			lookNow = Quaternion.Slerp(lookNow, aim, 1f - Mathf.Exp(dt * -7f));
			head.rotation = transform.rotation * lookNow * Quaternion.Inverse(transform.rotation) * head.rotation;
		}

		public GrahamVRSandboxNpc()
		{
			// Rebuilt from native code (token 0x0600047B, RVA 0x3156628)
			maxHealth = 100f; walkSpeed = 1.3f; runSpeed = 4.2f; grudge = 25f;
			giveUpBelow = 0.22f; sightRange = 18f; attackRange = 1.35f; attackDamage = 12f;
			attackEvery = 1.1f; wanderRadius = 22f; followDistance = 2.6f; bulletScale = 2.5f;
			height = 1.5f; cardSeconds = 8f; colour = new Color(1f, 1f, 1f, 1f);
			randomColour = true;
			skins = new SkinnedMeshRenderer[0];
			xrayParts = new Sprite[0];
			voices = new Voice[0];
			hearRange = 4.5f;
			shirtChance = 0.55f; hatChance = 0.45f;
			eyes = new Material[0];
			heardSince = -1f;
			lastHurtTime = -100f;
			mouthShape = -1;
			limbs = new Transform[4];
			marks = new List<Transform>();
			partDamage = new float[6];
			samples = new float[0x100];
			lastLine = -1;
			figure = new SpriteRenderer[6];
			punchAt = -10f; moveAt = -10f;
			cardBpm = -1; cardPct = -1;
			flinchAxis = Vector3.right;
			lookNow = Quaternion.identity;
		}

		static GrahamVRSandboxNpc()
		{
			// Rebuilt from native code (token 0x0600047C, RVA 0x3156938)
			GrahamVRSandboxNpc.SpeedId = Animator.StringToHash("Speed");
			GrahamVRSandboxNpc.StunnedId = Animator.StringToHash("Stunned");
			var array = new string[][] { new string[] { "uparm.L" }, new string[] { "uparm.R" }, new string[] { "thigh.L", "Thigh.L", "upperleg.L" }, new string[] { "thigh.R", "Thigh.R", "upperleg.R" } };
			GrahamVRSandboxNpc.LimbBones = array;
			var array6 = new string[] { "BARRY", "MILO", "DOT", "PIP", "GUS", "NORA", "KEV", "TILLY", "OTIS", "BEA", "RON", "WENDY", "ALFIE", "MAVIS", "CLIVE", "JUNE" };
			GrahamVRSandboxNpc.DefaultNames = array6;
			GrahamVRSandboxNpc.Fine = new Color(1f, 1f, 1f, 0.9f);
			GrahamVRSandboxNpc.Sore = new Color(1f, 0.8f, 0.2f, 1f);
			GrahamVRSandboxNpc.Bad = new Color(1f, 0.18f, 0.12f, 1f);
		}
	}
}
