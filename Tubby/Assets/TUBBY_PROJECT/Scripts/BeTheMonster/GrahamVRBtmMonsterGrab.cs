using System.Collections.Generic;
using GrahamVR.Networking;
using Photon.Pun;
using RootMotion.FinalIK;
using UnityEngine;
using UnityEngine.XR;

namespace GrahamVR.BTM
{
	[DefaultExecutionOrder(9000)]
	[RequireComponent(typeof(PhotonView))]
	public class GrahamVRBtmMonsterGrab : MonoBehaviourPun
	{
		private class Held
		{
			public int victim;

			public int monster;

			public int role;

			public bool left;

			public Vector3 headLocal;

			public float since;

			public float headHeight;

			public VRIK ik;

			public GrahamVRPMlocationFix floorFix;

			public bool floorFixWas;

			public float locoWas;

			public bool releasing;

			public float releaseT;

			public Vector3 lastDelta;

			public Quaternion rot0;

			public Quaternion rootRot0;

			public Quaternion yaw;

			public Quaternion tilt;

			public Vector3 head;

			public bool posed;

			public Quaternion wrist;

			public bool hasWrist;

			public Held()
			{
				// Rebuilt from native code (token 0x06000E26, RVA 0x3019CC8)
				locoWas = 1f;
				yaw = Quaternion.identity;
				tilt = Quaternion.identity;
			}
		}

		private class Pull
		{
			public int monster;

			public int victim;

			public int part;

			public bool left;

			public float rest;

			public float length;

			public float stretch;

			public bool sent;

			public bool creaked;

			public VRIK ik;

			public Transform legTarget;

			public bool gore;
		}

		private class Hand
		{
			public XRNode node;

			public bool left;

			public bool gripWas;

			public float gripStart;

			public int carry;

			public Pull pull;

			public bool piece;

			public Vector3 lastPos;

			public Vector3 velocity;

			public float nextSlap;

			public GrahamVRGrabPhysics grabber;

			public Hand()
			{
				// Rebuilt from native code (token 0x06000E28, RVA 0x301E7E8)
				gripStart = -10f; carry = -1;
			}
		}

		private class Vanish
		{
			public GrahamVRNetworkPlayer p;

			public List<Renderer> hidden;

			public Vector3 at;

			public float until;
		}

		public float grabRadius;

		public float grabWindow;

		public float maxHold;

		public float maxThrowSpeed;

		public float throwBoost;

		public float hapticAmplitude;

		public float tearStretch;

		public float lethalStretch;

		public float releaseBlend;

		public const int Pelvis = 0;

		public const int Spine = 1;

		public const int Chest = 2;

		public const int HeadRole = 3;

		public const int UpperArmL = 4;

		public const int LowerArmL = 5;

		public const int UpperArmR = 6;

		public const int LowerArmR = 7;

		public const int ThighL = 8;

		public const int CalfL = 9;

		public const int ThighR = 10;

		public const int CalfR = 11;

		private readonly Dictionary<int, Held> held;

		private readonly List<Held> letGo;

		private readonly List<Pull> pulls;

		private readonly Hand[] hands;

		private readonly List<(Transform t, Vector3 pos, Quaternion rot)> moved;

		private readonly List<(IKSolverVR.Leg leg, Transform target, float weight)> legsMoved;

		private readonly List<(VRIK ik, GrahamVRNetworkPlayer p)> realign;

		private readonly List<Vanish> vanished;

		private GrahamVRBtmRoundManager gm;

		private float nextHandSearch;

		private float strayFreezeSince;

		private Vector3 headVelocity;

		private Vector3 headLast;

		private readonly Dictionary<int, float> slappedAt;

		private const float GrabWindowMin = 1.2f;

		private const float GrabRadiusMin = 0.45f;

		private static readonly Dictionary<GrahamVRNetworkPlayer, (VRIK ik, float until)> ikCache;

		public static GrahamVRBtmMonsterGrab Instance { get; private set; }

		public bool LocalIsCarried
		{
			get
			{
				// Rebuilt from native code (token 0x06000DE7, RVA 0x3011E68)
				return BtmLocalFreeze.Active;
			}
		}

		private float Reach
		{
			get
			{
				// Rebuilt from native code (token 0x06000DF3, RVA 0x30186E0)
				var reachMul = GrahamVRBtmMonsterGrab.ReachMul;
				return System.Math.Max(grabRadius, 0.45f) * reachMul;
			}
		}

		private static float ReachMul
		{
			get
			{
				// Rebuilt from native code (token 0x06000DFD, RVA 0x3016BEC)
				float num;
				var localMonster = GrahamVRBtmMonsterAvatars.LocalMonster;
				if (localMonster == null) {
					num = 1f;
				} else {
					num = (localMonster.reachMultiplier < 0.5f ? 0.5f : localMonster.reachMultiplier);
				}
				return num;
			}
		}

		private static float PullMul
		{
			get
			{
				// Rebuilt from native code (token 0x06000DFE, RVA 0x3019748)
				float num;
				var localMonster = GrahamVRBtmMonsterAvatars.LocalMonster;
				if (localMonster == null) {
					num = 1f;
				} else {
					num = (localMonster.pullMultiplier < 0.5f ? 0.5f : localMonster.pullMultiplier);
				}
				return num;
			}
		}

		private void Awake()
		{
			// Rebuilt from native code (token 0x06000DE8, RVA 0x3011EF0)
			GrahamVRBtmMonsterGrab.Instance = this;
			gm = GetComponent<GrahamVRBtmRoundManager>();
			GrahamVRBtmDismember.Ripped += OnRipped;
			if (!((bool)GetComponent<BtmGrabEarly>())) {
				this.gameObject.AddComponent<BtmGrabEarly>();
			}
			if (!(bool)GetComponent<BtmGrabLate>()) {
				this.gameObject.AddComponent<BtmGrabLate>();
			}
		}

		private void OnDestroy()
		{
			// Rebuilt from native code (token 0x06000DE9, RVA 0x301215C)
			GrahamVRBtmDismember.Ripped -= OnRipped;
		}

		private void OnEnable()
		{
			// Rebuilt from native code (token 0x06000DEA, RVA 0x3012200)
			if (!((bool)gm)) {
				gm = GetComponent<GrahamVRBtmRoundManager>();
			}
			if ((bool)gm) {
				gm.PlayerKilled += OnKilled;
				gm.RoundEnded += OnRoundOver;
				var grahamVRBtmRoundManager3 = gm;
				var action3 = new System.Action<int[], int[], string>(OnRoundStart);
				grahamVRBtmRoundManager3.RoundStarted += action3;
			}
			GrahamVRForkliftSeat.Blocked = new System.Func<int, bool>(IsHeld);
		}

		private bool IsHeld(int actor)
		{
			// Rebuilt from native code (token 0x06000DEB, RVA 0x3012660)
			return held.ContainsKey(actor);
		}

		private void OnDisable()
		{
			// Rebuilt from native code (token 0x06000DEC, RVA 0x30126B8)
			if ((bool)gm) {
				gm.PlayerKilled -= OnKilled;
				gm.RoundEnded -= OnRoundOver;
				var grahamVRBtmRoundManager3 = gm;
				var action3 = new System.Action<int[], int[], string>(OnRoundStart);
				grahamVRBtmRoundManager3.RoundStarted -= action3;
			}
			if (GrahamVRForkliftSeat.Blocked == new System.Func<int, bool>(IsHeld)) {
				GrahamVRForkliftSeat.Blocked = null;
			}
			ClearAll();
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x06000DED, RVA 0x3013248)
			if (!gm || !PhotonNetwork.InRoom) {
				return;
			}
			bool isMonster = gm.round.active && gm.LocalIsMonster;
			FindGrabbers();
			Transform head = GrahamVR.Company.GrahamVRLocalPlayer.Head;
			if (head) {
				if (Time.deltaTime > 0f) {
					headVelocity = Vector3.Lerp(headVelocity, (head.position - headLast) / Time.deltaTime, 0.5f);
				}
				headLast = head.position;
			}
			foreach (Hand h in hands) {
				Transform me = HandOf(GrahamVRBtmRoundManager.LocalActor, h.left);
				if (me) {
					if (Time.deltaTime > 0f) {
						h.velocity = Vector3.Lerp(h.velocity, (me.position - h.lastPos) / Time.deltaTime, 0.5f);
					}
					h.lastPos = me.position;
				}
				if (isMonster) {
					Tick(h, me);
				} else {
					LetGoAll(h);
				}
			}
			UpdateVanished();
			if (BtmLocalFreeze.Active && !held.ContainsKey(GrahamVRBtmRoundManager.LocalActor)) {
				float now = Time.time;
				if (strayFreezeSince < 0f) {
					strayFreezeSince = now;
					return;
				}
				if (!(now - strayFreezeSince > 1f)) {
					return;
				}
				BtmLocalFreeze.Release(Vector3.zero);
			}
			strayFreezeSince = -1f;
		}

