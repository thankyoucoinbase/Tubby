namespace GrahamVR.Admin.Modules
{
	public sealed class PanelSettingsModule : GrahamVRAdminModule
	{
		public override string Tab
		{
			get
			{
				// Rebuilt from native code (token 0x06001248, RVA 0x3083FD8)
				return "Settings";
			}
		}

		public override string Name
		{
			get
			{
				// Rebuilt from native code (token 0x06001249, RVA 0x3084018)
				return "Controls";
			}
		}

		public override int Order
		{
			get
			{
				// Rebuilt from native code (token 0x0600124A, RVA 0x3084058)
				return 0;
			}
		}

		public override string Description
		{
			get
			{
				// Rebuilt from native code (token 0x0600124B, RVA 0x3084060)
				return "Which button opens the panel.";
			}
		}

		public override string Keywords
		{
			get
			{
				// Rebuilt from native code (token 0x0600124C, RVA 0x30840A0)
				return "toggle button menu open haptics vibration";
			}
		}

		public override void OnGUI(GrahamVRAdminGui gui)
		{
			// Rebuilt from native code (token 0x0600124D, RVA 0x30840E0)
			var panel = Panel;
			bool changed = false;
			int button = (int)panel.toggleButton;
			if (gui.Dropdown("Toggle button", ref button, GrahamVRAdminInput.ButtonNames) && button != 0)
			{
				panel.toggleButton = (GrahamAdminButton)button;
				changed = true;
			}
			int modifier = (int)panel.toggleModifier;
			if (gui.Dropdown("Hold with it", ref modifier, GrahamVRAdminInput.ButtonNames))
			{
				panel.toggleModifier = (GrahamAdminButton)modifier;
				changed = true;
			}
			changed |= gui.Slider("Hold time", ref panel.toggleHoldTime, 0f, 1.5f, 2, " s");
			changed |= gui.Toggle("Haptics", ref panel.haptics);
			if (changed)
			{
				panel.SaveSettings();
			}
			gui.Spacing();
			if (gui.ConfirmButton("Reset all settings"))
			{
				panel.ResetSettings();
			}
			if (gui.ConfirmButton("Factory reset"))
			{
				panel.FactoryReset();
			}
			gui.TextDim("Factory reset: every tool off and back to default, theme, Tubby FX, favorites and these settings.");
			gui.TextDim(panel.rememberSettings ? "Saved on this device." : "Not saved (rememberSettings is off).");
		}
	}
}
