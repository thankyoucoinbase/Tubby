using UnityEngine;

namespace GrahamVR.Admin.Modules
{
	public sealed class PhysicsModule : GrahamVRAdminModule
	{
		private Vector3 defaultGravity;

		private float gravityY;

		private bool changed;

		public override string Tab
		{
			get
			{
				// Rebuilt from native code (token 0x06001318, RVA 0x3093320)
				return "World";
			}
		}

		public override string Name
		{
			get
			{
				// Rebuilt from native code (token 0x06001319, RVA 0x3093360)
				return "Physics";
			}
		}

		public override int Order
		{
			get
			{
				// Rebuilt from native code (token 0x0600131A, RVA 0x30933A0)
				return 10;
			}
		}

		public override bool DefaultOpen
		{
			get
			{
				// Rebuilt from native code (token 0x0600131B, RVA 0x30933A8)
				return false;
			}
		}

		protected override void OnInit()
		{
			// Rebuilt from native code (token 0x0600131C, RVA 0x30933B0)
			defaultGravity = Physics.gravity;
		}

		public override void OnPanelOpened()
		{
			// Rebuilt from native code (token 0x0600131D, RVA 0x3093410)
			gravityY = Physics.gravity.y;
		}

		public override void OnGUI(GrahamVRAdminGui gui)
		{
			// Rebuilt from native code (token 0x0600131E, RVA 0x309346C)
			if (gui.Slider("World gravity", ref gravityY, -30f, 5f, 2, " m/s2")) {
				Physics.gravity = new Vector3(defaultGravity.x, gravityY, defaultGravity.z);
				changed = true;
			}
			gui.TextDim("Affects every rigidbody on this client (props too).");
			if (!gui.Button("Reset##physics", 0)) return;
			Restore();
		}

		public override void OnShutdown()
		{
			// Rebuilt from native code (token 0x0600131F, RVA 0x3093648)
			if (!changed) return;
			Restore();
		}

		private void Restore()
		{
			// Rebuilt from native code (token 0x06001320, RVA 0x30935C0)
			Physics.gravity = defaultGravity;
			changed = false;
			gravityY = defaultGravity.y;
		}
	}
}
