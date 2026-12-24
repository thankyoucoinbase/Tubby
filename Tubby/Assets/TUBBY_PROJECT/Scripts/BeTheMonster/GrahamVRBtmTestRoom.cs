using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.XR;

namespace GrahamVR.BTM
{
	[DefaultExecutionOrder(9100)]
	public class GrahamVRBtmTestRoom : MonoBehaviour
	{
		private class Slot
		{
			public GrahamVRBtmGoreBody body;

			public float respawnAt;

			public Vector3 home;

			public Quaternion homeRot;
		}

		private class Hand
		{
			public bool left;

			public XRNode node;

			public GrahamVRGrabPhysics grabber;

			public bool gripWas;

			public float gripStart;

			public GrahamVRBtmGoreBody body;

			public int part;

			public bool torso;

			public bool piece;

			public float startSep;

			public bool carry;

			public Vector3 carryPos;

			public Quaternion carryRot;

			public Vector3 lastPos;

			public Vector3 velocity;

			public float nextSlap;

			public bool Busy
			{
				get
				{
					// Rebuilt from native code (token 0x06000F3E, RVA 0x303491C)
					return (bool)body;
				}
			}

			public Hand()
			{
				// Rebuilt from native code (token 0x06000F3F, RVA 0x303678C)
				gripStart = -10f;
				part = -1;
			}
		}

		public const string PropKey = "btmTest";

		[Header("Room")]
		public Vector3 roomSize;

		public Vector3 roomOffset;

		public float spawnRange;

		[Header("Dummies")]
		public Transform[] spots;

		public Color dummyColour;

		public float dummyScale;

		public float respawnDelay;

		public float goreLifetime;

		[Header("Grabbing")]
		public float grabRadius;

		public float splitPull;

		public float throwBoost;

		public float maxThrowSpeed;

		public float hapticAmplitude;

		public const int TesterId = -77;

		private const int DummyActorBase = -1001;

		private string testing;

		private Slot[] slots;

		private readonly List<GrahamVRBtmGoreBody> dead;

		private readonly Hand[] hands;

		private float nextHandSearch;

		public static Transform debugHandL;

		public static Transform debugHandR;

		public static bool debugGripL;

		public static bool debugGripR;

		public static bool debugInput;

		public static GrahamVRBtmTestRoom Instance { get; private set; }

		public static bool LocalTesting
		{
			get
			{
				// Rebuilt from native code (token 0x06000F17, RVA 0x30327A8)
				bool flag;
				if (!(bool)GrahamVRBtmTestRoom.Instance) {
					flag = false;
				} else {
					flag = GrahamVRBtmTestRoom.Instance.testing != null;
				}
				return flag;
			}
		}

		public static string TestMonsterId
		{
			get
			{
				// Rebuilt from native code (token 0x06000F18, RVA 0x303287C)
				string testing2;
				if (!(bool)GrahamVRBtmTestRoom.Instance) {
					testing2 = null;
				} else {
					testing2 = GrahamVRBtmTestRoom.Instance.testing;
				}
				return testing2;
			}
		}

		private Bounds Room
		{
			get
			{
				// Rebuilt from native code (token 0x06000F22, RVA 0x3033350)
				Bounds result = default;
				var vector3 = this.transform.TransformPoint(roomOffset);
				var lossyScale = this.transform.lossyScale;
				var x = roomSize.x;
				var y = roomSize.y;
				var z = roomSize.z;
				result.center = new Vector3(0f, 0f, 0f); result.extents = new Vector3(0f, 0f, 0f);
				result.center = vector3;
				{ var __copy8_3 = result.extents; __copy8_3.z = z * Mathf.Abs(lossyScale.z) * 0.5f; result.extents = __copy8_3; }
				{ var __copy9_3 = result.extents; __copy9_3.x = x * Mathf.Abs(lossyScale.x) * 0.5f; result.extents = __copy9_3; } { var __copy9_74 = result.extents; __copy9_74.y = y * Mathf.Abs(lossyScale.y) * 0.5f; result.extents = __copy9_74; }
				return result;
			}
		}

