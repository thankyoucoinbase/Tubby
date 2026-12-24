using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Photon.Pun;
using UnityEngine;

namespace GrahamVR.Company
{
	public class GrahamVRExplosionForce : MonoBehaviour
	{
		public float explosionRadius;

		public float explosionForce;

		public Vector3 explosionPositionOffset;

		public float explosionDamage;

		public static bool Applying { get; private set; }

		public static event Action<Vector3, float, float, int> Exploded;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetStatics()
		{
			// Rebuilt from native code (token 0x060015C0, RVA 0x30D16EC)
			GrahamVRExplosionForce.Exploded = null;
			GrahamVRExplosionForce.Applying = false;
		}

		private void Start()
		{
			// Rebuilt from native code (token 0x060015C1, RVA 0x30D1770)
			if (!this.transform) return;
			var center = this.transform.position + explosionPositionOffset;
			var hits = Physics.OverlapSphere(center, explosionRadius);
			if (hits == null) return;
			foreach (var c in hits) {
				var rb = c.GetComponent<Rigidbody>();
				if (rb != null) {
					rb.AddExplosionForce(explosionForce, center, explosionRadius);
				}
			}
			var view = GetComponent<PhotonView>();
			Exploded?.Invoke(center, explosionRadius, explosionDamage, view == null ? -1 : view.OwnerActorNr);
			if (view != null && view.ViewID != 0 && PhotonNetwork.InRoom && !view.IsMine) return;
			var damaged = new HashSet<GrahamVRDamageable>();
			foreach (var c in hits) {
				var target = GrahamDamage.Find(c);
				if (target == null || !damaged.Add(target)) continue;
				var closest = !(c is MeshCollider mesh) || mesh.convex ? c.ClosestPoint(center) : c.bounds.ClosestPoint(center);
				var damage = explosionDamage * Mathf.Clamp01(1f - Vector3.Distance(center, closest) / Mathf.Max(explosionRadius, 0.01f));
				if (damage <= 0.5f) continue;
				try {
					Applying = true;
					target.TakeDamage(damage, center);
				} finally {
					Applying = false;
				}
			}
		}

		public GrahamVRExplosionForce()
		{
			// Rebuilt from native code (token 0x060015C2, RVA 0x30D1DA0)
			explosionDamage = 70f;
		}
	}
}
