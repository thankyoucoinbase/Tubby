using UnityEngine;

namespace GrahamVR.Bots
{
	public class GrahamMonsterPiece : MonoBehaviour
	{
		public float life;

		private float born;

		private Vector3 size;

		private GrahamVRGrabData[] grabs;

		private void Start()
		{
			// Rebuilt from native code (token 0x0600083B, RVA 0x2F95768)
			born = Time.time;
			size = this.transform.localScale;
			grabs = GetComponentsInChildren<GrahamVRGrabData>();
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x0600083C, RVA 0x2F957F0)
			var grahamVRGrabDataArray = grabs;
			if (!(grahamVRGrabDataArray.Length < 1)) {
				var local = 0;
				var num = grahamVRGrabDataArray.Length & 0xFFFFFFFF;
				while (true) {
					var grahamVRGrabData = grahamVRGrabDataArray[local];
					if (grahamVRGrabData == null || !grahamVRGrabData.IsHeld) {
						if (local + 1 < (int)grahamVRGrabDataArray.Length) {
							local++;
							num = grahamVRGrabDataArray.Length;
							continue;
						}
						break;
					}
					born = Time.time;
					return;
				}
			}
			var local2 = born + life - Time.time;
			if (!(!(local2 < 1.5f))) {
				this.transform.localScale = new Vector3((local2 / 1.5f < 0.01f ? 0.01f : local2 / 1.5f) * size.x, (local2 / 1.5f < 0.01f ? 0.01f : local2 / 1.5f) * size.y, (local2 / 1.5f < 0.01f ? 0.01f : local2 / 1.5f) * size.z);
			}
			if (!(local2 <= 0)) return;
			Destroy(this.gameObject);
		}

		public GrahamMonsterPiece()
		{
			// Rebuilt from native code (token 0x0600083D, RVA 0x2F95978)
			life = 45f;
		}
	}
}
