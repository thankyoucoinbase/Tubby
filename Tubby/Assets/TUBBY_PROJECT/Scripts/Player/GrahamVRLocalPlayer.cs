using System.Collections.Generic;
using UnityEngine;

namespace GrahamVR.Company
{
	public static class GrahamVRLocalPlayer
	{
		private static GrahamVRContinuousMovementPhysics movement;

		private static GrahamVRPhysicsRig rig;

		private static Rigidbody[] bodies;

		private static float nextSearchTime;

		public static GrahamVRContinuousMovementPhysics Movement
		{
			get
			{
				// Rebuilt from native code (token 0x060015A5, RVA 0x30CFA40)
				if (!(GrahamVRLocalPlayer.movement != null || !(Time.unscaledTime >= GrahamVRLocalPlayer.nextSearchTime))) {
					GrahamVRLocalPlayer.nextSearchTime = Time.unscaledTime + 0.5f;
					GrahamVRLocalPlayer.movement = Object.FindAnyObjectByType<GrahamVRContinuousMovementPhysics>();
					GrahamVRLocalPlayer.rig = null;
					GrahamVRLocalPlayer.bodies = null;
				}
				return GrahamVRLocalPlayer.movement;
			}
		}

		public static Rigidbody Body
		{
			get
			{
				// Rebuilt from native code (token 0x060015A6, RVA 0x30CEB68)
				Rigidbody rb;
				var movement2 = GrahamVRLocalPlayer.Movement;
				if (movement2 == null) {
					rb = null;
				} else {
					rb = movement2.rb;
				}
				return rb;
			}
		}

		public static Transform Head
		{
			get
			{
				// Rebuilt from native code (token 0x060015A7, RVA 0x30CFD1C)
				Transform directionSource;
				var movement2 = GrahamVRLocalPlayer.Movement;
				if (movement2 == null) {
					directionSource = null;
				} else {
					directionSource = movement2.directionSource;
				}
				return directionSource;
			}
		}

		public static Transform Root
		{
			get
			{
				// Rebuilt from native code (token 0x060015A8, RVA 0x30CFD9C)
				Transform transform;
				var body = GrahamVRLocalPlayer.Body;
				if (body == null) {
					transform = null;
					return transform;
				}
				var transform2 = body.transform;
				if (transform2.parent == null) {
					transform = transform2;
					return transform;
				}
				return transform2.parent;
			}
		}

		public static Vector3 Center
		{
			get
			{
				// Rebuilt from native code (token 0x060015A9, RVA 0x30CFE74)
				float x;
				float y;
				float z;
				var body = GrahamVRLocalPlayer.Body;
				if (body != null) {
					var head = GrahamVRLocalPlayer.Head;
					if (head == null) {
						var worldCenterOfMass = body.worldCenterOfMass;
						x = worldCenterOfMass.x;
						y = worldCenterOfMass.y;
						z = worldCenterOfMass.z;
					} else {
						var position = body.position;
						var position2 = head.position;
						x = position.x + (position2.x - position.x) * 0.5f;
						y = position.y + (position2.y - position.y) * 0.5f;
						z = position.z + (position2.z - position.z) * 0.5f;
					}
				} else {
					x = Vector3.zero.x;
					y = Vector3.zero.y;
					z = Vector3.zero.z;
				}
				return new Vector3(x, y, z);
			}
		}

