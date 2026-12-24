namespace GrahamVR.Admin.Modules
{
	public sealed class PlayerBodyModule : GrahamVRAdminModule
	{
		private float walkSpeed;

		private float sprintSpeed;

		private float acceleration;

		private float stepHeight;

		private float gravity;

		private bool changed;

		public override string Tab
		{
			get
			{
				// Rebuilt from native code (token 0x0600120B, RVA 0x308004C)
				return "Player";
			}
		}

		public override string Name
		{
			get
			{
				// Rebuilt from native code (token 0x0600120C, RVA 0x308008C)
				return "Body & Speed";
			}
		}

		public override int Order
		{
			get
			{
				// Rebuilt from native code (token 0x0600120D, RVA 0x30800CC)
				return 0;
			}
		}

		public override void OnPanelOpened()
		{
			// Rebuilt from native code (token 0x0600120E, RVA 0x30800D4)
			if (!this.Rig.Refresh()) return;
			walkSpeed = this.Rig.Player.walkMaxSpeed; sprintSpeed = this.Rig.Player.sprintMaxSpeed; acceleration = this.Rig.Player.acceleration; stepHeight = this.Rig.Player.stepHeight;
			gravity = this.Rig.GravityScale;
		}

		public override void OnGUI(GrahamVRAdminGui gui)
		{
			// Rebuilt from native code (token 0x0600120F, RVA 0x3080148)
			if (!this.Rig.Refresh()) {
				gui.TextDim("No Tubby rig in the scene."); return;
			}
			var player = this.Rig.Player;
			var rig2 = this.Rig;
			var sprintMaxSpeed = rig2.Default.sprintMaxSpeed;
			var acceleration2 = rig2.Default.acceleration;
			if (gui.Slider("Walk speed", ref walkSpeed, 0.5f, (rig2.Default.walkMaxSpeed * 6f < 30f ? 30f : rig2.Default.walkMaxSpeed * 6f), 1, " m/s")) {
				changed = true;
				player.walkMaxSpeed = walkSpeed;
			}
			if (gui.Slider("Sprint speed", ref sprintSpeed, 0.5f, (sprintMaxSpeed * 6f < 40f ? 40f : sprintMaxSpeed * 6f), 1, " m/s")) {
				changed = true;
				player.sprintMaxSpeed = sprintSpeed;
			}
			if (gui.Slider("Acceleration", ref acceleration, 1f, (acceleration2 * 6f < 200f ? 200f : acceleration2 * 6f), 0, null)) {
				changed = true;
				player.acceleration = acceleration;
			}
			if (gui.Slider("Step height", ref stepHeight, 0, 2f, 2, " m")) {
				changed = true;
				player.stepHeight = stepHeight;
			}
			if (gui.Slider("Gravity", ref gravity, -1f, 3f, 2, "x")) {
				changed = true;
				this.Rig.GravityScale = gravity;
			}
			gui.TextDim("Only changes your own Tubby.");
			if (!gui.Button("Reset##body", 0)) return;
			ResetAll();
		}

		public override void OnShutdown()
		{
			// Rebuilt from native code (token 0x06001210, RVA 0x3080534)
			if (!changed) return;
			ResetAll();
		}

		private void ResetAll()
		{
			// Rebuilt from native code (token 0x06001211, RVA 0x3080494)
			changed = false;
			if (!this.Rig.Refresh()) return;
			var rig = this.Rig;
			var rig2 = this.Rig;
			var walkMaxSpeed = rig.Default.walkMaxSpeed;
			var sprintMaxSpeed = rig.Default.sprintMaxSpeed;
			rig2.Player.walkMaxSpeed = walkMaxSpeed; rig2.Player.sprintMaxSpeed = sprintMaxSpeed;
			var acceleration2 = rig.Default.acceleration;
			rig2.Player.acceleration = acceleration2;
			var stepHeight2 = rig.Default.stepHeight;
			rig2.Player.stepHeight = stepHeight2;
			walkSpeed = walkMaxSpeed; sprintSpeed = sprintMaxSpeed;
			this.Rig.GravityScale = 1f;
			acceleration = acceleration2; stepHeight = stepHeight2;
			gravity = 1f;
		}

		public PlayerBodyModule()
		{
			// Rebuilt from native code (token 0x06001212, RVA 0x3080544)
			gravity = 1f;
			walkSpeed = 3f; sprintSpeed = 5f; acceleration = 20f; stepHeight = 0.3f;
		}
	}
}
