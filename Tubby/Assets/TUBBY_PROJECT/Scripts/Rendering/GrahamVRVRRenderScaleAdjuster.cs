using UnityEngine;

namespace GrahamVR
{
	public class GrahamVRVRRenderScaleAdjuster : MonoBehaviour
	{
		[Range(0.5f, 1f)]
		public float renderScale;

		[HideInInspector]
		private bool _quitOnUnsignedApk;

		private void Start()
		{
			// Rebuilt from native code (token 0x06000322, RVA 0x312A2C4)
			IsOnQuest2();
			SetRenderScaleForDevice();
		}

		private void SetRenderScaleForDevice()
		{
			// Rebuilt from native code (token 0x06000323, RVA 0x312A3DC)
			var num = GrahamVR.Networking.GrahamVRSettingsData.DeviceBaseScale(renderScale);
			var num2 = num;
			GrahamVR.Networking.GrahamVRSettingsData.SetBaseRenderScale(num);
			Debug.Log("Device base render scale " + num2.ToString() + " (" + SystemInfo.deviceModel + "), graphics setting \"" + GrahamVR.Networking.GrahamVRSettingsData.GraphicsNames[(int)GrahamVR.Networking.GrahamVRSettingsData.Graphics] + "\" -> render scale " + GrahamVR.Networking.GrahamVRSettingsData.RenderScale.ToString());
		}

		public void SetRenderScale(float scale)
		{
			// Rebuilt from native code (token 0x06000324, RVA 0x312A660)
			var num = scale;
			GrahamVR.Networking.GrahamVRSettingsData.SetBaseRenderScale(scale);
			var text = num.ToString();
			var eyeTextureResolutionScale = UnityEngine.XR.XRSettings.eyeTextureResolutionScale;
			Debug.Log("Render scale base set to: " + text + " -> " + eyeTextureResolutionScale.ToString());
		}

		private void IsOnQuest2()
		{
			// Rebuilt from native code (token 0x06000325, RVA 0x312A2DC)
			if (Application.platform != RuntimePlatform.Android) return;
			try {
				if (!IsOnQuest3() && _quitOnUnsignedApk) {
					Application.Quit();
				}
			} catch (System.Exception) {
			}
		}

		private bool IsOnQuest3()
		{
			// Rebuilt from native code (token 0x06000326, RVA 0x312A780)
			bool flag = false;
			if (!UnityEngine.Application.isEditor) {
				try {
					var androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer").GetStatic<AndroidJavaObject>("currentActivity");
					var androidJavaObject = androidJavaClass.Call<AndroidJavaObject>("getPackageManager", System.Array.Empty<object>());
					var text = androidJavaClass.Call<string>("getPackageName", System.Array.Empty<object>());
					var array = new object[2];
					array[0] = text;
					var obj = (object)64;
					array[1] = obj;
					var androidJavaObjectArray = androidJavaObject.Call<AndroidJavaObject>("getPackageInfo", array).Get<AndroidJavaObject[]>("signatures");
					if (androidJavaObjectArray == null) {
						flag = false;
					} else {
						flag = androidJavaObjectArray.Length != 0;
					}
				} catch (System.Exception exception) {
					flag = false;
				}
			} else {
				flag = true;
			}
			return flag;
		}

		public GrahamVRVRRenderScaleAdjuster()
		{
			// Rebuilt from native code (token 0x06000327, RVA 0x312ABC0)
			renderScale = 0.75f;
			_quitOnUnsignedApk = true;
		}
	}
}