		private void Tick(Hand h, Transform me)
		{
			// Rebuilt from native code (token 0x06000DEE, RVA 0x3013A40)
			float grip = GrahamVRPCInput.Grip(h.node);
			if (grip > 0.55f && !h.gripWas) {
				h.gripStart = Time.time;
			}
			if (h.carry >= 0) {
				if (!held.TryGetValue(h.carry, out Held hd) || hd.monster != GrahamVRBtmRoundManager.LocalActor || hd.left != h.left) {
					h.carry = -1;
					Busy(h);
				} else if (!(grip > 0.55f) || Time.time - hd.since > maxHold) {
					Release(h);
				}
			} else if (h.pull != null) {
				if (grip > 0.55f) {
					PullFeel(h);
				} else {
					EndPull(h);
				}
			} else if (h.piece) {
				if (!(grip > 0.55f)) {
					h.piece = false;
					Busy(h);
					if (GrahamVRBtmDismember.Instance) {
						GrahamVRBtmDismember.Instance.DropPiece(h.left, Vector3.ClampMagnitude(h.velocity * throwBoost, maxThrowSpeed));
					}
				}
			} else if (grip > 0.55f) {
				if (me && Time.time - h.gripStart < Mathf.Max(grabWindow, GrabWindowMin) && !TryPull(h, me)) {
					TryGrab(h, me);
				}
			} else if (me) {
				TrySlap(h, me);
			}
			h.gripWas = grip > 0.55f;
		}

		private void TrySlap(Hand h, Transform me)
		{
			// Rebuilt from native code (token 0x06000DEF, RVA 0x301629C)
			Vector3 rel = h.velocity - headVelocity;
			float speed = rel.magnitude;
			if (speed > 40f || speed < 2.2f || Time.time < h.nextSlap) {
				return;
			}
			GrahamVRNetworkManager manager = GrahamVRNetworkManager.Manager;
			if (manager == null) {
				return;
			}
			float best = Mathf.Max(ReachMul, 1f) * 0.1f;
			int role = -1;
			int victim = -1;
			foreach (int s in gm.round.survivors) {
				if (GrahamVRBtmDismember.Instance && GrahamVRBtmDismember.Instance.Doomed(s)) {
					continue;
				}
				GrahamVRNetworkPlayer p = manager.GetPlayerByActorId(s);
				if (!InRange(p, me.position, best)) {
					continue;
				}
				int r = NearestRole(p, me.position, out float d);
				if (r >= 0 && d < best) {
					role = r;
					victim = s;
					best = d;
				}
			}
			if (victim < 0) {
				return;
			}
			VRIK ik = IkOf(manager.GetPlayerByActorId(victim));
			Transform bone = ik ? RoleBone(ik.references, role) : null;
			if (!bone) {
				return;
			}
			Transform head = GrahamVR.Company.GrahamVRLocalPlayer.Head;
			if (head && BtmLocalFreeze.MapBetween(head.position, bone.position)) {
				return;
			}
			h.nextSlap = Time.time + 0.35f;
			Vector3 target;
			if (role == HeadRole) {
				target = bone.position + ik.transform.up * 0.11f;
			} else if (bone.childCount > 0) {
				target = ClosestOn(me.position, bone.position, bone.GetChild(0).position);
			} else {
				target = bone.position;
			}
			Vector3 hit = Vector3.MoveTowards(me.position, target, best);
			float strength = Mathf.Clamp01((speed - 2.2f) / 4.8f);
			photonView.RPC("RPC_Slapped", RpcTarget.All, victim, h.left, role, bone.InverseTransformPoint(hit), rel.normalized, strength);
			Haptic(h.node, Mathf.Lerp(0.5f, 1f, strength), 0.12f);
		}

		private static Vector3 ClosestOn(Vector3 p, Vector3 a, Vector3 b)
		{
			// Rebuilt from native code (token 0x06000DF0, RVA 0x30180EC)
			float num;
			if (!((b.z - a.z) * (b.z - a.z) + ((b.x - a.x) * (b.x - a.x) + (b.y - a.y) * (b.y - a.y)) > 1e-08f)) {
				num = 0;
			} else {
				var local = ((p.z - a.z) * (b.z - a.z) + ((p.x - a.x) * (b.x - a.x) + (p.y - a.y) * (b.y - a.y))) / ((b.z - a.z) * (b.z - a.z) + ((b.x - a.x) * (b.x - a.x) + (b.y - a.y) * (b.y - a.y)));
				num = (local < 0 ? 0 : (local > 1f ? 1f : local));
			}
			return new Vector3(a.x + (b.x - a.x) * num, a.y + (b.y - a.y) * num, a.z + (b.z - a.z) * num);
		}

		[PunRPC]
		private void RPC_Slapped(int victim, bool left, int role, Vector3 local, Vector3 dir, float strength, PhotonMessageInfo info)
		{
			// Rebuilt from native code (token 0x06000DF1, RVA 0x30181DC)
			if (info.Sender == null || !gm || role < Pelvis || role > CalfR || !gm.round.active) {
				return;
			}
			int monster = info.Sender.ActorNumber;
			if (System.Array.IndexOf(gm.round.monsters, monster) < 0 || System.Array.IndexOf(gm.round.survivors, victim) < 0) {
				return;
			}
			int key = (monster << 1) | (left ? 1 : 0);
			if (slappedAt.TryGetValue(key, out float last) && Time.time - last < 0.175f && Time.time >= last) {
				return;
			}
			if (!(local.sqrMagnitude < 1e+08f) || !(strength >= 0f) || !(dir.sqrMagnitude < 4f)) {
				return;
			}
			slappedAt[key] = Time.time;
			GrahamVRNetworkManager manager = GrahamVRNetworkManager.Manager;
			VRIK ik = IkOf(manager != null ? manager.GetPlayerByActorId(victim) : null);
			Transform bone = ik ? RoleBone(ik.references, role) : null;
			if (!bone) {
				return;
			}
			Vector3 at = bone.TransformPoint(local);
			if ((at - bone.position).sqrMagnitude > 1f) {
				return;
			}
			GrahamVRBtmBruises.Slap(victim, bone, local, dir, Mathf.Clamp01(strength));
			GrahamVRBtmBloodSplash.Splash(at, monster, victim, false, left, !left);
			if (GrahamVRBtmRoundManager.LocalActor != victim) {
				return;
			}
			foreach (Hand h in hands) {
				Haptic(h.node, Mathf.Lerp(0.6f, 1f, Mathf.Clamp01(strength)), 0.2f);
			}
		}

		private static void Busy(Hand h)
		{
			// Rebuilt from native code (token 0x06000DF2, RVA 0x30148B4)
			if (!(bool)h.grabber) return;
			bool num;
			if (h.carry >= 0 || h.pull != null || h.piece) {
				if (h.grabber.isGrabbing) {
					h.grabber.ForceRelease();
				}
				num = false;
			} else {
				num = true;
			}
			h.grabber.enabled = num;
		}

		private static VRIK IkOf(GrahamVRNetworkPlayer p)
		{
			// Rebuilt from native code (token 0x06000DF4, RVA 0x3017AB4)
			if (!p) {
				return null;
			}
			if (ikCache.TryGetValue(p, out (VRIK ik, float until) cached) && cached.ik && cached.ik.isActiveAndEnabled && Time.time < cached.until) {
				return cached.ik;
			}
			VRIK ik = GrahamVRBtmMonsterAvatars.FindActiveIk(p.transform);
			ikCache[p] = (ik, Time.time + 0.5f);
			return ik;
		}

		private static bool InRange(GrahamVRNetworkPlayer p, Vector3 at, float reach)
		{
			// Rebuilt from native code (token 0x06000DF5, RVA 0x3016C5C)
			bool flag;
			if ((bool)p) {
				if ((bool)p.Head) {
					var lossyScale = p.transform.lossyScale;
					var position = p.Head.position;
					flag = (position.z - at.z) * (position.z - at.z) + ((position.x - at.x) * (position.x - at.x) + (position.y - at.y) * (position.y - at.y)) < ((lossyScale.y < 1f ? 1f : lossyScale.y) * 2.2f + reach) * ((lossyScale.y < 1f ? 1f : lossyScale.y) * 2.2f + reach);
					return flag;
				}
			}
			flag = false;
			return flag;
		}

