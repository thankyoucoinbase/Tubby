namespace GrahamVR.Admin.Modules
{
	public sealed class PointerSettingsModule : GrahamVRAdminModule
	{
		public override string Tab
		{
			get
			{
				// Rebuilt from native code (token 0x0600124F, RVA 0x3084398)
				return "Settings";
			}
		}

		public override string Name
		{
			get
			{
				// Rebuilt from native code (token 0x06001250, RVA 0x30843D8)
				return "Pointer";
			}
		}

		public override int Order
		{
			get
			{
				// Rebuilt from native code (token 0x06001251, RVA 0x3084418)
				return 1;
			}
		}

		public override string Description
		{
			get
			{
				// Rebuilt from native code (token 0x06001252, RVA 0x3084420)
				return "The ray that comes out of your hand.";
			}
		}

		public override string Keywords
		{
			get
			{
				// Rebuilt from native code (token 0x06001253, RVA 0x3084460)
				return "ray laser cursor hand angle down smoothing";
			}
		}

		public override void OnGUI(GrahamVRAdminGui gui)
		{
			// Rebuilt from native code (token 0x06001254, RVA 0x30844A0)
			var grahamVRAdminPanel = Panel;
			int pointerHand = (int)grahamVRAdminPanel.pointerHand;
			var flag2 = gui.Dropdown("Pointer hand", ref pointerHand, GrahamVRAdminInput.HandNames, -1);
			if (flag2) {
				grahamVRAdminPanel.pointerHand = (GrahamAdminHand)pointerHand;
			}
			var flag3 = gui.Slider("Ray angle", ref grahamVRAdminPanel.pointerTilt, 0, 135f, 0, " deg");
			gui.Tooltip("0 = straight out of the front of the hand, 90 = straight down.");
			var flag4 = gui.Toggle("Ray from the tubby hand", ref grahamVRAdminPanel.rayFromVisibleHand);
			gui.Tooltip("Start the ray at the visible tubby hand instead of the tracked controller.");
			var flag5 = gui.Slider("Smoothing", ref grahamVRAdminPanel.pointerSmoothing, 0, 0.9f, 2, null);
			var num = gui.SplitWidth(2);
			bool flag;
			if (!gui.Button("Down", num)) {
				flag = flag2 | ((flag3 | flag4) | flag5);
			} else {
				grahamVRAdminPanel.pointerTilt = 90f;
				flag = true;
			}
			gui.SameLine(-1f);
			if (!gui.Button("Forward", num)) {
				if (!flag) return;
			} else {
				grahamVRAdminPanel.pointerTilt = 0f;
			}
			grahamVRAdminPanel.SaveSettings();
		}
	}
}
