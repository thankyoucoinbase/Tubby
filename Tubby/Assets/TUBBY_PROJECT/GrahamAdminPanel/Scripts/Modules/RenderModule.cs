using System;
using Unity.XR.Oculus;
using UnityEngine;
using UnityEngine.XR;

namespace GrahamVR.Admin.Modules
{
	public sealed class RenderModule : GrahamVRAdminModule
	{
		private static readonly string[] FoveationNames;

		private float renderScale;

		private int foveation;

		private bool dynamicFoveation;

		private string[] rateNames;

		private float[] rates;

		private int rateIndex;

		private float lodBias;

		private float farClip;

		private bool fog;

		private bool onDevice;

		private string qualityName;

		public override string Tab
		{
			get
			{
				// Rebuilt from native code (token 0x06001307, RVA 0x3092200)
				return "Visuals";
			}
		}

		public override string Name
		{
			get
			{
				// Rebuilt from native code (token 0x06001308, RVA 0x3092240)
				return "Render";
			}
		}

		public override int Order
		{
			get
			{
				// Rebuilt from native code (token 0x06001309, RVA 0x3092280)
				return 30;
			}
		}

		public override void OnPanelOpened()
		{
			// Rebuilt from native code (token 0x0600130A, RVA 0x3092288)
			onDevice = Application.platform == RuntimePlatform.Android && XRSettings.isDeviceActive;
			renderScale = XRSettings.eyeTextureResolutionScale;
			lodBias = QualitySettings.lodBias;
			string[] names = QualitySettings.names;
			int level = QualitySettings.GetQualityLevel();
			qualityName = level >= 0 && level < names.Length ? names[level] : string.Empty;
			fog = RenderSettings.fog;
			var camera = Camera.main;
			if (camera != null)
			{
				farClip = camera.farClipPlane;
			}
			if (!onDevice)
			{
				return;
			}
			try
			{
				foveation = Utils.foveatedRenderingLevel;
				dynamicFoveation = Utils.useDynamicFoveatedRendering;
				if (rates.Length == 0 && Performance.TryGetAvailableDisplayRefreshRates(out float[] available))
				{
					rates = available;
					rateNames = new string[rates.Length];
					for (int i = 0; i < rates.Length; i++)
					{
						rateNames[i] = Mathf.RoundToInt(rates[i]).ToString() + " Hz";
					}
				}
				if (Performance.TryGetDisplayRefreshRate(out float rate))
				{
					rateIndex = Array.IndexOf(rates, rate);
				}
			}
			catch (Exception e)
			{
				Debug.LogWarning("[GrahamAdminPanel] Oculus render settings unavailable: " + e.Message);
				onDevice = false;
			}
		}

		public override void OnGUI(GrahamVRAdminGui gui)
		{
			// Rebuilt from native code (token 0x0600130B, RVA 0x3092780)
			gui.BeginDisabled(!UnityEngine.XR.XRSettings.enabled);
			if (gui.Slider("Render scale", ref renderScale, 0.5f, 1.5f, 2, "x")) {
				UnityEngine.XR.XRSettings.eyeTextureResolutionScale = renderScale;
			}
			gui.EndDisabled();
			gui.Value("Eye texture", gui.Fmt.Clear().Append(UnityEngine.XR.XRSettings.eyeTextureWidth).Append(" x ").Append(UnityEngine.XR.XRSettings.eyeTextureHeight));
			if (!onDevice) {
				gui.TextDim("Foveation and refresh rate: Quest only.");
			} else {
				var num = (foveation < 0 ? 0 : (foveation < RenderModule.FoveationNames.Length - 1 ? foveation : RenderModule.FoveationNames.Length - 1));
				if (gui.Dropdown("Foveation", ref num, RenderModule.FoveationNames, -1)) {
					var local = num;
					foveation = local;
					Unity.XR.Oculus.Utils.foveatedRenderingLevel = local;
				}
				if (gui.Toggle("Dynamic foveation", ref dynamicFoveation)) {
					Unity.XR.Oculus.Utils.useDynamicFoveatedRendering = dynamicFoveation;
				}
				if (rateNames.Length != 0) {
					var num2 = System.Math.Max(rateIndex, 0);
					if (gui.Dropdown("Refresh rate", ref num2, rateNames, -1)) {
						var local2 = num2;
						rateIndex = local2;
						Unity.XR.Oculus.Performance.TrySetDisplayRefreshRate(rates[local2]);
					}
				}
			}
			if (gui.Slider("LOD bias", ref lodBias, 0.3f, 3f, 2, null)) {
				UnityEngine.QualitySettings.lodBias = lodBias;
			}
			if (gui.Slider("Far clip", ref farClip, 20f, 2000f, 0, " m")) {
				var main = UnityEngine.Camera.main;
				if (main != null) {
					main.farClipPlane = farClip;
				}
			}
			if (gui.Toggle("Fog", ref fog)) {
				UnityEngine.RenderSettings.fog = fog;
			}
			gui.Value("Quality level", qualityName);
		}

		public RenderModule()
		{
			// Rebuilt from native code (token 0x0600130C, RVA 0x3092BCC)
			renderScale = 1f; foveation = -1;
			rateNames = new string[0];
			rates = new float[0];
			rateIndex = -1;
			lodBias = 1f; farClip = 1000f;
			qualityName = string.Empty;
		}

		static RenderModule()
		{
			// Rebuilt from native code (token 0x0600130D, RVA 0x3092CA8)
			RenderModule.FoveationNames = new string[] { "Off", "Low", "Medium", "High", "High top" };
		}
	}
}
