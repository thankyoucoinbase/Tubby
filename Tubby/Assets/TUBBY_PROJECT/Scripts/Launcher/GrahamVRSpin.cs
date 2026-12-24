using UnityEngine;

namespace GrahamVR.Networking
{
	public class GrahamVRSpin : MonoBehaviour
	{
		public float DegreesPerSecond;

		private void Update()
		{
			// Rebuilt from native code (token 0x06000C59, RVA 0x2FDE4F4)
			this.transform.Rotate(0, 0, DegreesPerSecond * Time.deltaTime, UnityEngine.Space.Self);
		}

		public GrahamVRSpin()
		{
			// Rebuilt from native code (token 0x06000C5A, RVA 0x2FDE544)
			DegreesPerSecond = -18f;
		}
	}
}