		private static float ReachMul
		{
			get
			{
				// Rebuilt from native code (token 0x06000F2E, RVA 0x303483C)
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
				// Rebuilt from native code (token 0x06000F2F, RVA 0x30348AC)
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

		public static event Action Changed;

		private static void Publish(string id)
		{
			// Rebuilt from native code (token 0x06000F1B, RVA 0x3032AC0)
			if (!Photon.Pun.PhotonNetwork.InRoom) return;
			if (Photon.Pun.PhotonNetwork.LocalPlayer == null) return;
			var localPlayer = Photon.Pun.PhotonNetwork.LocalPlayer;
			var hashtable = new ExitGames.Client.Photon.Hashtable();
			hashtable.Add("btmTest", (id == null ? "" : id));
			localPlayer.SetCustomProperties(hashtable, null, null);
		}

		private void Awake()
		{
			// Rebuilt from native code (token 0x06000F1C, RVA 0x3032C04)
			GrahamVRBtmTestRoom.Instance = this;
		}

		private void OnDestroy()
		{
			// Rebuilt from native code (token 0x06000F1D, RVA 0x3032C5C)
			if (GrahamVRBtmTestRoom.Instance == this) {
				GrahamVRBtmTestRoom.Instance = null;
			}
			Clear();
		}

		private void OnDisable()
		{
			// Rebuilt from native code (token 0x06000F1E, RVA 0x3032E70)
			StopTesting();
			Clear();
		}

		public bool Become(string monsterId)
		{
			// Rebuilt from native code (token 0x06000F1F, RVA 0x3032F68)
			bool flag;
			if (!GrahamVRBtmTestRoom.InRound()) {
				if (!String.IsNullOrEmpty(monsterId)) {
					if (Photon.Pun.PhotonNetwork.InRoom) {
						testing = monsterId;
						GrahamVRBtmTestRoom.Publish(testing);
						GrahamVRBtmTestRoom.Changed?.Invoke();
						flag = true;
						return flag;
					}
				}
			}
			flag = false;
			return flag;
		}

public void StopTesting()
		{
			// Rebuilt from native code (token 0x06000F20, RVA 0x3032E88)
			if (testing == null) return;
			testing = null;
			Publish(null);
			foreach (var h in hands) {
				LetGo(h);
			}
			Changed?.Invoke();
		}

		private static bool InRound()
		{
			// Rebuilt from native code (token 0x06000F21, RVA 0x3033038)
			bool flag;
			var instance = GrahamVRBtmRoundManager.Instance;
			if (!(bool)instance || !instance.round.active) {
				flag = false;
				return flag;
			}
			if (!instance.LocalIsMonster) {
				return instance.LocalIsSurvivor;
			}
			flag = true;
			return flag;
		}

		private static Vector3 Abs(Vector3 v)
		{
			// Rebuilt from native code (token 0x06000F23, RVA 0x303340C)
			return new Vector3(Mathf.Abs(v.x), Mathf.Abs(v.y), Mathf.Abs(v.z));
		}

		private static Transform LocalHead()
		{
			// Rebuilt from native code (token 0x06000F24, RVA 0x303341C)
			Transform transform;
			var head = GrahamVR.Company.GrahamVRLocalPlayer.Head;
			if ((bool)head) {
				transform = head;
				return transform;
			}
			if (!(bool)Camera.main) {
				transform = null;
				return transform;
			}
			return Camera.main.transform;
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x06000F25, RVA 0x30334E0)
			bool num;
			bool flag;
			var transform = GrahamVRBtmTestRoom.LocalHead();
			var room = this.Room;
			if (!(bool)transform) {
				if (testing != null) {
					num = false;
					StopTesting();
					flag = num;
				} else {
					flag = false;
				}
			} else {
				var contains = room.Contains(transform.position);
				if (testing == null) {
					flag = contains;
				} else if (!contains) {
					num = false;
					StopTesting();
					flag = num;
				} else if (!GrahamVRBtmTestRoom.InRound()) {
					if (!Photon.Pun.PhotonNetwork.InRoom) {
						num = true;
						StopTesting();
						flag = num;
					} else {
						flag = true;
					}
				} else {
					num = true;
					StopTesting();
					flag = num;
				}
			}
			float num2;
			if (!(bool)transform) {
				num2 = float.MaxValue;
			} else {
				num2 = Mathf.Sqrt(room.SqrDistance(transform.position));
			}
			bool flag2;
			if (!(num2 < spawnRange)) {
				flag2 = false;
			} else {
				flag2 = !GrahamVRBtmTestRoom.InRound();
			}
			UpdateDummies(flag2);
			FindGrabbers();
			var handArray = hands;
			float x;
			float y;
			float z;
			if (!(handArray.Length < 1)) {
				var local2 = 0;
				var num4 = handArray.Length & 0xFFFFFFFF;
				while (true) {
					var hand = handArray[local2];
					var transform2 = GrahamVRBtmTestRoom.HandTransform(hand);
					if ((bool)transform2) {
						if (!(Time.deltaTime > 0)) {
							var position = transform2.position;
							x = position.x;
							y = position.y;
							z = position.z;
							hand.lastPos = new Vector3(x, y, z);
						} else {
							var position2 = transform2.position;
							var deltaTime = Time.deltaTime;
							hand.velocity.z = hand.velocity.z + ((position2.z - hand.lastPos.z) / deltaTime - hand.velocity.z) * 0.5f;
							hand.velocity.x = hand.velocity.x + ((position2.x - hand.lastPos.x) / deltaTime - hand.velocity.x) * 0.5f;
							hand.velocity.y = hand.velocity.y + ((position2.y - hand.lastPos.y) / deltaTime - hand.velocity.y) * 0.5f;
							var position3 = transform2.position;
							x = position3.x;
							y = position3.y;
							z = position3.z;
							hand.lastPos = new Vector3(x, y, z);
						}
					}
					if (!(flag & ((bool)transform2))) {
						LetGo(hand);
					} else {
						Tick(hand, transform2);
					}
					if (local2 + 1 < (int)handArray.Length) {
						local2++;
						num4 = handArray.Length;
						continue;
					}
					break;
				}
			}
			var list = dead;
			list.RemoveAll(b => !(bool)b);
		}

		private void UpdateDummies(bool near)
		{
			// Rebuilt from native code (token 0x06000F26, RVA 0x30338E0)
			Slot[] slotArray = default;
			float x = default;
			float z = default;
			float y = default;
			float x_2 = default;
			float y_2 = default;
			float z_2 = default;
			float w = default;
			if (slots.Length != spots.Length) {
				Clear();
				slots = new Slot[spots.Length];
				var slotArray2 = slots;
				var local = 0;
				var local2 = 32;
				while (true) {
					if (local >= slotArray2.Length) {
						slotArray = slotArray2;
						break;
					}
					slotArray2[local] = new Slot();
					slotArray2 = slots;
					local = local + 1;
					local2 = local2 + 8;
				}
			} else {
				slotArray = slots;
			}
			var local3 = -0x3E9;
			var slotArray3 = slotArray;
			for (int local4 = 0; local4 < slotArray3.Length; local4++) {
				var slot = slotArray3[(int)local4];
				var transform = spots[(int)local4];
				if (!(!((bool)slot.body) || !slot.body.Dead)) {
					slot.body = null;
					slot.respawnAt = Time.time + respawnDelay;
				}
				if (!near || !(bool)transform) {
					if (!(!((bool)slot.body) || Held(slot.body))) {
						slot.body.Remove();
						slot.body = null;
					}
				} else if (!(bool)slot.body) {
					if (!(Time.time < slot.respawnAt)) {
						slot.body = GrahamVRBtmGoreBody.SpawnDummy(local3, transform.position, transform.rotation, dummyScale, dummyColour);
						if (!(bool)slot.body) {
							slot.respawnAt = Time.time + 2f;
						} else {
							var position = slot.body.DummyPose.position;
							slot.home = position;
							var rotation = slot.body.DummyPose.rotation;
							slot.homeRot = rotation;
						}
					}
				} else if (!(slot.body.Dead || Carried(slot.body) || !(bool)slot.body.DummyPose)) {
					var dummyPose = slot.body.DummyPose;
					var position2 = slot.body.DummyPose.position;
					var deltaTime = Time.deltaTime;
					var local5 = (slot.home.z - position2.z) * (slot.home.z - position2.z) + ((slot.home.x - position2.x) * (slot.home.x - position2.x) + (slot.home.y - position2.y) * (slot.home.y - position2.y));
					if (local5 == 0) {
						y = slot.home.y; z = slot.home.z; x = slot.home.x;
					} else if (!(!(deltaTime * 4f >= 0)) && local5 <= deltaTime * 4f * (deltaTime * 4f)) {
						y = slot.home.y; z = slot.home.z; x = slot.home.x;
					} else {
						var local6 = position2.x + deltaTime * 4f * ((slot.home.x - position2.x) / Mathf.Sqrt(local5));
						y = position2.y + deltaTime * 4f * ((slot.home.y - position2.y) / Mathf.Sqrt(local5));
						z = position2.z + deltaTime * 4f * ((slot.home.z - position2.z) / Mathf.Sqrt(local5));
						x = local6;
					}
					var rotation2 = slot.body.DummyPose.rotation;
					var deltaTime2 = Time.deltaTime;
					var local7 = rotation2.w * slot.homeRot.w + (rotation2.z * slot.homeRot.z + (rotation2.x * slot.homeRot.x + rotation2.y * slot.homeRot.y));
					if (System.Math.Min(Mathf.Abs(local7), 1f) > 0.999999f) {
						x_2 = slot.homeRot.x; y_2 = slot.homeRot.y; z_2 = slot.homeRot.z; w = slot.homeRot.w;
					} else {
						var num = Mathf.Acos(System.Math.Min(Mathf.Abs(local7), 1f));
						if ((num + num) * 57.29578f == 0) {
							x_2 = slot.homeRot.x; y_2 = slot.homeRot.y; z_2 = slot.homeRot.z; w = slot.homeRot.w;
						} else {
							var quaternion = Quaternion.SlerpUnclamped(rotation2, slot.homeRot, (deltaTime2 * 360f / ((num + num) * 57.29578f) > 1f ? 1f : deltaTime2 * 360f / ((num + num) * 57.29578f)));
							x_2 = quaternion.x;
							y_2 = quaternion.y;
							z_2 = quaternion.z;
							w = quaternion.w;
						}
					}
					dummyPose.SetPositionAndRotation(new Vector3(x, y, z), new Quaternion(x_2, y_2, z_2, w));
				}
				local3 = local3 - 1;
				slotArray3 = slots;
			}
		}

private bool Held(GrahamVRBtmGoreBody b)
		{
			// Rebuilt from native code (token 0x06000F27, RVA 0x3034394)
			foreach (var h in hands) {
				if (h.body == b) return true;
			}
			return false;
		}

private bool Carried(GrahamVRBtmGoreBody b)
		{
			// Rebuilt from native code (token 0x06000F28, RVA 0x3034464)
			foreach (var h in hands) {
				if (h.body == b && h.carry) return true;
			}
			return false;
		}

		private static void Carry(Hand h, Transform me)
		{
			// Rebuilt from native code (token 0x06000F29, RVA 0x303453C)
			Transform dummyPose;
			if (!(bool)h.body) {
				dummyPose = null;
			} else {
				dummyPose = h.body.DummyPose;
			}
			if (!(bool)dummyPose) return;
			if (!(bool)me) return;
			h.carry = true;
			var quaternion = Quaternion.Inverse(me.rotation);
			var position = dummyPose.position;
			var position2 = me.position;
			var vector3 = quaternion * new Vector3(position.x - position2.x, position.y - position2.y, position.z - position2.z);
			h.carryPos = vector3;
			var quaternion2 = Quaternion.Inverse(me.rotation);
			var rotation = dummyPose.rotation;
			h.carryRot = new Quaternion(rotation.x * quaternion2.w + rotation.w * quaternion2.x + rotation.z * quaternion2.y - rotation.y * quaternion2.z, rotation.y * quaternion2.w + quaternion2.y * rotation.w + quaternion2.z * rotation.x - quaternion2.x * rotation.z, rotation.z * quaternion2.w + quaternion2.z * rotation.w + quaternion2.x * rotation.y - quaternion2.y * rotation.x, rotation.w * quaternion2.w - quaternion2.x * rotation.x - quaternion2.y * rotation.y - quaternion2.z * rotation.z);
		}

private void Clear()
		{
			// Rebuilt from native code (token 0x06000F2A, RVA 0x3032D34)
			foreach (var h in hands) {
				LetGo(h);
			}
			foreach (var slot in slots) {
				if (slot != null && slot.body) {
					slot.body.Remove();
				}
			}
			slots = new Slot[0];
		}

		private void FindGrabbers()
		{
			// Rebuilt from native code (token 0x06000F2B, RVA 0x3033F94)
			if (!(!(Time.unscaledTime < nextHandSearch))) {
				if ((bool)hands[0].grabber) {
					if ((bool)hands[1].grabber) return;
				}
			}
			nextHandSearch = Time.unscaledTime + 1f;
			var objectsByType = UnityEngine.Object.FindObjectsByType<GrahamVRGrabPhysics>(FindObjectsInactive.Include, FindObjectsSortMode.None);
			for (int local = 0; local < objectsByType.Length; local++) {
				var grahamVRGrabPhysics = objectsByType[(int)local];
				if (!((bool)grahamVRGrabPhysics.GetComponentInParent<GrahamVR.Networking.GrahamVRNetworkPlayer>())) {
					hands[(grahamVRGrabPhysics.eh != easyInputs.EasyHand.LeftHand ? 1 : 0)].grabber = grahamVRGrabPhysics;
				}
			}
		}

		private static Transform HandTransform(Hand h)
		{
			// Rebuilt from native code (token 0x06000F2C, RVA 0x3034188)
			Transform debugHandR2;
			if (!GrahamVRBtmTestRoom.debugInput) {
				if (!(bool)h.grabber) {
					debugHandR2 = null;
					return debugHandR2;
				}
				return h.grabber.transform;
			}
			if (!h.left) {
				debugHandR2 = GrahamVRBtmTestRoom.debugHandR;
				return debugHandR2;
			}
			debugHandR2 = GrahamVRBtmTestRoom.debugHandL;
			return debugHandR2;
		}

		private static bool Grip(Hand h)
		{
			// Rebuilt from native code (token 0x06000F2D, RVA 0x303477C)
			bool debugGripR2;
			bool flag;
			if (!GrahamVRBtmTestRoom.debugInput) {
				flag = GrahamVRPCInput.Grip(h.node) > 0.55f;
			} else {
				if (!h.left) {
					debugGripR2 = GrahamVRBtmTestRoom.debugGripR;
				} else {
					debugGripR2 = GrahamVRBtmTestRoom.debugGripL;
				}
				flag = debugGripR2;
			}
			return flag;
		}

		private void Tick(Hand h, Transform me)
		{
			// Rebuilt from native code (token 0x06000F30, RVA 0x3034250)
			var flag = GrahamVRBtmTestRoom.Grip(h);
			if (!flag) {
				if (!h.Busy) {
					TrySlap(h, me);
				} else {
					LetGo(h);
				}
			} else {
				if (!h.gripWas) {
					h.gripStart = Time.time;
				}
				if (!h.Busy) {
					if (!(!(Time.time - h.gripStart < 0.35f))) {
						if (!(bool)h.grabber || !h.grabber.isGrabbing) {
							TryGrab(h, me);
						}
					}
				} else {
					Hold(h, me);
				}
			}
			h.gripWas = flag;
		}

		private void TrySlap(Hand h, Transform me)
		{
			// Rebuilt from native code (token 0x06000F31, RVA 0x3035700)
			if (h.velocity.magnitude > 40f) return;
			if (h.velocity.magnitude < 2.2f || Time.time < h.nextSlap) return;
			float reach = ReachMul;
			Vector3 at = me.position;
			float speed = h.velocity.magnitude;
			GrahamVRBtmGoreBody hitBody = null;
			Rigidbody hitBone = null;
			float best = Mathf.Max(reach, 1f) * 0.1f;
			foreach (var slot in slots) {
				var body = slot != null ? slot.body : null;
				if (!body || body.Dead) continue;
				if ((body.transform.position - me.position).sqrMagnitude > 16f) continue;
				foreach (var rb in body.GetComponentsInChildren<Rigidbody>()) {
					foreach (var col in rb.GetComponents<Collider>()) {
						if (!col.enabled || col.isTrigger) continue;
						Vector3 p = !(col is MeshCollider mesh) || mesh.convex ? col.ClosestPoint(me.position) : col.bounds.ClosestPoint(me.position);
						float d = Vector3.Distance(p, me.position);
						if (d < best) {
							best = d;
							at = p;
							hitBody = body;
							hitBone = rb;
						}
					}
				}
			}
			if (!hitBone) return;
			h.nextSlap = Time.time + 0.35f;
			float strength = Mathf.Clamp01((speed - 2.2f) / 4.8f);
			GrahamVRBtmBruises.SlapBody(hitBody.transform, hitBone.transform, at, h.velocity.normalized, strength);
			Haptic(h.node, Mathf.Lerp(0.5f, 1f, strength), 0.12f);
		}

		private void TryGrab(Hand h, Transform me)
		{
			// Rebuilt from native code (token 0x06000F32, RVA 0x3034F38)
			float reach = ReachMul;
			GrahamVRBtmGoreBody target = null;
			int targetPart = -1;
			float best = grabRadius * reach;
			foreach (var slot in slots) {
				var body = slot != null ? slot.body : null;
				if (!body || body.Dead) continue;
				var limbs = new GrahamVRGoreRagdoll.Limb[] { body.Rag.armL, body.Rag.armR, body.Rag.legL, body.Rag.legR, body.Rag.head };
				var limbBodies = new HashSet<Rigidbody>();
				for (int i = 0; i < limbs.Length; i++) {
					var limb = limbs[i];
					if (limb == null || limb.bodies == null) continue;
					foreach (var rb in limb.bodies) {
						if (rb) {
							limbBodies.Add(rb);
						}
					}
					if (limb.severed || !limb.root) continue;
					float d = Dist(limb.bodies, me.position);
					if (d < best) {
						best = d;
						targetPart = i;
						target = body;
					}
				}
				var torso = new List<Rigidbody>();
				foreach (var rb in body.GetComponentsInChildren<Rigidbody>()) {
					if (!limbBodies.Contains(rb)) {
						torso.Add(rb);
					}
				}
				float torsoDist = Dist(torso.ToArray(), me.position);
				if (torsoDist < best) {
					best = torsoDist;
					targetPart = 5;
					target = body;
				}
			}
			if (!target) return;
			h.body = target;
			if (targetPart == 5) {
				h.torso = true;
				var other = Other(h);
				if (other.torso && other.body == target) {
					var otherHand = HandTransform(other);
					float sep = otherHand ? Vector3.Distance(me.position, otherHand.position) : 0f;
					other.startSep = sep;
					h.startSep = sep;
				} else {
					Carry(h, me);
				}
			} else {
				h.part = targetPart;
				target.Grip(TesterId, h.left, me, targetPart);
			}
			if (h.grabber) {
				h.grabber.enabled = false;
			}
			Haptic(h.node, hapticAmplitude, 0.12f);
		}

		private static float Dist(Rigidbody[] bodies, Vector3 p)
		{
			// Rebuilt from native code (token 0x06000F33, RVA 0x3035D8C)
			float x;
			float y;
			float z;
			float num;
			float num2;
			int num3;
			float num4;
			if (bodies.Length < 1) {
				num4 = float.MaxValue;
			} else {
				var num5 = float.MaxValue;
				var local = 0;
				var num6 = bodies.Length & 0xFFFFFFFF;
				while (true) {
					var rigidbody = bodies[local];
					if (!(bool)rigidbody) {
						num2 = num5;
						num3 = local;
					} else {
						var components = rigidbody.GetComponents<Collider>();
						if (components.Length < 1) {
							num2 = num5;
							num3 = local;
						} else {
							var num7 = num5;
							var local2 = local;
							var local3 = 0;
							var num8 = components.Length & 0xFFFFFFFF;
							while (true) {
								var collider = components[local3];
								if (!(bool)collider) {
									num = num7;
								} else {
									var enabled = collider.enabled;
									collider.enabled = true;
									if (!(collider is MeshCollider) || ((MeshCollider)collider).convex) {
										var vector3 = collider.ClosestPoint(p);
										x = vector3.x;
										y = vector3.y;
										z = vector3.z;
									} else {
										var bounds = collider.bounds;
										var vector32 = bounds.ClosestPoint(p);
										x = vector32.x;
										y = vector32.y;
										z = vector32.z;
									}
									collider.enabled = enabled;
									num = (num7 < Mathf.Sqrt((z - p.z) * (z - p.z) + ((x - p.x) * (x - p.x) + (y - p.y) * (y - p.y))) ? num7 : Mathf.Sqrt((z - p.z) * (z - p.z) + ((x - p.x) * (x - p.x) + (y - p.y) * (y - p.y))));
								}
								if (local3 + 1 < (int)components.Length) {
									num7 = num;
									local3++;
									num8 = components.Length;
									continue;
								}
								break;
							}
							num2 = num;
							num3 = local2;
						}
					}
					if (num3 + 1 < (int)bodies.Length) {
						num5 = num2;
						local = num3 + 1;
						num6 = bodies.Length;
						continue;
					}
					break;
				}
				num4 = num2;
			}
			return num4;
		}

		private Hand Other(Hand h)
		{
			// Rebuilt from native code (token 0x06000F34, RVA 0x3036068)
			return h.left ? hands[1] : hands[0];
		}

		private void Hold(Hand h, Transform me)
		{
			// Rebuilt from native code (token 0x06000F35, RVA 0x3034978)
			var body = h.body;
			if (!body) {
				LetGo(h);
				return;
			}
			if (h.piece) return;
			if (h.torso) {
				var other = Other(h);
				if (h.carry && !body.Dead && body.DummyPose) {
					body.DummyPose.SetPositionAndRotation(me.position + me.rotation * h.carryPos, me.rotation * h.carryRot);
				}
				if (!body.Dead && other.torso && other.body == body) {
					var otherHand = HandTransform(other);
					if (!otherHand || !h.left) return;
					float sep = Vector3.Distance(me.position, otherHand.position);
					float need = splitPull / PullMul;
					float pull = sep - h.startSep;
					float amp = 0.12f + Mathf.Clamp01(pull / need) * 0.8f;
					Haptic(h.node, amp, 0.03f);
					Haptic(other.node, amp, 0.03f);
					if (pull < need) return;
					body.Split(TesterId, me, otherHand);
					Killed(body);
					other.torso = false;
					other.piece = true;
					h.torso = false;
					h.piece = true;
					Haptic(h.node, 1f, 0.3f);
					Haptic(other.node, 1f, 0.3f);
					return;
				}
				Haptic(h.node, 0.08f, 0.03f);
				return;
			}
			if (h.part < 0) return;
			if (body.Dead) {
				h.piece = body.FistHolds(TesterId, h.left);
				return;
			}
			Haptic(h.node, Mathf.Clamp01(body.StretchOf(h.part) * 0.7f + 0.12f), 0.03f);
			if (!body.ReadyToTear(h.part, PullMul)) return;
			int part = h.part;
			var piece = body.Rip(part);
			h.part = -1;
			h.piece = true;
			foreach (var hand in hands) {
				Haptic(hand.node, 1f, 0.3f);
			}
			if (piece) {
				GrahamVRBtmCorpseSink.Sink(piece.gameObject, goreLifetime);
			}
			if (part == 4 || LimbsGone(body) >= 3) {
				Killed(body);
			}
		}

		private static int LimbsGone(GrahamVRBtmGoreBody gb)
		{
			// Rebuilt from native code (token 0x06000F36, RVA 0x30362B8)
			var rag = gb.Rag;
			var flag = GrahamVRBtmTestRoom.Gone(rag.armL);
			return (GrahamVRBtmTestRoom.Gone(rag.armR) ? 1 : 0) + (flag ? 1 : 0) + ((GrahamVRBtmTestRoom.Gone(rag.legL) ? 1 : 0) + (GrahamVRBtmTestRoom.Gone(rag.legR) ? 1 : 0));
		}

		private static bool Gone(GrahamVRGoreRagdoll.Limb l)
		{
			// Rebuilt from native code (token 0x06000F37, RVA 0x3036324)
			bool flag;
			if (l == null || l.severed) {
				flag = true;
			} else {
				flag = !(bool)l.root;
			}
			return flag;
		}

private void Killed(GrahamVRBtmGoreBody gb)
		{
			// Rebuilt from native code (token 0x06000F38, RVA 0x30360B8)
			if (!gb.Dead) {
				gb.Die(Vector3.zero);
			}
			if (!dead.Contains(gb)) {
				dead.Add(gb);
			}
			GrahamVRBtmCorpseSink.Sink(gb.gameObject, goreLifetime);
			foreach (var slot in slots) {
				if (slot != null && slot.body == gb) {
					slot.body = null;
					slot.respawnAt = Time.time + respawnDelay;
				}
			}
		}

		private void LetGo(Hand h)
		{
			// Rebuilt from native code (token 0x06000F39, RVA 0x3033108)
			float num;
			float num2;
			float num3;
			if ((bool)h.body) {
				var local = h.velocity.z * throwBoost * (h.velocity.z * throwBoost) + (h.velocity.x * throwBoost * (h.velocity.x * throwBoost) + h.velocity.y * throwBoost * (h.velocity.y * throwBoost));
				if (!(local > (maxThrowSpeed * maxThrowSpeed))) {
					num = h.velocity.z * throwBoost;
					num2 = h.velocity.x * throwBoost;
					num3 = h.velocity.y * throwBoost;
				} else {
					num = maxThrowSpeed * (h.velocity.z * throwBoost / Mathf.Sqrt(local));
					num2 = maxThrowSpeed * (h.velocity.x * throwBoost / Mathf.Sqrt(local));
					num3 = maxThrowSpeed * (h.velocity.y * throwBoost / Mathf.Sqrt(local));
				}
				h.body.ReleaseFist(-77, h.left, new Vector3(num2, num3, num), true);
			}
			if (h.torso) {
				var hand = Other(h);
				if (hand.torso) {
					if (hand.body == h.body) {
						hand.startSep = 0f;
						if (h.carry) {
							GrahamVRBtmTestRoom.Carry(hand, GrahamVRBtmTestRoom.HandTransform(hand));
						}
					}
				}
			}
			h.body = null;
			h.torso = false;
			h.piece = false;
			h.part = -1;
			h.carry = false;
			if (!(bool)h.grabber) return;
			if (!h.grabber.enabled) {
				h.grabber.enabled = true;
			}
		}

		private static void Haptic(XRNode node, float amp, float dur)
		{
			// Rebuilt from native code (token 0x06000F3A, RVA 0x3035D30)
			var deviceAtXRNode = InputDevices.GetDeviceAtXRNode(node);
			if (!deviceAtXRNode.isValid) return;
			deviceAtXRNode.SendHapticImpulse(0, amp, dur);
		}

		private void OnDrawGizmosSelected()
		{
			// Rebuilt from native code (token 0x06000F3B, RVA 0x30363A0)
			Gizmos.color = new Color(1f, 0.2f, 0.2f, 0.6f);
			var room = Room;
			Gizmos.DrawWireCube(room.center, room.size);
			foreach (var spot in spots) {
				if (spot) {
					Gizmos.DrawWireSphere(spot.position + Vector3.up, 0.25f);
				}
			}
		}

		public GrahamVRBtmTestRoom()
		{
			// Rebuilt from native code (token 0x06000F3C, RVA 0x303652C)
			spawnRange = 14f;
			roomSize = new Vector3(9f, 5f, 13f); roomOffset = new Vector3(0f, 2.3f, 0f);
			spots = new Transform[0];
			dummyColour = new Color(0.92f, 0.92f, 0.92f, 1f);
			dummyScale = 1f; respawnDelay = 0.25f; goreLifetime = 30f; grabRadius = 0.3f;
			splitPull = 0.35f; throwBoost = 1.3f; maxThrowSpeed = 14f; hapticAmplitude = 0.6f;
			slots = new Slot[0];
			dead = new List<GrahamVRBtmGoreBody>();
			hands = new Hand[] {
				new Hand { left = true, node = XRNode.LeftHand },
				new Hand { left = false, node = XRNode.RightHand }
			};
		}
	}
}
