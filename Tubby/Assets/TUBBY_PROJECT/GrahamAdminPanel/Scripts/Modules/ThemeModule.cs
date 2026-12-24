using UnityEngine;

namespace GrahamVR.Admin.Modules
{
	public sealed class ThemeModule : GrahamVRAdminModule
	{
		private const string PrefsKey = "GrahamAdminPanel.theme";

		private static readonly string[] Names;

		private static readonly float[] Hues;

		private string original;

		private int theme;

		private float cycleSpeed;

		public override string Tab
		{
			get
			{
				// Rebuilt from native code (token 0x060012DD, RVA 0x308F918)
				return "Settings";
			}
		}

		public override string Name
		{
			get
			{
				// Rebuilt from native code (token 0x060012DE, RVA 0x308F958)
				return "Theme";
			}
		}

		public override int Order
		{
			get
			{
				// Rebuilt from native code (token 0x060012DF, RVA 0x308F998)
				return 5;
			}
		}

		protected override void OnInit()
		{
			// Rebuilt from native code (token 0x060012E0, RVA 0x308F9A0)
			original = JsonUtility.ToJson(Panel.style);
			var int2 = PlayerPrefs.GetInt("GrahamAdminPanel.theme", 0);
			theme = (int2 < 0 ? 0 : (int2 < ThemeModule.Names.Length - 1 ? int2 : ThemeModule.Names.Length - 1));
			Apply();
		}

		public override void OnGUI(GrahamVRAdminGui gui)
		{
			// Rebuilt from native code (token 0x060012E1, RVA 0x308FB88)
			if (gui.Dropdown("Accent##theme", ref theme, ThemeModule.Names, -1)) {
				PlayerPrefs.SetInt("GrahamAdminPanel.theme", theme);
				Apply();
			}
			if (!(ThemeModule.Hues[theme] < -1.5f)) return;
			gui.Slider("Cycle speed##theme", ref cycleSpeed, 0.01f, 0.3f, 2, null);
		}

		public override void OnPanelOpened()
		{
			// Rebuilt from native code (token 0x060012E2, RVA 0x308FCE8)
			this.Ticking = ThemeModule.Hues[theme] < -1.5f;
		}

		public override void OnPanelClosed()
		{
			// Rebuilt from native code (token 0x060012E3, RVA 0x308FD7C)
			this.Ticking = false;
		}

		public override void OnUpdate()
		{
			// Rebuilt from native code (token 0x060012E4, RVA 0x308FD88)
			if (!Panel.IsOpen) return;
			var unscaledTime = Time.unscaledTime;
			ThemeModule.Tint(Panel.style, ((unscaledTime * cycleSpeed - Mathf.Floor(unscaledTime * cycleSpeed)) < 0 ? 0 : (unscaledTime * cycleSpeed - Mathf.Floor(unscaledTime * cycleSpeed) > 1f ? 1f : unscaledTime * cycleSpeed - Mathf.Floor(unscaledTime * cycleSpeed))));
		}

		public override void OnShutdown()
		{
			// Rebuilt from native code (token 0x060012E5, RVA 0x3090024)
			this.Ticking = false;
		}

		private void Apply()
		{
			// Rebuilt from native code (token 0x060012E6, RVA 0x308FA74)
			var num = ThemeModule.Hues[theme];
			if (!(num < -1.5f)) {
				this.Ticking = false;
				if (!(num < 0)) {
					ThemeModule.Tint(Panel.style, num); return;
				}
				JsonUtility.FromJsonOverwrite(original, Panel.style); return;
			}
			this.Ticking = Panel.IsOpen;
		}

		private static void Tint(GrahamVRAdminStyle s, float h)
		{
			// Rebuilt from native code (token 0x060012E7, RVA 0x308FE40)
			var color = Color.HSVToRGB(h, 0.64f, 1f, true);
			s.accent = new Color(color.r, color.g, color.b, 1f);
			var color2 = Color.HSVToRGB(h, 0.46f, 1f, true);
			s.accentBright = new Color(color2.r, color2.g, color2.b, 1f);
			var color3 = Color.HSVToRGB(h, 0.73f, 0.94f, true);
			s.accentDark = new Color(color3.r, color3.g, color3.b, 1f);
			var color4 = Color.HSVToRGB(h, 0.55f, 0.44f, true);
			s.buttonActive = new Color(color4.r, color4.g, color4.b, 1f);
			var color5 = Color.HSVToRGB(h, 0.5f, 0.2f, true);
			s.titleBg = new Color(color5.r, color5.g, color5.b, 0.96f);
			var color6 = Color.HSVToRGB(h, 0.57f, 1f, true);
			s.plot = new Color(color6.r, color6.g, color6.b, 1f);
			var color7 = Color.HSVToRGB(h, 0.53f, 1f, true);
			s.particle = new Color(color7.r, color7.g, color7.b, 0.12f);
			var color8 = Color.HSVToRGB(h, 0.37f, 1f, true);
			s.pointerRay = new Color(color8.r, color8.g, color8.b, 0.86f);
		}

		private static Color Hsv(float h, float s, float v, float a)
		{
			// Rebuilt from native code (token 0x060012E8, RVA 0x3090030)
			var color = Color.HSVToRGB(h, s, v, true);
			return new Color(color.r, color.g, color.b, a);
		}

		public ThemeModule()
		{
			// Rebuilt from native code (token 0x060012E9, RVA 0x3090058)
			cycleSpeed = 0.04f;
		}

		static ThemeModule()
		{
			// Rebuilt from native code (token 0x060012EA, RVA 0x309006C)
			ThemeModule.Names = new string[] { "Inspector colours", "Purple", "Classic blue", "Mint", "Crimson", "Amber", "RGB cycle" };
			ThemeModule.Hues = new float[] { -1f, 0.75f, 0.6f, 0.44f, 0.97f, 0.09f, -2f };
		}
	}
}
