using System;
using System.Collections;
using System.Collections.Generic;
using ExitGames.Client.Photon;
using GrahamVR.BTM;
using GrahamVR.Company;
using GrahamVR.Networking;
using Photon.Pun;
using Photon.Realtime;
using Photon.Voice.Unity;
using TMPro;
using UnityEngine;
using UnityEngine.XR;

namespace GrahamVR
{
	public class GrahamVRSandboxCombat : MonoBehaviour, IOnEventCallback, IInRoomCallbacks
	{
		private class HandState
		{
			public XRNode node;

			public bool left;

			public Vector3 lastPos;

			public Vector3 velocity;

			public bool has;

			public bool gripWas;

			public bool piece;

			public bool part2;

			public int victim;

			public int part;

			public Transform bone;

			public float startDist;

			public GrahamVRSandboxMelee other;

			public HandState()
			{
				// Rebuilt from native code (token 0x060003A7, RVA 0x313FBE8)
				victim = -1; part = -1;
			}
		}

		private struct Heal
		{
			public int actor;

			public int part;

			public float at;
		}

		private class Number
		{
			public TextMeshPro text;

			public Vector3 at;

			public float born;

			public bool crit;

			public Number()
			{
				// Rebuilt from native code (token 0x060003A8, RVA 0x313FBF8)
				born = -10f;
			}
		}

		private class Arm
		{
			public GameObject go;

			public Rigidbody body;

			public CapsuleCollider shape;

			public bool left;
		}

		public const byte CombatEvent = 192;

		public const int HitLayer = 12;

		private const byte KHit = 0;

		private const byte KDeath = 1;

		private const byte KRipAsk = 2;

		private const byte KRipped = 3;

		private const byte KLetGo = 4;

		public const int HeadOff = 16;

		public const int HeadBurst = 32;

		public const int TornOpen = 64;

		public const int HeadPulled = 128;

		private const byte Punch = 0;

		private const byte Bullet = 1;

		private const byte NpcBlow = 2;

		private const byte Blast = 3;

		private const byte Object = 4;

		private const byte Vehicle = 5;

		private const byte Fall = 6;

		private const byte Void = 7;

		private const byte NoHand = 255;

		public float maxHealth;

		public float punchMinSpeed;

		public float punchDamagePerSpeed;

		public float punchMin;

		public float punchMax;

		public float punchCooldown;

		public float bulletScale;

		public float ripReach;

		public float ripPull;

		public float ripDamage;

		public float headPull;

		public float headNeedsBelow;

		public float regenDelay;

		public float regenPerSecond;

		public float maxShield;

		public float shieldDelay;

		public float shieldPerSecond;

		public float headScale;

		public float armScale;

		public float legScale;

		public float fallSafeHeight;

		public float fallDamagePerMetre;

		public float blastScale;

		public float limbHealth;

		public float bulletLimb;

		public float bluntLimb;

		public float blastThrow;

		public float blowThrow;

		public float objectMinSpeed;

		public float objectDamagePerSpeed;

		public float objectMax;

		public float rammedPerSpeed;

		public float voidY;

		public float voidRespawnDelay;

		public float fadeOutTime;

		public float fadeInTime;

		public float rideTime;

		public float watchTime;

		public float spawnProtect;

		public float healAfter;

		public float regrowTime;

		public float corpseTime;

		public int maxCorpses;

		public int maxMarks;

		public Vector3 respawnPoint;

		public float respawnYaw;

		public TMP_FontAsset font;

		public static readonly List<GrahamVRSandboxMelee> Melee;

		private static Recorder recorder;

		private static float nextRecorderSearch;

		public static bool TestSpeaking;

		private GrahamVRBtmDismember dis;

		private float protectedUntil;

		private float lastHurt;

		private readonly HandState[] hands;

		private readonly Dictionary<long, float> nextPunch;

		private readonly Dictionary<GrahamVRNetworkPlayer, GameObject> hitboxes;

		private readonly Dictionary<GameObject, Rigidbody> hitBodies;

		private readonly List<GrahamVRNetworkPlayer> gone;

		private readonly Dictionary<GrahamVRForklift, int> forkliftsDone;

		private int hitboxVersion;

		private float nextSlowWork;

		private readonly Dictionary<int, List<Transform>> marks;

		private readonly Dictionary<int, float> nextMark;

		private readonly List<GameObject> corpses;

		private readonly List<Heal> healing;

		private float nextHitboxSync;

		private bool fading;

		private float fadeDeadline;

		public const string PvpKey = "sbxPvp";

		public const int NoThing = -1;

		private float hurtFlash;

		private float nextSelfBlast;

		private readonly HashSet<Rigidbody> selfHit;

		private float fallVy;

		private float fallTop;

		private Vector3 fallPos;

		private bool fallHas;

		private bool falling;

		public float LastDrop;

		private static float nextExit;

		private static Mesh skinNow;

		private static readonly List<Vector3> skinV;

		private static readonly List<Vector3> skinN;

		private bool lastHead;

		private float lastDamage;

		private int fate;

		private byte fateHand;

		private Transform hudRoot;

		private TextMeshPro hpText;

		private TextMeshPro shieldText;

		private TextMeshPro stateText;

		private SpriteRenderer hpFill;

		private SpriteRenderer shieldFill;

		private static Sprite white;

		private const float BarW = 1.7f;

		private TextMeshPro voteText;

		private string voteLine;

		private static readonly Color Red;

		private static readonly Color ShieldBlue;

		private int hudHp;

		private int hudShield;

		private int hudState;

		private readonly List<Number> numbers;

		private int nextNumber;

		private const float NumberLife = 0.9f;

		private readonly Dictionary<GrahamVRNetworkPlayer, Arm[]> arms;

		private readonly List<Collider> solid;

		private readonly Dictionary<int, float> nextBlast;

		private readonly Dictionary<int, float> deadUntil;

		private readonly float[] limbHurt;

		public Vector3 LastShove;

		private readonly Dictionary<long, float> nextObject;

		private readonly List<GrahamVRForklift> forks;

		private int lastBy;

		private int lastNpc;

		private byte lastKind;

		private float lastByAt;

		private GrahamVRGoreRagdoll myCorpse;

		private TextMeshPro noticeText;

		private float noticeUntil;

		[NonSerialized]
		public float DeathRed;

		private float hurtRed;

		private Renderer veil;

		private Material veilMaterial;

		private static readonly int VeilColor;

		public static GrahamVRSandboxCombat Instance { get; private set; }

		public static bool LocalSpeaking
		{
			get
			{
				// Rebuilt from native code (token 0x06000333, RVA 0x312BE30)
				bool flag;
				if (!GrahamVRSandboxCombat.TestSpeaking) {
					if (GrahamVRSandboxCombat.recorder == null) {
						if (!(Time.unscaledTime >= GrahamVRSandboxCombat.nextRecorderSearch)) {
						} else {
							GrahamVRSandboxCombat.nextRecorderSearch = Time.unscaledTime + 2f;
							GrahamVRSandboxCombat.recorder = UnityEngine.Object.FindAnyObjectByType<Recorder>();
						}
					}
					if (GrahamVRSandboxCombat.recorder != null) {
						if (GrahamVRSandboxCombat.recorder.IsCurrentlyTransmitting) {
							flag = GrahamVRSandboxCombat.recorder.VoiceDetection;
							return flag;
						}
					}
					flag = false;
					return flag;
				}
				flag = true;
				return flag;
			}
		}

		public float Health { get; private set; }

		public float Shield { get; private set; }

		public bool Dead { get; private set; }

		public bool Protected
		{
			get
			{
				// Rebuilt from native code (token 0x0600033A, RVA 0x312C06C)
				return Time.time < protectedUntil;
			}
		}

		private static int Me
		{
			get
			{
				// Rebuilt from native code (token 0x0600033B, RVA 0x312C090)
				int num;
				if (PhotonNetwork.LocalPlayer == null) {
					num = -1;
				} else {
					num = PhotonNetwork.LocalPlayer.ActorNumber;
				}
				return num;
			}
		}

		public static bool LocalPvp
		{
			get
			{
				// Rebuilt from native code (token 0x06000347, RVA 0x3132F0C)
				if (PhotonNetwork.LocalPlayer == null) {
					return true;
				}
				return GrahamVRSandboxCombat.PvpOf(PhotonNetwork.LocalPlayer);
			}
			set
			{
				// Rebuilt from native code (token 0x06000348, RVA 0x3132FBC)
				if (PhotonNetwork.LocalPlayer == null) return;
				var hashtable = new ExitGames.Client.Photon.Hashtable();
				hashtable["sbxPvp"] = (object)value;
				PhotonNetwork.LocalPlayer.SetCustomProperties(hashtable, null, null);
			}
		}

		public GrahamVRGoreRagdoll MyCorpse
		{
			get
			{
				// Rebuilt from native code (token 0x0600039D, RVA 0x313EE88)
				return myCorpse;
			}
		}

		private void Awake()
		{
			// Rebuilt from native code (token 0x0600033C, RVA 0x312C114)
			GrahamVRSandboxCombat.Instance = this;
			dis = GetComponent<GrahamVRBtmDismember>();
			Health = maxHealth; Shield = maxShield;
		}

		private void OnEnable()
		{
			// Rebuilt from native code (token 0x0600033D, RVA 0x312C1EC)
			PhotonNetwork.AddCallbackTarget(this);
			for (int local = 0; local < 32; local++) {
				Physics.IgnoreLayerCollision(12, local, ((((ulong)local > (ulong)(8) ? 1 : 0) | (62 >> local)) & 1) != 0);
			}
			GrahamVR.Bots.GrahamVRAi.SkipTarget = new Func<Vector3, bool>(GrahamVRSandboxCombat.NotATarget);
			GrahamVR.Company.GrahamVRExplosionForce.Exploded += OnExploded;
		}

		private void OnDisable()
		{
			// Rebuilt from native code (token 0x0600033E, RVA 0x312C384)
			PhotonNetwork.RemoveCallbackTarget(this);
			GrahamVR.Company.GrahamVRExplosionForce.Exploded -= OnExploded;
			if (GrahamVRSandboxDeathView.Active != null) {
				UnityEngine.Object.Destroy(GrahamVRSandboxDeathView.Active.gameObject);
			}
			DropArms();
			if (veil != null) {
				UnityEngine.Object.Destroy(veil.gameObject);
			}
			for (int local = 0; local < 32; local++) {
				Physics.IgnoreLayerCollision(12, local, false);
			}
			foreach (var current in hitboxes) {
				var value2 = current.Value;
				if (value2 == null) {
					continue;
				}
				UnityEngine.Object.Destroy(value2);
			}
			hitboxes.Clear();
			hitBodies.Clear();
			forkliftsDone.Clear();
			if (fading) {
				GrahamVRScreenFade.InAfterLoad(fadeInTime);
				fading = false;
			}
			GrahamVR.Bots.GrahamVRKill.Immune = false;
			GrahamVR.Bots.GrahamVRAi.SkipTarget = null;
		}

		private void OnDestroy()
		{
			// Rebuilt from native code (token 0x0600033F, RVA 0x312CA58)
			if (GrahamVRSandboxCombat.Instance != this) return;
			GrahamVRSandboxCombat.Instance = null;
		}

		private static void EnsureGoreAssets()
		{
			// Rebuilt from native code (token 0x06000340, RVA 0x312CB84)
			if (GrahamVRGoreFX.A != null) return;
			var gameObject = UnityEngine.Resources.Load<GameObject>("Gore/GoreTubby");
			GrahamVRGoreRagdoll grahamVRGoreRagdoll;
			if (gameObject == null) {
				grahamVRGoreRagdoll = null;
			} else {
				grahamVRGoreRagdoll = gameObject.GetComponent<GrahamVRGoreRagdoll>();
			}
			if (grahamVRGoreRagdoll == null) return;
			if (grahamVRGoreRagdoll.assets == null) return;
			GrahamVRGoreFX.A = grahamVRGoreRagdoll.assets;
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x06000341, RVA 0x312CD3C)
			var nm = GrahamVRNetworkManager.Manager;
			if (nm == null) return;
			if (Time.unscaledTime >= nextHitboxSync) {
				nextHitboxSync = Time.unscaledTime + 0.5f;
				SyncHitboxes(nm);
			}
			foreach (var pair in hitboxes) {
				var p = pair.Key;
				var box = pair.Value;
				if (p == null || box == null || p.Head == null) continue;
				float size = Mathf.Max(p.transform.lossyScale.y, 0.25f);
				if (!Mathf.Approximately(box.transform.localScale.x, size)) {
					box.transform.localScale = Vector3.one * size;
				}
			}
			for (int i = healing.Count - 1; i >= 0; i--) {
				if (Time.time < healing[i].at) continue;
				var heal = healing[i];
				healing.RemoveAt(i);
				if (dis != null) {
					dis.StartRegrow(heal.actor, heal.part, regrowTime);
				}
			}
			if (!Dead && Health < maxHealth && Time.time - lastHurt > regenDelay) {
				Health = Mathf.Min(maxHealth, Health + regenPerSecond * Time.deltaTime);
			}
			if (!Dead && Shield < maxShield && Time.time - lastHurt > shieldDelay) {
				Shield = Mathf.Min(maxShield, Shield + shieldPerSecond * Time.deltaTime);
			}
			UpdateHud();
			UpdateNumbers();
			UpdateVeil();
			if (Time.unscaledTime >= nextSlowWork) {
				nextSlowWork = Time.unscaledTime + 2f;
				SelfHitboxes();
				ForkliftsPassThrough();
			}
			if (fading && Time.unscaledTime > fadeDeadline) {
				GrahamVRScreenFade.InAfterLoad(fadeInTime);
				fading = false;
			}
			var head = GrahamVRLocalPlayer.Head;
			GrahamVR.Bots.GrahamVRKill.Immune = Dead || Protected || (head != null && GrahamVRSandboxSafeZone.Inside(head.position));
			if (!PhotonNetwork.InRoom || Dead || Time.deltaTime <= 0f) {
				hands[0].has = hands[1].has = false;
				return;
			}
			var body = GrahamVRLocalPlayer.Body;
			Vector3 bodyVel = body == null ? Vector3.zero : body.linearVelocity;
			HandUpdate(hands[0], nm.LeftHand, bodyVel, nm);
			HandUpdate(hands[1], nm.RightHand, bodyVel, nm);
		}

		private void SyncHitboxes(GrahamVRNetworkManager nm)
		{
			// Rebuilt from native code (token 0x06000342, RVA 0x312D620)
			gone.Clear();
			foreach (var pair in hitboxes) {
				var p = pair.Key;
				var box = pair.Value;
				if (p == null || box == null || !p.gameObject.activeInHierarchy || !nm.Players.Contains(p) || p.photonView.OwnerActorNr != box.GetComponent<GrahamVRSandboxPlayerHitbox>().actor) {
					gone.Add(p);
				}
			}
			foreach (var p in gone) {
				var box = hitboxes[p];
				if (box != null) {
					hitBodies.Remove(box);
					UnityEngine.Object.Destroy(box);
				}
				hitboxes.Remove(p);
				DropArms(p);
			}
			foreach (var pair in hitboxes) {
				if (pair.Value == null) continue;
				pair.Value.SetActive(!IsDead(pair.Key.photonView.OwnerActorNr));
			}
			foreach (var p in nm.Players) {
				if (p == null || p.photonView == null || p.photonView.IsMine || hitboxes.ContainsKey(p)) continue;
				var box = new GameObject("Sandbox Hitbox") { layer = HitLayer };
				box.transform.position = p.Head == null ? p.transform.position : p.Head.position;
				box.AddComponent<GrahamVRSandboxPlayerHitbox>().actor = p.photonView.OwnerActorNr;
				var rb = box.AddComponent<Rigidbody>();
				rb.isKinematic = true;
				rb.interpolation = RigidbodyInterpolation.None;
				var head = box.AddComponent<SphereCollider>();
				head.radius = 0.2f;
				var torso = box.AddComponent<CapsuleCollider>();
				torso.radius = 0.22f;
				torso.height = 0.95f;
				torso.center = new Vector3(0f, -0.6f, 0f);
				foreach (var own in GrahamVRSandboxCombat.LocalBodyColliders()) {
					Physics.IgnoreCollision(head, own, true);
					Physics.IgnoreCollision(torso, own, true);
				}
				hitboxes[p] = box;
				hitBodies[box] = rb;
				arms[p] = new Arm[] { NewArm(p, true), NewArm(p, false) };
				hitboxVersion++;
			}
		}

