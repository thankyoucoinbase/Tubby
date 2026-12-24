using UnityEngine;

namespace GrahamVR.Bots
{
	public class GrahamMonsterHitbox : MonoBehaviour
	{
		public GrahamVRMonsterGore owner;

		private void OnCollisionEnter(Collision c)
		{
			// Rebuilt from native code (token 0x06000839, RVA 0x2F956CC)
			if (owner == null) return;
			owner.Melee(c);
		}
	}
}