		public static Rigidbody[] Bodies
		{
			get
			{
				// Rebuilt from native code (token 0x060015AA, RVA 0x30CFFC8)
				var body = Body;
				if (body == null) return System.Array.Empty<Rigidbody>();
				if (bodies == null || bodies.Length == 0 || bodies[0] != body) {
					bodies = FindBodies(body);
				}
				return bodies;
			}
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetStatics()
		{
			// Rebuilt from native code (token 0x060015A4, RVA 0x30CFC90)
			GrahamVRLocalPlayer.movement = null;
			GrahamVRLocalPlayer.rig = null;
			GrahamVRLocalPlayer.bodies = null;
			GrahamVRLocalPlayer.nextSearchTime = 0f;
		}

		public static bool IsInside(Collider zone)
		{
			// Rebuilt from native code (token 0x060015AB, RVA 0x30D0394)
			if (GrahamVRLocalPlayer.Body == null) {
				return false;
			}
			return GrahamVRLocalPlayer.Contains(zone, GrahamVRLocalPlayer.Center);
		}

		public static bool Contains(Collider zone, Vector3 point)
		{
			// Rebuilt from native code (token 0x060015AC, RVA 0x30D041C)
			bool flag;
			if (!(zone == null || !zone.enabled)) {
				if (zone.bounds.Contains(point)) {
					if (!(zone is MeshCollider) || ((MeshCollider)zone).convex) {
						var vector3 = zone.ClosestPoint(point);
						flag = (vector3.z - point.z) * (vector3.z - point.z) + ((vector3.x - point.x) * (vector3.x - point.x) + (vector3.y - point.y) * (vector3.y - point.y)) < 1e-06f;
						return flag;
					}
					flag = true;
					return flag;
				}
			}
			flag = false;
			return flag;
		}

		public static void Teleport(Vector3 center)
		{
			// Rebuilt from native code (token 0x060015AD, RVA 0x30D05A8)
			var root = GrahamVRLocalPlayer.Root;
			if (root != null) {
				var position = root.position;
				var center2 = GrahamVRLocalPlayer.Center;
				root.position = new Vector3(position.x + (center.x - center2.x), position.y + (center.y - center2.y), position.z + (center.z - center2.z));
				Physics.SyncTransforms();
			}
		}

		public static void TeleportTo(Vector3 feet, Quaternion rotation)
		{
			// Rebuilt from native code (token 0x060015AE, RVA 0x30D06C0)
			GrahamVRSeat.ReleaseLocal(false);
			var root = Root;
			var body = Body;
			if (root == null || body == null) return;
			var feetPoint = body.transform;
			var head = Head;
			if (head != null) {
				var from = Vector3.ProjectOnPlane(head.forward, Vector3.up);
				var to = Vector3.ProjectOnPlane(rotation * Vector3.forward, Vector3.up);
				if (from.sqrMagnitude > 1e-04f && to.sqrMagnitude > 1e-04f) {
					root.RotateAround(feetPoint.position, Vector3.up, Vector3.SignedAngle(from, to, Vector3.up));
				}
			}
			root.position += feet - feetPoint.position;
			Physics.SyncTransforms();
			foreach (var rb in Bodies) {
				if (rb == null) continue;
				rb.position = rb.transform.position;
				rb.rotation = rb.transform.rotation;
				if (!rb.isKinematic) {
					rb.linearVelocity = Vector3.zero;
					rb.angularVelocity = Vector3.zero;
				}
			}
			Physics.SyncTransforms();
		}

		public static void Knock(Vector3 velocity)
		{
			// Rebuilt from native code (token 0x060015AF, RVA 0x30D0CF4)
			var body = Body;
			if (body == null || body.isKinematic) return;
			var sqr = velocity.sqrMagnitude;
			if (float.IsNaN(sqr) || sqr < 0.04f) return;
			velocity = Vector3.ClampMagnitude(velocity, 16f);
			if (Movement != null) {
				Movement.AddKnockback(Mathf.Clamp(velocity.magnitude * 0.12f, 0.15f, 1.3f));
			}
			SetVelocity(Vector3.ClampMagnitude(body.linearVelocity + velocity, 18f));
		}

		public static void SetVelocity(Vector3 velocity)
		{
			// Rebuilt from native code (token 0x060015B0, RVA 0x30CF948)
			var bodies2 = GrahamVRLocalPlayer.Bodies;
			if (bodies2.Length < 1) return;
			var local = 0;
			var num = bodies2.Length & 0xFFFFFFFF;
			while (true) {
				var rigidbody = bodies2[local];
				if (!(rigidbody == null || rigidbody.isKinematic)) {
					rigidbody.linearVelocity = velocity;
				}
				if (local + 1 < (int)bodies2.Length) {
					local++;
					num = bodies2.Length;
					continue;
				}
				break;
			}
		}

		private static Rigidbody[] FindBodies(Rigidbody body)
		{
			// Rebuilt from native code (token 0x060015B1, RVA 0x30D012C)
			var list = new List<Rigidbody>();
			list.Add(body);
			if (GrahamVRLocalPlayer.rig == null) {
				if (GrahamVRLocalPlayer.Root != null) {
					GrahamVRLocalPlayer.rig = GrahamVRLocalPlayer.Root.GetComponentInChildren<GrahamVRPhysicsRig>();
				}
			}
			if (GrahamVRLocalPlayer.rig != null) {
				GrahamVRLocalPlayer.AddJointBody(list, GrahamVRLocalPlayer.rig.HeadJoint);
				GrahamVRLocalPlayer.AddJointBody(list, GrahamVRLocalPlayer.rig.leftHandJoint);
				GrahamVRLocalPlayer.AddJointBody(list, GrahamVRLocalPlayer.rig.rightHandJoint);
				GrahamVRLocalPlayer.AddJointBody(list, GrahamVRLocalPlayer.rig.feetJoint);
			}
			return list.ToArray();
		}

		private static void AddJointBody(List<Rigidbody> list, Joint joint)
		{
			// Rebuilt from native code (token 0x060015B2, RVA 0x30D0F84)
			if (joint == null) return;
			var rigidbody = joint.GetComponent<Rigidbody>();
			if (rigidbody == null) return;
			if (!list.Contains(rigidbody)) {
				list.Add(rigidbody);
			}
		}
	}
}