		private void FixedUpdate()
		{
			// Rebuilt from native code (token 0x06000343, RVA 0x3131568)
			FallDamage();
			Rigidbody rigidbody = default;
			foreach (var current in hitboxes) {
				var key = current.Key;
				var value2 = current.Value;
				if (key == null) {
					continue;
				}
				if (value2 == null) {
					continue;
				}
				if (key.Head == null) {
					continue;
				}
				if (!hitBodies.TryGetValue(value2, out rigidbody)) {
					continue;
				}
				if (rigidbody == null) {
					continue;
				}
				var grahamVRSandboxPlayerHitbox = value2.GetComponent<GrahamVRSandboxPlayerHitbox>();
				if (grahamVRSandboxPlayerHitbox != null) {
					var position = key.Head.position;
					var position2 = rigidbody.position;
					grahamVRSandboxPlayerHitbox.moving = Mathf.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y))) / Time.fixedDeltaTime;
				}
				rigidbody.MovePosition(key.Head.position);
			}
			MoveArms();
			Ramming();
		}

		private void ForkliftsPassThrough()
		{
			// Rebuilt from native code (token 0x06000344, RVA 0x312F7D0)
			forks.Clear();
			foreach (var fork in UnityEngine.Object.FindObjectsByType<GrahamVRForklift>(FindObjectsSortMode.None)) {
				forks.Add(fork);
				if (hitboxes.Count == 0) continue;
				if (forkliftsDone.TryGetValue(fork, out var done) && done == hitboxVersion) continue;
				forkliftsDone[fork] = hitboxVersion;
				var parts = fork.GetComponentsInChildren<Collider>(true);
				foreach (var pair in hitboxes) {
					if (pair.Value == null) continue;
					foreach (var solidPart in SolidParts(pair.Key)) {
						foreach (var part in parts) {
							if (part != null && !part.isTrigger) {
								Physics.IgnoreCollision(solidPart, part, true);
							}
						}
					}
				}
			}
		}

		private static List<Collider> LocalBodyColliders()
		{
			// Rebuilt from native code (token 0x06000345, RVA 0x3130F60)
			int num;
			var list = new List<Collider>();
			var bodies = GrahamVR.Company.GrahamVRLocalPlayer.Bodies;
			if (!(bodies.Length < 1)) {
				var local = 0;
				var num2 = bodies.Length & 0xFFFFFFFF;
				while (true) {
					var rigidbody = bodies[local];
					if (rigidbody == null) {
						num = local;
					} else {
						var componentsInChildren = rigidbody.GetComponentsInChildren<Collider>(true);
						if (componentsInChildren.Length < 1) {
							num = local;
						} else {
							var local2 = local;
							var local3 = 0;
							var num3 = componentsInChildren.Length & 0xFFFFFFFF;
							while (true) {
								var collider = componentsInChildren[local3];
								if (!(collider == null || collider.isTrigger)) {
									if (!collider.CompareTag("HandTag")) {
										list.Add(collider);
									}
								}
								if (local3 + 1 < (int)componentsInChildren.Length) {
									local3++;
									num3 = componentsInChildren.Length;
									continue;
								}
								break;
							}
							num = local2;
						}
					}
					if (num + 1 < (int)bodies.Length) {
						local = num + 1;
						num2 = bodies.Length;
						continue;
					}
					break;
				}
			}
			return list;
		}

		public static bool PvpOf(Player p)
		{
			// Rebuilt from native code (token 0x06000346, RVA 0x3132E58)
			if (p != null && p.CustomProperties.TryGetValue(PvpKey, out var value) && value is bool on) {
				return on;
			}
			return true;
		}

		private static bool PvpBetween(int a, int b)
		{
			// Rebuilt from native code (token 0x06000349, RVA 0x31330C4)
			bool flag;
			if (PhotonNetwork.InRoom) {
				if (PhotonNetwork.CurrentRoom != null) {
					var player = PhotonNetwork.CurrentRoom.GetPlayer(a, false);
					var player2 = PhotonNetwork.CurrentRoom.GetPlayer(b, false);
					if (!GrahamVRSandboxCombat.PvpOf(player)) {
						flag = false;
						return flag;
					}
					return GrahamVRSandboxCombat.PvpOf(player2);
				}
			}
			flag = true;
			return flag;
		}

		private void HandUpdate(HandState h, Transform hand, Vector3 bodyVel, GrahamVRNetworkManager nm)
		{
			// Rebuilt from native code (token 0x0600034A, RVA 0x312FD9C)
			if (hand == null) {
				h.has = false;
				return;
			}
			Vector3 pos = hand.position;
			if (!h.has) {
				h.lastPos = pos;
				h.has = true;
				return;
			}
			Vector3 raw = (pos - h.lastPos) / Time.deltaTime;
			h.velocity = Vector3.Lerp(h.velocity, raw, 0.5f);
			h.lastPos = pos;
			Vector3 swing = raw - bodyVel;
			float grip = GrahamVRPCInput.Grip(h.node);
			if (h.piece) {
				if (!(grip > 0.55f)) {
					h.piece = false;
					if (dis != null) {
						dis.DropPiece(h.left, Vector3.ClampMagnitude(h.velocity * 1.2f, 9f));
					}
				}
			} else if (h.part2) {
				if (!(grip > 0.55f)) {
					h.part2 = false;
					Vector3 throwVel = Vector3.ClampMagnitude(h.velocity * 1.3f, 12f);
					GrahamVRSandboxHeldPart.LetGo(GrahamVRSandboxCombat.Me, h.left ? 0 : 1, throwVel);
					Send(new object[] { KLetGo, (byte)(h.left ? 0 : 1), throwVel }, ReceiverGroup.Others);
				}
			} else if (h.part < 0) {
				if (grip > 0.55f && !h.gripWas) {
					TryGrabLimb(h, pos, nm);
				}
			} else if (h.other == null) {
				var victim = nm.GetPlayerByActorId(h.victim);
				if (!(grip > 0.55f) || victim == null || h.bone == null || (dis != null && dis.Has(h.victim, h.part))) {
					h.part = -1;
				} else {
					float size = Mathf.Max(victim.transform.lossyScale.y, 0.25f);
					if (Vector3.Distance(pos, h.bone.position) - h.startDist > size * (h.part == 4 ? headPull : ripPull)) {
						Send(new object[] { KRipAsk, h.victim, (byte)h.part, (byte)(h.left ? 0 : 1) }, ReceiverGroup.Others);
						GrahamVRSandboxCombat.Haptic(h.node, 0.8f, 0.12f);
						h.part = -1;
					}
				}
			} else if (!(grip > 0.55f) || h.bone == null) {
				h.part = -1;
				h.other = null;
			} else if (Vector3.Distance(pos, h.bone.position) - h.startDist > (h.part == 4 ? headPull : ripPull)) {
				h.other.Rip(h.part, (pos - h.bone.position).normalized, h.left ? 0 : 1);
				GrahamVRSandboxCombat.Haptic(h.node, 0.8f, 0.12f);
				h.part = -1;
				h.other = null;
			}
			h.gripWas = grip > 0.55f;
			float speed = swing.magnitude;
			if (speed < punchMinSpeed || h.part >= 0 || h.piece || h.part2) return;
			if (GrahamVRSandboxSafeZone.Inside(pos)) return;
			Vector3 point;
			for (int i = 0; i < nm.Players.Count; i++) {
				var p = nm.Players[i];
				if (p == null || p.photonView == null || p.photonView.IsMine || p.Head == null) continue;
				int actor = p.photonView.OwnerActorNr;
				long key = ((long)actor << 1) | (h.left ? 0L : 1L);
				if (IsDead(actor) || (nextPunch.TryGetValue(key, out var next) && Time.time < next)) continue;
				float size = Mathf.Max(p.transform.lossyScale.y, 0.25f);
				Vector3 head = p.Head.position;
				if (!GrahamVRSandboxCombat.Near(pos, head, head, size * 0.2f, out point) && !GrahamVRSandboxCombat.Near(pos, head + Vector3.down * (size * 0.2f), head + Vector3.down * (size * 1.05f), size * 0.24f, out point)) continue;
				nextPunch[key] = Time.time + punchCooldown;
				if (GrahamVRSandboxSafeZone.Inside(head) || !GrahamVRSandboxCombat.PvpBetween(GrahamVRSandboxCombat.Me, actor)) return;
				SendHit(actor, Mathf.Clamp(speed * punchDamagePerSpeed, punchMin, punchMax), point, head, swing.normalized, Punch);
				GrahamVRSandboxCombat.Haptic(h.node, 0.6f, 0.08f);
				return;
			}
			for (int i = 0; i < GrahamVRSandboxCombat.Melee.Count; i++) {
				var melee = GrahamVRSandboxCombat.Melee[i];
				if (melee == null || !melee.Touches(pos, out point)) continue;
				long key = ((long)(100000 + i) << 1) | (h.left ? 0L : 1L);
				if (nextPunch.TryGetValue(key, out var next) && Time.time < next) continue;
				nextPunch[key] = Time.time + punchCooldown;
				melee.Punched(Mathf.Clamp(speed * punchDamagePerSpeed, punchMin, punchMax), point, swing.normalized);
				GrahamVRSandboxCombat.Haptic(h.node, 0.6f, 0.08f);
				return;
			}
		}

		private static float Away(Vector3 p, Vector3 a, Vector3 b)
		{
			// Rebuilt from native code (token 0x0600034B, RVA 0x31342AC)
			var local = ((p.z - a.z) * (b.z - a.z) + ((p.x - a.x) * (b.x - a.x) + (p.y - a.y) * (b.y - a.y))) / ((b.z - a.z) * (b.z - a.z) + ((b.x - a.x) * (b.x - a.x) + (b.y - a.y) * (b.y - a.y)) < 1e-06f ? 1e-06f : (b.z - a.z) * (b.z - a.z) + ((b.x - a.x) * (b.x - a.x) + (b.y - a.y) * (b.y - a.y)));
			return (a.z + (b.z - a.z) * (local < 0 ? 0 : (local > 1f ? 1f : local)) - p.z) * (a.z + (b.z - a.z) * (local < 0 ? 0 : (local > 1f ? 1f : local)) - p.z) + ((a.x + (b.x - a.x) * (local < 0 ? 0 : (local > 1f ? 1f : local)) - p.x) * (a.x + (b.x - a.x) * (local < 0 ? 0 : (local > 1f ? 1f : local)) - p.x) + (a.y + (b.y - a.y) * (local < 0 ? 0 : (local > 1f ? 1f : local)) - p.y) * (a.y + (b.y - a.y) * (local < 0 ? 0 : (local > 1f ? 1f : local)) - p.y));
		}

		private void TryGrabLimb(HandState h, Vector3 pos, GrahamVRNetworkManager nm)
		{
			// Rebuilt from native code (token 0x0600034C, RVA 0x3133368)
			if (dis == null || GrahamVRSandboxSafeZone.Inside(pos)) return;
			float best = float.MaxValue;
			for (int i = 0; i < nm.Players.Count; i++) {
				var p = nm.Players[i];
				if (p == null || p.photonView == null || p.photonView.IsMine || p.Head == null) continue;
				float size = Mathf.Max(p.transform.lossyScale.y, 0.25f);
				if ((p.Head.position - pos).sqrMagnitude > size * size * 4.84f) continue;
				int actor = p.photonView.OwnerActorNr;
				if (dis.RegrowingAny(actor) || !GrahamVRSandboxCombat.PvpBetween(GrahamVRSandboxCombat.Me, actor)) continue;
				for (int part = 0; part < 5; part++) {
					if (dis.Has(actor, part)) continue;
					var bone = GrahamVRBtmDismember.Bone(p.transform, part);
					var grab = GrahamVRBtmDismember.GrabPoint(p.transform, part);
					if (bone == null || !grab.HasValue) continue;
					if (!GrahamVRSandboxCombat.Near(pos, bone.position, grab.Value, size * ripReach, out _)) continue;
					float away = GrahamVRSandboxCombat.Away(pos, bone.position, grab.Value);
					if (away >= best) continue;
					h.victim = actor;
					h.part = part;
					h.bone = bone;
					h.other = null;
					best = away;
					h.startDist = Vector3.Distance(pos, bone.position);
				}
			}
			for (int i = 0; i < GrahamVRSandboxCombat.Melee.Count; i++) {
				var melee = GrahamVRSandboxCombat.Melee[i];
				if (melee == null) continue;
				for (int part = 0; part < 5; part++) {
					var bone = melee.Limb(part);
					if (bone == null || (bone.position - pos).sqrMagnitude > 1f) continue;
					var tip = bone;
					if (part != 4) {
						for (int depth = 0; depth < 2 && tip.childCount > 0; depth++) {
							tip = tip.GetChild(0);
						}
					}
					Vector3 end = part == 4 ? bone.position + Vector3.up * 0.2f : Vector3.Lerp(bone.position, tip.position, 0.75f);
					if (!GrahamVRSandboxCombat.Near(pos, bone.position, end, ripReach, out _)) continue;
					float away = GrahamVRSandboxCombat.Away(pos, bone.position, end);
					if (away >= best) continue;
					h.victim = -1;
					h.part = part;
					h.bone = bone;
					h.other = melee;
					best = away;
					h.startDist = Vector3.Distance(pos, bone.position);
				}
			}
			if (h.part < 0) return;
			GrahamVRSandboxCombat.Haptic(h.node, 0.3f, 0.05f);
		}

		private static bool Near(Vector3 p, Vector3 a, Vector3 b, float radius, out Vector3 point)
		{
			// Rebuilt from native code (token 0x0600034D, RVA 0x3133E20)
			float num;
			if (!((b.z - a.z) * (b.z - a.z) + ((b.x - a.x) * (b.x - a.x) + (b.y - a.y) * (b.y - a.y)) > 1e-06f)) {
				num = 0;
			} else {
				var local = ((p.z - a.z) * (b.z - a.z) + ((p.x - a.x) * (b.x - a.x) + (p.y - a.y) * (b.y - a.y))) / ((b.z - a.z) * (b.z - a.z) + ((b.x - a.x) * (b.x - a.x) + (b.y - a.y) * (b.y - a.y)));
				num = (local < 0 ? 0 : (local > 1f ? 1f : local));
			}
			var local2 = (p.x - (a.x + (b.x - a.x) * num)) * (p.x - (a.x + (b.x - a.x) * num)) + (p.y - (a.y + (b.y - a.y) * num)) * (p.y - (a.y + (b.y - a.y) * num));
			point = new Vector3(a.x + (b.x - a.x) * num + (p.x - (a.x + (b.x - a.x) * num)) * 0.6f, a.y + (b.y - a.y) * num + (p.y - (a.y + (b.y - a.y) * num)) * 0.6f, a.z + (b.z - a.z) * num + (p.z - (a.z + (b.z - a.z) * num)) * 0.6f);
			return (p.z - (a.z + (b.z - a.z) * num)) * (p.z - (a.z + (b.z - a.z) * num)) + local2 <= radius * radius;
		}

		private static void Haptic(XRNode node, float amp, float dur)
		{
			// Rebuilt from native code (token 0x0600034E, RVA 0x313330C)
			var deviceAtXRNode = InputDevices.GetDeviceAtXRNode(node);
			if (!deviceAtXRNode.isValid) return;
			deviceAtXRNode.SendHapticImpulse(0, amp, dur);
		}

		private void Send(object[] data, ReceiverGroup to)
		{
			// Rebuilt from native code (token 0x0600034F, RVA 0x3133208)
			if (!PhotonNetwork.InRoom) return;
			PhotonNetwork.RaiseEvent((byte)0xC0, data, new RaiseEventOptions { Receivers = to }, SendOptions.SendReliable);
		}

		private void SendHit(int victim, float damage, Vector3 point, Vector3 victimHead, Vector3 dir, byte kind, int npc = 0, int with = 0, Vector3 withAt = default(Vector3))
		{
			// Rebuilt from native code (token 0x06000350, RVA 0x3133F10)
			var array = new object[9];
			var obj = (object)(byte)0;
			if (obj != null && obj == null) {
			} else {
				array[0] = obj;
				var obj2 = (object)victim;
				if (obj2 != null && obj2 == null) {
				} else {
					array[1] = obj2;
					var obj3 = (object)damage;
					if (obj3 != null && obj3 == null) {
					} else {
						array[2] = obj3;
						var obj4 = (object)new Vector3(point.x - victimHead.x, point.y - victimHead.y, point.z - victimHead.z);
						if (obj4 != null && obj4 == null) {
						} else {
							array[3] = obj4;
							var obj5 = (object)dir;
							if (obj5 != null && obj5 == null) {
							} else {
								array[4] = obj5;
								var obj6 = (object)kind;
								if (obj6 != null && obj6 == null) {
								} else {
									array[5] = obj6;
									var obj7 = (object)npc;
									if (obj7 != null && obj7 == null) {
									} else {
										array[6] = obj7;
										var obj8 = (object)with;
										if (obj8 != null && obj8 == null) {
										} else {
											array[7] = obj8;
											var obj9 = (object)withAt;
											if (obj9 != null && obj9 == null) {
											} else {
												array[8] = obj9;
												Send(array, ReceiverGroup.All);
												return;
											}
										}
									}
								}
							}
						}
					}
				}
			}
			throw new ArrayTypeMismatchException();
		}

		public void HitPlayer(int actor, float damage, Vector3 point, Vector3 dir, int npcView = 0)
		{
			// Rebuilt from native code (token 0x06000351, RVA 0x313435C)
			GrahamVRNetworkPlayer playerByActorId;
			var manager = GrahamVRNetworkManager.Manager;
			if (manager == null) {
				playerByActorId = null;
			} else {
				playerByActorId = manager.GetPlayerByActorId(actor);
			}
			if (playerByActorId == null) return;
			if (playerByActorId.Head == null) return;
			SendHit(actor, damage, point, playerByActorId.Head.position, dir, (byte)2, npcView, 0, new Vector3(0f, 0f, 0f));
		}

		public void Struck(int actor, float damage, Vector3 point, Vector3 dir, PhotonView weapon)
		{
			// Rebuilt from native code (token 0x06000352, RVA 0x3134534)
			Struck(actor, damage, point, dir, (byte)0, weapon);
		}

		private void Struck(int actor, float damage, Vector3 point, Vector3 dir, byte kind, PhotonView with)
		{
			// Rebuilt from native code (token 0x06000353, RVA 0x3134540)
			var nm = GrahamVRNetworkManager.Manager;
			var p = nm == null ? null : nm.GetPlayerByActorId(actor);
			var head = GrahamVRLocalPlayer.Head;
			if (p == null || p.Head == null || head == null) return;
			if (!GrahamVRSandboxCombat.PvpBetween(GrahamVRSandboxCombat.Me, actor)) return;
			if (GrahamVRSandboxSafeZone.Blocks(head.position, p.Head.position)) return;
			SendHit(actor, Mathf.Min(maxHealth, damage), point, p.Head.position, dir, kind, 0, GrahamVRSandboxCombat.IdOf(with), with != null ? with.transform.InverseTransformPoint(point) : Vector3.zero);
		}

		public static int IdOf(PhotonView v)
		{
			// Rebuilt from native code (token 0x06000354, RVA 0x31348A8)
			int num;
			if (v == null) {
				num = -1;
			} else {
				num = (v.ViewID != 0 ? v.ViewID : -1);
			}
			return num;
		}

		public void Shot(int actor, float amount, Vector3 point)
		{
			// Rebuilt from native code (token 0x06000355, RVA 0x312AD44)
			var nm = GrahamVRNetworkManager.Manager;
			var p = nm == null ? null : nm.GetPlayerByActorId(actor);
			var head = GrahamVRLocalPlayer.Head;
			if (p == null || p.Head == null || head == null) return;
			if (GrahamVRSandboxSafeZone.Blocks(head.position, p.Head.position)) return;
			if (!GrahamVRSandboxCombat.PvpBetween(GrahamVRSandboxCombat.Me, actor)) return;
			if (!GrahamVRExplosionForce.Applying) {
				Vector3 shot = point - head.position;
				SendHit(actor, Mathf.Min(maxHealth, bulletScale * amount), point, p.Head.position, shot.sqrMagnitude > 0.001f ? shot.normalized : Vector3.forward, Bullet);
				return;
			}
			if (nextBlast.TryGetValue(actor, out var next) && Time.time < next) return;
			nextBlast[actor] = Time.time + 0.2f;
			Vector3 chest = p.Head.position + Vector3.down * 0.45f;
			Vector3 toChest = chest - point;
			Vector3 inside = Vector3.ClampMagnitude(toChest, 0.25f);
			SendHit(actor, blastScale * amount, chest - inside, p.Head.position, toChest.sqrMagnitude > 0.001f ? toChest.normalized : Vector3.up, Blast);
		}

		public void OnEvent(EventData e)
		{
			// Rebuilt from native code (token 0x06000356, RVA 0x3134928)
			if (e.Code != CombatEvent) return;
			if (!(e.CustomData is object[] d) || d.Length < 2 || !(d[0] is byte)) return;
			try {
				switch ((byte)d[0]) {
					case KHit:
						if (d.Length < 6) return;
						int npc = d.Length > 6 && d[6] is int view ? view : 0;
						OnHit(e.Sender, (int)d[1], (float)d[2], (Vector3)d[3], (Vector3)d[4], (byte)d[5], npc, d.Length > 8 ? (int)d[7] : -1, d.Length > 8 ? (Vector3)d[8] : Vector3.zero);
						break;
					case KDeath:
						if (d.Length < 8) return;
						OnDeath(e.Sender, (Vector3)d[1], (float)d[2], (Vector3)d[3], (bool)d[4], (int)d[5], (byte)d[6], (int)d[7], d.Length > 8 ? (int)d[8] : 0, d.Length > 9 ? (byte)d[9] : NoHand);
						break;
					case KRipAsk:
						if (d.Length < 4) return;
						OnRipAsk(e.Sender, (int)d[1], (byte)d[2], (byte)d[3]);
						break;
					case KRipped:
						if (d.Length < 4) return;
						OnRipped(e.Sender, (byte)d[1], (int)d[2], (byte)d[3]);
						break;
					case KLetGo:
						if (d.Length < 3) return;
						GrahamVRSandboxHeldPart.LetGo(e.Sender, (byte)d[1], Vector3.ClampMagnitude((Vector3)d[2], 14f));
						break;
				}
			} catch (Exception ex) {
				Debug.LogException(ex);
			}
		}

		private void OnHit(int attacker, int victim, float damage, Vector3 local, Vector3 dir, byte kind, int npc = 0, int with = 0, Vector3 withAt = default(Vector3))
		{
			// Rebuilt from native code (token 0x06000357, RVA 0x3135190)
			var nm = GrahamVRNetworkManager.Manager;
			var p = nm == null ? null : nm.GetPlayerByActorId(victim);
			if (p == null || p.Head == null) return;
			if (float.IsNaN(damage)) return;
			damage = Mathf.Clamp(damage, 0f, maxHealth + maxShield);
			if (local.sqrMagnitude > 9f) return;
			Vector3 head = p.Head.position;
			if (GrahamVRSandboxSafeZone.Inside(p.Head.position)) return;
			if (kind != NpcBlow && !GrahamVRSandboxCombat.PvpBetween(attacker, victim)) return;
			if (dir.sqrMagnitude < 0.001f) {
				dir = Vector3.forward;
			}
			dir.Normalize();
			if (IsDead(victim)) return;
			Vector3 point = local + head;
			if (kind == Bullet) {
				Blood(p, victim, point, dir, Bullet);
			} else {
				GrahamVRSandboxCombat.Beaten(p.ColourObjects, victim, null, point, dir, damage);
				if (kind == NpcBlow) {
					GrahamVRSandboxCombat.FistOfNpc(npc, point, dir, damage);
				} else if (kind == Punch || kind == Object) {
					GrahamVRSandboxCombat.DoneWith(attacker, with, withAt, point, dir, damage);
				}
			}
			float size = Mathf.Max(p.transform.lossyScale.y, 0.25f);
			int limb = LimbAt(p, point, local / size, size);
			float scale = ZoneScale(local / size, out bool headHit);
			if (kind == Blast) {
				scale = 1f;
				headHit = false;
			} else if (limb >= 0) {
				scale = limb > 1 ? legScale : armScale;
				headHit = false;
			}
			if (GrahamVRSandboxCombat.Me == attacker && kind != NpcBlow && GrahamVRSandboxCombat.Me != victim) {
				GrahamVRSandboxCombat.ShowDamage(point, damage * scale, headHit);
			}
			if (GrahamVRSandboxCombat.Me != victim || Dead || Protected) return;
			lastNpc = npc;
			lastKind = kind;
			lastBy = kind != NpcBlow ? attacker : -1;
			lastByAt = Time.time;
			lastHead = headHit;
			lastDamage = damage * scale;
			Shove(kind, damage * scale, dir);
			HurtLimb(limb, damage * scale * (kind == Bullet ? bulletLimb : bluntLimb), kind, dir, attacker);
			Hurt(damage * scale, dir);
		}

		private float ZoneScale(Vector3 fromHead, out bool head)
		{
			// Rebuilt from native code (token 0x06000358, RVA 0x313834C)
			head = fromHead.y > -0.2f;
			float num;
			if (!(fromHead.y > -0.2f)) {
				if (!(fromHead.y < -0.85f)) {
					if (!(Mathf.Sqrt(fromHead.x * fromHead.x + fromHead.z * fromHead.z) > 0.27f)) {
						num = 1f;
					} else {
						num = armScale;
					}
				} else {
					num = legScale;
				}
			} else {
				num = headScale;
			}
			return num;
		}

		private void Hurt(float damage, Vector3 dir)
		{
			// Rebuilt from native code (token 0x06000359, RVA 0x3138BA4)
			if (damage <= 0) return;
			if (Dead) return;
			Health = Health - (damage - (Shield < damage ? Shield : damage));
			Shield = Shield - (Shield < damage ? Shield : damage);
			lastHurt = Time.time;
			hurtFlash = Time.time;
			hurtRed = (hurtRed > ((damage / 120f + 0.12f) < 0.15f ? 0.15f : (damage / 120f + 0.12f > 0.5f ? 0.5f : damage / 120f + 0.12f)) ? hurtRed : ((damage / 120f + 0.12f) < 0.15f ? 0.15f : (damage / 120f + 0.12f > 0.5f ? 0.5f : damage / 120f + 0.12f)));
			GrahamVRSandboxCombat.Haptic(XRNode.LeftHand, 0.5f, 0.1f);
			GrahamVRSandboxCombat.Haptic(XRNode.RightHand, 0.5f, 0.1f);
			if (Health <= 0) {
				Die(dir, false);
			}
		}

		public void SelfDamage(float amount, Vector3 point)
		{
			// Rebuilt from native code (token 0x0600035A, RVA 0x312BB18)
			var head = GrahamVRLocalPlayer.Head;
			if (head == null || Dead || Protected || GrahamVRSandboxSafeZone.Inside(head.position)) return;
			if (Time.time < nextSelfBlast) return;
			nextSelfBlast = Time.time + 0.2f;
			Vector3 away = head.position - point;
			lastBy = GrahamVRSandboxCombat.Me;
			lastNpc = 0;
			lastKind = Blast;
			lastByAt = Time.time;
			lastHead = false;
			float damage = blastScale * amount;
			lastDamage = damage;
			Vector3 dir = away.sqrMagnitude > 0.001f ? away.normalized : Vector3.up;
			HurtLimb(-1, damage, Blast, dir, GrahamVRSandboxCombat.Me);
			Hurt(damage, dir);
		}

		private void SelfHitboxes()
		{
			// Rebuilt from native code (token 0x0600035B, RVA 0x312F658)
			var bodies = GrahamVR.Company.GrahamVRLocalPlayer.Bodies;
			if (bodies.Length < 1) return;
			var local = 0;
			var num = bodies.Length & 0xFFFFFFFF;
			while (true) {
				var rigidbody = bodies[local];
				if (rigidbody != null) {
					if (selfHit.Add(rigidbody)) {
						if (rigidbody.GetComponent<GrahamVRSandboxSelfHit>() == null) {
							rigidbody.gameObject.AddComponent<GrahamVRSandboxSelfHit>();
						}
					}
				}
				if (local + 1 < (int)bodies.Length) {
					local++;
					num = bodies.Length;
					continue;
				}
				break;
			}
		}

		private void FallDamage()
		{
			// Rebuilt from native code (token 0x0600035C, RVA 0x3131984)
			var body = GrahamVRLocalPlayer.Body;
			if (body == null) {
				fallHas = false;
				falling = false;
				return;
			}
			Vector3 pos = body.transform.position;
			if (!Dead && pos.y < voidY) {
				Blame(Void);
				Die(Vector3.down, true);
				return;
			}
			float vy = fallHas && Time.fixedDeltaTime > 0f ? (pos.y - fallPos.y) / Time.fixedDeltaTime : 0f;
			if (!fallHas || (pos - fallPos).sqrMagnitude > 4f || body.isKinematic) {
				falling = false;
				vy = 0f;
			} else if (!falling && vy < -2.5f) {
				falling = true;
				fallTop = fallPos.y;
			} else if (falling && vy > -0.6f) {
				falling = false;
				float drop = fallTop - pos.y;
				LastDrop = drop;
				if (!Dead && !Protected && drop > fallSafeHeight && !GrahamVRSandboxSafeZone.Inside(pos)) {
					Blame(Fall);
					Hurt((drop - fallSafeHeight) * fallDamagePerMetre, Vector3.down);
				}
			}
			fallVy = vy;
			fallPos = pos;
			fallHas = true;
		}

		private void Blood(GrahamVRNetworkPlayer p, int victim, Vector3 point, Vector3 dir, byte kind)
		{
			// Rebuilt from native code (token 0x0600035D, RVA 0x3136A40)
			int num;
			var num2 = 0f;
			if (!nextMark.TryGetValue(victim, out num2) || !(Time.time < num2)) {
				nextMark[victim] = Time.time + 0.12f;
				num = 0;
			} else {
				num = 1;
			}
			List<Transform> list = default;
			if (!marks.TryGetValue(victim, out list)) {
				var dictionary = marks;
				var list2 = new List<Transform>();
				list = list2;
				dictionary[victim] = list2;
			}
			List<SkinnedMeshRenderer> colourObjects;
			if ((num & (1L << 0)) == 0) {
				colourObjects = p.ColourObjects;
			} else {
				colourObjects = null;
			}
			GrahamVRSandboxCombat.BloodOn(colourObjects, list, point, dir, ((kind & 0xFF) == 1), maxMarks, false);
		}

		private static float Bad(float damage)
		{
			// Rebuilt from native code (token 0x0600035E, RVA 0x3139D90)
			return ((((damage + -4f) / 46f) < 0 ? 0 : ((damage + -4f) / 46f > 1f ? 1f : (damage + -4f) / 46f)) < 0 ? 0 : (((damage + -4f) / 46f) < 0 ? 0 : ((damage + -4f) / 46f > 1f ? 1f : (damage + -4f) / 46f))) * 0.65f + 0.35f;
		}

		public static void Beaten(IList<SkinnedMeshRenderer> skins, int actor, Transform npc, Vector3 point, Vector3 dir, float damage)
		{
			// Rebuilt from native code (token 0x0600035F, RVA 0x3136C74)
			GrahamVRSandboxCombat.EnsureGoreAssets();
			var a = GrahamVRGoreFX.A;
			if (a == null) return;
			if (GrahamVRSandboxCombat.Instance == null) return;
			var local3 = ((((damage + -4f) / 46f) < 0 ? 0 : ((damage + -4f) / 46f > 1f ? 1f : (damage + -4f) / 46f)) < 0 ? 0 : (((damage + -4f) / 46f) < 0 ? 0 : ((damage + -4f) / 46f > 1f ? 1f : (damage + -4f) / 46f))) * 0.65f;
			var local4 = (dir.x + Vector3.up.x * 0.25f) * (dir.x + Vector3.up.x * 0.25f) + (dir.y + Vector3.up.y * 0.25f) * (dir.y + Vector3.up.y * 0.25f);
			float x;
			float y;
			float z;
			if (!(Mathf.Sqrt((dir.z + Vector3.up.z * 0.25f) * (dir.z + Vector3.up.z * 0.25f) + local4) > 1e-05f)) {
				x = Vector3.zero.x;
				y = Vector3.zero.y;
				z = Vector3.zero.z;
			} else {
				var local5 = (dir.x + Vector3.up.x * 0.25f) / Mathf.Sqrt((dir.z + Vector3.up.z * 0.25f) * (dir.z + Vector3.up.z * 0.25f) + local4);
				var local6 = (dir.y + Vector3.up.y * 0.25f) / Mathf.Sqrt((dir.z + Vector3.up.z * 0.25f) * (dir.z + Vector3.up.z * 0.25f) + local4);
				var local7 = (dir.z + Vector3.up.z * 0.25f) / Mathf.Sqrt((dir.z + Vector3.up.z * 0.25f) * (dir.z + Vector3.up.z * 0.25f) + local4);
				x = local5;
				y = local6;
				z = local7;
			}
			var num6 = (double)(((local3 + 0.35f) < 0 ? 0 : (local3 + 0.35f > 1f ? 1f : local3 + 0.35f)) * 58f + 12f);
			var num7 = System.Math.Truncate(num6);
			var num8 = num6 - System.Math.Truncate(num6);
			double local;
			double num;
			if (((local3 + 0.35f) < 0 ? 0 : (local3 + 0.35f > 1f ? 1f : local3 + 0.35f)) * 58f + 12f >= 0) {
				if (num8 != 0.5) {
					num = System.Math.Floor((double)(((local3 + 0.35f) < 0 ? 0 : (local3 + 0.35f > 1f ? 1f : local3 + 0.35f)) * 58f + 12f) + 0.5);
					GrahamVRGoreFX.Burst(point, new Vector3(x, y, z), (num == double.PositiveInfinity ? -0x80000000 : (int)num), ((local3 + 0.35f) < 0 ? 0 : (local3 + 0.35f > 1f ? 1f : local3 + 0.35f)) * 0.90000004f + 0.7f, null);
				} else {
					local = 1.0;
					num = (((long)num7 & 1) == 0 ? num7 : num7 + local);
					GrahamVRGoreFX.Burst(point, new Vector3(x, y, z), (num == double.PositiveInfinity ? -0x80000000 : (int)num), ((local3 + 0.35f) < 0 ? 0 : (local3 + 0.35f > 1f ? 1f : local3 + 0.35f)) * 0.90000004f + 0.7f, null);
				}
			} else if (num8 != -0.5) {
				num = System.Math.Ceiling((double)(((local3 + 0.35f) < 0 ? 0 : (local3 + 0.35f > 1f ? 1f : local3 + 0.35f)) * 58f + 12f) + -0.5);
				GrahamVRGoreFX.Burst(point, new Vector3(x, y, z), (num == double.PositiveInfinity ? -0x80000000 : (int)num), ((local3 + 0.35f) < 0 ? 0 : (local3 + 0.35f > 1f ? 1f : local3 + 0.35f)) * 0.90000004f + 0.7f, null);
			} else {
				local = -1.0;
				num = (((long)num7 & 1) == 0 ? num7 : num7 + local);
				GrahamVRGoreFX.Burst(point, new Vector3(x, y, z), (num == double.PositiveInfinity ? -0x80000000 : (int)num), ((local3 + 0.35f) < 0 ? 0 : (local3 + 0.35f > 1f ? 1f : local3 + 0.35f)) * 0.90000004f + 0.7f, null);
			}
			var local8 = (Vector3.up.x * 0.4f - dir.x) * (Vector3.up.x * 0.4f - dir.x) + (Vector3.up.y * 0.4f - dir.y) * (Vector3.up.y * 0.4f - dir.y);
			float z_2;
			float x_2;
			float y_2;
			if (!(Mathf.Sqrt((Vector3.up.z * 0.4f - dir.z) * (Vector3.up.z * 0.4f - dir.z) + local8) > 1e-05f)) {
				z_2 = Vector3.zero.z;
				x_2 = Vector3.zero.x;
				y_2 = Vector3.zero.y;
			} else {
				var local9 = (Vector3.up.x * 0.4f - dir.x) / Mathf.Sqrt((Vector3.up.z * 0.4f - dir.z) * (Vector3.up.z * 0.4f - dir.z) + local8);
				var local10 = (Vector3.up.y * 0.4f - dir.y) / Mathf.Sqrt((Vector3.up.z * 0.4f - dir.z) * (Vector3.up.z * 0.4f - dir.z) + local8);
				z_2 = (Vector3.up.z * 0.4f - dir.z) / Mathf.Sqrt((Vector3.up.z * 0.4f - dir.z) * (Vector3.up.z * 0.4f - dir.z) + local8);
				x_2 = local9;
				y_2 = local10;
			}
			var num9 = (double)(((local3 + 0.35f) < 0 ? 0 : (local3 + 0.35f > 1f ? 1f : local3 + 0.35f)) * 15f + 3f);
			num7 = System.Math.Truncate(num9);
			var num10 = num9 - System.Math.Truncate(num9);
			double local2;
			double num2;
			if (((local3 + 0.35f) < 0 ? 0 : (local3 + 0.35f > 1f ? 1f : local3 + 0.35f)) * 15f + 3f >= 0) {
				if (num10 != 0.5) {
					num2 = System.Math.Floor((double)(((local3 + 0.35f) < 0 ? 0 : (local3 + 0.35f > 1f ? 1f : local3 + 0.35f)) * 15f + 3f) + 0.5);
				} else {
					local2 = 1.0;
					num2 = (((long)num7 & 1) == 0 ? num7 : num7 + local2);
				}
			} else if (num10 != -0.5) {
				num2 = System.Math.Ceiling((double)(((local3 + 0.35f) < 0 ? 0 : (local3 + 0.35f > 1f ? 1f : local3 + 0.35f)) * 15f + 3f) + -0.5);
			} else {
				local2 = -1.0;
				num2 = (((long)num7 & 1) == 0 ? num7 : num7 + local2);
			}
			GrahamVRGoreFX.Burst(point, new Vector3(x_2, y_2, z_2), (num2 == double.PositiveInfinity ? -0x80000000 : (int)num2), 0.6f, null);
			GrahamVRGoreFX.Sound(a.splat, point, ((local3 + 0.35f) < 0 ? 0 : (local3 + 0.35f > 1f ? 1f : local3 + 0.35f)) * 0.5f + 0.5f, 0.08f, 14f);
			if (!(local3 + 0.35f > 0.7f)) {
				if (skins == null) return;
				if (skins.Count < 1) return;
				GrahamVRSandboxCombat.Instance.StartCoroutine(GrahamVRSandboxCombat.Bruise(skins, actor, npc, point, dir, local3 + 0.35f));
				return;
			}
			GrahamVRGoreFX.Sound(a.bone_, point, 0.7f, 0.08f, 14f);
			var local11 = Vector3.up.z * Vector3.up.z + (Vector3.up.x * Vector3.up.x + Vector3.up.y * Vector3.up.y);
			float num3;
			float num4;
			float num5;
			if (!(local11 < Mathf.Epsilon)) {
				num3 = dir.z - Vector3.up.z * (dir.z * Vector3.up.z + (dir.x * Vector3.up.x + dir.y * Vector3.up.y)) / local11;
				num4 = dir.x - Vector3.up.x * (dir.z * Vector3.up.z + (dir.x * Vector3.up.x + dir.y * Vector3.up.y)) / local11;
				num5 = dir.y - Vector3.up.y * (dir.z * Vector3.up.z + (dir.x * Vector3.up.x + dir.y * Vector3.up.y)) / local11;
			} else {
				num3 = dir.z;
				num4 = dir.x;
				num5 = dir.y;
			}
			var num11 = UnityEngine.Random.Range(0.3f, 0.9f);
			if (!GrahamVRGoreFX.Floor(new Vector3(point.x + num4 * num11, point.y + num5 * num11, point.z + num3 * num11), out var raycastHit)) {
				if (skins == null) return;
				if (skins.Count < 1) return;
				GrahamVRSandboxCombat.Instance.StartCoroutine(GrahamVRSandboxCombat.Bruise(skins, actor, npc, point, dir, local3 + 0.35f));
				return;
			}
			GrahamVRGoreFX.Decal(raycastHit.point, raycastHit.normal, UnityEngine.Random.Range(0.12f, 0.28f), false, new Vector3(dir.x * 4f, dir.y * 4f, dir.z * 4f));
			if (skins == null) return;
			if (skins.Count < 1) return;
			GrahamVRSandboxCombat.Instance.StartCoroutine(GrahamVRSandboxCombat.Bruise(skins, actor, npc, point, dir, local3 + 0.35f));
		}

		private static IEnumerator Bruise(IList<SkinnedMeshRenderer> skins, int actor, Transform npc, Vector3 point, Vector3 dir, float bad)
		{
			// Rebuilt from native code (token 0x06000360, RVA 0x3139DE0)
			// Iterator rebuilt from _Bruise_d__161.MoveNext.
			Vector3 vector3 = default;
			Vector3 vector32 = default;
			Transform transform = default;
			if (npc == null) {
				yield return new WaitForEndOfFrame();
			}
			if (GrahamVRSandboxCombat.SkinAt(skins, point, 0.4f, out vector32, out vector3, out transform)) {
				var transform2 = GrahamVRSandboxCombat.BoneAt(skins, vector32, transform);
				transform = transform2;
				if (npc == null) {
					GrahamVRSandboxStains.OnPlayer(actor, transform2, vector32, dir, bad, true);
				} else {
					GrahamVRSandboxStains.OnBody(npc, transform2, vector32, dir, bad, true);
				}
			}
		}

		public static void DoneWith(int attacker, int with, Vector3 withAt, Vector3 point, Vector3 dir, float damage)
		{
			// Rebuilt from native code (token 0x06000361, RVA 0x3137814)
			if (with == -1) return;
			if (with != 0) {
				var view = PhotonView.Find(with);
				if (view == null || !(withAt.sqrMagnitude < 25f)) return;
				GrahamVRSandboxStains.OnThing(view.transform, view.transform.TransformPoint(withAt), dir, Mathf.Lerp(0.35f, 1f, Mathf.InverseLerp(4f, 50f, damage)));
				return;
			}
			var nm = GrahamVRNetworkManager.Manager;
			var p = nm == null ? null : nm.GetPlayerByActorId(attacker);
			if (p == null || p.LeftHand == null || p.RightHand == null) return;
			float left = (p.LeftHand.position - point).sqrMagnitude;
			float right = (p.RightHand.position - point).sqrMagnitude;
			Transform fist = null;
			foreach (var skin in p.ColourObjects) {
				if (skin == null || !skin.enabled || !skin.gameObject.activeInHierarchy) continue;
				foreach (var bone in skin.bones) {
					if (bone != null && bone.name == (left < right ? "hand.L" : "hand.R")) {
						fist = bone;
						break;
					}
				}
				if (fist != null) break;
			}
			GrahamVRSandboxCombat.Fist(fist, dir, (b, at) => GrahamVRSandboxStains.OnPlayer(attacker, b, at, dir, GrahamVRSandboxCombat.Bad(damage) * 0.7f, false));
		}

		private static void FistOfNpc(int view, Vector3 point, Vector3 dir, float damage)
		{
			// Rebuilt from native code (token 0x06000362, RVA 0x31375E8)
			PhotonView photonView;
			GrahamVRSandboxNpc npc = default;
			if (view < 1) {
				photonView = null;
			} else {
				photonView = PhotonView.Find(view);
			}
			GrahamVRSandboxNpc grahamVRSandboxNpc;
			if (photonView == null) {
				grahamVRSandboxNpc = null;
			} else {
				grahamVRSandboxNpc = photonView.GetComponent<GrahamVRSandboxNpc>();
			}
			npc = grahamVRSandboxNpc;
			if (npc == null) return;
			if (!npc.Dead) {
				var transform = npc.Fist(point);
				var x = dir.x;
				var y = dir.y;
				var z = dir.z;
				GrahamVRSandboxCombat.Fist(transform, new Vector3(x, y, z), (b, at) => {
					var transform = npc.transform;
					var x = dir.x;
					var y = dir.y;
					var z = dir.z;
					var num = GrahamVRSandboxCombat.Bad(damage);
					GrahamVRSandboxStains.OnBody(transform, b, at, new Vector3(x, y, z), num * 0.7f, false);
				});
			}
		}

		private static void Fist(Transform bone, Vector3 dir, Action<Transform, Vector3> stain)
		{
			// Rebuilt from native code (token 0x06000363, RVA 0x3139EC4)
			if (bone == null) return;
			Vector3 along = bone.childCount > 0 ? bone.GetChild(0).position - bone.position : Vector3.zero;
			stain(bone, along + bone.position + dir * 0.03f);
		}

		public static void BloodOn(IList<SkinnedMeshRenderer> skins, List<Transform> marks, Vector3 point, Vector3 dir, bool bullet, int maxMarks, bool atOnce = false)
		{
			// Rebuilt from native code (token 0x06000364, RVA 0x313961C)
			GrahamVRSandboxCombat.EnsureGoreAssets();
			if (GrahamVRGoreFX.A == null) return;
			if (bullet) {
				GrahamVRGoreFX.Burst(point, -dir, 22, 1.3f);
				if (Time.time >= GrahamVRSandboxCombat.nextExit) {
					GrahamVRSandboxCombat.nextExit = Time.time + 0.09f;
					GrahamVRGoreFX.Burst(point + dir * 0.24f, dir, 34, 1.9f);
					Vector3 spray = (dir + UnityEngine.Random.insideUnitSphere * 0.22f).normalized;
					if (Physics.Raycast(point + dir * 0.35f, spray, out var hit, 4f, 1, QueryTriggerInteraction.Ignore) && hit.rigidbody == null) {
						GrahamVRGoreFX.Decal(hit.point, hit.normal, UnityEngine.Random.Range(0.18f, 0.42f), false, spray * 6f);
					} else if (GrahamVRGoreFX.Floor(point + dir * UnityEngine.Random.Range(0.3f, 1.2f), out hit)) {
						GrahamVRGoreFX.Decal(hit.point, hit.normal, UnityEngine.Random.Range(0.15f, 0.35f), false, dir * 4f);
					}
					if (UnityEngine.Random.value < 0.35f) {
						GrahamVRGoreFX.Sound(GrahamVRGoreFX.A.squelch, point, 0.6f);
					}
				}
			} else {
				GrahamVRGoreFX.Burst(point, dir, 14, 0.9f);
				GrahamVRGoreFX.Sound(GrahamVRGoreFX.A.splat, point, 0.7f);
			}
			if (skins == null || marks == null || skins.Count == 0 || GrahamVRSandboxCombat.Instance == null) return;
			GrahamVRSandboxCombat.Instance.StartCoroutine(GrahamVRSandboxCombat.Mark(skins, marks, point, maxMarks, atOnce));
		}

		private static IEnumerator Mark(IList<SkinnedMeshRenderer> skins, List<Transform> marks, Vector3 point, int maxMarks, bool atOnce)
		{
			// Rebuilt from native code (token 0x06000365, RVA 0x313A058)
			if (!atOnce) {
				yield return new WaitForEndOfFrame();
			}
			if (!GrahamVRSandboxCombat.SkinAt(skins, point, 0.35f, out var pos, out var normal, out var bone) || bone == null) yield break;
			var hole = GrahamVRGoreFX.BulletHole(GrahamVRSandboxCombat.BoneAt(skins, pos, bone), pos, normal, UnityEngine.Random.Range(0, 3) * 0.008f + 0.024f, UnityEngine.Random.Range(0, 4));
			if (hole == null) yield break;
			marks.RemoveAll(m => m == null);
			marks.Add(hole);
			while (marks.Count > maxMarks) {
				if (marks[0] != null) {
					UnityEngine.Object.Destroy(marks[0].gameObject);
				}
				marks.RemoveAt(0);
			}
		}

		public static bool SkinAt(IList<SkinnedMeshRenderer> skins, Vector3 point, float reach, out Vector3 pos, out Vector3 normal, out Transform bone)
		{
			// Rebuilt from native code (token 0x06000366, RVA 0x313A128)
			pos = point;
			normal = Vector3.up;
			bone = null;
			if (GrahamVRSandboxCombat.skinNow == null) {
				GrahamVRSandboxCombat.skinNow = new Mesh { name = "Sandbox skin" };
			}
			float best = reach * reach;
			for (int i = 0; i < skins.Count; i++) {
				var skin = skins[i];
				if (skin == null || !skin.enabled || !skin.gameObject.activeInHierarchy || skin.sharedMesh == null || skin.name.Contains("_LOD")) continue;
				if (skin.bounds.SqrDistance(point) > best) continue;
				skin.BakeMesh(GrahamVRSandboxCombat.skinNow, true);
				GrahamVRSandboxCombat.skinNow.GetVertices(GrahamVRSandboxCombat.skinV);
				GrahamVRSandboxCombat.skinNow.GetNormals(GrahamVRSandboxCombat.skinN);
				Matrix4x4 world = skin.transform.localToWorldMatrix;
				int nearest = -1;
				for (int v = 0; v < GrahamVRSandboxCombat.skinV.Count; v++) {
					float d = (world.MultiplyPoint3x4(GrahamVRSandboxCombat.skinV[v]) - point).sqrMagnitude;
					if (d < best) {
						best = d;
						nearest = v;
					}
				}
				if (nearest < 0) continue;
				pos = world.MultiplyPoint3x4(GrahamVRSandboxCombat.skinV[nearest]);
				if (GrahamVRSandboxCombat.skinN.Count != GrahamVRSandboxCombat.skinV.Count) {
					normal = (pos - skin.bounds.center).normalized;
				} else {
					normal = world.inverse.transpose.MultiplyVector(GrahamVRSandboxCombat.skinN[nearest]).normalized;
				}
				bone = skin.rootBone;
			}
			return bone != null;
		}

		private static Transform BoneAt(IList<SkinnedMeshRenderer> skins, Vector3 pos, Transform otherwise)
		{
			// Rebuilt from native code (token 0x06000367, RVA 0x313A920)
			Transform best = otherwise;
			float bestScore = float.MaxValue;
			for (int i = 0; i < skins.Count; i++) {
				var skin = skins[i];
				if (skin == null || !skin.enabled || !skin.gameObject.activeInHierarchy) continue;
				foreach (var bone in skin.bones) {
					if (bone == null || bone.lossyScale.x < 0.01f) continue;
					float slack = bone.name.StartsWith("Bone") ? 0.16f : 0.06f;
					float dist = Vector3.Distance(bone.position, pos);
					for (int c = 0; c < bone.childCount; c++) {
						Vector3 seg = bone.GetChild(c).position - bone.position;
						float len2 = seg.sqrMagnitude;
						if (len2 < 1e-06f || len2 > 0.5f) continue;
						float t = Mathf.Clamp01(Vector3.Dot(seg, pos - bone.position) / len2);
						dist = Mathf.Min(dist, Vector3.Distance(bone.position + seg * t, pos));
					}
					if (dist - slack < bestScore) {
						best = bone;
						bestScore = dist - slack;
					}
				}
				if (best != otherwise) return best;
			}
			return best;
		}

		private void ClearMarks(int actor)
		{
			// Rebuilt from native code (token 0x06000368, RVA 0x313AE5C)
			if (!marks.TryGetValue(actor, out var list)) return;
			foreach (var mark in list) {
				if (mark != null) {
					UnityEngine.Object.Destroy(mark.gameObject);
				}
			}
			list.Clear();
		}

		private void OnRipAsk(int attacker, int victim, byte part, byte hand)
		{
			// Rebuilt from native code (token 0x06000369, RVA 0x3136230)
			if (GrahamVRSandboxCombat.Me != victim || Dead || Protected || dis == null || hand > 1) return;
			if (!GrahamVRSandboxCombat.PvpBetween(attacker, GrahamVRSandboxCombat.Me) || part > 4) return;
			if (part != 4 && (dis.Has(GrahamVRSandboxCombat.Me, part) || dis.RegrowingAny(GrahamVRSandboxCombat.Me))) return;
			var nm = GrahamVRNetworkManager.Manager;
			var p = nm == null ? null : nm.GetPlayerByActorId(attacker);
			var head = GrahamVRLocalPlayer.Head;
			if (p == null || p.Head == null || head == null) return;
			if (GrahamVRSandboxSafeZone.Blocks(p.Head.position, head.position)) return;
			if ((p.Head.position - head.position).sqrMagnitude > 16f) return;
			if (part != 4) {
				Send(new object[] { KRipped, part, attacker, hand }, ReceiverGroup.All);
				lastBy = attacker;
				lastNpc = 0;
				lastKind = Punch;
				lastByAt = Time.time;
				Hurt(ripDamage, (head.position - p.Head.position).normalized);
				return;
			}
			PullHead(attacker, hand, (p.Head.position - head.position).normalized);
		}

		private void PullHead(int attacker, byte hand, Vector3 dir)
		{
			// Rebuilt from native code (token 0x0600036A, RVA 0x313B074)
			lastBy = attacker;
			lastNpc = 0;
			lastKind = (byte)0;
			lastByAt = Time.time;
			lastHead = false;
			lastDamage = 0f;
			if (!(!(Health + Shield > ((maxHealth + maxShield) * headNeedsBelow)))) {
				Hurt(ripDamage, dir);
				if (!Dead) return;
			}
			fate = 0x80;
			fateHand = hand;
			Die(dir, false);
		}

		private int Fate()
		{
			// Rebuilt from native code (token 0x0600036B, RVA 0x313B144)
			int num;
			if (!(Time.time - lastByAt > 1f)) {
				if (lastKind == 5) {
					if (lastDamage > 60f) {
						num = 64;
						return num;
					}
					if (lastHead) {
						if (!(lastDamage >= 32f)) {
							num = 0;
							return num;
						}
					} else {
						num = 0;
						return num;
					}
				} else if (lastKind != 3) {
					if (!lastHead) {
						num = 0;
						return num;
					}
					if (!(lastKind == 1)) {
						if (!(lastDamage >= 32f)) {
							num = 0;
							return num;
						}
					}
				} else {
					if (!(lastDamage > 150f)) {
						if (!(lastDamage > 90f)) {
							num = 0;
							return num;
						}
						num = 64;
						return num;
					}
					num = 80;
					return num;
				}
				if (!(UnityEngine.Random.value < 0.5f)) {
					num = 16;
					return num;
				}
				num = 32;
				return num;
			}
			num = 0;
			return num;
		}

		public void Took(Rigidbody part, int actor, int hand)
		{
			// Rebuilt from native code (token 0x0600036C, RVA 0x313B220)
			var flag = part == null;
			if (hand > 1) return;
			if (flag) return;
			GrahamVRSandboxHeldPart.Hold(part, actor, hand);
			if (GrahamVRSandboxCombat.Me != actor) return;
			hands[(int)hand].part2 = true;
		}

		private void OnRipped(int victim, byte part, int attacker, byte hand)
		{
			// Rebuilt from native code (token 0x0600036D, RVA 0x31367A4)
			if (dis == null || part > 3) return;
			if (hand >= 2 && hand != NoHand) return;
			if (!dis.SandboxRip(victim, part, attacker, hand != NoHand ? hand : -1)) return;
			if (hand <= 1 && GrahamVRSandboxCombat.Me == attacker) {
				hands[hand].piece = true;
			}
			float at = Time.time + Mathf.Max(0f, healAfter - regrowTime);
			for (int i = 0; i < healing.Count; i++) {
				if (healing[i].actor == victim) {
					var heal = healing[i];
					heal.at = at;
					healing[i] = heal;
				}
			}
			healing.Add(new Heal { actor = victim, part = part, at = at });
		}

		private void Die(Vector3 dir)
		{
			// Rebuilt from native code (token 0x0600036E, RVA 0x3138CF8)
			Die(dir, false);
		}

		private void Die(Vector3 dir, bool intoVoid)
		{
			// Rebuilt from native code (token 0x0600036F, RVA 0x3138D60)
			if (Dead) return;
			Health = 0f;
			Shield = 0f;
			falling = false;
			Dead = true;
			GrahamVRForklift.ForceLocalExit();
			var head = GrahamVRLocalPlayer.Head;
			var body = GrahamVRLocalPlayer.Body;
			Vector3 feet = body != null ? body.position : head != null ? head.position + Vector3.down * 1.5f : Vector3.zero;
			if (head != null) {
				feet = Physics.Raycast(head.position, Vector3.down, out var ground, 3f, 1, QueryTriggerInteraction.Ignore)
					? new Vector3(head.position.x, ground.point.y + 0.02f, head.position.z)
					: new Vector3(head.position.x, Mathf.Min(feet.y, head.position.y - 0.5f), head.position.z);
			}
			float yaw = head != null ? head.eulerAngles.y : 0f;
			int by = Time.time - lastByAt < 6f ? lastBy : 0;
			int npc = Time.time - lastByAt < 6f ? lastNpc : 0;
			float push = lastKind == Blast ? 3.2f : lastKind == Vehicle ? 2.6f : lastKind == Bullet ? 0.9f : 1.5f;
			for (int i = 0; i < limbHurt.Length; i++) {
				limbHurt[i] = 0f;
			}
			int how = fate != 0 ? fate : intoVoid ? 0 : Fate();
			byte into = fate != 0 ? fateHand : NoHand;
			fate = 0;
			fateHand = NoHand;
			if (!PhotonNetwork.InRoom) {
				OnDeath(GrahamVRSandboxCombat.Me, feet, yaw, dir * push, intoVoid, by, lastKind, npc, how, into);
			} else {
				Send(new object[] { KDeath, feet, yaw, dir * push, intoVoid, by, lastKind, npc, how, into }, ReceiverGroup.All);
			}
			StartCoroutine(Respawn(intoVoid, by, npc));
		}

		private float DeathSeconds(bool intoVoid)
		{
			// Rebuilt from native code (token 0x06000370, RVA 0x313B3DC)
			float num;
			float local;
			if (!intoVoid) {
				num = rideTime + watchTime;
				local = 0.64f;
			} else {
				num = voidRespawnDelay;
				local = 0.6f;
			}
			return num + local + fadeOutTime + 0.15f;
		}

		private IEnumerator Respawn(bool intoVoid, int by, int npc)
		{
			// Rebuilt from native code (token 0x06000371, RVA 0x313B340)
			float wait = Time.time + 0.5f;
			while (myCorpse == null && Time.time < wait) {
				yield return null;
			}
			GrahamVRSandboxDeathView death = null;
			if (myCorpse != null) {
				var ride = (myCorpse.head == null || myCorpse.head.root == null ? (Component)myCorpse : myCorpse.head.root).transform;
				var corpse = (myCorpse.pelvis == null ? (Component)myCorpse : myCorpse.pelvis).transform;
				death = GrahamVRSandboxDeathView.Begin(ride, corpse, () => KillerHead(by, npc), DeathLine(by, npc), font, intoVoid ? 60f : rideTime, intoVoid ? 0f : watchTime);
			}
			yield return new WaitForSeconds((intoVoid ? voidRespawnDelay : rideTime + watchTime) + (intoVoid ? 0.6f : 0.64f));
			fading = true;
			fadeDeadline = Time.unscaledTime + fadeOutTime + 4f;
			GrahamVRScreenFade.Out(fadeOutTime);
			yield return new WaitForSecondsRealtime(fadeOutTime + 0.05f);
			DeathRed = 0f;
			hurtRed = 0f;
			if (death != null) {
				yield return death.End(respawnPoint, respawnYaw);
			} else {
				GrahamVRLocalPlayer.TeleportTo(respawnPoint, Quaternion.Euler(0f, respawnYaw, 0f));
				GrahamVRLocalPlayer.SetVelocity(Vector3.zero);
			}
			myCorpse = null;
			Dead = false;
			Health = maxHealth;
			Shield = maxShield;
			fallHas = false;
			falling = false;
			lastByAt = -100f;
			protectedUntil = Time.time + spawnProtect;
			yield return null;
			yield return null;
			GrahamVRScreenFade.InAfterLoad(fadeInTime);
			fading = false;
		}

		private void OnDeath(int victim, Vector3 feet, float yaw, Vector3 dir, bool intoVoid, int by, byte kind, int npc, int how, byte into)
		{
			// Rebuilt from native code (token 0x06000372, RVA 0x3135800)
			var nm = GrahamVRNetworkManager.Manager;
			var p = nm == null ? null : nm.GetPlayerByActorId(victim);
			int gone = dis == null ? 0 : dis.MaskOf(victim) & 0xF;
			deadUntil[victim] = Time.time + DeathSeconds(intoVoid) + 0.3f;
			if (float.IsNaN(dir.x + dir.y + dir.z)) {
				dir = Vector3.up;
			}
			dir = Vector3.ClampMagnitude(dir, 4f);
			int torn = gone | (how & ~0xF);
			if (kind == Blast) {
				torn |= 1 << (Mathf.Abs(Mathf.RoundToInt(feet.x * 31f + feet.z * 17f)) % 4);
			}
			if (GrahamVRSandboxCombat.Me == by && by >= 1 && victim != GrahamVRSandboxCombat.Me) {
				Notice("KILLED " + GrahamVRSandboxCombat.NameOf(victim));
			}
			healing.RemoveAll(h => victim == h.actor);
			if (dis != null) {
				dis.Forget(victim);
			}
			ClearMarks(victim);
			if (victim == GrahamVRSandboxCombat.Me) {
				hands[0].part = hands[1].part = -1;
			}
			Color colour = Color.white;
			if (p != null && p.photonView.Owner != null && p.photonView.Owner.CustomProperties.TryGetValue("Colour", out var value) && value is string json) {
				colour = JsonUtility.FromJson<Color>(json);
			}
			Vector3 at = p == null || p.Head == null ? feet : p.Head.position;
			GrahamVRGoreRagdoll rag = null;
			if ((feet - at).sqrMagnitude < 25f && (!intoVoid || victim == GrahamVRSandboxCombat.Me)) {
				rag = Corpse(feet, yaw, dir, colour, torn, intoVoid ? 4f : corpseTime, gone, by, into);
				if (victim == GrahamVRSandboxCombat.Me) {
					myCorpse = rag;
				}
			}
			GrahamVRSandboxStains.Died(victim, rag == null ? null : rag.transform);
			if (p == null) return;
			StartCoroutine(HideWhileDead(p, DeathSeconds(intoVoid)));
		}

		public GrahamVRGoreRagdoll Corpse(Vector3 feet, float yaw, Vector3 dir, Color colour, int torn, float seconds = -1f, int gone = 0, int holder = 0, byte hand = 255)
		{
			// Rebuilt from native code (token 0x06000373, RVA 0x313B6B8)
			bool flag;
			float num;
			GrahamVRGoreRagdoll grahamVRGoreRagdoll;
			var gameObject = UnityEngine.Resources.Load<GameObject>("Gore/GoreTubby");
			if (gameObject == null) {
				grahamVRGoreRagdoll = null;
			} else {
				var spawned = Instantiate(gameObject, feet, Quaternion.Euler(0f, yaw, 0f));
				spawned.name = "Sandbox Corpse";
				var grahamVRGoreRagdoll2 = spawned.GetComponent<GrahamVRGoreRagdoll>();
				if (grahamVRGoreRagdoll2 != null) {
					grahamVRGoreRagdoll2.randomColour = false;
					grahamVRGoreRagdoll2.Paint(colour);
					Physics.SyncTransforms();
					var list = corpses;
					list.RemoveAll(c => (c == null));
					corpses.Add(spawned);
					while (corpses.Count > maxCorpses) {
						if (myCorpse == null) {
							flag = false;
						} else {
							flag = corpses[0] == myCorpse.gameObject;
						}
						UnityEngine.Object.Destroy(corpses[(flag ? 1 : 0)]);
						corpses.RemoveAt((flag ? 1 : 0));
					}
					if (seconds > 0) {
						num = seconds;
					} else {
						num = corpseTime;
					}
					UnityEngine.Object.Destroy(spawned, num);
					StartCoroutine(CorpseStart(grahamVRGoreRagdoll2, dir, torn, gone, holder, hand));
					grahamVRGoreRagdoll = grahamVRGoreRagdoll2;
				} else {
					UnityEngine.Object.Destroy(spawned);
					grahamVRGoreRagdoll = null;
				}
			}
			return grahamVRGoreRagdoll;
		}

		private IEnumerator CorpseStart(GrahamVRGoreRagdoll rag, Vector3 dir, int torn, int gone, int holder, byte hand)
		{
			// Rebuilt from native code (token 0x06000374, RVA 0x313BCAC)
			yield return null;
			yield return new WaitForFixedUpdate();
			if (rag == null) yield break;
			var limbs = new GrahamVRGoreRagdoll.Limb[] { rag.armL, rag.armR, rag.legL, rag.legR };
			for (int i = 0; i < limbs.Length; i++) {
				if (((gone | torn) & (1 << i)) == 0) continue;
				try {
					rag.ForceSever(limbs[i], false);
				} catch (Exception ex) {
					Debug.LogException(ex);
				}
				if ((gone & (1 << i)) != 0) {
					GrahamVRSandboxCombat.Vanish(rag, limbs[i]);
				}
			}
			foreach (var rb in rag.GetComponentsInChildren<Rigidbody>()) {
				if (!rb.isKinematic) {
					rb.AddForce(dir * 2.5f + Vector3.up * 0.8f, ForceMode.VelocityChange);
				}
			}
			var skull = rag.head.root;
			Vector3 top = skull == null ? rag.transform.position + Vector3.up : skull.position;
			try {
				if ((torn & TornOpen) != 0) {
					rag.ForceSplitTorso();
				}
				if ((torn & HeadPulled) != 0 && !rag.head.severed) {
					rag.ForceSever(rag.head, true);
					if (hand < 2) {
						Took(rag.head.root, holder, hand);
					}
				} else if ((torn & HeadOff) != 0 && !rag.head.severed) {
					rag.ForceSever(rag.head, false);
					if (rag.head.root != null) {
						rag.head.root.linearVelocity = dir.normalized * 2.4f + Vector3.up * 3.6f;
						rag.head.root.angularVelocity = UnityEngine.Random.insideUnitSphere * 12f;
					}
				} else if ((torn & HeadBurst) != 0 && !rag.head.severed) {
					rag.SplitHead();
					GrahamVRGoreFX.Burst(top + Vector3.up * 0.1f, Vector3.up, 120, 2f);
					GrahamVRGoreFX.Burst(top + Vector3.up * 0.1f, dir, 80, 2.2f);
					for (int i = 0; i < 4; i++) {
						Vector3 spread = Vector3.ProjectOnPlane(UnityEngine.Random.insideUnitSphere + dir.normalized, Vector3.up);
						if (GrahamVRGoreFX.Floor(top + spread * 0.7f, out var hit)) {
							GrahamVRGoreFX.Decal(hit.point, hit.normal, UnityEngine.Random.Range(0.3f, 0.6f), false, dir * 3f);
						}
					}
				}
			} catch (Exception ex) {
				Debug.LogException(ex);
			}
		}

		private static void Vanish(GrahamVRGoreRagdoll rag, GrahamVRGoreRagdoll.Limb limb)
		{
			// Rebuilt from native code (token 0x06000375, RVA 0x313BD8C)
			int num;
			var text = "Gore_" + limb.name;
			var transformArray = new Transform[] { rag.transform, rag.DebrisRoot };
			if (!(transformArray.Length < 1)) {
				var local = 0;
				var num5 = transformArray.Length & 0xFFFFFFFF;
				while (true) {
					var transform = transformArray[local];
					if (transform == null) {
						num = local;
					} else {
						var componentsInChildren = transform.GetComponentsInChildren<Renderer>(true);
						if (componentsInChildren.Length < 1) {
							num = local;
						} else {
							var local2 = local;
							var local3 = 0;
							do {
								var renderer = componentsInChildren[(int)local3];
								if (renderer.name.StartsWith(text)) {
									renderer.enabled = false;
								}
								local3++;
							} while (local3 < componentsInChildren.Length);
							num = local2;
						}
					}
					if (num + 1 < (int)transformArray.Length) {
						local = num + 1;
						num5 = transformArray.Length;
						continue;
					}
					break;
				}
			}
			var endCaps = limb.endCaps;
			if (!(endCaps.Length < 1)) {
				var local4 = 0;
				var num6 = endCaps.Length & 0xFFFFFFFF;
				while (true) {
					var gameObject = endCaps[local4];
					if (gameObject != null) {
						gameObject.SetActive(false);
					}
					if (local4 + 1 < (int)endCaps.Length) {
						local4++;
						num6 = endCaps.Length;
						continue;
					}
					break;
				}
			}
			if (limb.end != null) {
				limb.end.gameObject.SetActive(false);
			}
			var bodies = limb.bodies;
			if (bodies.Length < 1) return;
			var local5 = 0;
			var num7 = bodies.Length & 0xFFFFFFFF;
			int num2;
			int num3;
			int num4;
			while (true) {
				var rigidbody = bodies[local5];
				if (rigidbody == null) {
					num4 = local5;
				} else {
					var components = rigidbody.GetComponents<Collider>();
					if (components.Length < 1) {
						num2 = local5;
					} else {
						var local6 = local5;
						var local7 = 0;
						do {
							components[local7].enabled = false;
							local7++;
						} while (local7 < components.Length);
						num2 = local6;
					}
					var componentsInChildren2 = rigidbody.GetComponentsInChildren<Renderer>();
					if (componentsInChildren2.Length < 1) {
						num3 = num2;
					} else {
						var local8 = num2;
						var local9 = 0;
						do {
							componentsInChildren2[local9].enabled = false;
							local9++;
						} while (local9 < componentsInChildren2.Length);
						num3 = local8;
					}
					rigidbody.isKinematic = true;
					num4 = num3;
				}
				if (num4 + 1 < (int)bodies.Length) {
					local5 = num4 + 1;
					num7 = bodies.Length;
					continue;
				}
				break;
			}
		}

		private IEnumerator HideWhileDead(GrahamVRNetworkPlayer p, float seconds)
		{
			// Rebuilt from native code (token 0x06000376, RVA 0x313BC28)
			// Iterator rebuilt from _HideWhileDead_d__191.MoveNext.
			var hidden = new List<Renderer>();
			var componentsInChildren = p.GetComponentsInChildren<Renderer>();
			if (!(componentsInChildren.Length < 1)) {
				var local = 0;
				var num2 = componentsInChildren.Length & 0xFFFFFFFF;
				while (true) {
					var renderer = componentsInChildren[local];
					if (!(renderer == null || renderer.forceRenderingOff)) {
						renderer.forceRenderingOff = true;
						hidden.Add(renderer);
					}
					if (local + 1 < (int)componentsInChildren.Length) {
						local = local + 1;
						num2 = componentsInChildren.Length;
						continue;
					}
					break;
				}
			}
			yield return new WaitForSeconds(seconds);
			foreach (var current in hidden) {
				if (current == null) {
					continue;
				}
				current.forceRenderingOff = false;
			}
		}

		private static Sprite White()
		{
			// Rebuilt from native code (token 0x06000377, RVA 0x313C1C0)
			if (GrahamVRSandboxCombat.white == null) {
				var width = Texture2D.whiteTexture.width;
				GrahamVRSandboxCombat.white = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, (float)Texture2D.whiteTexture.width, (float)Texture2D.whiteTexture.height), new Vector2(0.5f, 0.5f), (float)width);
			}
			return GrahamVRSandboxCombat.white;
		}

		private SpriteRenderer HudBar(string name, Vector3 pos, Vector2 size, Color c, int order)
		{
			// Rebuilt from native code (token 0x06000378, RVA 0x313C33C)
			var gameObject = new GameObject(name);
			gameObject.transform.SetParent(hudRoot, false);
			gameObject.transform.localPosition = pos;
			gameObject.transform.localScale = new Vector3(size.x, size.y, 1f);
			var spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
			spriteRenderer.sprite = GrahamVRSandboxCombat.White();
			spriteRenderer.color = c;
			spriteRenderer.sortingOrder = order + 30000;
			return spriteRenderer;
		}

		private TextMeshPro HudText(string name, Vector3 pos, float size, TextAlignmentOptions align)
		{
			// Rebuilt from native code (token 0x06000379, RVA 0x313C4E0)
			var gameObject = new GameObject(name);
			gameObject.transform.SetParent(hudRoot, false);
			gameObject.transform.localPosition = pos;
			var textMeshPro = gameObject.AddComponent<TextMeshPro>();
			if (font != null) {
				textMeshPro.font = font;
			}
			textMeshPro.fontSize = size;
			textMeshPro.fontStyle = FontStyles.Bold;
			textMeshPro.alignment = align;
			textMeshPro.enableWordWrapping = false;
			textMeshPro.rectTransform.sizeDelta = new Vector2(1.7f, 0.3f);
			textMeshPro.sortingOrder = 30010;
			return textMeshPro;
		}

		private void BuildHud(Transform head)
		{
			// Rebuilt from native code (token 0x0600037A, RVA 0x313C6B0)
			hudRoot = new GameObject("Sandbox HUD").transform;
			hudRoot.SetParent(head, false);
			hudRoot.localPosition = new Vector3(-0.2f, -0.19f, 0.6f);
			hudRoot.localRotation = Quaternion.Euler(14f, -16f, 0f);
			hudRoot.localScale = new Vector3(Vector3.one.x * 0.1f, Vector3.one.y * 0.1f, Vector3.one.z * 0.1f);
			hpText = HudText("HP", new Vector3(0, 0.19f, 0), 2.9f, TextAlignmentOptions.Left);
			var spriteRenderer = HudBar("HP Back", new Vector3(0, 0, 0), new Vector2(1.7f, 0.085f), new Color(1f, 1f, 1f, 0.22f), 0);
			hpFill = HudBar("HP Fill", new Vector3(0, 0, -0.001f), new Vector2(1.7f, 0.085f), new Color(1f, 1f, 1f, 1f), 1);
			var spriteRenderer2 = HudBar("Shield Back", new Vector3(0, -0.1f, 0), new Vector2(1.7f, 0.05f), new Color(1f, 1f, 1f, 0.18f), 0);
			shieldFill = HudBar("Shield Fill", new Vector3(0, -0.1f, -0.001f), new Vector2(1.7f, 0.05f), new Color(0.55f, 0.85f, 1f, 1f), 1);
			shieldText = HudText("Shield", new Vector3(0, -0.24f, 0), 1.7f, TextAlignmentOptions.Left);
			stateText = HudText("State", new Vector3(0, -0.4f, 0), 1.5f, TextAlignmentOptions.Left);
		}

		public void SetVoteLine(string text)
		{
			// Rebuilt from native code (token 0x0600037B, RVA 0x313CA8C)
			if (text != voteLine) {
				voteLine = text;
				ShowVoteLine();
			}
		}

		private void ShowVoteLine()
		{
			// Rebuilt from native code (token 0x0600037C, RVA 0x313CAE0)
			if (hudRoot == null) return;
			if (voteText == null) {
				if (voteLine == null) return;
				voteText = HudText("Vote", new Vector3(0, 0.42f, 0), 1.5f, TextAlignmentOptions.Left);
			}
			voteText.gameObject.SetActive(voteLine != null);
			if (voteLine == null) return;
			voteText.text = voteLine;
		}

		public void ClearGore()
		{
			// Rebuilt from native code (token 0x0600037D, RVA 0x313CC14)
			GrahamVRSandboxTear.ClearPieces();
			GrahamVRSandboxStains.ClearAll();
			foreach (var current in corpses) {
				if (current == null) {
					continue;
				}
				UnityEngine.Object.Destroy(current);
			}
			var count = corpses.Count;
			corpses.Clear();
			if (!(count < 1)) {
			}
			var objectsByType = UnityEngine.Object.FindObjectsByType<GrahamGoreDebris>(FindObjectsSortMode.None);
			for (int local = 0; local < objectsByType.Length; local++) {
				UnityEngine.Object.Destroy(objectsByType[(int)local].gameObject);
			}
			foreach (var current2 in GrahamVRBtmGoreBody.Worn.Values) {
				if (current2 == null) {
					continue;
				}
				for (int local2 = 0; local2 < 4; local2++) {
					var limb = current2.LimbOf(local2);
					if (!(limb == null || !limb.severed)) {
						if (limb.root != null) {
							GrahamVRBtmCorpseSink.Sink(limb.root.gameObject, 0);
						}
					}
				}
			}
			var objectsByType2 = UnityEngine.Object.FindObjectsByType<Rigidbody>(FindObjectsSortMode.None);
			for (int local3 = 0; local3 < objectsByType2.Length; local3++) {
				var rigidbody = objectsByType2[(int)local3];
				if (rigidbody.transform.root.name.StartsWith("BTM Torn ")) {
					UnityEngine.Object.Destroy(rigidbody.transform.root.gameObject);
				}
			}
			var objectsByType3 = UnityEngine.Object.FindObjectsByType<GrahamGoreBloodHits>(FindObjectsSortMode.None);
			for (int local4 = 0; local4 < objectsByType3.Length; local4++) {
				var particleSystem = objectsByType3[(int)local4].GetComponent<ParticleSystem>();
				if (particleSystem != null) {
					particleSystem.Clear(true);
				}
			}
			GrahamVRGoreBlood.Clear();
		}

		private static void HudFill(SpriteRenderer bar, float y, float height, float amount)
		{
			// Rebuilt from native code (token 0x0600037E, RVA 0x313D2DC)
			bar.transform.localScale = new Vector3((((amount < 0 ? 0 : (amount > 1f ? 1f : amount)) * 1.7f) < 1e-04f ? 1e-04f : (amount < 0 ? 0 : (amount > 1f ? 1f : amount)) * 1.7f), height, 1f);
			bar.transform.localPosition = new Vector3((1f - (amount < 0 ? 0 : (amount > 1f ? 1f : amount))) * -0.85f, y, -0.001f);
		}

		private void UpdateHud()
		{
			// Rebuilt from native code (token 0x0600037F, RVA 0x312E470)
			var head = GrahamVRLocalPlayer.Head;
			if (head == null) return;
			if (hudRoot == null) {
				BuildHud(head);
				ShowVoteLine();
			}
			bool show = (GrahamVRSandboxSpawner.Instance == null || !GrahamVRSandboxSpawner.Instance.MenuOpen) && !Dead;
			if (show != hudRoot.gameObject.activeSelf) {
				hudRoot.gameObject.SetActive(show);
			}
			if (!show) return;
			float hp = Health;
			float now = Time.time;
			float flash = hurtFlash;
			int hpShown = Dead ? 0 : Mathf.CeilToInt(Health);
			if (hpShown != hudHp) {
				hudHp = hpShown;
				hpText.text = "<size=55%>HP</size> " + hpShown;
			}
			hpText.color = !(now - flash < 0.18f || hp < 35f) && !Dead ? Color.white : GrahamVRSandboxCombat.Red;
			int shieldShown = Mathf.CeilToInt(Shield);
			if (shieldShown != hudShield) {
				hudShield = shieldShown;
				shieldText.text = "<size=75%>SHIELD</size> " + shieldShown;
			}
			shieldText.color = Shield > 0.5f ? GrahamVRSandboxCombat.ShieldBlue : new Color(1f, 1f, 1f, 0.4f);
			GrahamVRSandboxCombat.HudFill(hpFill, 0f, 0.085f, Dead ? 0f : Health / maxHealth);
			hpFill.color = hp < 35f || now - flash < 0.18f ? GrahamVRSandboxCombat.Red : Color.white;
			GrahamVRSandboxCombat.HudFill(shieldFill, -0.1f, 0.05f, maxShield > 0f ? Shield / maxShield : 0f);
			int state;
			if (Dead) {
				state = 1;
			} else if (Protected) {
				state = Mathf.CeilToInt(protectedUntil - Time.time) + 10;
			} else if (GrahamVRSandboxSafeZone.Inside(head.position)) {
				state = 2;
			} else {
				state = GrahamVRSandboxCombat.LocalPvp ? 0 : 3;
			}
			if (state != hudState) {
				hudState = state;
				string line;
				if (state == 1) {
					line = "";
				} else if (state == 2) {
					line = "SAFE ZONE";
				} else if (state == 3) {
					line = "PVP OFF";
				} else if (state > 9) {
					line = "SAFE " + (state - 10);
				} else {
					line = "";
				}
				stateText.text = line;
			}
			stateText.color = Dead ? GrahamVRSandboxCombat.Red : new Color(1f, 1f, 1f, 0.7f);
		}

		public static void ShowDamage(Vector3 at, float amount, bool crit)
		{
			// Rebuilt from native code (token 0x06000380, RVA 0x313840C)
			if (GrahamVRSandboxCombat.Instance == null) return;
			GrahamVRSandboxCombat.Instance.Pop(at, amount, crit);
		}

		private void Pop(Vector3 at, float amount, bool crit)
		{
			// Rebuilt from native code (token 0x06000381, RVA 0x313D390)
			if (amount < 0.5f) return;
			if (!(numbers.Count > 9)) {
				var gameObject = new GameObject("Damage Number").AddComponent<TextMeshPro>();
				if (font != null) {
					gameObject.font = font;
				}
				gameObject.fontStyle = FontStyles.Bold;
				gameObject.alignment = TextAlignmentOptions.Center;
				gameObject.enableWordWrapping = false;
				gameObject.rectTransform.sizeDelta = new Vector2(3f, 1f);
				gameObject.sortingOrder = 29000;
				numbers.Add(new Number { text = gameObject });
			}
			var number = numbers[nextNumber - nextNumber / numbers.Count * numbers.Count];
			nextNumber = nextNumber + 1;
			var num3 = UnityEngine.Random.Range(-0.08f, 0.08f);
			var num4 = UnityEngine.Random.Range(-0.08f, 0.08f);
			number.at = new Vector3(at.x + num3, at.y + 0.1f, at.z + num4);
			var text2 = number.text;
			number.born = Time.time;
			number.crit = crit;
			var num5 = (double)amount;
			var num6 = System.Math.Truncate(num5);
			var num7 = num5 - System.Math.Truncate(num5);
			double local;
			double num;
			int num2;
			if (amount >= 0) {
				if (num7 != 0.5) {
					num = System.Math.Floor((double)amount + 0.5);
					num2 = (num == double.PositiveInfinity ? -0x80000000 : (int)num);
					var text3 = num2.ToString();
					text2.text = text3 + (crit ? "!" : "");
					number.text.fontSize = (crit ? 3.2f : 2.2f);
					number.text.gameObject.SetActive(true);
					return;
				}
				local = 1.0;
				num = (((long)num6 & 1) == 0 ? num6 : num6 + local);
				num2 = (num == double.PositiveInfinity ? -0x80000000 : (int)num);
				var text4 = num2.ToString();
				text2.text = text4 + (crit ? "!" : "");
				number.text.fontSize = (crit ? 3.2f : 2.2f);
				number.text.gameObject.SetActive(true);
				return;
			}
			if (num7 != -0.5) {
				num = System.Math.Ceiling((double)amount + -0.5);
				num2 = (num == double.PositiveInfinity ? -0x80000000 : (int)num);
				var text5 = num2.ToString();
				text2.text = text5 + (crit ? "!" : "");
				number.text.fontSize = (crit ? 3.2f : 2.2f);
				number.text.gameObject.SetActive(true);
				return;
			}
			local = -1.0;
			num = (((long)num6 & 1) == 0 ? num6 : num6 + local);
			num2 = (num == double.PositiveInfinity ? -0x80000000 : (int)num);
			var text6 = num2.ToString();
			text2.text = text6 + (crit ? "!" : "");
			number.text.fontSize = (crit ? 3.2f : 2.2f);
			number.text.gameObject.SetActive(true);
		}

		private void UpdateNumbers()
		{
			// Rebuilt from native code (token 0x06000382, RVA 0x312EC50)
			float x = default;
			float y = default;
			float z = default;
			float num = default;
			float num2 = default;
			float num3 = default;
			float local = default;
			float num4 = default;
			var head = GrahamVR.Company.GrahamVRLocalPlayer.Head;
			for (int local2 = 0; local2 < numbers.Count; local2++) {
				var number = numbers[local2];
				if (!number.text.gameObject.activeSelf) {
					continue;
				}
				var local3 = (Time.time - number.born) / 0.9f;
				if (local3 >= 1f) {
					number.text.gameObject.SetActive(false);
				} else if (head != null) {
					var local4 = number.at.z + (1f - (1f - local3) * (1f - local3)) * 0.55f * Vector3.up.z;
					var local5 = number.at.x + Vector3.up.x * ((1f - (1f - local3) * (1f - local3)) * 0.55f);
					var local6 = number.at.y + Vector3.up.y * ((1f - (1f - local3) * (1f - local3)) * 0.55f);
					var position = head.position;
					var local7 = (position.z - local4) * (position.z - local4) + ((position.x - local5) * (position.x - local5) + (position.y - local6) * (position.y - local6));
					if (!(local7 > 0.36f)) {
						num2 = local6; num = local5; num3 = local4;
					} else {
						if (!(Mathf.Sqrt(local7) > 1e-05f)) {
							x = Vector3.zero.x;
							y = Vector3.zero.y;
							z = Vector3.zero.z;
						} else {
							x = (position.x - local5) / Mathf.Sqrt(local7);
							y = (position.y - local6) / Mathf.Sqrt(local7);
							z = (position.z - local4) / Mathf.Sqrt(local7);
						}
						num2 = local6 + y * 0.3f;
						num = local5 + x * 0.3f;
						num3 = local4 + z * 0.3f;
					}
					var position2 = head.position;
					number.text.transform.position = new Vector3(num, num2, num3);
					var position3 = head.position;
					number.text.transform.rotation = Quaternion.LookRotation(new Vector3(num - position3.x, num2 - position3.y, num3 - position3.z), Vector3.up);
					var local8 = (position2.z - num3) * (position2.z - num3) + ((position2.x - num) * (position2.x - num) + (position2.y - num2) * (position2.y - num2));
					var local9 = Vector3.one.x * ((Mathf.Sqrt(local8) * 0.11f) < 0.09f ? 0.09f : (Mathf.Sqrt(local8) * 0.11f > 1.4f ? 1.4f : Mathf.Sqrt(local8) * 0.11f));
					var local10 = Vector3.one.y * ((Mathf.Sqrt(local8) * 0.11f) < 0.09f ? 0.09f : (Mathf.Sqrt(local8) * 0.11f > 1.4f ? 1.4f : Mathf.Sqrt(local8) * 0.11f));
					var local11 = ((Mathf.Sqrt(local8) * 0.11f) < 0.09f ? 0.09f : (Mathf.Sqrt(local8) * 0.11f > 1.4f ? 1.4f : Mathf.Sqrt(local8) * 0.11f)) * Vector3.one.z;
					number.text.transform.localScale = new Vector3(local9 * ((local3 * -6f + 1f) < 0 ? 1f : (local3 * -6f + 1f > 1f ? 1f : local3 * -6f + 1f) * 0.35f + 1f), local10 * ((local3 * -6f + 1f) < 0 ? 1f : (local3 * -6f + 1f > 1f ? 1f : local3 * -6f + 1f) * 0.35f + 1f), ((local3 * -6f + 1f) < 0 ? 1f : (local3 * -6f + 1f > 1f ? 1f : local3 * -6f + 1f) * 0.35f + 1f) * local11);
					if (local3 < 0.6f) {
						local = 0.3f; num4 = 1f;
					} else {
						local = (local3 + -0.6f) / -0.4f;
						num4 = (local3 + -0.6f) / -0.4f + 1f;
					}
					number.text.color = new Color(1f, (number.crit == false ? 1f : 0.3f), (number.crit == false ? 1f : 0.15f), num4);
				} else {
					number.text.gameObject.SetActive(false);
					continue;
				}
			}
		}

		public void OnPlayerLeftRoom(Player other)
		{
			// Rebuilt from native code (token 0x06000383, RVA 0x313D828)
			healing.RemoveAll(h => (other.ActorNumber == h.actor));
			ClearMarks(other.ActorNumber);
			if (dis != null) {
				dis.Forget(other.ActorNumber);
			}
			deadUntil.Remove(other.ActorNumber);
		}

		public void OnPlayerEnteredRoom(Player newPlayer)
		{
			// Rebuilt from native code (token 0x06000384, RVA 0x313D9B4)

		}

		public void OnRoomPropertiesUpdate(ExitGames.Client.Photon.Hashtable changed)
		{
			// Rebuilt from native code (token 0x06000385, RVA 0x313D9B8)

		}

		public void OnPlayerPropertiesUpdate(Player target, ExitGames.Client.Photon.Hashtable changed)
		{
			// Rebuilt from native code (token 0x06000386, RVA 0x313D9BC)

		}

		public void OnMasterClientSwitched(Player newMaster)
		{
			// Rebuilt from native code (token 0x06000387, RVA 0x313D9C0)

		}

		public void TestHit(float amount, Vector3 fromHead, Vector3 dir, int kind)
		{
			// Rebuilt from native code (token 0x06000388, RVA 0x313D9C4)
			OnHit(GrahamVRSandboxCombat.Me, GrahamVRSandboxCombat.Me, amount, fromHead, dir, (byte)kind, 0, 0, new Vector3(0f, 0f, 0f));
		}

		public void TestHurt(float amount)
		{
			// Rebuilt from native code (token 0x06000389, RVA 0x313DAB0)
			OnHit(GrahamVRSandboxCombat.Me, GrahamVRSandboxCombat.Me, amount, new Vector3(0, -0.3f, 0.1f), Vector3.forward, (byte)0, 0, 0, new Vector3(0f, 0f, 0f));
		}

		public bool IsDead(int actor)
		{
			// Rebuilt from native code (token 0x0600038A, RVA 0x3130ED4)
			bool flag;
			var num = 0f;
			if (!deadUntil.TryGetValue(actor, out num)) {
				flag = false;
			} else {
				flag = Time.time < num;
			}
			return flag;
		}

		private static bool NotATarget(Vector3 head)
		{
			// Rebuilt from native code (token 0x0600038B, RVA 0x313DBA0)
			if (GrahamVRSandboxSafeZone.Inside(head)) return true;
			var nm = GrahamVRNetworkManager.Manager;
			if (GrahamVRSandboxCombat.Instance == null || nm == null) return false;
			foreach (var p in nm.Players) {
				if (p == null || p.Head == null || p.photonView == null) continue;
				if (GrahamVRSandboxCombat.Instance.IsDead(p.photonView.OwnerActorNr) && (p.Head.position - head).sqrMagnitude < 0.01f) {
					return true;
				}
			}
			return false;
		}

		private Arm NewArm(GrahamVRNetworkPlayer p, bool left)
		{
			// Rebuilt from native code (token 0x0600038C, RVA 0x31311A4)
			Transform transform;
			var local = (left ? "Sandbox Arm L" : "Sandbox Arm R");
			var gameObject = new GameObject(local) { layer = 12 };
			var transform2 = gameObject.transform;
			if (p.Head == null) {
				transform = p.transform;
			} else {
				transform = p.Head;
			}
			transform2.position = transform.position;
			gameObject.AddComponent<GrahamVRSandboxPlayerHitbox>().actor = p.photonView.OwnerActorNr;
			var rigidbody = gameObject.AddComponent<Rigidbody>();
			rigidbody.isKinematic = true;
			var capsuleCollider = gameObject.AddComponent<CapsuleCollider>();
			capsuleCollider.direction = 2;
			capsuleCollider.radius = 0.075f;
			capsuleCollider.height = 0.4f;
			foreach (var current in GrahamVRSandboxCombat.LocalBodyColliders()) {
				Physics.IgnoreCollision(capsuleCollider, current, true);
			}
			return new Arm { go = gameObject, body = rigidbody, shape = capsuleCollider, left = left };
		}

		private static bool ArmLine(GrahamVRNetworkPlayer p, bool left, out Vector3 shoulder, out Vector3 hand)
		{
			// Rebuilt from native code (token 0x0600038D, RVA 0x313DFF0)
			var z_3 = Vector3.zero.z;
			hand.z = z_3;
			var x_3 = Vector3.zero.x;
			var y_3 = Vector3.zero.y;
			hand.x = x_3;
			hand.y = y_3;
			shoulder = new Vector3(x_3, y_3, z_3);
			Transform rightHand;
			if (!left) {
				rightHand = p.RightHand;
			} else {
				rightHand = p.LeftHand;
			}
			var transform = rightHand;
			float z;
			float x;
			float y;
			float num;
			float num2;
			float num3;
			float x_2;
			float y_2;
			float z_2;
			float num4;
			float num5;
			float num6;
			bool flag;
			if (!(p.Head == null)) {
				if (transform != null) {
					var lossyScale = p.transform.lossyScale;
					var forward = p.Head.forward;
					var local = Vector3.up.z * Vector3.up.z + (Vector3.up.x * Vector3.up.x + Vector3.up.y * Vector3.up.y);
					if (local < Mathf.Epsilon) {
						z = forward.z;
						x = forward.x;
						y = forward.y;
					} else {
						z = forward.z - Vector3.up.z * (forward.z * Vector3.up.z + (forward.x * Vector3.up.x + forward.y * Vector3.up.y)) / local;
						x = forward.x - Vector3.up.x * (forward.z * Vector3.up.z + (forward.x * Vector3.up.x + forward.y * Vector3.up.y)) / local;
						y = forward.y - Vector3.up.y * (forward.z * Vector3.up.z + (forward.x * Vector3.up.x + forward.y * Vector3.up.y)) / local;
					}
					if (!(x * x + y * y + z * z < 0.01f)) {
						num = z;
						num2 = x;
						num3 = y;
					} else {
						var up = p.Head.up;
						var local2 = Vector3.up.z * Vector3.up.z + (Vector3.up.x * Vector3.up.x + Vector3.up.y * Vector3.up.y);
						if (local2 < Mathf.Epsilon) {
							num = up.z;
							num2 = up.x;
							num3 = up.y;
						} else {
							num = up.z - Vector3.up.z * (up.z * Vector3.up.z + (up.x * Vector3.up.x + up.y * Vector3.up.y)) / local2;
							num2 = up.x - Vector3.up.x * (up.z * Vector3.up.z + (up.x * Vector3.up.x + up.y * Vector3.up.y)) / local2;
							num3 = up.y - Vector3.up.y * (up.z * Vector3.up.z + (up.x * Vector3.up.x + up.y * Vector3.up.y)) / local2;
						}
					}
					if (!(Mathf.Sqrt(num * num + (num3 * num3 + num2 * num2)) > 1e-05f)) {
						x_2 = Vector3.zero.x;
						y_2 = Vector3.zero.y;
						z_2 = Vector3.zero.z;
					} else {
						x_2 = num2 / Mathf.Sqrt(num * num + (num3 * num3 + num2 * num2));
						y_2 = num3 / Mathf.Sqrt(num * num + (num3 * num3 + num2 * num2));
						z_2 = num / Mathf.Sqrt(num * num + (num3 * num3 + num2 * num2));
					}
					var position = p.Head.position;
					var local3 = (left ? -0.17f : 0.17f) * (lossyScale.y < 0.25f ? 0.25f : lossyScale.y) * (Vector3.up.x * y_2 - Vector3.up.y * x_2) + (position.z + (lossyScale.y < 0.25f ? 0.25f : lossyScale.y) * 0.32f * Vector3.down.z);
					var local4 = (left ? -0.17f : 0.17f) * (lossyScale.y < 0.25f ? 0.25f : lossyScale.y) * (Vector3.up.y * z_2 - Vector3.up.z * y_2) + (position.x + (lossyScale.y < 0.25f ? 0.25f : lossyScale.y) * 0.32f * Vector3.down.x);
					var local5 = (left ? -0.17f : 0.17f) * (lossyScale.y < 0.25f ? 0.25f : lossyScale.y) * (Vector3.up.z * x_2 - Vector3.up.x * z_2) + (position.y + (lossyScale.y < 0.25f ? 0.25f : lossyScale.y) * 0.32f * Vector3.down.y);
					shoulder = new Vector3(local4, local5, local3);
					var position2 = transform.position;
					var local6 = (position2.z - shoulder.z) * (position2.z - shoulder.z) + ((position2.x - shoulder.x) * (position2.x - shoulder.x) + (position2.y - shoulder.y) * (position2.y - shoulder.y));
					if (!(local6 > ((lossyScale.y < 0.25f ? 0.25f : lossyScale.y) * 0.95f * ((lossyScale.y < 0.25f ? 0.25f : lossyScale.y) * 0.95f)))) {
						num4 = position2.x - shoulder.x;
						num5 = position2.y - shoulder.y;
						num6 = position2.z - shoulder.z;
					} else {
						num4 = (lossyScale.y < 0.25f ? 0.25f : lossyScale.y) * 0.95f * ((position2.x - shoulder.x) / Mathf.Sqrt(local6));
						num5 = (lossyScale.y < 0.25f ? 0.25f : lossyScale.y) * 0.95f * ((position2.y - shoulder.y) / Mathf.Sqrt(local6));
						num6 = (lossyScale.y < 0.25f ? 0.25f : lossyScale.y) * 0.95f * ((position2.z - shoulder.z) / Mathf.Sqrt(local6));
					}
					hand = new Vector3(local4 + num4, local5 + num5, local3 + num6);
					flag = (local4 + num4 - shoulder.x) * (local4 + num4 - shoulder.x) + (local5 + num5 - shoulder.y) * (local5 + num5 - shoulder.y) + (local3 + num6 - shoulder.z) * (local3 + num6 - shoulder.z) > 0.0025f;
					return flag;
				}
			}
			flag = false;
			return flag;
		}

		private void MoveArms()
		{
			// Rebuilt from native code (token 0x0600038E, RVA 0x3131C5C)
			foreach (var pair in arms) {
				var p = pair.Key;
				if (p == null || p.photonView == null) continue;
				int actor = p.photonView.OwnerActorNr;
				foreach (var arm in pair.Value) {
					if (arm.go == null) continue;
					bool on = !IsDead(actor) && (dis == null || !dis.Has(actor, arm.left ? 0 : 1)) && GrahamVRSandboxCombat.ArmLine(p, arm.left, out _, out _);
					if (on != arm.go.activeSelf) {
						arm.go.SetActive(on);
					}
					if (!on) continue;
					GrahamVRSandboxCombat.ArmLine(p, arm.left, out var shoulder, out var hand);
					float size = Mathf.Max(p.transform.lossyScale.y, 0.25f);
					float length = size * 0.15f + Vector3.Distance(hand, shoulder);
					if (Mathf.Abs(arm.shape.height - length) > 0.03f) {
						arm.shape.height = length;
					}
					if (!Mathf.Approximately(arm.shape.radius, size * 0.075f)) {
						arm.shape.radius = size * 0.075f;
					}
					arm.body.MovePosition((hand + shoulder) * 0.5f);
					arm.body.MoveRotation(Quaternion.LookRotation(hand - shoulder));
				}
			}
		}

		private void DropArms(GrahamVRNetworkPlayer p)
		{
			// Rebuilt from native code (token 0x0600038F, RVA 0x3130D90)
			if (!arms.TryGetValue(p, out var list)) return;
			foreach (var arm in list) {
				if (arm.go != null) {
					UnityEngine.Object.Destroy(arm.go);
				}
			}
			arms.Remove(p);
		}

		private void DropArms()
		{
			// Rebuilt from native code (token 0x06000390, RVA 0x312C830)
			foreach (var pair in arms) {
				foreach (var arm in pair.Value) {
					if (arm.go != null) {
						UnityEngine.Object.Destroy(arm.go);
					}
				}
			}
			arms.Clear();
		}

		private List<Collider> SolidParts(GrahamVRNetworkPlayer p)
		{
			// Rebuilt from native code (token 0x06000391, RVA 0x3132BFC)
			solid.Clear();
			if (hitboxes.TryGetValue(p, out var box) && box != null) {
				solid.AddRange(box.GetComponents<Collider>());
			}
			if (arms.TryGetValue(p, out var list)) {
				foreach (var arm in list) {
					if (arm.shape != null) {
						solid.Add(arm.shape);
					}
				}
			}
			return solid;
		}

		private int LimbAt(GrahamVRNetworkPlayer p, Vector3 point, Vector3 fromHead, float size)
		{
			// Rebuilt from native code (token 0x06000392, RVA 0x3137F18)
			float x;
			float y;
			float z;
			float x_2;
			float y_2;
			float z_2;
			int num;
			Vector3 vector3 = default;
			Vector3 vector32 = default;
			Vector3 vector33 = default;
			var local = 1;
			while (true) {
				if (GrahamVRSandboxCombat.ArmLine(p, (local & 1) != 0, out vector33, out vector32)) {
					if (GrahamVRSandboxCombat.Near(point, new Vector3(vector33.x + (vector32.x - vector33.x) * 0.12f, vector33.y + (vector32.y - vector33.y) * 0.12f, vector33.z + (vector32.z - vector33.z) * 0.12f), new Vector3(vector32.x, vector32.y, vector32.z), size * 0.12f, out vector3)) {
						if (Mathf.Sqrt(fromHead.x * fromHead.x + fromHead.z * fromHead.z) > 0.17f) {
							num = 1 & ~local;
							break;
						}
					}
				}
				if ((local & (1L << 0)) != 0) {
					local = 0;
					continue;
				}
				if (fromHead.y > -0.78f) {
					num = -1;
					break;
				}
				var forward = p.Head.forward;
				var local2 = Vector3.up.z * Vector3.up.z + (Vector3.up.x * Vector3.up.x + Vector3.up.y * Vector3.up.y);
				if (local2 < Mathf.Epsilon) {
					x = forward.x;
					y = forward.y;
					z = forward.z;
				} else {
					x = forward.x - Vector3.up.x * (forward.z * Vector3.up.z + (forward.x * Vector3.up.x + forward.y * Vector3.up.y)) / local2;
					y = forward.y - Vector3.up.y * (forward.z * Vector3.up.z + (forward.x * Vector3.up.x + forward.y * Vector3.up.y)) / local2;
					z = forward.z - Vector3.up.z * (forward.z * Vector3.up.z + (forward.x * Vector3.up.x + forward.y * Vector3.up.y)) / local2;
				}
				if (!(x * x + y * y + z * z > 0.01f)) {
					x_2 = Vector3.forward.x;
					y_2 = Vector3.forward.y;
					z_2 = Vector3.forward.z;
				} else if (!(Mathf.Sqrt(x * x + y * y + z * z) > 1e-05f)) {
					x_2 = Vector3.zero.x;
					y_2 = Vector3.zero.y;
					z_2 = Vector3.zero.z;
				} else {
					x_2 = x / Mathf.Sqrt(x * x + y * y + z * z);
					y_2 = y / Mathf.Sqrt(x * x + y * y + z * z);
					z_2 = z / Mathf.Sqrt(x * x + y * y + z * z);
				}
				num = (fromHead.z * (Vector3.up.x * y_2 - Vector3.up.y * x_2) + (fromHead.x * (Vector3.up.y * z_2 - Vector3.up.z * y_2) + fromHead.y * (Vector3.up.z * x_2 - Vector3.up.x * z_2)) < 0 ? 2 : 3);
				break;
			}
			return num;
		}

		private void HurtLimb(int limb, float damage, byte kind, Vector3 dir, int attacker)
		{
			// Rebuilt from native code (token 0x06000393, RVA 0x3138860)
			if (dis == null || dis.RegrowingAny(GrahamVRSandboxCombat.Me)) return;
			if (kind == Blast) {
				if (damage < 70f) return;
				limb = UnityEngine.Random.Range(0, 4);
				damage = limbHealth;
			} else if (limb < 0) {
				return;
			}
			limbHurt[limb] += damage;
			if (limbHurt[limb] < limbHealth || dis.Has(GrahamVRSandboxCombat.Me, limb)) return;
			limbHurt[limb] = 0f;
			if (!PhotonNetwork.InRoom) {
				OnRipped(GrahamVRSandboxCombat.Me, (byte)limb, attacker, NoHand);
				return;
			}
			Send(new object[] { KRipped, (byte)limb, attacker, NoHand }, ReceiverGroup.All);
		}

		public void Shove(Vector3 velocity)
		{
			// Rebuilt from native code (token 0x06000394, RVA 0x313E598)
			if (Dead) return;
			if (!(velocity.z * velocity.z + (velocity.x * velocity.x + velocity.y * velocity.y) < 0.04f) && (ulong)(BitConverter.SingleToInt32Bits(velocity.z * velocity.z + (velocity.x * velocity.x + velocity.y * velocity.y)) & 0x7FFFFFFF) <= (ulong)0x7F800000) {
				var body = GrahamVR.Company.GrahamVRLocalPlayer.Body;
				if (body == null || body.isKinematic) {
					return;
				}
				LastShove = velocity;
				GrahamVR.Company.GrahamVRLocalPlayer.Knock(velocity);
			}
		}

		public void ShoveBy(Vector3 velocity, int by)
		{
			// Rebuilt from native code (token 0x06000395, RVA 0x313E6AC)
			var head = GrahamVR.Company.GrahamVRLocalPlayer.Head;
			if (head == null) return;
			if (Time.time < protectedUntil) return;
			if (!GrahamVRSandboxSafeZone.Inside(head.position)) {
				if (by < 1) {
					Shove(velocity);
					return;
				}
				if (GrahamVRSandboxCombat.Me == by) {
					Shove(velocity);
					return;
				}
				if (!GrahamVRSandboxCombat.PvpBetween(by, GrahamVRSandboxCombat.Me)) {
					return;
				}
				Shove(velocity);
			}
		}

		public void MonsterBeaten()
		{
			// Rebuilt from native code (token 0x06000396, RVA 0x313E848)
			Notice("MONSTER DOWN");
		}

		private void Shove(byte kind, float damage, Vector3 dir)
		{
			// Rebuilt from native code (token 0x06000397, RVA 0x3138578)
			float local;
			float x;
			float y;
			float z;
			float x_2;
			float y_2;
			float z_2;
			if ((kind & 0xFF) != 3) {
				if ((kind & 0xFF) == 1) {
					local = 0.5f;
				} else if ((kind & 0xFF) == 5) {
					local = 11f;
				} else {
					local = (((damage / 40f) < 0 ? 0 : (damage / 40f > 1f ? 1f : damage / 40f)) < 0 ? 0 : ((damage / 40f) < 0 ? 0 : (damage / 40f > 1f ? 1f : damage / 40f))) * (blowThrow + -1.2f) + 1.2f;
				}
				var local2 = Vector3.up.z * Vector3.up.z + (Vector3.up.x * Vector3.up.x + Vector3.up.y * Vector3.up.y);
				if (local2 < Mathf.Epsilon) {
					x = dir.x;
					y = dir.y;
					z = dir.z;
				} else {
					x = dir.x - Vector3.up.x * (dir.z * Vector3.up.z + (dir.x * Vector3.up.x + dir.y * Vector3.up.y)) / local2;
					y = dir.y - Vector3.up.y * (dir.z * Vector3.up.z + (dir.x * Vector3.up.x + dir.y * Vector3.up.y)) / local2;
					z = dir.z - Vector3.up.z * (dir.z * Vector3.up.z + (dir.x * Vector3.up.x + dir.y * Vector3.up.y)) / local2;
				}
				if (!(x * x + y * y + z * z > 0.01f)) {
					x_2 = dir.x;
					y_2 = dir.y;
					z_2 = dir.z;
				} else if (!(Mathf.Sqrt(x * x + y * y + z * z) > 1e-05f)) {
					x_2 = Vector3.zero.x;
					y_2 = Vector3.zero.y;
					z_2 = Vector3.zero.z;
				} else {
					x_2 = x / Mathf.Sqrt(x * x + y * y + z * z);
					y_2 = y / Mathf.Sqrt(x * x + y * y + z * z);
					z_2 = z / Mathf.Sqrt(x * x + y * y + z * z);
				}
				Shove(new Vector3(x_2 * local + Vector3.up.x * ((kind & 0xFF) == 5 ? 4.5f : ((kind & 0xFF) == 1 ? 0 : local * 0.3f)), y_2 * local + Vector3.up.y * ((kind & 0xFF) == 5 ? 4.5f : ((kind & 0xFF) == 1 ? 0 : local * 0.3f)), local * z_2 + ((kind & 0xFF) == 5 ? 4.5f : ((kind & 0xFF) == 1 ? 0 : local * 0.3f)) * Vector3.up.z));
			}
		}

		private void OnExploded(Vector3 at, float radius, float damage, int owner)
		{
			// Rebuilt from native code (token 0x06000398, RVA 0x313E890)
			var head = GrahamVRLocalPlayer.Head;
			if (head == null || Dead) return;
			Vector3 center = GrahamVRLocalPlayer.Center;
			Vector3 away = center - at;
			float k = 1f - Mathf.Clamp01(away.magnitude / (Mathf.Max(1f, radius) * 1.5f));
			if (k <= 0f) return;
			if (Physics.Linecast(at + Vector3.up * 0.3f, center, out var hit, 1, QueryTriggerInteraction.Ignore) && hit.rigidbody == null) {
				k *= 0.3f;
			}
			GrahamVRSandboxCombat.Haptic(XRNode.LeftHand, Mathf.Clamp01(k + 0.3f), 0.35f);
			GrahamVRSandboxCombat.Haptic(XRNode.RightHand, Mathf.Clamp01(k + 0.3f), 0.35f);
			if (Protected || GrahamVRSandboxSafeZone.Inside(head.position)) return;
			if (owner >= 1 && GrahamVRSandboxCombat.Me != owner && !GrahamVRSandboxCombat.PvpBetween(owner, GrahamVRSandboxCombat.Me)) return;
			Shove((away.normalized + Vector3.up * 0.65f).normalized * Mathf.Lerp(2.5f, blastThrow, k));
		}

		public void ObjectHit(Collision c, int actor, GrahamVRSandboxNpc npc, float own = 0f)
		{
			// Rebuilt from native code (token 0x06000399, RVA 0x312B3C8)
			var rb = c.rigidbody;
			if (rb == null || rb.isKinematic || c.contactCount == 0) return;
			if (rb.GetComponentInParent<GrahamVR.Scrap.GrahamVRNetGrabbable>() == null && rb.GetComponentInParent<GrahamVRGrabData>() == null) return;
			if (rb.GetComponentInParent<GrahamVRSandboxMeleeWeapon>() != null) return;
			var view = rb.GetComponentInParent<PhotonView>();
			if (view != null && PhotonNetwork.InRoom && !view.IsMine) return;
			Vector3 velocity = c.relativeVelocity;
			if (velocity.magnitude - own < objectMinSpeed) return;
			long key = ((long)rb.GetInstanceID() << 20) ^ (npc == null ? actor : npc.GetInstanceID());
			if (nextObject.TryGetValue(key, out var next) && Time.time < next) return;
			if (nextObject.Count > 200) {
				nextObject.Clear();
			}
			nextObject[key] = Time.time + 0.5f;
			float mass = rb.mass;
			float damage = Mathf.Min(objectMax, objectDamagePerSpeed * (velocity.magnitude - own - objectMinSpeed + 1f) * Mathf.Clamp(Mathf.Sqrt(mass), 0.7f, 3f));
			Vector3 point = c.GetContact(0).point;
			Vector3 dir = c.relativeVelocity.normalized;
			var part = c.GetContact(0).thisCollider;
			Vector3 push = Vector3.Dot(-dir, part.bounds.center - rb.worldCenterOfMass) < 0f ? dir : -dir;
			if (npc == null) {
				Struck(actor, damage, point, push, Object, view);
				return;
			}
			npc.Struck(damage, point, push, view);
		}

		private void Ramming()
		{
			// Rebuilt from native code (token 0x0600039A, RVA 0x31322BC)
			for (int i = 0; i < forks.Count; i++) {
				var fork = forks[i];
				if (fork == null || fork.photonView == null) continue;
				if (PhotonNetwork.InRoom && !fork.photonView.IsMine) continue;
				var rb = fork.GetComponent<Rigidbody>();
				if (rb == null || rb.linearVelocity.sqrMagnitude < 9f) continue;
				Vector3 velocity = rb.linearVelocity;
				foreach (var pair in hitboxes) {
					var p = pair.Key;
					var box = pair.Value;
					if (p == null || p.Head == null || box == null || !box.activeSelf) continue;
					Vector3 head = p.Head.position;
					int actor = p.photonView.OwnerActorNr;
					Vector3 chest = head + Vector3.down * 0.5f;
					if (!GrahamVRSandboxCombat.Rams(fork.transform, velocity, chest) || !Ready(fork, actor)) continue;
					Struck(actor, Mathf.Min(maxHealth, velocity.magnitude * rammedPerSpeed), chest, velocity.normalized, Vehicle, null);
				}
				for (int j = 0; j < GrahamVRSandboxCombat.Melee.Count; j++) {
					var npc = GrahamVRSandboxCombat.Melee[j] as GrahamVRSandboxNpc;
					if (npc == null || npc.Dead) continue;
					Vector3 at = npc.transform.position + Vector3.up * 0.8f;
					if (!GrahamVRSandboxCombat.Rams(fork.transform, velocity, at) || !Ready(fork, npc.GetInstanceID())) continue;
					npc.Struck(velocity.magnitude * rammedPerSpeed, at, velocity.normalized, null);
				}
			}
		}

		private static bool Rams(Transform f, Vector3 velocity, Vector3 chest)
		{
			// Rebuilt from native code (token 0x0600039B, RVA 0x313ECB8)
			bool flag;
			var vector3 = f.InverseTransformPoint(chest);
			var vector32 = f.InverseTransformDirection(velocity);
			if (Mathf.Abs(vector3.x) > 0.95f) {
				flag = false;
			} else if (vector3.y < -0.3f) {
				flag = false;
			} else if (vector3.y > 2.2f) {
				flag = false;
			} else if (Mathf.Abs(vector3.z) > 2.5f) {
				flag = false;
			} else if (!(Mathf.Abs(vector3.z) > 0.8f)) {
				flag = false;
			} else {
				flag = vector3.z * vector32.z > 0;
			}
			return flag;
		}

		private bool Ready(GrahamVRForklift f, int who)
		{
			// Rebuilt from native code (token 0x0600039C, RVA 0x313ED94)
			bool flag;
			var num = 0f;
			var instanceID = f.GetInstanceID();
			if (!nextObject.TryGetValue(((int)who ^ ((int)instanceID << 20)), out num) || !(Time.time < num)) {
				nextObject[((int)who ^ ((int)instanceID << 20))] = Time.time + 1.2f;
				flag = true;
			} else {
				flag = false;
			}
			return flag;
		}

		private void Blame(byte kind)
		{
			// Rebuilt from native code (token 0x0600039E, RVA 0x3138D00)
			if (!(Time.time - lastByAt < 6f) || !((lastKind & 0xFE) != 6)) {
				lastKind = kind;
				lastBy = 0; lastNpc = 0;
			}
			lastByAt = Time.time;
		}

		private static string NameOf(int actor)
		{
			// Rebuilt from native code (token 0x0600039F, RVA 0x313B41C)
			string nickName;
			if (!PhotonNetwork.InRoom) {
				nickName = null;
			} else {
				var player = PhotonNetwork.CurrentRoom.GetPlayer(actor, false);
				if (player == null) {
					nickName = null;
				} else {
					nickName = player.NickName;
				}
			}
			string text;
			if (!String.IsNullOrEmpty(nickName)) {
				if (nickName.Length < 19) {
					text = nickName;
				} else {
					text = nickName.Substring(0, 18);
				}
				return text.ToUpperInvariant();
			}
			return "SOMEONE";
		}

		private static GrahamVRSandboxNpc NpcOf(int view)
		{
			// Rebuilt from native code (token 0x060003A0, RVA 0x313EE90)
			PhotonView photonView;
			if (view == 0) {
				photonView = null;
			} else {
				photonView = PhotonView.Find(view);
			}
			if (photonView == null) {
				return null;
			}
			return photonView.GetComponent<GrahamVRSandboxNpc>();
		}

		private Transform KillerHead(int by, int npcView)
		{
			// Rebuilt from native code (token 0x060003A1, RVA 0x313EF44)
			Transform head;
			GrahamVRNetworkPlayer playerByActorId;
			var grahamVRSandboxNpc = GrahamVRSandboxCombat.NpcOf(npcView);
			if (grahamVRSandboxNpc == null) {
				if (!(by < 1)) {
					if (!(GrahamVRSandboxCombat.Me == by)) {
						if (!IsDead(by)) {
							var manager = GrahamVRNetworkManager.Manager;
							if (manager == null) {
								playerByActorId = null;
							} else {
								playerByActorId = manager.GetPlayerByActorId(by);
							}
							if (playerByActorId == null) {
								head = null;
								return head;
							}
							head = playerByActorId.Head;
							return head;
						}
					}
				}
				head = null;
				return head;
			}
			if (grahamVRSandboxNpc.head == null) {
				return grahamVRSandboxNpc.transform;
			}
			head = grahamVRSandboxNpc.head;
			return head;
		}

		private string DeathLine(int by, int npcView)
		{
			// Rebuilt from native code (token 0x060003A2, RVA 0x313F150)
			string text;
			string num;
			var grahamVRSandboxNpc = GrahamVRSandboxCombat.NpcOf(npcView);
			if (grahamVRSandboxNpc == null) {
				if (!(by < 1 || GrahamVRSandboxCombat.Me == by)) {
					var text3 = GrahamVRSandboxCombat.NameOf(by);
					if (text3 != null) {
						text = text3;
						if (lastKind == 1) {
							num = "SHOT BY ";
							return num + text;
						}
						if (lastKind != 3) {
							num = (lastKind == 5 ? "RUN OVER BY " : "KILLED BY ");
							return num + text;
						}
						num = "BLOWN UP BY ";
						return num + text;
					}
				}
			} else if (grahamVRSandboxNpc.DisplayName != null) {
				text = grahamVRSandboxNpc.DisplayName;
				if (lastKind == 1) {
					num = "SHOT BY ";
					return num + text;
				}
				if (lastKind != 3) {
					num = (lastKind == 5 ? "RUN OVER BY " : "KILLED BY ");
					return num + text;
				}
				num = "BLOWN UP BY ";
				return num + text;
			}
			string text2;
			if (lastKind == 3) {
				text2 = "BLEW YOURSELF UP";
				return text2;
			}
			if (lastKind == 6) {
				text2 = "FELL TO YOUR DEATH";
				return text2;
			}
			if (lastKind != 7) {
				text2 = "";
				return text2;
			}
			text2 = "FELL OFF THE MAP";
			return text2;
		}

		private void Notice(string text)
		{
			// Rebuilt from native code (token 0x060003A3, RVA 0x313B528)
			if (hudRoot == null) return;
			if (noticeText == null) {
				noticeText = HudText("Notice", new Vector3(0, 0.64f, 0), 1.9f, TextAlignmentOptions.Left);
			}
			noticeText.text = text;
			noticeText.color = GrahamVRSandboxCombat.Red;
			noticeText.gameObject.SetActive(true);
			noticeUntil = Time.time + 3f;
		}

		private void UpdateVeil()
		{
			// Rebuilt from native code (token 0x060003A4, RVA 0x312F1A4)
			if (!(noticeText == null || !noticeText.gameObject.activeSelf || !(Time.time > noticeUntil))) {
				noticeText.gameObject.SetActive(false);
			}
			var deltaTime = Time.deltaTime;
			var local = (!(Mathf.Abs(0 - hurtRed) <= deltaTime * 0.9f) ? hurtRed + (!(0 - hurtRed >= 0) ? -(deltaTime * 0.9f) : deltaTime * 0.9f) : 0);
			hurtRed = local;
			var local2 = (local > DeathRed ? local : DeathRed);
			float num;
			if (Dead) {
				num = local2;
			} else if (!(Health < maxHealth * 0.25f)) {
				num = local2;
			} else {
				var num2 = Mathf.Sin(Time.time * 5f);
				num = (local2 > (num2 * 0.06f + 0.1f) ? local2 : num2 * 0.06f + 0.1f);
			}
			var head = GrahamVR.Company.GrahamVRLocalPlayer.Head;
			if (veil == null) {
				if (num < 0.01f) return;
				if (head == null) return;
				var material = UnityEngine.Resources.Load<Material>("GrahamScreenFade");
				if (material == null) return;
				var primitive = GameObject.CreatePrimitive(PrimitiveType.Sphere);
				primitive.name = "Sandbox Red";
				UnityEngine.Object.Destroy(primitive.GetComponent<Collider>());
				primitive.transform.SetParent(head, false);
				primitive.transform.localScale = new Vector3(Vector3.one.x * 0.7f, Vector3.one.y * 0.7f, Vector3.one.z * 0.7f);
				veil = primitive.GetComponent<Renderer>();
				veilMaterial = new Material(material);
				veil.sharedMaterial = veilMaterial;
				veil.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
				veil.receiveShadows = false;
			}
			if (!((num > 0.01f) == veil.enabled)) {
				veil.enabled = num > 0.01f;
			}
			if (!(num > 0.01f)) return;
			veilMaterial.SetColor(GrahamVRSandboxCombat.VeilColor, new Color(0.5f, 0, 0, num));
		}

		public GrahamVRSandboxCombat()
		{
			// Rebuilt from native code (token 0x060003A5, RVA 0x313F358)
			maxHealth = 150f; punchMinSpeed = 2.2f; punchDamagePerSpeed = 4f; punchMin = 4f; punchMax = 22f; punchCooldown = 0.4f; bulletScale = 3f; ripReach = 0.17f;
			ripPull = 0.18f; ripDamage = 30f; headPull = 0.26f; headNeedsBelow = 0.5f; regenDelay = 8f; regenPerSecond = 5f; maxShield = 75f; shieldDelay = 6f;
			shieldPerSecond = 16f; headScale = 1.6f; armScale = 0.8f; legScale = 0.75f; fallSafeHeight = 4f; fallDamagePerMetre = 15f; blastScale = 2.2f; limbHealth = 65f;
			bulletLimb = 1.6f; bluntLimb = 0.6f; blastThrow = 13f; blowThrow = 4.5f; objectMinSpeed = 3f; objectDamagePerSpeed = 4.5f; objectMax = 70f; rammedPerSpeed = 14f;
			voidY = -12f; voidRespawnDelay = 0.9f; fadeOutTime = 0.35f; fadeInTime = 0.6f; rideTime = 2.2f; watchTime = 4.8f; spawnProtect = 3f; healAfter = 40f;
			regrowTime = 12f; corpseTime = 25f; maxCorpses = 5; maxMarks = 14;
			respawnPoint = new Vector3(0f, 0.1f, 60f);
			var handStateArray = new HandState[2];
			var handState = new HandState { node = XRNode.LeftHand, left = true };
			if (handState == null) {
				throw new ArrayTypeMismatchException();
			}
			handStateArray[0] = handState;
			var handState2 = new HandState { left = false, node = XRNode.RightHand };
			if (handState2 == null) {
				throw new ArrayTypeMismatchException();
			}
			handStateArray[1] = handState2;
			hands = handStateArray;
			nextPunch = new Dictionary<long, float>();
			hitboxes = new Dictionary<GrahamVRNetworkPlayer, GameObject>();
			hitBodies = new Dictionary<GameObject, Rigidbody>();
			gone = new List<GrahamVRNetworkPlayer>();
			forkliftsDone = new Dictionary<GrahamVRForklift, int>();
			marks = new Dictionary<int, List<Transform>>();
			nextMark = new Dictionary<int, float>();
			corpses = new List<GameObject>();
			healing = new List<Heal>();
			hurtFlash = -10f;
			selfHit = new HashSet<Rigidbody>();
			fateHand = (byte)0xFF;
			hudState = -1;
			hudHp = -1; hudShield = -1;
			numbers = new List<Number>();
			arms = new Dictionary<GrahamVRNetworkPlayer, Arm[]>();
			solid = new List<Collider>();
			nextBlast = new Dictionary<int, float>();
			deadUntil = new Dictionary<int, float>();
			limbHurt = new float[4];
			nextObject = new Dictionary<long, float>();
			forks = new List<GrahamVRForklift>();
			lastByAt = -100f;
		}

		static GrahamVRSandboxCombat()
		{
			// Rebuilt from native code (token 0x060003A6, RVA 0x313FA34)
			GrahamVRSandboxCombat.Melee = new List<GrahamVRSandboxMelee>();
			GrahamVRSandboxCombat.skinV = new List<Vector3>();
			GrahamVRSandboxCombat.skinN = new List<Vector3>();
			GrahamVRSandboxCombat.Red = new Color(1f, 0.22f, 0.16f, 1f);
			GrahamVRSandboxCombat.ShieldBlue = new Color(0.55f, 0.85f, 1f, 1f);
			GrahamVRSandboxCombat.VeilColor = Shader.PropertyToID("_Color");
		}
	}
}
