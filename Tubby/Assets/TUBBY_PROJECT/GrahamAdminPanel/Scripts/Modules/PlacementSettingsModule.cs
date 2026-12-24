namespace GrahamVR.Admin.Modules
{
	public sealed class PlacementSettingsModule : GrahamVRAdminModule
	{
		private static readonly string[] AnchorNames;

		public override string Tab
		{
			get
			{
				// Rebuilt from native code (token 0x06001256, RVA 0x308473C)
				return "Settings";
			}
		}

		public override string Name
		{
			get
			{
				// Rebuilt from native code (token 0x06001257, RVA 0x308477C)
				return "Placement";
			}
		}

		public override int Order
		{
			get
			{
				// Rebuilt from native code (token 0x06001258, RVA 0x30847BC)
				return 2;
			}
		}

		public override string Description
		{
			get
			{
				// Rebuilt from native code (token 0x06001259, RVA 0x30847C4)
				return "Where the panel sits and how big it is. Grab it with grip, the bar under it or the top bar to move it.";
			}
		}

		public override string Keywords
		{
			get
			{
				// Rebuilt from native code (token 0x0600125A, RVA 0x3084804)
				return "move drag position anchor scale size recenter";
			}
		}

		public override void OnGUI(GrahamVRAdminGui gui)
		{
			// Rebuilt from native code (token 0x0600125B, RVA 0x3084844)
			int num;
			var grahamVRAdminPanel = Panel;
			int anchor = (int)grahamVRAdminPanel.anchor;
			if (!gui.Dropdown("Anchor", ref anchor, PlacementSettingsModule.AnchorNames, -1)) {
				num = 0;
			} else {
				grahamVRAdminPanel.anchor = (GrahamAdminAnchor)anchor;
				grahamVRAdminPanel.ResetPlacement();
				num = 1;
			}
			var flag = gui.Slider("Panel scale", ref grahamVRAdminPanel.panelScale, 0.5f, 1.6f, 2, "x");
			if (gui.Button("Recenter in front of me", 0)) {
				grahamVRAdminPanel.ResetPlacement();
			}
			if ((num | (flag ? 1 : 0)) == 0) return;
			grahamVRAdminPanel.SaveSettings();
		}

		static PlacementSettingsModule()
		{
			// Rebuilt from native code (token 0x0600125D, RVA 0x30849C8)
			PlacementSettingsModule.AnchorNames = new string[] { "Follow body", "World locked", "Above other hand" };
		}
	}
}
