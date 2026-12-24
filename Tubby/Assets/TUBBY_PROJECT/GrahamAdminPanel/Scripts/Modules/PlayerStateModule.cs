namespace GrahamVR.Admin.Modules
{
	public sealed class PlayerStateModule : GrahamVRAdminModule
	{
		public override string Tab
		{
			get
			{
				// Rebuilt from native code (token 0x0600117C, RVA 0x307629C)
				return "Debug";
			}
		}

		public override string Name
		{
			get
			{
				// Rebuilt from native code (token 0x0600117D, RVA 0x30762DC)
				return "Player State";
			}
		}

		public override int Order
		{
			get
			{
				// Rebuilt from native code (token 0x0600117E, RVA 0x307631C)
				return 30;
			}
		}

		public override bool DefaultOpen
		{
			get
			{
				// Rebuilt from native code (token 0x0600117F, RVA 0x3076324)
				return false;
			}
		}

		public override void OnGUI(GrahamVRAdminGui gui)
		{
			// Rebuilt from native code (token 0x06001180, RVA 0x307632C)
			if (!this.Rig.Refresh()) {
				gui.TextDim("No Tubby rig in the scene.");
				return;
			}
			var velocity = this.Rig.Velocity;
			gui.Value("Root", this.Rig.Root.position, 2);
			gui.Value("Head", this.Rig.Head.position, 2);
			gui.Value("Velocity", velocity, 2);
			gui.Value("Speed", UnityEngine.Mathf.Sqrt(velocity.z * velocity.z + (velocity.x * velocity.x + velocity.y * velocity.y)), 2, " m/s");
			gui.Value("Joystick walking off", this.Rig.MovementDisabled);
			gui.Value("Noclip", this.Rig.Noclip);
			bool useGravity;
			if (this.Rig.Body == null) {
				useGravity = false;
			} else {
				useGravity = this.Rig.Body.useGravity;
			}
			gui.Value("Uses gravity", useGravity);
			gui.Value("Gravity scale", this.Rig.GravityScale * this.Rig.LowGravityFactor, 2, "x");
			gui.Value("Frozen by moderator", Panel.Net.Frozen);
		}
	}
}
