using System.Collections.Generic;
using GrahamVR.Company;
using UnityEngine;

namespace GrahamVR.BTM
{
	public static class BtmLocalFreeze
	{
		private static bool active;

		private static GrahamVRContinuousMovementPhysics move;

		private static Behaviour turn;

		private static readonly List<(Rigidbody rb, bool kin)> bodies;

		private static Vector3 lastGood;

		private static bool hasGood;

		private static readonly RaycastHit[] wallHits;

		public static bool Active
		{
			get
			{
				// Rebuilt from native code (token 0x06000E34, RVA 0x301EB24)
				return BtmLocalFreeze.active;
			}
		}

		public static void Freeze()
		{
			// Rebuilt from native code (token 0x06000E35, RVA 0x3019D34)
			if (active) return;
			GrahamVRSeat.ReleaseLocal(false);
			GrahamVRForklift.ForceLocalExit();
			active = true;
			move = GrahamVRLocalPlayer.Movement;
			if ((bool)move)
			{
				move.enabled = false;
				turn = move.GetComponent<GrahamVRTurn>();
				if ((bool)turn)
				{
					turn.enabled = false;
				}
			}
			bodies.Clear();
			foreach (Rigidbody rb in GrahamVRLocalPlayer.Bodies)
			{
				if ((bool)rb)
				{
					bodies.Add((rb, rb.isKinematic));
					if (!rb.isKinematic)
					{
						rb.linearVelocity = Vector3.zero;
					}
					rb.isKinematic = true;
				}
			}
			Transform head = GrahamVRLocalPlayer.Head;
			hasGood = (bool)head;
			if ((bool)head)
			{
				lastGood = head.position;
			}
		}

		internal static bool MapBetween(Vector3 a, Vector3 b)
		{
			// Rebuilt from native code (token 0x06000E36, RVA 0x3017E64)
			Vector3 delta = b - a;
			float distance = delta.magnitude;
			if (distance < 0.01f) return false;
			int count = Physics.RaycastNonAlloc(a, delta / distance, wallHits, distance, -5, QueryTriggerInteraction.Ignore);
			for (int i = 0; i < count; i++)
			{
				if ((bool)wallHits[i].collider && !(bool)wallHits[i].collider.attachedRigidbody)
				{
					return true;
				}
			}
			return false;
		}

		private static bool CanBeAt(Vector3 eyes)
		{
			// Rebuilt from native code (token 0x06000E37, RVA 0x301EB7C)
			if (!BtmLocalFreeze.MapBetween(BtmLocalFreeze.lastGood, eyes)) {
				return BtmLocalFreeze.MapBetween(eyes, new Vector3(eyes.x + Vector3.down.x * 30f, eyes.y + Vector3.down.y * 30f, eyes.z + Vector3.down.z * 30f));
			}
			return false;
		}

		public static void MoveEyesTo(Vector3 eyes)
		{
			// Rebuilt from native code (token 0x06000E38, RVA 0x301BE9C)
			if (!BtmLocalFreeze.active) {
				BtmLocalFreeze.Freeze();
			}
			var root = GrahamVR.Company.GrahamVRLocalPlayer.Root;
			var head = GrahamVR.Company.GrahamVRLocalPlayer.Head;
			if (!(bool)root) return;
			if (!(bool)head) return;
			var position = root.position;
			var position2 = head.position;
			root.position = new Vector3(position.x + (eyes.x - position2.x), position.y + (eyes.y - position2.y), position.z + (eyes.z - position2.z));
			if (!BtmLocalFreeze.hasGood) {
				BtmLocalFreeze.lastGood = eyes;
				BtmLocalFreeze.hasGood = true;
				return;
			}
			if (!BtmLocalFreeze.CanBeAt(eyes)) return;
			BtmLocalFreeze.lastGood = eyes;
		}

		public static void Release(Vector3 velocity)
		{
			// Rebuilt from native code (token 0x06000E39, RVA 0x3014234)
			if (!active) return;
			active = false;
			Transform root = GrahamVRLocalPlayer.Root;
			Transform head = GrahamVRLocalPlayer.Head;
			if (hasGood && (bool)root && (bool)head && !CanBeAt(head.position))
			{
				Debug.Log("[BTM] Let go outside the map: put back where you could last be");
				root.position += lastGood - head.position;
				velocity = Vector3.zero;
			}
			hasGood = false;
			Physics.SyncTransforms();
			foreach (var (rb, _) in bodies)
			{
				if ((bool)rb)
				{
					rb.position = rb.transform.position;
					rb.rotation = rb.transform.rotation;
				}
			}
			foreach (var (rb, kin) in bodies)
			{
				if ((bool)rb)
				{
					rb.isKinematic = kin;
				}
			}
			bodies.Clear();
			if ((bool)move)
			{
				move.enabled = true;
			}
			if ((bool)turn)
			{
				turn.enabled = true;
			}
			move = null;
			turn = null;
			GrahamVRLocalPlayer.SetVelocity(velocity);
		}

		static BtmLocalFreeze()
		{
			// Rebuilt from native code (token 0x06000E3A, RVA 0x301ECA8)
			BtmLocalFreeze.bodies = new List<System.ValueTuple<Rigidbody, bool>>();
			BtmLocalFreeze.wallHits = new UnityEngine.RaycastHit[24];
		}
	}
}