		private void TryGrab(Hand h, Transform me)
		{
			// Rebuilt from native code (token 0x06000DF6, RVA 0x301594C)
			var num5 = 0f;
			var manager = GrahamVRNetworkManager.Manager;
			if (manager == null) return;
			var reach = this.Reach;
			var survivors = gm.round.survivors;
			float num;
			float num2;
			int num3;
			int num4;
			if (survivors.Length < 1) {
				num3 = -1;
				num4 = -1;
			} else {
				num3 = -1;
				num4 = -1;
				var num6 = reach;
				var local = 0;
				var num7 = survivors.Length & 0xFFFFFFFF;
				while (true) {
					var num8 = survivors[local];
					if (held.ContainsKey(num8)) {
						num2 = num6;
					} else if ((bool)GrahamVRBtmDismember.Instance && GrahamVRBtmDismember.Instance.Doomed(num8)) {
						num2 = num6;
					} else {
						var playerByActorId = manager.GetPlayerByActorId(num8);
						if (!GrahamVRBtmMonsterGrab.InRange(playerByActorId, me.position, num6)) {
							num2 = num6;
						} else {
							var num9 = GrahamVRBtmMonsterGrab.NearestRole(playerByActorId, me.position, out num5);
							if (!GrahamVRForklift.IsDriver(num8)) {
								num = num5;
							} else {
								var local2 = num5 * 0.45f;
								num5 = local2;
								num = local2;
							}
							if (num9 < 0) {
								num2 = num6;
							} else if (!(num < num6)) {
								num2 = num6;
							} else {
								num3 = num9;
								num4 = num8;
								num2 = num;
							}
						}
					}
					if (local + 1 < (int)survivors.Length) {
						num6 = num2;
						local++;
						num7 = survivors.Length;
						continue;
					}
					break;
				}
			}
			var local3 = num4;
			if (local3 < 0) return;
			var playerByActorId2 = manager.GetPlayerByActorId(local3);
			var activeIk = GrahamVRBtmMonsterAvatars.FindActiveIk(playerByActorId2.transform);
			Transform transform;
			if (!(bool)activeIk) {
				transform = null;
			} else {
				transform = GrahamVRBtmMonsterGrab.RoleBone(activeIk.references, num3);
			}
			if (!(bool)playerByActorId2.Head) return;
			var head2 = GrahamVR.Company.GrahamVRLocalPlayer.Head;
			Transform head;
			if ((bool)head2) {
				var position = head2.position;
				if (!(bool)transform) {
					head = playerByActorId2.Head;
				} else {
					head = transform;
				}
				if (BtmLocalFreeze.MapBetween(position, head.position)) return;
			}
			var position2 = playerByActorId2.Head.position;
			float x;
			float y;
			float z;
			if (!(bool)transform) {
				var position3 = me.position;
				x = position3.x;
				y = position3.y;
				z = position3.z;
			} else {
				var position4 = transform.position;
				x = position4.x;
				y = position4.y;
				z = position4.z;
			}
			var vector3 = Quaternion.Inverse(me.rotation) * new Vector3(position2.x - x, position2.y - y, position2.z - z);
			Grabbed(local3, GrahamVRBtmRoundManager.LocalActor, h.left, num3, vector3, me.rotation);
			var photonView = this.photonView;
			var array = new object[] { (int)local3, GrahamVRBtmRoundManager.LocalActor, h.left, ((int)num3), vector3, me.rotation };
			photonView.RPC("RPC_Grabbed", RpcTarget.Others, array);
			GrahamVRBtmMonsterGrab.Haptic(h.node, hapticAmplitude, 0.15f);
		}

		private void Release(Hand h)
		{
			// Rebuilt from native code (token 0x06000DF7, RVA 0x3014974)
			var carry = h.carry;
			h.carry = -1;
			GrahamVRBtmMonsterGrab.Busy(h);
			if (carry < 0) return;
			float num;
			float num2;
			float num3;
			float num4;
			float local;
			if (!(Mathf.Sqrt(h.velocity.x * h.velocity.x + h.velocity.y * h.velocity.y + h.velocity.z * h.velocity.z) < 1.5f)) {
				var local2 = h.velocity.z * throwBoost;
				num4 = h.velocity.x * throwBoost;
				local = h.velocity.y * throwBoost;
				if (!(local2 * local2 + (h.velocity.x * throwBoost * (h.velocity.x * throwBoost) + h.velocity.y * throwBoost * (h.velocity.y * throwBoost)) > (maxThrowSpeed * maxThrowSpeed))) {
					num2 = h.velocity.y * throwBoost;
					num = h.velocity.x * throwBoost;
					num3 = local2;
				} else {
					var local3 = h.velocity.x * throwBoost / Mathf.Sqrt(local2 * local2 + (h.velocity.x * throwBoost * (h.velocity.x * throwBoost) + h.velocity.y * throwBoost * (h.velocity.y * throwBoost)));
					var local4 = h.velocity.y * throwBoost / Mathf.Sqrt(local2 * local2 + (h.velocity.x * throwBoost * (h.velocity.x * throwBoost) + h.velocity.y * throwBoost * (h.velocity.y * throwBoost)));
					var local5 = local2 / Mathf.Sqrt(local2 * local2 + (h.velocity.x * throwBoost * (h.velocity.x * throwBoost) + h.velocity.y * throwBoost * (h.velocity.y * throwBoost)));
					num4 = local3 * maxThrowSpeed;
					local = local4 * maxThrowSpeed;
					num2 = local4 * maxThrowSpeed;
					num = local3 * maxThrowSpeed;
					num3 = maxThrowSpeed * local5;
				}
			} else {
				num4 = Vector3.zero.x;
				local = Vector3.zero.y;
				num2 = Vector3.zero.y;
				num = Vector3.zero.x;
				num3 = Vector3.zero.z;
			}
			Released(carry, GrahamVRBtmRoundManager.LocalActor, new Vector3(num, num2, num3));
			var photonView = this.photonView;
			var array = new object[] { carry, (object)new Vector3(num, num2, num3) };
			photonView.RPC("RPC_Released", RpcTarget.Others, array);
		}

		private void LetGoAll(Hand h)
		{
			// Rebuilt from native code (token 0x06000DF8, RVA 0x3013E7C)
			if (h.carry >= 0) {
				Release(h);
			}
			if (h.pull != null) {
				EndPull(h);
			}
			if (!h.piece) return;
			h.piece = false;
			GrahamVRBtmMonsterGrab.Busy(h);
		}

		private bool TryPull(Hand h, Transform me)
		{
			// Rebuilt from native code (token 0x06000DF9, RVA 0x30152FC)
			GrahamVRNetworkManager manager = GrahamVRNetworkManager.Manager;
			if (manager == null || held.Count == 0) {
				return false;
			}
			float best = Reach;
			int victim = -1;
			int part = -1;
			foreach (KeyValuePair<int, Held> kv in held) {
				Held hd = kv.Value;
				if (hd.releasing) {
					continue;
				}
				GrahamVRNetworkPlayer p = manager.GetPlayerByActorId(kv.Key);
				if (!p) {
					continue;
				}
				int pt = PartOfRole(NearestRole(p, me.position, out float d));
				if (pt < 0 || d >= best || (GrahamVRBtmDismember.Instance && GrahamVRBtmDismember.Instance.Has(kv.Key, pt))) {
					continue;
				}
				if (hd.monster == GrahamVRBtmRoundManager.LocalActor && hd.left == h.left) {
					continue;
				}
				best = d;
				victim = kv.Key;
				part = pt;
			}
			if (victim < 0) {
				return false;
			}
			StartPull(victim, GrahamVRBtmRoundManager.LocalActor, h.left, part);
			photonView.RPC("RPC_Pull", RpcTarget.Others, victim, h.left, part);
			Haptic(h.node, hapticAmplitude, 0.12f);
			return true;
		}

		private void EndPull(Hand h)
		{
			// Rebuilt from native code (token 0x06000DFA, RVA 0x3014C80)
			var pull = h.pull;
			h.pull = null;
			GrahamVRBtmMonsterGrab.Busy(h);
			if (pull == null) return;
			StopPull(pull.monster, pull.left);
			var photonView = this.photonView;
			var array = new object[] { h.left };
			photonView.RPC("RPC_Unpull", RpcTarget.Others, array);
		}

