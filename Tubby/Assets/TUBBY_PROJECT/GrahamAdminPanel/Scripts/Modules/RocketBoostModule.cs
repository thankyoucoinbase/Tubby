using UnityEngine;

namespace GrahamVR.Admin.Modules
{
	public sealed class RocketBoostModule : GrahamVRAdminModule
	{
		private int buttonIndex;

		private float strength;

		private float lift;

		private bool wasDown;

		private float last;

		public override string Tab
		{
			get
			{
				// Rebuilt from native code (token 0x060011D8, RVA 0x307D1A0)
				return "Fun";
			}
		}

		public override string Name
		{
			get
			{
				// Rebuilt from native code (token 0x060011D9, RVA 0x307D1E0)
				return "Rocket Boost";
			}
		}

		public override int Order
		{
			get
			{
				// Rebuilt from native code (token 0x060011DA, RVA 0x307D220)
				return 20;
			}
		}

		public override void OnGUI(GrahamVRAdminGui gui)
		{
			// Rebuilt from native code (token 0x060011DB, RVA 0x307D228)
			if (gui.Dropdown("Boost button##boost", ref buttonIndex, GrahamVRAdminInput.ButtonNames))
			{
				Ticking = buttonIndex != 0;
			}
			if (buttonIndex != 0 && (GrahamAdminButton)buttonIndex == Panel.toggleButton)
			{
				gui.Text("That's also the panel button.", gui.Style.warning);
			}
			gui.Slider("Strength##boost", ref strength, 2f, 30f, 1, " m/s");
			gui.Slider("Upward kick##boost", ref lift, 0f, 1f, 2);
			if (gui.Button("Boost now"))
			{
				Boost();
			}
			gui.TextDim("The Mod Menu uses Left Y and Right A; pick something else if it's in the scene.");
		}

		public override void OnUpdate()
		{
			// Rebuilt from native code (token 0x060011DC, RVA 0x307D6E0)
			bool num;
			if (buttonIndex != 0) {
				if (GrahamVRAdminInput.Get((GrahamAdminButton)buttonIndex)) {
					if (!(wasDown || !(!Panel.IsOpen || !Panel.PointerOverPanel))) {
						Boost();
					}
					num = true;
					wasDown = num;
					return;
				}
			}
			num = false;
			wasDown = num;
		}

		public override void OnShutdown()
		{
			// Rebuilt from native code (token 0x060011DD, RVA 0x307D784)
			buttonIndex = 0;
			this.Ticking = false;
		}

		private void Boost()
		{
			// Rebuilt from native code (token 0x060011DE, RVA 0x307D408)
			if (Time.unscaledTime - last < 0.3f || !Rig.Refresh() || Rig.Body == null || Rig.Body.isKinematic)
			{
				return;
			}
			last = Time.unscaledTime;
			Vector3 direction = (Rig.Head.forward + Vector3.up * lift).normalized;
			Rig.Body.linearVelocity += direction * strength;
			GrahamVRAdminInput.Haptic(GrahamAdminHand.Left, 0.5f, 0.08f);
			GrahamVRAdminInput.Haptic(GrahamAdminHand.Right, 0.5f, 0.08f);
		}

		public RocketBoostModule()
		{
			// Rebuilt from native code (token 0x060011DF, RVA 0x307D794)
			strength = 9f; lift = 0.35f;
		}
	}
}
