using System.Collections.Generic;
using GrahamVR.Scrap;
using Photon.Pun;
using UnityEngine;

namespace GrahamVR
{
	[RequireComponent(typeof(Rigidbody))]
	public class GrahamVRSandboxMeleeWeapon : MonoBehaviourPun
	{
		public float minSpeed;

		public float damagePerSpeed;

		public float minDamage;

		public float maxDamage;

		public float cooldown;

		public float thrownScale;

		private GrahamVRNetGrabbable grab;

		private Rigidbody body;

		private float lastHeld;

		private readonly Dictionary<int, float> nextHit;

		private void Awake()
		{
			// Rebuilt from native code (token 0x0600040B, RVA 0x314758C)
			grab = GetComponent<GrahamVRNetGrabbable>();
			body = GetComponent<Rigidbody>();
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x0600040C, RVA 0x314761C)
			if (grab == null) return;
			if (!grab.HeldByMe) return;
			lastHeld = Time.time;
		}

		private void OnCollisionEnter(Collision c)
		{
			// Rebuilt from native code (token 0x0600040D, RVA 0x31476A4)
			bool thrown;
			if (grab == null || !grab.HeldByMe) {
				if (!(Time.time - lastHeld < 2.5f)) return;
				if (PhotonNetwork.InRoom && !photonView.IsMine) return;
				thrown = true;
			} else {
				thrown = false;
			}
			Vector3 velocity = c.relativeVelocity;
			if (velocity.magnitude < minSpeed) return;
			if (c.contactCount == 0) return;
			Vector3 point = c.GetContact(0).point;
			Vector3 dir = c.relativeVelocity.normalized;
			float damage = Mathf.Clamp(velocity.magnitude * damagePerSpeed, minDamage, maxDamage);
			float scale = thrown ? thrownScale : 1f;
			var hitbox = c.collider.GetComponentInParent<GrahamVRSandboxPlayerHitbox>();
			var npc = hitbox != null ? null : c.collider.GetComponentInParent<GrahamVRSandboxNpc>();
			if (hitbox == null && npc == null) return;
			int id = hitbox == null ? npc.GetInstanceID() : hitbox.actor;
			if (nextHit.TryGetValue(id, out var next) && Time.time < next) return;
			nextHit[id] = Time.time + cooldown;
			if (hitbox == null) {
				npc.Struck(damage * scale, point, -dir, photonView);
			} else if (GrahamVRSandboxCombat.Instance != null) {
				GrahamVRSandboxCombat.Instance.Struck(hitbox.actor, damage * scale, point, -dir, photonView);
			}
			if (thrown) return;
			foreach (var node in new[] { UnityEngine.XR.XRNode.LeftHand, UnityEngine.XR.XRNode.RightHand }) {
				var device = UnityEngine.XR.InputDevices.GetDeviceAtXRNode(node);
				if (device.isValid) {
					device.SendHapticImpulse(0u, Mathf.Clamp01(velocity.magnitude * 0.06f + 0.4f), 0.09f);
				}
			}
		}

		public GrahamVRSandboxMeleeWeapon()
		{
			// Rebuilt from native code (token 0x0600040E, RVA 0x3147F08)
			lastHeld = -10f;
			minSpeed = 2.2f; damagePerSpeed = 9f; minDamage = 10f; maxDamage = 75f;
			cooldown = 0.35f; thrownScale = 0.6f;
			nextHit = new Dictionary<int, float>();
		}
	}
}
