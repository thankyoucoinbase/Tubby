namespace GrahamVR.Admin.Modules
{
	public sealed class TimeModule : GrahamVRAdminModule
	{
		private float timeScale;

		private bool scalePhysicsStep;

		private float baseFixedDelta;

		private bool changed;

		public override string Tab
		{
			get
			{
				// Rebuilt from native code (token 0x0600130E, RVA 0x3092E28)
				return "World";
			}
		}

		public override string Name
		{
			get
			{
				// Rebuilt from native code (token 0x0600130F, RVA 0x3092E68)
				return "Time";
			}
		}

		public override int Order
		{
			get
			{
				// Rebuilt from native code (token 0x06001310, RVA 0x3092EA8)
				return 0;
			}
		}

		protected override void OnInit()
		{
			// Rebuilt from native code (token 0x06001311, RVA 0x3092EB0)
			baseFixedDelta = UnityEngine.Time.fixedDeltaTime;
		}

		public override void OnPanelOpened()
		{
			// Rebuilt from native code (token 0x06001312, RVA 0x3092ECC)
			timeScale = UnityEngine.Time.timeScale;
		}

		public override void OnGUI(GrahamVRAdminGui gui)
		{
			// Rebuilt from native code (token 0x06001313, RVA 0x3092EE8)
			if (gui.Slider("Time scale", ref timeScale, 0.05f, 3f, 2, "x")) {
				Apply();
			}
			var num = gui.SplitWidth(5);
			Preset(gui, "0.1x", 0.1f, num);
			gui.SameLine(-1f);
			Preset(gui, "0.25x", 0.25f, num);
			gui.SameLine(-1f);
			Preset(gui, "0.5x", 0.5f, num);
			gui.SameLine(-1f);
			Preset(gui, "1x", 1f, num);
			gui.SameLine(-1f);
			Preset(gui, "2x", 2f, num);
			if (gui.Toggle("Scale physics step with time", ref scalePhysicsStep)) {
				Apply();
			}
			gui.Value("Fixed step", UnityEngine.Time.fixedDeltaTime * 1000f, 1, " ms");
			gui.TextDim("Local only. Arm locomotion launches harder in slow motion.");
		}

		public override void OnShutdown()
		{
			// Rebuilt from native code (token 0x06001314, RVA 0x30932C0)
			if (!changed) return;
			UnityEngine.Time.timeScale = 1f;
			UnityEngine.Time.fixedDeltaTime = baseFixedDelta;
			changed = false;
			timeScale = 1f;
		}

		private void Preset(GrahamVRAdminGui gui, string label, float value, float width)
		{
			// Rebuilt from native code (token 0x06001315, RVA 0x30931D0)
			if (!gui.ToggleButton(label, (UnityEngine.Mathf.Abs(value - timeScale) < ((UnityEngine.Mathf.Abs(timeScale) > UnityEngine.Mathf.Abs(value) ? UnityEngine.Mathf.Abs(timeScale) : UnityEngine.Mathf.Abs(value)) * 1e-06f > (UnityEngine.Mathf.Epsilon * 8f) ? (UnityEngine.Mathf.Abs(timeScale) > UnityEngine.Mathf.Abs(value) ? UnityEngine.Mathf.Abs(timeScale) : UnityEngine.Mathf.Abs(value)) * 1e-06f : UnityEngine.Mathf.Epsilon * 8f)), width)) return;
			timeScale = value;
			Apply();
		}

		private void Apply()
		{
			// Rebuilt from native code (token 0x06001316, RVA 0x3093180)
			UnityEngine.Time.timeScale = timeScale;
			float num;
			if (!scalePhysicsStep) {
				num = baseFixedDelta;
			} else {
				num = (baseFixedDelta * timeScale < 5e-04f ? 5e-04f : baseFixedDelta * timeScale);
			}
			UnityEngine.Time.fixedDeltaTime = num;
			changed = true;
		}

		public TimeModule()
		{
			// Rebuilt from native code (token 0x06001317, RVA 0x30932FC)
			timeScale = 1f;
			scalePhysicsStep = true;
			baseFixedDelta = 0.02f;
		}
	}
}