		private void PullFeel(Hand h)
		{
			// Rebuilt from native code (token 0x06000DFB, RVA 0x3014DE0)
			Pull pull = h.pull;
			if (!pulls.Contains(pull)) {
				h.pull = null;
				Busy(h);
				return;
			}
			Haptic(h.node, Mathf.Clamp01(pull.stretch * 1.6f + 0.12f), 0.03f);
			if (pull.sent) {
				return;
			}
			if (pull.gore) {
				GrahamVRBtmGoreBody body = GrahamVRBtmGoreBody.Get(pull.victim);
				if (!body || !body.ReadyToTear(pull.part, PullMul)) {
					return;
				}
				pull.sent = true;
				foreach (Hand hand in hands) {
					Haptic(hand.node, 1f, 0.3f);
				}
				if (GrahamVRBtmDismember.Instance) {
					GrahamVRBtmDismember.Instance.RequestRip(pull.victim, pull.part, h.left ? 0 : 1);
				}
				return;
			}
			if (pull.stretch < ((pull.part == 4 || pull.part == 5) ? lethalStretch : tearStretch) / PullMul) {
				return;
			}
			pull.sent = true;
			bool left = h.left;
			if (held.TryGetValue(pull.victim, out Held hd) && hd.monster == GrahamVRBtmRoundManager.LocalActor && PartOfRole(hd.role) == pull.part && pull.part != 5) {
				left = hd.left;
			}
			foreach (Hand hand in hands) {
				Haptic(hand.node, 1f, 0.3f);
			}
			if (GrahamVRBtmDismember.Instance) {
				GrahamVRBtmDismember.Instance.RequestRip(pull.victim, pull.part, left ? 0 : 1);
			}
		}

		private void FindGrabbers()
		{
			// Rebuilt from native code (token 0x06000DFC, RVA 0x3013690)
			if (!(!(Time.unscaledTime < nextHandSearch))) {
				if ((bool)hands[0].grabber) {
					if ((bool)hands[1].grabber) return;
				}
			}
			nextHandSearch = Time.unscaledTime + 1f;
			var objectsByType = Object.FindObjectsByType<GrahamVRGrabPhysics>(FindObjectsInactive.Include, FindObjectsSortMode.None);
			for (int local = 0; local < objectsByType.Length; local++) {
				var grahamVRGrabPhysics = objectsByType[(int)local];
				if (!((bool)grahamVRGrabPhysics.GetComponentInParent<GrahamVRNetworkPlayer>())) {
					hands[(grahamVRGrabPhysics.eh != easyInputs.EasyHand.LeftHand ? 1 : 0)].grabber = grahamVRGrabPhysics;
				}
			}
		}

		[PunRPC]
		private void RPC_Grabbed(int victim, int monster, bool left, int role, Vector3 headLocal, Quaternion handRot, PhotonMessageInfo info)
		{
			// Rebuilt from native code (token 0x06000DFF, RVA 0x30197B8)
			if (info.Sender == null) return;
			if (info.Sender.ActorNumber != monster) return;
			Grabbed(victim, monster, left, role, headLocal, handRot);
		}

		private void Grabbed(int victim, int monster, bool left, int role, Vector3 headLocal, Quaternion handRot)
		{
			// Rebuilt from native code (token 0x06000E00, RVA 0x3018750)
			if (!gm || !gm.round.active) {
				return;
			}
			if (System.Array.IndexOf(gm.round.monsters, monster) < 0 || System.Array.IndexOf(gm.round.survivors, victim) < 0) {
				return;
			}
			if (GrahamVRBtmDismember.Instance && GrahamVRBtmDismember.Instance.Doomed(victim)) {
				return;
			}
			if (held.TryGetValue(victim, out Held old) && !old.releasing) {
				if (old.monster < monster) {
					return;
				}
				Unpin(old, false);
				held.Remove(victim);
				if (old.monster == GrahamVRBtmRoundManager.LocalActor && old.monster != monster) {
					Hand hand = hands[old.left ? 0 : 1];
					hand.carry = -1;
					Busy(hand);
				}
			}
			letGo.RemoveAll(x => x.victim == victim);
			GrahamVRNetworkManager manager = GrahamVRNetworkManager.Manager;
			GrahamVRNetworkPlayer p = manager != null ? manager.GetPlayerByActorId(victim) : null;
			if (!p || !p.Head) {
				return;
			}
			GrahamVRForkliftSeat.StandActor(victim);
			GrahamVRSeat.StandActor(victim);
			Held hd = new Held { victim = victim, monster = monster, role = role, left = left };
			hd.headLocal = headLocal;
			hd.rot0 = handRot;
			hd.since = Time.time;
			hd.ik = GrahamVRBtmMonsterAvatars.FindActiveIk(p.transform);
			if (hd.ik) {
				hd.rootRot0 = hd.ik.transform.rotation;
				hd.headHeight = Mathf.Max(0.4f, p.Head.position.y - hd.ik.transform.position.y);
				hd.floorFix = hd.ik.GetComponent<GrahamVRPMlocationFix>();
				if (hd.floorFix) {
					hd.floorFixWas = hd.floorFix.enabled;
					hd.floorFix.enabled = false;
				}
				hd.locoWas = hd.ik.solver.locomotion.weight;
				hd.ik.solver.locomotion.weight = 0f;
			}
			held[victim] = hd;
			if (GrahamVRBtmRoundManager.LocalActor == monster) {
				hands[left ? 0 : 1].carry = victim;
				Busy(hands[left ? 0 : 1]);
			}
			if (victim == GrahamVRBtmRoundManager.LocalActor) {
				BtmLocalFreeze.Freeze();
				Haptic(XRNode.LeftHand, 0.9f, 0.35f);
				Haptic(XRNode.RightHand, 0.9f, 0.35f);
			}
			if (GrahamVRGoreFX.A != null) {
				GrahamVRGoreFX.Sound(GrahamVRGoreFX.A.squelch, p.Head.position, 0.5f, 0.08f, 14f);
			}
		}

		[PunRPC]
		private void RPC_Released(int victim, Vector3 velocity, PhotonMessageInfo info)
		{
			// Rebuilt from native code (token 0x06000E01, RVA 0x301A1F4)
			if (info.Sender == null) return;
			float x;
			float z;
			float y;
			if (!(velocity.z * velocity.z + (velocity.x * velocity.x + velocity.y * velocity.y) > (maxThrowSpeed * maxThrowSpeed))) {
				x = velocity.x;
				z = velocity.z;
				y = velocity.y;
			} else {
				x = velocity.x / Mathf.Sqrt(velocity.z * velocity.z + (velocity.x * velocity.x + velocity.y * velocity.y)) * maxThrowSpeed;
				z = velocity.z / Mathf.Sqrt(velocity.z * velocity.z + (velocity.x * velocity.x + velocity.y * velocity.y)) * maxThrowSpeed;
				y = velocity.y / Mathf.Sqrt(velocity.z * velocity.z + (velocity.x * velocity.x + velocity.y * velocity.y)) * maxThrowSpeed;
			}
			Released(victim, info.Sender.ActorNumber, new Vector3(x, y, z));
		}

		private void Released(int victim, int monster, Vector3 velocity)
		{
			// Rebuilt from native code (token 0x06000E02, RVA 0x3018FD4)
			Held held2 = default;
			if (!held.TryGetValue(victim, out held2)) return;
			if (held2.monster != monster) return;
			Drop(held2, velocity);
		}

		private void Drop(Held hd, Vector3 velocity)
		{
			// Rebuilt from native code (token 0x06000E03, RVA 0x301A2DC)
			held.Remove(hd.victim);
			Unpin(hd, true);
			pulls.RemoveAll(pl => {
				var victim = pl.victim;
				var victim2 = hd.victim;
				if (!(victim != victim2)) {
					GrahamVRBtmMonsterGrab.ForgetPull(pl, false);
				}
				return victim == victim2;
			});
			if (!(hd.victim != GrahamVRBtmRoundManager.LocalActor)) {
				BtmLocalFreeze.Release(velocity);
			}
			if (hd.monster != GrahamVRBtmRoundManager.LocalActor) return;
			if (hands[((hd.left ? 1 : 0) ^ 1)].carry != hd.victim) return;
			hands[((hd.left ? 1 : 0) ^ 1)].carry = -1;
			GrahamVRBtmMonsterGrab.Busy(hands[((hd.left ? 1 : 0) ^ 1)]);
		}

