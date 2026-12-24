using UnityEngine;

namespace GrahamVR.BTM
{
	[DefaultExecutionOrder(10100)]
	public class BtmGrabLate : MonoBehaviour
	{
		private GrahamVRBtmMonsterGrab grab;

		private void LateUpdate()
		{
			// Rebuilt from native code (token 0x06000E32, RVA 0x301EA3C)
			if (!((bool)grab)) {
				grab = GetComponent<GrahamVRBtmMonsterGrab>();
			}
			if (!(bool)grab) return;
			grab.PostIk();
		}
	}
}
