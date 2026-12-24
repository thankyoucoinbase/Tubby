using UnityEngine;

namespace GrahamVR
{
	public class GrahamVRFollowXPosition : MonoBehaviour
	{
		public Transform target;

		private void Update()
		{
			// Rebuilt from native code (token 0x06000263, RVA 0x3114180)
			var position = this.transform.position;
			this.transform.position = new Vector3(target.position.x, position.y, position.z);
		}
	}
}