		private void Unpin(Held hd, bool blend)
		{
			// Rebuilt from native code (token 0x06000E04, RVA 0x30197E0)
			if (hd.ik) {
				if (hd.floorFix) {
					hd.floorFix.enabled = hd.floorFixWas;
				}
				Vector3 fwd = Vector3.ProjectOnPlane(hd.ik.transform.forward, Vector3.up);
				hd.ik.transform.rotation = fwd.sqrMagnitude > 0.0001f ? Quaternion.LookRotation(fwd, Vector3.up) : Quaternion.identity;
				hd.ik.solver.locomotion.weight = hd.locoWas;
				if (hd.ik.solver.initiated) {
					hd.ik.solver.Reset();
				}
				GrahamVRNetworkManager manager = GrahamVRNetworkManager.Manager;
				GrahamVRNetworkPlayer p = manager != null ? manager.GetPlayerByActorId(hd.victim) : null;
				if (p) {
					realign.Add((hd.ik, p));
				}
			}
			if (!blend || hd.victim == GrahamVRBtmRoundManager.LocalActor || !(hd.lastDelta.sqrMagnitude > 0.0001f)) {
				return;
			}
			hd.releaseT = 0f;
			hd.releasing = true;
			letGo.Add(hd);
		}

		[PunRPC]
		private void RPC_Pull(int victim, bool left, int part, PhotonMessageInfo info)
		{
			// Rebuilt from native code (token 0x06000E05, RVA 0x301A528)
			if (info.Sender == null) return;
			StartPull(victim, info.Sender.ActorNumber, left, part);
		}

		[PunRPC]
		private void RPC_Unpull(bool left, PhotonMessageInfo info)
		{
			// Rebuilt from native code (token 0x06000E06, RVA 0x301A54C)
			if (info.Sender == null) return;
			StopPull(info.Sender.ActorNumber, left);
		}

		private void StartPull(int victim, int monster, bool left, int part)
		{
			// Rebuilt from native code (token 0x06000E07, RVA 0x30190B4)
			if (!gm || !gm.round.active || System.Array.IndexOf(gm.round.monsters, monster) < 0 || !held.ContainsKey(victim)) {
				return;
			}
			StopPull(monster, left);
			GrahamVRNetworkManager manager = GrahamVRNetworkManager.Manager;
			GrahamVRNetworkPlayer p = manager != null ? manager.GetPlayerByActorId(victim) : null;
			Transform hand = HandOf(monster, left);
			VRIK ik = p ? GrahamVRBtmMonsterAvatars.FindActiveIk(p.transform) : null;
			if (!ik || !hand) {
				return;
			}
			Pull pl = new Pull { monster = monster, victim = victim, part = part, left = left, ik = ik };
			Vector3 anchor = PullAnchor(pl, held[victim]);
			pl.length = Mathf.Max(0.15f, LimbLength(ik.references, part));
			pl.rest = Vector3.Distance(anchor, hand.position);
			GrahamVRBtmGoreBody body = GrahamVRBtmGoreBody.Get(victim);
			if (body && part != 5) {
				pl.gore = true;
				body.Grip(monster, left, hand, part);
			} else if (part == 2 || part == 3) {
				pl.legTarget = new GameObject("BTM Pull Target").transform;
			}
			pulls.Add(pl);
			if (GrahamVRBtmRoundManager.LocalActor == monster) {
				hands[left ? 0 : 1].pull = pl;
				Busy(hands[left ? 0 : 1]);
			}
		}

		private void StopPull(int monster, bool left)
		{
			// Rebuilt from native code (token 0x06000E08, RVA 0x30195F8)
			if (pulls.Count < 1) return;
			var count = pulls.Count;
			do {
				if (!(pulls[count - 1].monster != monster || pulls[count - 1].left != left)) {
					GrahamVRBtmMonsterGrab.ForgetPull(pulls[count - 1], false);
					pulls.RemoveAt(count - 1);
				}
				count--;
			} while (count > 0);
		}

		private static void ForgetPull(Pull pl, bool keepFist = false)
		{
			// Rebuilt from native code (token 0x06000E09, RVA 0x301A944)
			if ((bool)pl.legTarget) {
				Object.Destroy(pl.legTarget.gameObject);
			}
			if (!pl.gore) return;
			if (keepFist) return;
			var grahamVRBtmGoreBody = GrahamVRBtmGoreBody.Get(pl.victim);
			if (!(bool)grahamVRBtmGoreBody) return;
			grahamVRBtmGoreBody.ReleaseFist(pl.monster, pl.left, Vector3.zero, false);
		}

		private void OnRipped(int victim, int part, bool dead, int hand, int killer)
		{
			// Rebuilt from native code (token 0x06000E0A, RVA 0x301AAC4)
			for (int i = pulls.Count - 1; i >= 0; i--) {
				Pull pl = pulls[i];
				if (pl.victim != victim || (part != 5 && pl.part != part)) {
					continue;
				}
				if (pl.monster == GrahamVRBtmRoundManager.LocalActor && hands[pl.left ? 0 : 1].pull == pl) {
					hands[pl.left ? 0 : 1].pull = null;
					Busy(hands[pl.left ? 0 : 1]);
				}
				ForgetPull(pl, pl.part == part);
				pulls.RemoveAt(i);
			}
			if (hand >= 0 && GrahamVRBtmRoundManager.LocalActor == killer) {
				hands[hand].piece = true;
				Busy(hands[hand]);
			}
			if (part == 5 && GrahamVRBtmRoundManager.LocalActor == killer) {
				foreach (Hand h in hands) {
					h.piece = true;
					Busy(h);
				}
			}
			if (dead || !held.TryGetValue(victim, out Held hd)) {
				return;
			}
			int heldPart = PartOfRole(hd.role);
			if (part != 5 && heldPart == part) {
				Drop(hd, Vector3.zero);
			}
		}

		private void LateUpdate()
		{
			// Rebuilt from native code (token 0x06000E0B, RVA 0x301ADC4)
			if (held.Count == 0 && letGo.Count == 0) {
				return;
			}
			GrahamVRNetworkManager manager = GrahamVRNetworkManager.Manager;
			if (!gm) {
				return;
			}
			bool active = gm.round.active;
			int[] monsters = gm.round.monsters;
			int[] survivors = gm.round.survivors;
			foreach (Held hd in new List<Held>(held.Values)) {
				GrahamVRNetworkPlayer p = manager != null ? manager.GetPlayerByActorId(hd.victim) : null;
				Transform hand = HandOf(hd.monster, hd.left);
				bool valid = active && System.Array.IndexOf(survivors, hd.victim) >= 0 && System.Array.IndexOf(monsters, hd.monster) >= 0;
				if (!p || !p.Head || !valid || !hand) {
					Drop(hd, Vector3.zero);
					continue;
				}
				Quaternion rot = hand.rotation;
				if (hd.monster != GrahamVRBtmRoundManager.LocalActor) {
					if (hd.hasWrist) {
						rot = Quaternion.Slerp(hd.wrist, rot, 1f - Mathf.Exp(Time.deltaTime * -16f));
					}
					hd.wrist = rot;
					hd.hasWrist = true;
				}
				Vector3 head = hand.position + rot * hd.headLocal;
				Quaternion turn = rot * Quaternion.Inverse(hd.rot0);
				bool local = hd.victim == GrahamVRBtmRoundManager.LocalActor;
				if (local) {
					BtmLocalFreeze.MoveEyesTo(head);
				}
				hd.lastDelta = head - p.Head.position;
				if (!local) {
					float m = Mathf.Sqrt(turn.y * turn.y + turn.w * turn.w);
					if (m > 0.05f) {
						hd.yaw = new Quaternion(0f, turn.y / m, 0f, turn.w / m);
					}
					hd.tilt = turn * Quaternion.Inverse(hd.yaw);
				} else {
					hd.yaw = Quaternion.identity;
					hd.tilt = Quaternion.identity;
				}
				hd.head = head;
				hd.posed = true;
				Pose(p, head, hd.yaw);
				if (hd.ik) {
					Hang(hd, head, hd.yaw);
				}
			}
			for (int i = letGo.Count - 1; i >= 0; i--) {
				Held hd = letGo[i];
				GrahamVRNetworkPlayer p = manager != null ? manager.GetPlayerByActorId(hd.victim) : null;
				hd.releaseT += Time.deltaTime / Mathf.Max(0.05f, releaseBlend);
				if (!p || hd.releaseT >= 1f) {
					letGo.RemoveAt(i);
				} else {
					Shift(p, (1f - Mathf.SmoothStep(0f, 1f, hd.releaseT)) * hd.lastDelta);
				}
			}
			foreach (Pull pl in pulls) {
				if (!held.TryGetValue(pl.victim, out Held hd)) {
					continue;
				}
				GrahamVRNetworkPlayer p = manager != null ? manager.GetPlayerByActorId(pl.victim) : null;
				Transform hand = HandOf(pl.monster, pl.left);
				if (!p || !hand || !pl.ik) {
					continue;
				}
				if (pl.gore) {
					GrahamVRBtmGoreBody body = GrahamVRBtmGoreBody.Get(pl.victim);
					pl.stretch = body ? body.StretchOf(pl.part) : 0f;
					continue;
				}
				Vector3 anchor = PullAnchor(pl, hd);
				pl.stretch = Mathf.Max(0f, Vector3.Distance(anchor, hand.position) - pl.rest) / pl.length;
				if (!pl.creaked && pl.stretch > 0.2f) {
					pl.creaked = true;
					if (GrahamVRGoreFX.A != null) {
						GrahamVRGoreFX.Sound(GrahamVRGoreFX.A.squelch, hand.position, 0.6f, 0.08f, 14f);
					}
				}
				switch (pl.part) {
					case 0:
						Move(p.LeftHand, BeforeTilt(hd, hand.position));
						break;
					case 1:
						Move(p.RightHand, BeforeTilt(hd, hand.position));
						break;
					case 2:
						PullLeg(pl.ik.solver.leftLeg, pl, hand, hd);
						break;
					case 3:
						PullLeg(pl.ik.solver.rightLeg, pl, hand, hd);
						break;
				}
			}
		}

