using UnityEngine;

namespace GrahamVR.Admin.Modules
{
	public sealed class MeasureModule : GrahamVRAdminModule
	{
		private static readonly Color32 PointColor;

		private static readonly Color32 LineColor;

		private static readonly Color32 PreviewColor;

		internal bool measuring;

		private int points;

		private Vector3 a;

		private Vector3 b;

		public override string Tab
		{
			get
			{
				// Rebuilt from native code (token 0x060012D4, RVA 0x308F268)
				return "World";
			}
		}

		public override string Name
		{
			get
			{
				// Rebuilt from native code (token 0x060012D5, RVA 0x308F2A8)
				return "Measure";
			}
		}

		public override int Order
		{
			get
			{
				// Rebuilt from native code (token 0x060012D6, RVA 0x308F2E8)
				return 25;
			}
		}

		public override bool DefaultOpen
		{
			get
			{
				// Rebuilt from native code (token 0x060012D7, RVA 0x308F2F0)
				return false;
			}
		}

		public void SetMeasuring(bool on)
		{
			// Rebuilt from native code (token 0x060012D8, RVA 0x308D810)
			measuring = on;
			if (!on) return;
			var module = Panel.GetModule<InspectorModule>();
			if (module == null) return;
			module.picking = false;
		}

		public override void OnGUI(GrahamVRAdminGui gui)
		{
			// Rebuilt from native code (token 0x060012D9, RVA 0x308F2F8)
			var flag = measuring;
			if (gui.Toggle("Measure with the pointer", ref flag)) {
				SetMeasuring(flag);
			}
			var debugDraw = Panel.DebugDraw;
			int num;
			if (measuring) {
				var flag2 = WorldPointer.Raycast(Panel, 200f, false, out var slot_20);
				if (measuring) {
					gui.TextDim("Aim off the panel and pull the trigger on two points.");
					if (flag2) {
						if (debugDraw != null) {
							WorldPointer.Cross(debugDraw, slot_20.point, 0.05f, MeasureModule.PointColor);
							if (!(points != 1)) {
								debugDraw.Line(a, slot_20.point, MeasureModule.PreviewColor);
							}
						}
						gui.Value("Aim distance", slot_20.distance, 2, " m");
						if (!(points != 1)) {
							var point = slot_20.point;
							gui.Value("Live length", Mathf.Sqrt((a.z - point.z) * (a.z - point.z) + ((a.x - point.x) * (a.x - point.x) + (a.y - point.y) * (a.y - point.y))), 3, " m");
						}
						if (Panel.PointerClickedOffPanel) {
							var point2 = slot_20.point;
							if (points != 1) {
								a = point2;
								num = 1;
							} else {
								b = point2;
								num = 2;
							}
							points = num;
						}
					}
				}
			}
			if (!(points < 1 || debugDraw == null)) {
				WorldPointer.Cross(debugDraw, a, 0.06f, MeasureModule.PointColor);
			}
			if (!(points != 2)) {
				if (debugDraw != null) {
					WorldPointer.Cross(debugDraw, b, 0.06f, MeasureModule.PointColor);
					debugDraw.Line(a, b, MeasureModule.LineColor);
				}
				var local = b.x - a.x;
				var local2 = b.y - a.y;
				var num2 = b.x - a.x;
				var num3 = b.y - a.y;
				var local3 = (b.z - a.z) * (b.z - a.z);
				gui.Value("Distance", Mathf.Sqrt(num2 * num2 + num3 * num3 + local3), 3, " m");
				gui.Value("Horizontal", Mathf.Sqrt(num2 * num2 + local3), 3, " m");
				gui.Value("Height", local2, 3, " m");
			}
			if (points < 1) return;
			if (!gui.Button("Clear##measure", 0)) return;
			points = 0;
		}

		public override void OnShutdown()
		{
			// Rebuilt from native code (token 0x060012DA, RVA 0x308F898)
			measuring = false;
			points = 0;
		}

		static MeasureModule()
		{
			// Rebuilt from native code (token 0x060012DC, RVA 0x308F8AC)
			MeasureModule.PointColor = new Color32(90, 220, 0xFF, 0xFF);
			MeasureModule.LineColor = new Color32(0xFF, 0xFF, 0xFF, 230);
			MeasureModule.PreviewColor = new Color32(0xFF, 0xFF, 0xFF, 110);
		}
	}
}
