using UnityEngine;

namespace GrahamVR.Admin.Modules
{
	public sealed class JoystickFlyModule : GrahamVRAdminModule
	{
		private static readonly string[] StickNames;

		private static readonly string[] DirectionNames;

		private static readonly string[] VerticalNames;

		private bool enabledByUser;

		internal bool forced;

		private int stick;

		private int direction;

		private int vertical;

		private float speed;

		private float acceleration;

		private float boost;

		private float deadzone;

		private bool hover;

		public override string Tab
		{
			get
			{
				// Rebuilt from native code (token 0x060011E0, RVA 0x307D7A8)
				return "Movement";
			}
		}

		public override string Name
		{
			get
			{
				// Rebuilt from native code (token 0x060011E1, RVA 0x307D7E8)
				return "Joystick Fly";
			}
		}

		public override int Order
		{
			get
			{
				// Rebuilt from native code (token 0x060011E2, RVA 0x307D828)
				return 0;
			}
		}

		public override string Description
		{
			get
			{
				// Rebuilt from native code (token 0x060011E3, RVA 0x307D830)
				return "Fly with a thumbstick. Pick which stick in the dropdown.";
			}
		}

		public bool Flying
		{
			get
			{
				// Rebuilt from native code (token 0x060011E4, RVA 0x307D870)
				if (!enabledByUser) {
					return forced;
				}
				return true;
			}
		}

		public override void OnGUI(GrahamVRAdminGui gui)
		{
			// Rebuilt from native code (token 0x060011E5, RVA 0x307D890)
			var flag = enabledByUser;
			if (gui.Toggle("Enabled##fly", ref flag)) {
				enabledByUser = flag;
				Refresh();
			}
			if (forced) {
				gui.SameLine(14f);
				gui.Text("(on for noclip)", gui.Style.warning);
			}
			var flag2 = gui.Dropdown("Stick", ref stick, JoystickFlyModule.StickNames, -1);
			var flag3 = gui.Dropdown("Direction", ref direction, JoystickFlyModule.DirectionNames, -1);
			var flag4 = gui.Dropdown("Vertical", ref vertical, JoystickFlyModule.VerticalNames, -1);
			var flag5 = gui.Slider("Fly speed", ref speed, 1f, 40f, 1, " m/s");
			var flag6 = gui.Slider("Acceleration", ref acceleration, 2f, 150f, 0, " m/s2");
			var flag7 = gui.Slider("Boost (stick click)", ref boost, 1f, 5f, 1, "x");
			var flag8 = gui.Slider("Deadzone", ref deadzone, 0, 0.6f, 2, null);
			if (gui.Toggle("Hover when idle (no gravity)", ref hover)) {
				Refresh();
			}
			if ((int)Panel.pointerHand != (stick != 0 ? 1 : 0)) return;
			gui.TextDim("Same stick as the pointer: it's ignored while you point at the panel.");
		}

		public override void OnUpdate()
		{
			// Rebuilt from native code (token 0x060011E6, RVA 0x307DCEC)
			if (!Rig.Refresh() || Rig.Body == null || Rig.Body.isKinematic)
			{
				return;
			}
			var hand = stick != 0 ? GrahamAdminHand.Right : GrahamAdminHand.Left;
			Vector2 move = GrahamVRAdminInput.Stick(hand);
			float up = vertical == 1 ? GrahamVRAdminInput.Stick(GrahamVRAdminInput.Other(hand)).y : 0f;
			bool boosting = GrahamVRAdminInput.StickClick(hand);
			if (Panel.IsOpen && Panel.PointerOverPanel)
			{
				// The pointer hand's stick scrolls the panel while it is aimed at it.
				if (Panel.pointerHand == hand)
				{
					move = Vector2.zero;
					boosting = false;
				}
				else if (GrahamVRAdminInput.Other(hand) == Panel.pointerHand)
				{
					up = 0f;
				}
			}
			if (move.magnitude < deadzone)
			{
				move = Vector2.zero;
			}
			if (Mathf.Abs(up) < deadzone)
			{
				up = 0f;
			}
			var head = Rig.Head;
			var basis = head;
			if (direction == 1)
			{
				var handTransform = Rig.Hand(hand);
				basis = handTransform != null ? handTransform : head;
			}
			Vector3 forward = basis.forward;
			Vector3 right = basis.right;
			if (vertical != 0)
			{
				forward = new Vector3(forward.x, 0f, forward.z).normalized;
				right = new Vector3(right.x, 0f, right.z).normalized;
			}
			Vector3 target = (forward * move.y + right * move.x) * speed + Vector3.up * (up * speed);
			if (boosting)
			{
				target *= boost;
			}
			if (target.sqrMagnitude > 0.0001f || hover || forced)
			{
				Rig.SetVelocity(Vector3.MoveTowards(Rig.Velocity, target, acceleration * Time.deltaTime));
			}
		}

		public override void OnShutdown()
		{
			// Rebuilt from native code (token 0x060011E7, RVA 0x307E368)
			enabledByUser = false; forced = false;
			Refresh();
		}

		public void SetForced(bool on)
		{
			// Rebuilt from native code (token 0x060011E8, RVA 0x307E370)
			forced = on;
			Refresh();
		}

		internal void Refresh()
		{
			// Rebuilt from native code (token 0x060011E9, RVA 0x307DBEC)
			bool num;
			if (!enabledByUser) {
				num = forced;
			} else {
				num = true;
			}
			this.Ticking = num;
			if (Panel == null) return;
			if (Panel.Rig == null) return;
			var rig = this.Rig;
			bool num2;
			if (enabledByUser || forced) {
				if (!hover) {
					num2 = forced;
				} else {
					num2 = true;
				}
			} else {
				num2 = false;
			}
			rig.HoldGravity(1, num2);
		}

		public JoystickFlyModule()
		{
			// Rebuilt from native code (token 0x060011EA, RVA 0x307E378)
			hover = true;
			speed = 8f; acceleration = 40f; boost = 2.5f; deadzone = 0.15f;
		}

		static JoystickFlyModule()
		{
			// Rebuilt from native code (token 0x060011EB, RVA 0x307E394)
			JoystickFlyModule.StickNames = new string[] { "Left stick", "Right stick" };
			JoystickFlyModule.DirectionNames = new string[] { "Where I look", "Where the controller points" };
			JoystickFlyModule.VerticalNames = new string[] { "Follow direction", "Other stick up/down", "Level only" };
		}
	}
}
