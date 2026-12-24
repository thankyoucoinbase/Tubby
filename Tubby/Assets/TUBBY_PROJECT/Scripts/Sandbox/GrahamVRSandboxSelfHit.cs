using UnityEngine;

namespace GrahamVR
{
	public class GrahamVRSandboxSelfHit : MonoBehaviour, GrahamVRDamageable
	{
		public void TakeDamage(float amount, Vector3 point)
		{
			// Rebuilt from native code (token 0x0600032F, RVA 0x312B9C0)
			if (GrahamVRSandboxCombat.Instance == null) return;
			GrahamVRSandboxCombat.Instance.SelfDamage(amount, point);
		}
	}
}
