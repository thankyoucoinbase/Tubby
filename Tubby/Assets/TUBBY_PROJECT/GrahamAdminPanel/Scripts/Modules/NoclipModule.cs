namespace GrahamVR.Admin.Modules
{
	public sealed class NoclipModule : GrahamVRAdminModule
	{
		private bool noclip;

		private bool freeze;

		public override string Tab
		{
			get
			{
				// Rebuilt from native code (token 0x0600121B, RVA 0x3081360)
				return "Player";
			}
		}

		public override string Name
		{
			get
			{
				// Rebuilt from native code (token 0x0600121C, RVA 0x30813A0)
				return "Noclip & Freeze";
			}
		}

		public override int Order
		{
			get
			{
				// Rebuilt from native code (token 0x0600121D, RVA 0x30813E0)
				return 20;
			}
		}

		public bool Active
		{
			get
			{
				// Rebuilt from native code (token 0x0600121E, RVA 0x30813E8)
				return noclip;
			}
		}

		public override void OnGUI(GrahamVRAdminGui gui)
		{
			// Rebuilt from native code (token 0x0600121F, RVA 0x30813F0)
			if (!this.Rig.Refresh()) {
				gui.TextDim("No player."); return;
			}
			var flag = noclip;
			if (gui.Toggle("Noclip", ref flag)) {
				SetNoclip(flag);
			}
			gui.TextDim("Flies through walls with the Joystick Fly controls (Movement tab).");
			freeze = this.Rig.MovementDisabled;
			if (!gui.Toggle("Disable joystick walking", ref freeze)) return;
			this.Rig.MovementDisabled = freeze;
		}

		public override void OnShutdown()
		{
			// Rebuilt from native code (token 0x06001220, RVA 0x3081634)
			SetNoclip(false);
			if (Panel == null) return;
			if (Panel.Rig == null) return;
			if (!Panel.Net.Frozen) {
				this.Rig.MovementDisabled = false;
			}
		}

		public void SetNoclip(bool on)
		{
			// Rebuilt from native code (token 0x06001221, RVA 0x308154C)
			if (noclip != on) {
				if (on) {
					if (!this.Rig.Refresh()) {
						return;
					}
				}
				noclip = on;
				var module = Panel.GetModule<JoystickFlyModule>();
				if (module != null) {
					module.forced = on;
					module.Refresh();
				}
				this.Rig.HoldGravity(2, on);
				this.Rig.SetNoclip(on);
			}
		}
	}
}