		private static Vector3 BeforeTilt(Held hd, Vector3 world)
		{
			// Rebuilt from native code (token 0x06000E0C, RVA 0x301C8EC)
			float x;
			float z;
			float y;
			if (!hd.posed) {
				x = world.x;
				z = world.z;
				y = world.y;
			} else {
				var z_2 = hd.head.z;
				var x_2 = hd.head.x;
				var y_2 = hd.head.y;
				var vector3 = Quaternion.Inverse(hd.tilt) * new Vector3(world.x - hd.head.x, world.y - hd.head.y, world.z - hd.head.z);
				x = x_2 + vector3.x;
				z = z_2 + vector3.z;
				y = y_2 + vector3.y;
			}
			return new Vector3(x, y, z);
		}

		internal void PostIk()
		{
			// Rebuilt from native code (token 0x06000E0D, RVA 0x301CE28)
			foreach (Held hd in held.Values) {
				if (!hd.posed || !hd.ik) {
					continue;
				}
				hd.posed = false;
				Transform t = hd.ik.transform;
				t.SetPositionAndRotation(hd.head + hd.tilt * (t.position - hd.head), hd.tilt * t.rotation);
			}
		}

		internal void Unshift()
		{
			// Rebuilt from native code (token 0x06000E0E, RVA 0x301D124)
			for (int i = moved.Count - 1; i >= 0; i--) {
				if (moved[i].t) {
					moved[i].t.SetPositionAndRotation(moved[i].pos, moved[i].rot);
				}
			}
			moved.Clear();
			for (int i = legsMoved.Count - 1; i >= 0; i--) {
				legsMoved[i].leg.target = legsMoved[i].target;
				legsMoved[i].leg.positionWeight = legsMoved[i].weight;
			}
			legsMoved.Clear();
			foreach ((VRIK ik, GrahamVRNetworkPlayer p) in realign) {
				if (!ik || !p || !p.Head) {
					continue;
				}
				if (held.ContainsKey(p.photonView ? p.photonView.OwnerActorNr : -1)) {
					continue;
				}
				Vector3 fwd = Vector3.ProjectOnPlane(p.Head.forward, Vector3.up);
				if (fwd.sqrMagnitude < 0.0001f) {
					fwd = Vector3.ProjectOnPlane(p.Head.up, Vector3.up);
				}
				if (fwd.sqrMagnitude < 0.0001f) {
					continue;
				}
				float y = ik.transform.position.y;
				ik.transform.SetPositionAndRotation(new Vector3(p.Head.position.x, y, p.Head.position.z), Quaternion.LookRotation(fwd.normalized, Vector3.up));
				if (ik.solver.initiated) {
					ik.solver.Reset();
				}
			}
			realign.Clear();
		}

		private void Shift(GrahamVRNetworkPlayer p, Vector3 delta)
		{
			// Rebuilt from native code (token 0x06000E0F, RVA 0x301C79C)
			var position = p.Head.position;
			Move(p.Head, new Vector3(delta.x + position.x, delta.y + position.y, delta.z + position.z));
			if ((bool)p.LeftHand) {
				var position2 = p.LeftHand.position;
				Move(p.LeftHand, new Vector3(delta.x + position2.x, delta.y + position2.y, delta.z + position2.z));
			}
			if (!(bool)p.RightHand) return;
			var position3 = p.RightHand.position;
			Move(p.RightHand, new Vector3(delta.x + position3.x, delta.y + position3.y, delta.z + position3.z));
		}

		private void Move(Transform t, Vector3 to)
		{
			// Rebuilt from native code (token 0x06000E10, RVA 0x301C97C)
			if (!t) {
				return;
			}
			moved.Add((t, t.position, t.rotation));
			t.position = to;
		}

		private void MoveRot(Transform t, Vector3 to, Quaternion rot)
		{
			// Rebuilt from native code (token 0x06000E11, RVA 0x301D9AC)
			if (!t) {
				return;
			}
			moved.Add((t, t.position, t.rotation));
			t.SetPositionAndRotation(to, rot);
		}

		private void Pose(GrahamVRNetworkPlayer p, Vector3 head, Quaternion turn)
		{
			// Rebuilt from native code (token 0x06000E12, RVA 0x301C080)
			var position = p.Head.position;
			if ((bool)p.LeftHand) {
				var leftHand = p.LeftHand;
				var position2 = leftHand.position;
				var vector3 = turn * new Vector3(position2.x - position.x, position2.y - position.y, position2.z - position.z);
				var rotation = p.LeftHand.rotation;
				MoveRot(leftHand, new Vector3(head.x + vector3.x, head.y + vector3.y, head.z + vector3.z), new Quaternion(turn.y * rotation.z + (turn.w * rotation.x + turn.x * rotation.w) - turn.z * rotation.y, turn.z * rotation.x + (turn.w * rotation.y + turn.y * rotation.w) - turn.x * rotation.z, turn.x * rotation.y + (turn.w * rotation.z + turn.z * rotation.w) - turn.y * rotation.x, turn.w * rotation.w - turn.x * rotation.x - turn.y * rotation.y - turn.z * rotation.z));
			}
			if ((bool)p.RightHand) {
				var rightHand = p.RightHand;
				var position3 = rightHand.position;
				var vector32 = turn * new Vector3(position3.x - position.x, position3.y - position.y, position3.z - position.z);
				var rotation2 = p.RightHand.rotation;
				MoveRot(rightHand, new Vector3(head.x + vector32.x, head.y + vector32.y, head.z + vector32.z), new Quaternion(turn.y * rotation2.z + (turn.w * rotation2.x + turn.x * rotation2.w) - turn.z * rotation2.y, turn.z * rotation2.x + (turn.w * rotation2.y + turn.y * rotation2.w) - turn.x * rotation2.z, turn.x * rotation2.y + (turn.w * rotation2.z + turn.z * rotation2.w) - turn.y * rotation2.x, turn.w * rotation2.w - turn.x * rotation2.x - turn.y * rotation2.y - turn.z * rotation2.z));
			}
			var rotation3 = p.Head.rotation;
			MoveRot(p.Head, head, new Quaternion(turn.y * rotation3.z + (turn.w * rotation3.x + turn.x * rotation3.w) - turn.z * rotation3.y, turn.z * rotation3.x + (turn.w * rotation3.y + turn.y * rotation3.w) - turn.x * rotation3.z, turn.x * rotation3.y + (turn.w * rotation3.z + turn.z * rotation3.w) - turn.y * rotation3.x, turn.w * rotation3.w - turn.x * rotation3.x - turn.y * rotation3.y - turn.z * rotation3.z));
		}

