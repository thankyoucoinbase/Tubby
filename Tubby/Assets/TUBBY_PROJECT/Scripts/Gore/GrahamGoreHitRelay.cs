using UnityEngine;

namespace GrahamVR
{
	public class GrahamGoreHitRelay : MonoBehaviour
	{
		public GrahamVRGoreRagdoll owner;

		private Rigidbody rb;

		private void Awake()
		{
			// Rebuilt from native code (token 0x06000076, RVA 0x2F4FF70)
			rb = GetComponent<Rigidbody>();
		}

		private void OnCollisionEnter(Collision c)
		{
			// Rebuilt from native code (token 0x06000077, RVA 0x2F4FFC8)
			if (owner == null) return;
			owner.OnBodyHit(rb, c);
		}
	}
}
