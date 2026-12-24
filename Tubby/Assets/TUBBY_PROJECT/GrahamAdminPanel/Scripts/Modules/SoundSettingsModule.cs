namespace GrahamVR.Admin.Modules
{
	public sealed class SoundSettingsModule : GrahamVRAdminModule
	{
		public override string Tab
		{
			get
			{
				// Rebuilt from native code (token 0x06001264, RVA 0x3084DD8)
				return "Settings";
			}
		}

		public override string Name
		{
			get
			{
				// Rebuilt from native code (token 0x06001265, RVA 0x3084E18)
				return "Sound";
			}
		}

		public override int Order
		{
			get
			{
				// Rebuilt from native code (token 0x06001266, RVA 0x3084E58)
				return 4;
			}
		}

		public override string Keywords
		{
			get
			{
				// Rebuilt from native code (token 0x06001267, RVA 0x3084E60)
				return "audio volume click hover";
			}
		}

		public override void OnGUI(GrahamVRAdminGui gui)
		{
			// Rebuilt from native code (token 0x06001268, RVA 0x3084EA0)
			var grahamVRAdminPanel = Panel;
			var flag = gui.Slider("UI volume", ref grahamVRAdminPanel.uiVolume, 0, 1f, 2, null);
			var flag2 = gui.Toggle("Hover sounds", ref grahamVRAdminPanel.hoverSounds);
			if (flag || flag2) {
				grahamVRAdminPanel.SaveSettings();
			}
		}
	}
}
