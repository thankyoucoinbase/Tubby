using UnityEngine;

namespace GrahamVR
{
	[DefaultExecutionOrder(-100)]
	public class GrahamVRWaterDepth : MonoBehaviour
	{
		private void OnEnable()
		{
			// Rebuilt from native code (token 0x060001FF, RVA 0x3107CC4)
			GrahamVRWaterDepth.Apply();
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x06000200, RVA 0x3107D4C)
			if ((ulong)((int)(((uint)(0x8888888 + Time.frameCount * 0xEEEEEEEF) >> 3) | ((uint)(0x8888888 + Time.frameCount * 0xEEEEEEEF) << 29))) <= (ulong)0x2222222) {
				GrahamVRWaterDepth.Apply();
			}
		}

		private static void Apply()
		{
			// Rebuilt from native code (token 0x06000201, RVA 0x3107CC8)
			var allCameras = Camera.allCameras;
			for (int local = 0; local < allCameras.Length; local++) {
				allCameras[local].depthTextureMode = allCameras[local].depthTextureMode | (DepthTextureMode)1;
			}
		}
	}
}
