using UnityEngine;

namespace GrahamVR.Admin.Modules
{
	public sealed class HandThrustersModule : GrahamVRAdminModule
	{
		private bool on;

		private float strength;

		public override string Tab
		{
			get
			{
				// Rebuilt from native code (token 0x060011AD, RVA 0x3079528)
				return "Experimental";
			}
		}

		public override string Name
		{
			get
			{
				// Rebuilt from native code (token 0x060011AE, RVA 0x3079568)
				return "Hand Thrusters";
			}
		}

		public override int Order
		{
			get
			{
				// Rebuilt from native code (token 0x060011AF, RVA 0x30795A8)
				return 10;
			}
		}

		public override void OnGUI(GrahamVRAdminGui gui)
		{
			// Rebuilt from native code (token 0x060011B0, RVA 0x30795B0)
			if (gui.Toggle("Grip pushes you where the controller points", ref on)) {
				this.Ticking = on;
			}
			var flag = gui.Slider("Thrust", ref strength, 2f, 60f, 0, " m/s2");
			gui.TextDim("Shares the grip with Air Platforms and grabbing.");
		}

		public override void OnFixedUpdate()
		{
			// Rebuilt from native code (token 0x060011B1, RVA 0x307969C)
			if (!this.Rig.Refresh()) return;
			if (this.Rig.Body == null) return;
			if (!this.Rig.Body.isKinematic) {
				Thrust(GrahamAdminHand.Left);
				Thrust(GrahamAdminHand.Right);
			}
		}

		public override void OnShutdown()
		{
			// Rebuilt from native code (token 0x060011B2, RVA 0x30798B8)
			on = false;
			this.Ticking = false;
		}

		private void Thrust(GrahamAdminHand hand)
		{
			// Rebuilt from native code (token 0x060011B3, RVA 0x307977C)
			float grip = GrahamVRAdminInput.Grip(hand);
			var transform = Rig.Hand(hand);
			if (grip > 0.3f && transform != null)
			{
				Rig.Body.AddForce(transform.forward * (grip * strength), ForceMode.Acceleration);
			}
		}

		public HandThrustersModule()
		{
			// Rebuilt from native code (token 0x060011B4, RVA 0x30798C8)
			strength = 18f;
		}
	}
}
