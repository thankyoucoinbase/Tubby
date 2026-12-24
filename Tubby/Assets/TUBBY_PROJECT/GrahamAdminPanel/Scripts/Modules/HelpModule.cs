namespace GrahamVR.Admin.Modules
{
	public sealed class HelpModule : GrahamVRAdminModule
	{
		public override string Tab
		{
			get
			{
				// Rebuilt from native code (token 0x0600126A, RVA 0x3084F68)
				return "Settings";
			}
		}

		public override string Name
		{
			get
			{
				// Rebuilt from native code (token 0x0600126B, RVA 0x3084FA8)
				return "Help";
			}
		}

		public override int Order
		{
			get
			{
				// Rebuilt from native code (token 0x0600126C, RVA 0x3084FE8)
				return 10;
			}
		}

		public override bool Wide
		{
			get
			{
				// Rebuilt from native code (token 0x0600126D, RVA 0x3084FF0)
				return true;
			}
		}

		public override string Keywords
		{
			get
			{
				// Rebuilt from native code (token 0x0600126E, RVA 0x3084FF8)
				return "controls how to";
			}
		}

		public override void OnGUI(GrahamVRAdminGui gui)
		{
			// Rebuilt from native code (token 0x0600126F, RVA 0x3085038)
			gui.BulletText("Trigger: click, hold to drag sliders.");
			gui.BulletText("Move the panel: hold grip while pointing at it, or pull the trigger on the bar under it or the empty top bar. While moving, thumbstick up/down pushes it away / pulls it closer.");
			gui.BulletText("Pointer thumbstick up/down: scroll. Left/right: nudge a slider or dropdown.");
			gui.BulletText("Search: point at the search box and type on the keyboard that pops up.");
			gui.BulletText("Star a card (or use its ... menu) to put it in Favorites.");
			gui.BulletText("Editor: F1 toggles, mouse points and clicks, right mouse drags, wheel scrolls, type to search, WASD/QE flies.");
			gui.Spacing();
			gui.TextWrapped("New tools: copy Scripts/Modules/ExampleTool.cs, rename the class, set Tab and Name. The panel finds every GrahamAdminModule subclass by itself.");
			gui.Value("Version", "2.0");
		}
	}
}
