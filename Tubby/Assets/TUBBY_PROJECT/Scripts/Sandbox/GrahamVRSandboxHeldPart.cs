using System.Collections.Generic;
using UnityEngine;

namespace GrahamVR
{
	public class GrahamVRSandboxHeldPart : MonoBehaviour
	{
		private static readonly List<GrahamVRSandboxHeldPart> all;

		private int actor;

		private int hand;

		private Rigidbody body;

		private float until;

		private Quaternion turn;

		private Vector3 grip;

		private bool first;

		public static void Hold(Rigidbody rb, int actor, int hand)
		{
			// Rebuilt from native code (token 0x0600052C, RVA 0x316E6B8)
			if (rb == null) return;
			GrahamVRSandboxHeldPart.LetGo(actor, hand, Vector3.zero);
			var grahamVRSandboxHeldPart = rb.gameObject.AddComponent<GrahamVRSandboxHeldPart>();
			grahamVRSandboxHeldPart.body = rb;
			grahamVRSandboxHeldPart.actor = actor; grahamVRSandboxHeldPart.hand = hand;
			grahamVRSandboxHeldPart.until = Time.time + 30f;
			rb.isKinematic = true;
			var components = rb.GetComponents<Collider>();
			for (int local = 0; local < components.Length; local++) {
				components[local].isTrigger = true;
			}
		}

		public static bool Holding(int actor, int hand)
		{
			// Rebuilt from native code (token 0x0600052D, RVA 0x316EA80)
			foreach (var part in GrahamVRSandboxHeldPart.all) {
				if (part != null && part.actor == actor && part.hand == hand) {
					return true;
				}
			}
			return false;
		}

		public static void LetGo(int actor, int hand, Vector3 velocity)
		{
			// Rebuilt from native code (token 0x0600052E, RVA 0x316E890)
			if (GrahamVRSandboxHeldPart.all.Count < 1) return;
			var count = GrahamVRSandboxHeldPart.all.Count;
			do {
				if (GrahamVRSandboxHeldPart.all[count - 1] != null) {
					if (!(GrahamVRSandboxHeldPart.all[count - 1].actor != actor)) {
						if (!(GrahamVRSandboxHeldPart.all[count - 1].hand != hand)) {
							GrahamVRSandboxHeldPart.all[count - 1].Drop(velocity);
						}
					}
				}
				count--;
			} while (count > 0);
		}

		private void OnEnable()
		{
			// Rebuilt from native code (token 0x0600052F, RVA 0x316EE10)
			GrahamVRSandboxHeldPart.all.Add(this);
		}

		private void OnDisable()
		{
			// Rebuilt from native code (token 0x06000530, RVA 0x316EEE4)
			GrahamVRSandboxHeldPart.all.Remove(this);
		}

		private void Drop(Vector3 velocity)
		{
			// Rebuilt from native code (token 0x06000531, RVA 0x316EC48)
			if (body != null) {
				var components = body.GetComponents<Collider>();
				for (int local = 0; local < components.Length; local++) {
					components[local].isTrigger = false;
				}
				body.isKinematic = false;
				body.linearVelocity = velocity;
				var insideUnitSphere = UnityEngine.Random.insideUnitSphere;
				body.angularVelocity = new Vector3(insideUnitSphere.x * 5f, insideUnitSphere.y * 5f, insideUnitSphere.z * 5f);
			}
			GrahamVRSandboxHeldPart.all.Remove(this);
			Destroy(this);
		}

		private void FixedUpdate()
		{
			// Rebuilt from native code (token 0x06000532, RVA 0x316EF64)
			GrahamVR.Networking.GrahamVRNetworkPlayer playerByActorId;
			var manager = GrahamVR.Networking.GrahamVRNetworkManager.Manager;
			if (manager == null) {
				playerByActorId = null;
			} else {
				playerByActorId = manager.GetPlayerByActorId(actor);
			}
			Transform leftHand;
			Transform transform;
			if (playerByActorId == null) {
				transform = null;
			} else {
				if (hand == 0) {
					leftHand = playerByActorId.LeftHand;
				} else {
					leftHand = playerByActorId.RightHand;
				}
				transform = leftHand;
			}
			float x;
			float y;
			float z;
			if (!(transform == null)) {
				if (!(body == null || !(!(Time.time > until)))) {
					if (first) {
						first = false;
						var quaternion = Quaternion.Inverse(transform.rotation);
						var rotation = body.rotation;
						turn = new Quaternion(rotation.x * quaternion.w + rotation.w * quaternion.x + rotation.z * quaternion.y - rotation.y * quaternion.z, rotation.y * quaternion.w + quaternion.y * rotation.w + quaternion.z * rotation.x - quaternion.x * rotation.z, rotation.z * quaternion.w + quaternion.z * rotation.w + quaternion.x * rotation.y - quaternion.y * rotation.x, rotation.w * quaternion.w - quaternion.x * rotation.x - quaternion.y * rotation.y - quaternion.z * rotation.z);
						var quaternion2 = Quaternion.Inverse(transform.rotation);
						var position = body.position;
						var position2 = transform.position;
						var vector3 = quaternion2 * new Vector3(position.x - position2.x, position.y - position2.y, position.z - position2.z);
						if (!(vector3.z * vector3.z + (vector3.x * vector3.x + vector3.y * vector3.y) > 0.0256f)) {
							x = vector3.x;
							y = vector3.y;
							z = vector3.z;
						} else {
							x = vector3.x / Mathf.Sqrt(vector3.z * vector3.z + (vector3.x * vector3.x + vector3.y * vector3.y)) * 0.16f;
							y = vector3.y / Mathf.Sqrt(vector3.z * vector3.z + (vector3.x * vector3.x + vector3.y * vector3.y)) * 0.16f;
							z = vector3.z / Mathf.Sqrt(vector3.z * vector3.z + (vector3.x * vector3.x + vector3.y * vector3.y)) * 0.16f;
						}
						grip = new Vector3(x, y, z);
					}
					var position3 = body.position;
					var position4 = transform.position;
					var vector32 = transform.rotation * grip;
					body.MovePosition(new Vector3(position3.x + (position4.x + vector32.x - position3.x) * 0.6f, position3.y + (position4.y + vector32.y - position3.y) * 0.6f, position3.z + (position4.z + vector32.z - position3.z) * 0.6f));
					var rigidbody = body;
					var rotation2 = transform.rotation;
					var quaternion3 = Quaternion.Slerp(rigidbody.rotation, new Quaternion(turn.x * rotation2.w + rotation2.x * turn.w + rotation2.y * turn.z - rotation2.z * turn.y, turn.y * rotation2.w + rotation2.y * turn.w + rotation2.z * turn.x - rotation2.x * turn.z, turn.z * rotation2.w + rotation2.z * turn.w + rotation2.x * turn.y - rotation2.y * turn.x, turn.w * rotation2.w - rotation2.x * turn.x - rotation2.y * turn.y - rotation2.z * turn.z), 0.6f);
					rigidbody.MoveRotation(quaternion3);
					return;
				}
			}
			Drop(Vector3.zero);
		}

		public GrahamVRSandboxHeldPart()
		{
			// Rebuilt from native code (token 0x06000533, RVA 0x316F4F0)
			first = true;
		}

		static GrahamVRSandboxHeldPart()
		{
			// Rebuilt from native code (token 0x06000534, RVA 0x316F500)
			GrahamVRSandboxHeldPart.all = new List<GrahamVRSandboxHeldPart>();
		}
	}
}
