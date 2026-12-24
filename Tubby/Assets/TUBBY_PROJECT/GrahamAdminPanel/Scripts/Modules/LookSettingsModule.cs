namespace GrahamVR.Admin.Modules
{
	public sealed class LookSettingsModule : GrahamVRAdminModule
	{
		public override string Tab
		{
			get
			{
				// Rebuilt from native code (token 0x0600125E, RVA 0x3084AE0)
				return "Settings";
			}
		}

		public override string Name
		{
			get
			{
				// Rebuilt from native code (token 0x0600125F, RVA 0x3084B20)
				return "Look";
			}
		}

		public override int Order
		{
			get
			{
				// Rebuilt from native code (token 0x06001260, RVA 0x3084B60)
				return 3;
			}
		}

		public override string Keywords
		{
			get
			{
				// Rebuilt from native code (token 0x06001261, RVA 0x3084B68)
				return "brightness bright dark opacity transparent particles animation text font size on top";
			}
		}

		public override void OnGUI(GrahamVRAdminGui gui)
		{
			// Rebuilt from native code (token 0x06001262, RVA 0x3084BA8)
			var grahamVRAdminPanel = Panel;
			var flag = gui.Slider("Brightness", ref grahamVRAdminPanel.brightness, 0.5f, 2.5f, 2, "x");
			gui.Tooltip("Turn it up if post-processing makes the panel too dark. 1 = colours as designed.");
			var flag2 = gui.Slider("Background opacity", ref grahamVRAdminPanel.backgroundOpacity, 0.2f, 1f, 2, null);
			var flag3 = gui.Toggle("Animations", ref grahamVRAdminPanel.animations);
			var flag4 = gui.Toggle("Particles", ref grahamVRAdminPanel.particles);
			var flag5 = gui.Toggle("Always on top", ref grahamVRAdminPanel.alwaysOnTop);
			gui.Tooltip("Draw the panel over walls and players.");
			var flag6 = gui.Slider("Text size", ref grahamVRAdminPanel.style.fontSize, 12f, 15.5f, 1, null);
			if (!(((flag | flag2) | (flag3 | flag4)) | flag5)) return;
			grahamVRAdminPanel.SaveSettings();
		}
	}
}
