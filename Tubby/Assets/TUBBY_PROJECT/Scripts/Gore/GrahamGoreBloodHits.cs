using System.Collections.Generic;
using UnityEngine;

namespace GrahamVR
{
	public class GrahamGoreBloodHits : MonoBehaviour
	{
		private ParticleSystem ps;

		private readonly List<ParticleCollisionEvent> events;

		private float next;

		private void Awake()
		{
			// Rebuilt from native code (token 0x06000071, RVA 0x2F4F2BC)
			ps = GetComponent<ParticleSystem>();
		}

		private void OnParticleCollision(GameObject other)
		{
			// Rebuilt from native code (token 0x06000072, RVA 0x2F4F314)
			if (Time.time < next) return;
			if (ps == null) return;
			if (other.GetComponentInParent<GrahamVRGoreRagdoll>() != null) return;
			if (other.GetComponentInParent<GrahamGoreDebris>() != null) return;
			Collider col = other.GetComponent<Collider>();
			Rigidbody rb = col != null ? col.attachedRigidbody : other.GetComponentInParent<Rigidbody>();
			if (rb != null) return;
			int count = ps.GetCollisionEvents(other, events);
			int n = Mathf.Min(count, 10);
			for (int i = 0; i < n; i++)
			{
				GrahamVRGoreFX.Decal(events[i].intersection, events[i].normal, Random.Range(0.04f, 0.13f), false, events[i].velocity);
			}
			next = Time.time + 0.02f;
			if (Random.value < 0.08f)
			{
				GrahamVRGoreFX.Sound(GrahamVRGoreFX.A != null ? GrahamVRGoreFX.A.splat : null, events.Count > 0 ? events[0].intersection : transform.position, 0.25f);
			}
		}

		public GrahamGoreBloodHits()
		{
			// Rebuilt from native code (token 0x06000073, RVA 0x2F4F82C)
			events = new List<ParticleCollisionEvent>();
		}
	}
}
