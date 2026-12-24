using UnityEngine;

namespace GrahamVR
{
	public class GrahamVRSandboxPatrol : MonoBehaviour
	{
		public GameObject owner;

		private void Update()
		{
			// Rebuilt from native code (token 0x06000412, RVA 0x3148CD0)
			if (owner != null) return;
			Destroy(this.gameObject);
		}
	}
}
