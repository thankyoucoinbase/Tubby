using UnityEngine;

namespace GrahamVR.Admin.Modules
{
	public sealed class GrahamVRExampleTool : GrahamVRAdminModule
	{
		private static readonly string[] Axes;

		private static readonly Vector3[] AxisVectors;

		private static readonly Color32 CubeColor;

		private GameObject cube;

		private bool spin;

		private float speed;

		private int axis;

		public override string Tab
		{
			get
			{
				// Rebuilt from native code (token 0x06001192, RVA 0x307736C)
				return "Experimental";
			}
		}

		public override string Name
		{
			get
			{
				// Rebuilt from native code (token 0x06001193, RVA 0x30773AC)
				return "Example Tool";
			}
		}

		public override int Order
		{
			get
			{
				// Rebuilt from native code (token 0x06001194, RVA 0x30773EC)
				return 100;
			}
		}

		public override bool DefaultOpen
		{
			get
			{
				// Rebuilt from native code (token 0x06001195, RVA 0x30773F4)
				return false;
			}
		}

		public override void OnGUI(GrahamVRAdminGui gui)
		{
			// Rebuilt from native code (token 0x06001196, RVA 0x30773FC)
			gui.TextDim("Template: see Scripts/Modules/ExampleTool.cs.");
			var flag = cube == null;
			if (gui.Button((flag ? "Spawn cube" : "Move cube here"), 0)) {
				PlaceCube();
			}
			if (gui.Toggle("Spin", ref spin)) {
				this.Ticking = spin;
			}
			var flag2 = gui.Slider("Speed##example", ref speed, 0, 720f, 0, " deg/s");
			var flag3 = gui.Dropdown("Axis", ref axis, GrahamVRExampleTool.Axes, -1);
			if (cube == null) return;
			gui.Value("Rotation", cube.transform.eulerAngles, 0);
		}

		public override void OnUpdate()
		{
			// Rebuilt from native code (token 0x06001197, RVA 0x30778DC)
			if (cube == null) return;
			cube.transform.Rotate(GrahamVRExampleTool.AxisVectors[axis], speed * Time.deltaTime, UnityEngine.Space.World);
		}

		public override void OnShutdown()
		{
			// Rebuilt from native code (token 0x06001198, RVA 0x3077A08)
			spin = false;
			this.Ticking = false;
			GrahamAdminShapes.Destroy(cube);
			cube = null;
		}

		private void PlaceCube()
		{
			// Rebuilt from native code (token 0x06001199, RVA 0x3077660)
			var headTransform = Panel.HeadTransform;
			if (headTransform != null) {
				if (cube == null) {
					cube = GrahamAdminShapes.Create(Panel, PrimitiveType.Cube, GrahamVRExampleTool.CubeColor, "GrahamAdminPanel Example Cube", false);
					cube.transform.localScale = new Vector3(Vector3.one.x * 0.2f, Vector3.one.y * 0.2f, Vector3.one.z * 0.2f);
				}
				var position = headTransform.position;
				var forward = headTransform.forward;
				cube.transform.position = new Vector3(position.x + forward.x * 0.8f, position.y + forward.y * 0.8f, position.z + forward.z * 0.8f);
				Notify("Example cube placed");
			}
		}

		public GrahamVRExampleTool()
		{
			// Rebuilt from native code (token 0x0600119A, RVA 0x3077DC8)
			speed = 90f;
		}

		static GrahamVRExampleTool()
		{
			// Rebuilt from native code (token 0x0600119B, RVA 0x3077DD8)
			GrahamVRExampleTool.Axes = new string[] { "Y (yaw)", "X (pitch)", "Z (roll)" };
			var vector3Array = new Vector3[3];
			var z = Vector3.up.z;
			var length = vector3Array.Length;
			vector3Array[0].x = Vector3.up.x;
			vector3Array[0].y = Vector3.up.y;
			vector3Array[0].z = z;
			var z_2 = Vector3.right.z;
			vector3Array[1].x = Vector3.right.x;
			vector3Array[1].y = Vector3.right.y;
			vector3Array[1].z = z_2;
			var z_3 = Vector3.forward.z;
			vector3Array[2].x = Vector3.forward.x;
			vector3Array[2].y = Vector3.forward.y;
			vector3Array[2].z = z_3;
			GrahamVRExampleTool.AxisVectors = vector3Array;
			GrahamVRExampleTool.CubeColor = new Color32(120, 220, 0xFF, 230);
		}
	}
}