		private static void Hang(Held hd, Vector3 head, Quaternion turn)
		{
			// Rebuilt from native code (token 0x06000E13, RVA 0x301C3E8)
			float z;
			float x;
			float y;
			var transform = hd.ik.transform;
			var vector3 = hd.rootRot0 * Vector3.forward;
			var local = Vector3.up.z * Vector3.up.z + (Vector3.up.x * Vector3.up.x + Vector3.up.y * Vector3.up.y);
			if (local < Mathf.Epsilon) {
				z = vector3.z;
				x = vector3.x;
				y = vector3.y;
			} else {
				z = vector3.z - Vector3.up.z * (vector3.z * Vector3.up.z + (vector3.x * Vector3.up.x + vector3.y * Vector3.up.y)) / local;
				x = vector3.x - Vector3.up.x * (vector3.z * Vector3.up.z + (vector3.x * Vector3.up.x + vector3.y * Vector3.up.y)) / local;
				y = vector3.y - Vector3.up.y * (vector3.z * Vector3.up.z + (vector3.x * Vector3.up.x + vector3.y * Vector3.up.y)) / local;
			}
			float z_2;
			float x_2;
			float y_2;
			float y_3;
			float w;
			float z_3;
			float x_3;
			if (!(x * x + y * y + z * z > 1e-04f)) {
				y_3 = Quaternion.identity.y;
				w = Quaternion.identity.w;
				z_3 = Quaternion.identity.z;
				x_3 = Quaternion.identity.x;
			} else {
				if (!(Mathf.Sqrt(x * x + y * y + z * z) > 1e-05f)) {
					z_2 = Vector3.zero.z;
					x_2 = Vector3.zero.x;
					y_2 = Vector3.zero.y;
				} else {
					z_2 = z / Mathf.Sqrt(x * x + y * y + z * z);
					x_2 = x / Mathf.Sqrt(x * x + y * y + z * z);
					y_2 = y / Mathf.Sqrt(x * x + y * y + z * z);
				}
				var quaternion = Quaternion.LookRotation(new Vector3(x_2, y_2, z_2), Vector3.up);
				y_3 = quaternion.y;
				w = quaternion.w;
				z_3 = quaternion.z;
				x_3 = quaternion.x;
			}
			transform.SetPositionAndRotation(new Vector3(head.x - hd.headHeight * Vector3.up.x, head.y - hd.headHeight * Vector3.up.y, head.z - Vector3.up.z * hd.headHeight), new Quaternion(turn.y * z_3 + (turn.w * x_3 + turn.x * w) - turn.z * y_3, turn.z * x_3 + (turn.w * y_3 + turn.y * w) - turn.x * z_3, turn.x * y_3 + (turn.w * z_3 + turn.z * w) - turn.y * x_3, turn.w * w - turn.x * x_3 - turn.y * y_3 - turn.z * z_3));
		}

		private void PullLeg(IKSolverVR.Leg leg, Pull pl, Transform hand, Held hd)
		{
			// Rebuilt from native code (token 0x06000E14, RVA 0x301CB64)
			if (!pl.legTarget) {
				return;
			}
			legsMoved.Add((leg, leg.target, leg.positionWeight));
			pl.legTarget.SetPositionAndRotation(BeforeTilt(hd, hand.position), Quaternion.Inverse(hd.tilt) * hand.rotation);
			leg.target = pl.legTarget;
			leg.positionWeight = 1f;
		}

		private static Vector3 PullAnchor(Pull pl, Held hd)
		{
			// Rebuilt from native code (token 0x06000E15, RVA 0x301A570)
			VRIK.References r = pl.ik.references;
			switch (pl.part) {
				case 0:
					return (r.leftUpperArm ? r.leftUpperArm : r.chest).position;
				case 1:
					return (r.rightUpperArm ? r.rightUpperArm : r.chest).position;
				case 2:
					return (r.leftThigh ? r.leftThigh : r.pelvis).position;
				case 3:
					return (r.rightThigh ? r.rightThigh : r.pelvis).position;
				case 4:
					return (r.chest ? r.chest : r.spine).position;
				default:
					Transform hand = HandOf(hd.monster, hd.left);
					return (hand ? hand : r.chest).position;
			}
		}

