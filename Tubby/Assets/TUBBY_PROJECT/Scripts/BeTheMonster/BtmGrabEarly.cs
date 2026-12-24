using UnityEngine;

namespace GrahamVR.BTM
{
	[DefaultExecutionOrder(-30000)]
	public class BtmGrabEarly : MonoBehaviour
	{
		private GrahamVRBtmMonsterGrab grab;

		private void Update()
		{
			// Rebuilt from native code (token 0x06000E30, RVA 0x301E954)
			if (!((bool)grab)) {
				grab = GetComponent<GrahamVRBtmMonsterGrab>();
			}
			if (!(bool)grab) return;
			grab.Unshift();
		}
	}
}
