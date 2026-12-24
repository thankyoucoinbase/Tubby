using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace GrahamVR.Networking
{
	public static class GrahamVRSettingsData
	{
		public enum TurnMode
		{
			Smooth = 0,
			Snap = 1,
			None = 2
		}

		private class SaveOnExit : MonoBehaviour
		{
			private void OnApplicationPause(bool paused)
			{
				// Rebuilt from native code (token 0x06000C38, RVA 0x2FDC5D0)
				if (!paused) return;
				PlayerPrefs.Save();
			}

			private void OnApplicationFocus(bool focus)
			{
				// Rebuilt from native code (token 0x06000C39, RVA 0x2FDC5E0)
				if (!focus) {
					PlayerPrefs.Save();
				}
			}

			private void OnApplicationQuit()
			{
				// Rebuilt from native code (token 0x06000C3A, RVA 0x2FDC5F0)
				PlayerPrefs.Save();
			}
		}

		public static readonly string[] GraphicsNames;

		private static string deviceModel;

		public static readonly int[] SnapAngles;

		public static readonly string[] TurnSpeedNames;

		public static readonly float[] TurnSpeeds;

		private static readonly float[] GraphicsScales;

		private static float baseRenderScale;

		public static bool IsQuest2
		{
			get
			{
				// Rebuilt from native code (token 0x06000C19, RVA 0x2FDB0AC)
				return GrahamVRSettingsData.DeviceModel.Contains("quest 2");
			}
		}

		public static bool UltraAllowed
		{
			get
			{
				// Rebuilt from native code (token 0x06000C1A, RVA 0x2FDB1E4)
				if (!GrahamVRSettingsData.DeviceModel.Contains("quest 3")) {
					return UnityEngine.Application.isEditor;
				}
				return true;
			}
		}

		public static int GraphicsCount
		{
			get
			{
				// Rebuilt from native code (token 0x06000C1B, RVA 0x2FDB298)
				int num;
				if (!GrahamVRSettingsData.UltraAllowed) {
					num = GrahamVRSettingsData.GraphicsNames.Length - 1;
				} else {
					num = GrahamVRSettingsData.GraphicsNames.Length;
				}
				return num;
			}
		}

		private static string DeviceModel
		{
			get
			{
				// Rebuilt from native code (token 0x06000C1C, RVA 0x2FDB120)
				string deviceModel2;
				if (GrahamVRSettingsData.deviceModel != null) {
					deviceModel2 = GrahamVRSettingsData.deviceModel;
				} else {
					var deviceModel3 = SystemInfo.deviceModel;
					var text = (deviceModel3 == null ? "" : deviceModel3).ToLowerInvariant();
					GrahamVRSettingsData.deviceModel = text;
					deviceModel2 = text;
				}
				return deviceModel2;
			}
		}

		public static int Graphics
		{
			get
			{
				// Rebuilt from native code (token 0x06000C1F, RVA 0x2FDB4F4)
				var int2 = PlayerPrefs.GetInt("gs_graphics", 1);
				var graphicsCount = GrahamVRSettingsData.GraphicsCount;
				return (int2 < 0 ? 0 : (int2 < graphicsCount - 1 ? int2 : graphicsCount - 1));
			}
			set
			{
				// Rebuilt from native code (token 0x06000C20, RVA 0x2FDB584)
				var graphicsCount = GrahamVRSettingsData.GraphicsCount;
				PlayerPrefs.SetInt("gs_graphics", (value < 0 ? 0 : (value < graphicsCount - 1 ? value : graphicsCount - 1)));
				GrahamVRSettingsData.Save();
			}
		}

		public static TurnMode Turn
		{
			get
			{
				// Rebuilt from native code (token 0x06000C21, RVA 0x2FDB690)
				return (TurnMode)PlayerPrefs.GetInt("gs_turn", 0);
			}
			set
			{
				// Rebuilt from native code (token 0x06000C22, RVA 0x2FDB6D8)
				PlayerPrefs.SetInt("gs_turn", (int)value);
				GrahamVRSettingsData.Save();
			}
		}

		public static int SnapIndex
		{
			get
			{
				// Rebuilt from native code (token 0x06000C23, RVA 0x2FDB754)
				return PlayerPrefs.GetInt("gs_snap", 1);
			}
			set
			{
				// Rebuilt from native code (token 0x06000C24, RVA 0x2FDB79C)
				PlayerPrefs.SetInt("gs_snap", (value < 0 ? 0 : (value < GrahamVRSettingsData.SnapAngles.Length - 1 ? value : GrahamVRSettingsData.SnapAngles.Length - 1)));
				GrahamVRSettingsData.Save();
			}
		}

		public static int TurnSpeedIndex
		{
			get
			{
				// Rebuilt from native code (token 0x06000C25, RVA 0x2FDB838)
				return PlayerPrefs.GetInt("gs_turnspeed", 1);
			}
			set
			{
				// Rebuilt from native code (token 0x06000C26, RVA 0x2FDB880)
				PlayerPrefs.SetInt("gs_turnspeed", (value < 0 ? 0 : (value < GrahamVRSettingsData.TurnSpeeds.Length - 1 ? value : GrahamVRSettingsData.TurnSpeeds.Length - 1)));
				GrahamVRSettingsData.Save();
			}
		}

		public static int Volume
		{
			get
			{
				// Rebuilt from native code (token 0x06000C27, RVA 0x2FDB91C)
				return PlayerPrefs.GetInt("gs_volume", 10);
			}
			set
			{
				// Rebuilt from native code (token 0x06000C28, RVA 0x2FDB964)
				PlayerPrefs.SetInt("gs_volume", System.Math.Max((int)System.Math.Min(value, 10), 0));
				GrahamVRSettingsData.Save();
			}
		}

		public static bool Haptics
		{
			get
			{
				// Rebuilt from native code (token 0x06000C29, RVA 0x2FDB9EC)
				return PlayerPrefs.GetInt("gs_haptics", 1) == 1;
			}
			set
			{
				// Rebuilt from native code (token 0x06000C2A, RVA 0x2FDBA40)
				PlayerPrefs.SetInt("gs_haptics", (value ? 1 : 0));
				GrahamVRSettingsData.Save();
			}
		}

		public static bool ShowFps
		{
			get
			{
				// Rebuilt from native code (token 0x06000C2B, RVA 0x2FDBABC)
				return PlayerPrefs.GetInt("gs_fps", 0) == 1;
			}
			set
			{
				// Rebuilt from native code (token 0x06000C2C, RVA 0x2FDBB10)
				PlayerPrefs.SetInt("gs_fps", (value ? 1 : 0));
				GrahamVRSettingsData.Save();
			}
		}

		public static int SnapAngle
		{
			get
			{
				// Rebuilt from native code (token 0x06000C2D, RVA 0x2FDBB8C)
				return GrahamVRSettingsData.SnapAngles[(int)GrahamVRSettingsData.SnapIndex];
			}
		}

		public static float TurnSpeed
		{
			get
			{
				// Rebuilt from native code (token 0x06000C2E, RVA 0x2FDBC08)
				return GrahamVRSettingsData.TurnSpeeds[(int)GrahamVRSettingsData.TurnSpeedIndex];
			}
		}

		public static float BaseRenderScale
		{
			get
			{
				// Rebuilt from native code (token 0x06000C2F, RVA 0x2FDBC84)
				return GrahamVRSettingsData.baseRenderScale;
			}
		}

		public static float RenderScale
		{
			get
			{
				// Rebuilt from native code (token 0x06000C30, RVA 0x2FDBCDC)
				var graphics = GrahamVRSettingsData.Graphics;
				return GrahamVRSettingsData.baseRenderScale * GrahamVRSettingsData.GraphicsScales[(int)(graphics < 0 ? 0 : (graphics < GrahamVRSettingsData.GraphicsScales.Length - 1 ? graphics : GrahamVRSettingsData.GraphicsScales.Length - 1))];
			}
		}

		public static event Action Changed;

		public static float DeviceBaseScale(float fallback)
		{
			// Rebuilt from native code (token 0x06000C31, RVA 0x2FDBD90)
			float num;
			var deviceModel2 = GrahamVRSettingsData.DeviceModel;
			if (!deviceModel2.Contains("quest 2")) {
				num = (deviceModel2.Contains("quest 3") ? 0.9f : fallback);
			} else {
				num = 0.6f;
			}
			return num;
		}

		public static void SetBaseRenderScale(float scale)
		{
			// Rebuilt from native code (token 0x06000C32, RVA 0x2FDBE5C)
			GrahamVRSettingsData.baseRenderScale = (scale < 0.3f ? 0.3f : (scale > 2f ? 2f : scale));
			GrahamVRSettingsData.Apply();
		}

		private static void Save()
		{
			// Rebuilt from native code (token 0x06000C33, RVA 0x2FDB610)
			PlayerPrefs.Save();
			GrahamVRSettingsData.Apply();
			GrahamVRSettingsData.Changed?.Invoke();
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		private static void Boot()
		{
			// Rebuilt from native code (token 0x06000C34, RVA 0x2FDC0E0)
			GrahamVRSettingsData.baseRenderScale = GrahamVRSettingsData.DeviceBaseScale(GrahamVRSettingsData.baseRenderScale);
			GrahamVRSettingsData.Apply();
			var gameObject = new GameObject("Graham Save On Exit") { hideFlags = HideFlags.HideAndDontSave };
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
			gameObject.AddComponent<SaveOnExit>();
		}

		public static void Apply()
		{
			// Rebuilt from native code (token 0x06000C35, RVA 0x2FDBEDC)
			var graphics = GrahamVRSettingsData.Graphics;
			var renderScale = GrahamVRSettingsData.RenderScale;
			try {
				if (!(!(Mathf.Abs(UnityEngine.XR.XRSettings.eyeTextureResolutionScale - renderScale) > 0.001f))) {
					UnityEngine.XR.XRSettings.eyeTextureResolutionScale = renderScale;
				}
			} catch {
			}
			QualitySettings.shadows = (ShadowQuality)((graphics > 0 ? 1 : 0) << 1);
			QualitySettings.shadowDistance = (graphics > 0 ? (graphics == 1 ? 15f : (graphics == 2 ? 25f : 40f)) : 0);
			var isQuest2 = GrahamVRSettingsData.IsQuest2;
			if (!(QualitySettings.globalTextureMipmapLimit == (((ulong)System.Math.Max((int)System.Math.Min(graphics, 3), 0) < (ulong)2) & isQuest2 ? 1 : 0))) {
				QualitySettings.globalTextureMipmapLimit = (((ulong)System.Math.Max((int)System.Math.Min(graphics, 3), 0) < (ulong)2) & isQuest2 ? 1 : 0);
			}
			if (GrahamVRSettingsData.IsQuest2) {
				if (!((int)QualitySettings.anisotropicFiltering == (graphics > 0 ? 1 : 0))) {
					QualitySettings.anisotropicFiltering = (AnisotropicFiltering)(graphics > 0 ? 1 : 0);
				}
			}
			AudioListener.volume = (float)GrahamVRSettingsData.Volume / 10f;
			GrahamVRSettingsData.ApplyFoveation(System.Math.Max((int)System.Math.Min(graphics, 3), 0));
		}

		private static void ApplyFoveation(int graphics)
		{
			// Rebuilt from native code (token 0x06000C36, RVA 0x2FDC1F0)
			try {
				Unity.XR.Oculus.Utils.useDynamicFoveatedRendering = true;
				if (Unity.XR.Oculus.Utils.foveatedRenderingLevel == (graphics == 0 ? 3 : (graphics <= 2 ? 2 : 1))) return;
				Unity.XR.Oculus.Utils.foveatedRenderingLevel = (graphics == 0 ? 3 : (graphics <= 2 ? 2 : 1));
			} catch {
				return;
			}
		}

		static GrahamVRSettingsData()
		{
			// Rebuilt from native code (token 0x06000C37, RVA 0x2FDC2B4)
			GrahamVRSettingsData.GraphicsNames = new string[] { "Low", "Balanced", "High", "Ultra" };
			GrahamVRSettingsData.SnapAngles = new int[] { 30, 45, 60, 90 };
			GrahamVRSettingsData.TurnSpeedNames = new string[] { "Slow", "Normal", "Fast" };
			GrahamVRSettingsData.TurnSpeeds = new float[] { 90f, 150f, 220f };
			GrahamVRSettingsData.GraphicsScales = new float[] { 0.8f, 1f, 1.15f, 1.3f };
			GrahamVRSettingsData.baseRenderScale = 0.6f;
		}
	}
}
