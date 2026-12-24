using UnityEngine;

namespace GrahamVR
{
	public class GrahamGlassShardTrigger : MonoBehaviour
	{
		public GrahamVRGlassShard shard;

		public BoxCollider box;

		private float lastHit;

		private void OnTriggerEnter(Collider other)
		{
			// Rebuilt from native code (token 0x060002F3, RVA 0x3122CC8)
			if (shard == null) return;
			if (Time.time - lastHit < 0.15f) return;
			Rigidbody rb = other.attachedRigidbody;
			if (rb == null || rb.isKinematic) return;
			if (rb.GetComponentInParent<GrahamVRGlassShard>() != null) return;
			if (rb.linearVelocity.magnitude < 1.6f) return;
			lastHit = Time.time;
			shard.BreakLocally(true);
		}
	}
}
