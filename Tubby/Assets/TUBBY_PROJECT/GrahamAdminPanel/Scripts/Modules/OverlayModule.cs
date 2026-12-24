namespace GrahamVR.Admin.Modules
{
	public sealed class OverlayModule : GrahamVRAdminModule
	{
		public override string Tab
		{
			get
			{
				// Rebuilt from native code (token 0x060012EB, RVA 0x30902B4)
				return "Visuals";
			}
		}

		public override string Name
		{
			get
			{
				// Rebuilt from native code (token 0x060012EC, RVA 0x30902F4)
				return "HUD Overlay";
			}
		}

		public override int Order
		{
			get
			{
				// Rebuilt from native code (token 0x060012ED, RVA 0x3090334)
				return 0;
			}
		}

		public override void OnGUI(GrahamVRAdminGui gui)
		{
			// Rebuilt from native code (token 0x060012EE, RVA 0x309033C)
			string text;
			var hud = Panel.Hud;
			if (hud == null) {
				text = "No material on the GrahamAdminPanel, so there's no HUD.";
			} else {
				var flag = gui.Toggle("FPS counter", ref hud.ShowFps);
				gui.BeginDisabled(!hud.ShowFps);
				gui.SameLine(16f);
				var flag2 = gui.Toggle("+ frame time", ref hud.ShowFrameTime);
				gui.EndDisabled();
				var flag3 = gui.Toggle("Speedometer", ref hud.ShowSpeed);
				gui.SameLine(16f);
				if (gui.Button("Reset top speed", 0)) {
					hud.ResetTopSpeed();
				}
				var flag4 = gui.Toggle("Room / ping line", ref hud.ShowNetwork);
				var flag5 = gui.Slider("Distance", ref hud.Distance, 0.3f, 1.5f, 2, " m");
				text = "Head-locked, stays on with the panel closed.";
			}
			gui.TextDim(text);
		}

		public override void OnShutdown()
		{
			// Rebuilt from native code (token 0x060012EF, RVA 0x3090544)
			if (Panel.Hud == null) return;
			Panel.Hud.ShowFps = false;
			Panel.Hud.ShowSpeed = false; Panel.Hud.ShowNetwork = false;
		}
	}
}
