namespace GrahamVR.Admin.Modules
{
	public sealed class LowGravityModule : GrahamVRAdminModule
	{
		private bool on;

		private float amount;

		public override string Tab
		{
			get
			{
				// Rebuilt from native code (token 0x060011EC, RVA 0x307E5C4)
				return "Movement";
			}
		}

		public override string Name
		{
			get
			{
				// Rebuilt from native code (token 0x060011ED, RVA 0x307E604)
				return "Low Gravity";
			}
		}

		public override int Order
		{
			get
			{
				// Rebuilt from native code (token 0x060011EE, RVA 0x307E644)
				return 20;
			}
		}

		public override void OnGUI(GrahamVRAdminGui gui)
		{
			// Rebuilt from native code (token 0x060011EF, RVA 0x307E64C)
			float num;
			var flag = gui.Toggle("Enabled##lowgrav", ref on);
			var flag2 = gui.Slider("Gravity left", ref amount, 0, 1f, 2, "x");
			if (flag || flag2) {
				if (!on) {
					num = 1f;
				} else {
					num = amount;
				}
				this.Rig.LowGravityFactor = num;
			}
			gui.TextDim("Multiplies with Player > Gravity. Moon = 0.17x.");
		}

		public override void OnShutdown()
		{
			// Rebuilt from native code (token 0x060011F0, RVA 0x307E75C)
			on = false;
			if (Panel == null) return;
			if (Panel.Rig == null) return;
			this.Rig.LowGravityFactor = 1f;
		}

		public LowGravityModule()
		{
			// Rebuilt from native code (token 0x060011F1, RVA 0x307E7F4)
			amount = 0.35f;
		}
	}
}
