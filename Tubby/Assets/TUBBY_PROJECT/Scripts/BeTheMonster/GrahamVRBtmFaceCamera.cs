using UnityEngine;

namespace GrahamVR.BTM
{
	public class GrahamVRBtmFaceCamera : MonoBehaviour
	{
		private void LateUpdate()
		{
			// Rebuilt from native code (token 0x06000D21, RVA 0x2FFAA4C)
			var main = Camera.main;
			if (main == null) return;
			var position = this.transform.position;
			var position2 = main.transform.position;
			if (!((position.x - position2.x) * (position.x - position2.x) + (position.z - position2.z) * (position.z - position2.z) > 1e-04f)) return;
			this.transform.rotation = Quaternion.LookRotation(new Vector3(position.x - position2.x, 0, position.z - position2.z));
		}
	}
}
