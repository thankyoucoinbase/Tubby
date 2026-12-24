using UnityEngine;

namespace GrahamVR
{
	public class GrahamVRSandboxPlayerHitbox : MonoBehaviour, GrahamVRDamageable
	{
		public int actor;

		public float moving;

		public void TakeDamage(float amount, Vector3 point)
		{
			// Rebuilt from native code (token 0x0600032C, RVA 0x312ABD8)
			if (GrahamVRSandboxCombat.Instance == null) return;
			GrahamVRSandboxCombat.Instance.Shot(actor, amount, point);
		}

		private void OnCollisionEnter(Collision c)
		{
			// Rebuilt from native code (token 0x0600032D, RVA 0x312B284)
			if (GrahamVRSandboxCombat.Instance == null) return;
			GrahamVRSandboxCombat.Instance.ObjectHit(c, actor, null, moving);
		}
	}
}
