using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace GrahamVR.Networking
{
	public static class GrahamWeather
	{
		public enum Kind
		{
			Rain = 0,
			Snow = 1
		}

		private static readonly int RainOffId;

		private static readonly int SnowOffId;

		public static bool RainOn { get; private set; }

		public static bool SnowOn { get; private set; }

		public static event Action OnChanged;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		private static void Load()
		{
			// Rebuilt from native code (token 0x06000C61, RVA 0x2FDE87C)
			GrahamWeather.RainOn = PlayerPrefs.GetInt("GW_Rain", 0) == 1;
			GrahamWeather.SnowOn = PlayerPrefs.GetInt("GW_Snow", 1) == 1;
			GrahamWeather.Apply();
		}

		public static bool IsOn(Kind k)
		{
			// Rebuilt from native code (token 0x06000C62, RVA 0x2FDEAC4)
			bool rainOn;
			if (k == Kind.Rain) {
				rainOn = GrahamWeather.RainOn;
			} else {
				rainOn = GrahamWeather.SnowOn;
			}
			return rainOn;
		}

		public static void Set(Kind k, bool on)
		{
			// Rebuilt from native code (token 0x06000C63, RVA 0x2FDEBA0)
			string text;
			if (k == Kind.Rain) {
				GrahamWeather.RainOn = on;
				text = "GW_Rain";
			} else {
				GrahamWeather.SnowOn = on;
				text = "GW_Snow";
			}
			PlayerPrefs.SetInt(text, (on ? 1 : 0));
			PlayerPrefs.Save();
			GrahamWeather.Apply();
			GrahamWeather.OnChanged?.Invoke();
		}

		public static void Toggle(Kind k)
		{
			// Rebuilt from native code (token 0x06000C64, RVA 0x2FDED0C)
			GrahamWeather.Set(k, !GrahamWeather.IsOn(k));
		}

		private static void Apply()
		{
			// Rebuilt from native code (token 0x06000C65, RVA 0x2FDE9AC)
			Shader.SetGlobalFloat(GrahamWeather.RainOffId, (!GrahamWeather.RainOn ? 1f : 0));
			Shader.SetGlobalFloat(GrahamWeather.SnowOffId, (!GrahamWeather.SnowOn ? 1f : 0));
		}

		static GrahamWeather()
		{
			// Rebuilt from native code (token 0x06000C66, RVA 0x2FDED70)
			GrahamWeather.RainOffId = Shader.PropertyToID("_GW_RainOff");
			GrahamWeather.SnowOffId = Shader.PropertyToID("_GW_SnowOff");
			GrahamWeather.SnowOn = true;
		}
	}
}