		private static float LimbLength(VRIK.References rf, int part)
		{
			// Rebuilt from native code (token 0x06000E16, RVA 0x301A7A8)
			float num = default;
			Transform leftForearm = default;
			Transform leftHand = default;
			Transform chest = default;
			switch (part) {
				case 0:
					num = D(rf.leftUpperArm, rf.leftForearm);
					leftForearm = rf.leftForearm;
					leftHand = rf.leftHand;
					return num + D(leftForearm, leftHand);
				case 1:
					num = D(rf.rightUpperArm, rf.rightForearm);
					leftForearm = rf.rightForearm;
					leftHand = rf.rightHand;
					return num + D(leftForearm, leftHand);
				case 2:
					num = D(rf.leftThigh, rf.leftCalf);
					leftForearm = rf.leftCalf;
					leftHand = rf.leftFoot;
					return num + D(leftForearm, leftHand);
				case 3:
					num = D(rf.rightThigh, rf.rightCalf);
					leftForearm = rf.rightCalf;
					leftHand = rf.rightFoot;
					return num + D(leftForearm, leftHand);
				case 4:
					chest = rf.chest;
					break;
				default:
					chest = rf.pelvis;
					break;
			}
			return D(chest, rf.head);
			float D(Transform a, Transform b) {
				float num = default;
				if ((bool)a) {
					if ((bool)b) {
						var position = a.position;
						var position2 = b.position;
						num = Mathf.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y)));
						return num;
					}
				}
				num = 0.4f;
				return num;
			}
		}

		private void OnKilled(int victim, int killer)
		{
			// Rebuilt from native code (token 0x06000E17, RVA 0x301DD0C)
			float x = default;
			Held held2 = default;
			if (held.TryGetValue(victim, out held2)) {
				Drop(held2, Vector3.zero);
			}
			letGo.RemoveAll(x => (x.victim == victim));
			var manager = GrahamVRNetworkManager.Manager;
			GrahamVRNetworkPlayer playerByActorId;
			if (manager == null) {
				playerByActorId = null;
			} else {
				playerByActorId = manager.GetPlayerByActorId(victim);
			}
			var vanish = new Vanish { p = playerByActorId, hidden = new List<Renderer>() };
			float y;
			float z;
			if (!(bool)playerByActorId || !(bool)playerByActorId.Head) {
				x = Vector3.zero.x;
				y = Vector3.zero.y;
				z = Vector3.zero.z;
			} else {
				var position = playerByActorId.Head.position;
				x = position.x;
				y = position.y;
				z = position.z;
			}
			vanish.at = new Vector3(x, y, z);
			vanish.until = Time.time + 6f;
			GrahamVRBtmMonsterGrab.HideAvatar(playerByActorId, vanish.hidden);
			if (!(bool)playerByActorId) return;
			vanished.Add(vanish);
		}

		public static void HideAvatar(GrahamVRNetworkPlayer p, List<Renderer> into)
		{
			// Rebuilt from native code (token 0x06000E18, RVA 0x301E134)
			if (!(bool)p) return;
			var componentsInChildren = p.GetComponentsInChildren<Renderer>(false);
			for (int local = 0; local < componentsInChildren.Length; local++) {
				var renderer = componentsInChildren[(int)local];
				if (renderer.enabled) {
					renderer.enabled = false;
					into.Add(renderer);
				}
			}
		}

		private void UpdateVanished()
		{
			// Rebuilt from native code (token 0x06000E19, RVA 0x3013F1C)
			var local = vanished.Count - 1;
			if (vanished.Count < 1) return;
			var local2 = local;
			int num;
			int num2;
			while (true) {
				var vanish = vanished[local2];
				if (!(bool)vanish.p || !(bool)vanish.p.Head) {
					num = 0;
				} else {
					var position = vanish.p.Head.position;
					num = ((position.x - vanish.at.x) * (position.x - vanish.at.x) + (position.y - vanish.at.y) * (position.y - vanish.at.y) + (position.z - vanish.at.z) * (position.z - vanish.at.z) > 16f ? 1 : 0);
				}
				if (((num | ((!((bool)vanish.p)) ? 1 : 0)) & (1L << 0)) == 0 && !(Time.time > vanish.until)) {
					num2 = local2;
				} else {
					var local3 = local2;
					foreach (var current in vanish.hidden) {
						if (!(bool)current) {
							continue;
						}
						current.enabled = true;
					}
					vanished.RemoveAt(local3);
					num2 = local3;
				}
				if (num2 > 0) {
					local2 = num2 - 1;
					continue;
				}
				break;
			}
		}

		private void OnRoundStart(int[] s, int[] m, string map)
		{
			// Rebuilt from native code (token 0x06000E1A, RVA 0x301E2A0)
			ClearAll();
		}

		private void OnRoundOver(string winner)
		{
			// Rebuilt from native code (token 0x06000E1B, RVA 0x301E2A4)
			ClearAll();
		}

		private void ClearAll()
		{
			// Rebuilt from native code (token 0x06000E1C, RVA 0x3012AF8)
			foreach (Held hd in new List<Held>(held.Values)) {
				Drop(hd, Vector3.zero);
			}
			held.Clear();
			letGo.Clear();
			foreach (Pull pl in pulls) {
				ForgetPull(pl);
			}
			pulls.Clear();
			foreach (Hand h in hands) {
				h.pull = null;
				h.carry = -1;
				h.piece = false;
				Busy(h);
			}
			Unshift();
			foreach (Vanish v in vanished) {
				foreach (Renderer r in v.hidden) {
					if (r) {
						r.enabled = true;
					}
				}
			}
			vanished.Clear();
			BtmLocalFreeze.Release(Vector3.zero);
		}

		public static Transform HandOf(int actor, bool left)
		{
			// Rebuilt from native code (token 0x06000E1D, RVA 0x3013908)
			GrahamVRNetworkPlayer playerByActorId;
			var manager = GrahamVRNetworkManager.Manager;
			if (manager == null) {
				playerByActorId = null;
			} else {
				playerByActorId = manager.GetPlayerByActorId(actor);
			}
			Transform rightHand;
			Transform transform;
			if (!(bool)playerByActorId) {
				transform = null;
			} else {
				if (!left) {
					rightHand = playerByActorId.RightHand;
				} else {
					rightHand = playerByActorId.LeftHand;
				}
				transform = rightHand;
			}
			return transform;
		}

		private static Transform RoleBone(VRIK.References r, int role)
		{
			// Rebuilt from native code (token 0x06000E1E, RVA 0x3017CB4)
			switch (role) {
				case Pelvis:
					return r.pelvis;
				case Spine:
					return r.spine ? r.spine : r.pelvis;
				case Chest:
					return r.chest ? r.chest : r.spine;
				case HeadRole:
					return r.head;
				case UpperArmL:
					return r.leftUpperArm;
				case LowerArmL:
					return r.leftForearm;
				case UpperArmR:
					return r.rightUpperArm;
				case LowerArmR:
					return r.rightForearm;
				case ThighL:
					return r.leftThigh;
				case CalfL:
					return r.leftCalf;
				case ThighR:
					return r.rightThigh;
				case CalfR:
					return r.rightCalf;
				default:
					return r.chest;
			}
		}

		public static int PartOfRole(int role)
		{
			// Rebuilt from native code (token 0x06000E1F, RVA 0x3019094)
			switch (role) {
				case Pelvis:
				case Spine:
				case Chest:
					return 5;
				case HeadRole:
					return 4;
				case UpperArmL:
				case LowerArmL:
					return 0;
				case UpperArmR:
				case LowerArmR:
					return 1;
				case ThighL:
				case CalfL:
					return 2;
				case ThighR:
				case CalfR:
					return 3;
				default:
					return -1;
			}
		}

		public static int NearestRole(GrahamVRNetworkPlayer p, Vector3 at, out float dist)
		{
			// Rebuilt from native code (token 0x06000E20, RVA 0x3016D80)
			dist = float.MaxValue;
			VRIK ik = IkOf(p);
			if (!ik) {
				return -1;
			}
			VRIK.References r = ik.references;
			Vector3 lossy = p.transform.lossyScale;
			Vector3 up = ik.transform.up;
			(Transform a, Transform b, Vector3 tip, float radius, int role)[] segments = new (Transform, Transform, Vector3, float, int)[] {
				(r.pelvis, r.spine ? r.spine : r.chest, Vector3.zero, 0.16f, Pelvis),
				(r.spine, r.chest, Vector3.zero, 0.16f, Spine),
				(r.chest, r.neck ? r.neck : r.head, Vector3.zero, 0.15f, Chest),
				(r.neck, r.head, Vector3.zero, 0.07f, HeadRole),
				(r.head, null, up * 0.22f, 0.13f, HeadRole),
				(r.leftShoulder, r.leftUpperArm, Vector3.zero, 0.07f, UpperArmL),
				(r.leftUpperArm, r.leftForearm, Vector3.zero, 0.07f, UpperArmL),
				(r.leftForearm, r.leftHand, Vector3.zero, 0.06f, LowerArmL),
				(r.leftHand, null, Vector3.zero, 0.07f, LowerArmL),
				(r.rightShoulder, r.rightUpperArm, Vector3.zero, 0.07f, UpperArmR),
				(r.rightUpperArm, r.rightForearm, Vector3.zero, 0.07f, UpperArmR),
				(r.rightForearm, r.rightHand, Vector3.zero, 0.06f, LowerArmR),
				(r.rightHand, null, Vector3.zero, 0.07f, LowerArmR),
				(r.leftThigh, r.leftCalf, Vector3.zero, 0.09f, ThighL),
				(r.leftCalf, r.leftFoot, Vector3.zero, 0.07f, CalfL),
				(r.leftFoot, null, Vector3.zero, 0.07f, CalfL),
				(r.rightThigh, r.rightCalf, Vector3.zero, 0.09f, ThighR),
				(r.rightCalf, r.rightFoot, Vector3.zero, 0.07f, CalfR),
				(r.rightFoot, null, Vector3.zero, 0.07f, CalfR)
			};
			float scale = Mathf.Max(0.3f, lossy.y);
			int best = -1;
			foreach ((Transform a, Transform b, Vector3 tip, float radius, int role) in segments) {
				if (!a || a.lossyScale.sqrMagnitude < 1e-06f) {
					continue;
				}
				Vector3 from = a.position;
				Vector3 to = (b && b.lossyScale.sqrMagnitude > 1e-06f) ? b.position : from + tip * scale;
				float d = Mathf.Max(0f, DistToSegment(at, from, to) - radius * scale);
				if (d < dist) {
					dist = d;
					best = role;
				}
			}
			return best;
		}

		private static float DistToSegment(Vector3 p, Vector3 a, Vector3 b)
		{
			// Rebuilt from native code (token 0x06000E21, RVA 0x301E2A8)
			float num;
			if (!((b.z - a.z) * (b.z - a.z) + ((b.x - a.x) * (b.x - a.x) + (b.y - a.y) * (b.y - a.y)) > 1e-08f)) {
				num = 0;
			} else {
				var local = ((p.z - a.z) * (b.z - a.z) + ((p.x - a.x) * (b.x - a.x) + (p.y - a.y) * (b.y - a.y))) / ((b.z - a.z) * (b.z - a.z) + ((b.x - a.x) * (b.x - a.x) + (b.y - a.y) * (b.y - a.y)));
				num = (local < 0 ? 0 : (local > 1f ? 1f : local));
			}
			return Mathf.Sqrt((p.z - (a.z + (b.z - a.z) * num)) * (p.z - (a.z + (b.z - a.z) * num)) + ((p.x - (a.x + (b.x - a.x) * num)) * (p.x - (a.x + (b.x - a.x) * num)) + (p.y - (a.y + (b.y - a.y) * num)) * (p.y - (a.y + (b.y - a.y) * num))));
		}

		private static void Haptic(XRNode node, float amp, float dur)
		{
			// Rebuilt from native code (token 0x06000E22, RVA 0x3018180)
			var deviceAtXRNode = InputDevices.GetDeviceAtXRNode(node);
			if (!deviceAtXRNode.isValid) return;
			deviceAtXRNode.SendHapticImpulse(0, amp, dur);
		}

		public GrahamVRBtmMonsterGrab()
		{
			// Rebuilt from native code (token 0x06000E23, RVA 0x301E3EC)
			grabRadius = 0.3f; grabWindow = 0.35f; maxHold = 25f; maxThrowSpeed = 14f;
			throwBoost = 1.3f; hapticAmplitude = 0.6f; tearStretch = 0.45f; lethalStretch = 0.55f;
			releaseBlend = 0.35f;
			held = new Dictionary<int, Held>();
			letGo = new List<Held>();
			pulls = new List<Pull>();
			hands = new Hand[] {
				new Hand { node = XRNode.LeftHand, left = true },
				new Hand { node = XRNode.RightHand, left = false }
			};
			moved = new List<System.ValueTuple<Transform, Vector3, Quaternion>>();
			legsMoved = new List<System.ValueTuple<IKSolverVR.Leg, Transform, float>>();
			realign = new List<System.ValueTuple<VRIK, GrahamVRNetworkPlayer>>();
			vanished = new List<Vanish>();
			strayFreezeSince = -1f;
			slappedAt = new Dictionary<int, float>();
		}

		static GrahamVRBtmMonsterGrab()
		{
			// Rebuilt from native code (token 0x06000E24, RVA 0x301E7FC)
			GrahamVRBtmMonsterGrab.ikCache = new Dictionary<GrahamVRNetworkPlayer, System.ValueTuple<VRIK, float>>();
		}
	}
}
