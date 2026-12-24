using System.Collections.Generic;
using UnityEngine;

namespace GrahamVR.Admin.Modules
{
	public sealed class TestObjectsModule : GrahamVRAdminModule
	{
		private const int MaxObjects = 40;

		private static readonly string[] ShapeNames;

		private static readonly Color32 ObjectColor;

		private readonly List<GameObject> spawned;

		private int shape;

		private float size;

		private float mass;

		public override string Tab
		{
			get
			{
				// Rebuilt from native code (token 0x060011B5, RVA 0x30798D8)
				return "Experimental";
			}
		}

		public override string Name
		{
			get
			{
				// Rebuilt from native code (token 0x060011B6, RVA 0x3079918)
				return "Test Objects";
			}
		}

		public override int Order
		{
			get
			{
				// Rebuilt from native code (token 0x060011B7, RVA 0x3079958)
				return 30;
			}
		}

		public override void OnGUI(GrahamVRAdminGui gui)
		{
			// Rebuilt from native code (token 0x060011B8, RVA 0x3079960)
			var flag = gui.Dropdown("Shape", ref shape, TestObjectsModule.ShapeNames, -1);
			var flag2 = gui.Slider("Size##objects", ref size, 0.05f, 2f, 2, " m");
			var flag3 = gui.Slider("Mass", ref mass, 0.1f, 50f, 1, " kg");
			var num = gui.SplitWidth(2);
			gui.BeginDisabled(spawned.Count > 39);
			if (gui.Button("Spawn in front", num)) {
				Spawn();
			}
			gui.EndDisabled();
			gui.SameLine(-1f);
			if (gui.Button("Clear all", num)) {
				Clear();
			}
			gui.Value("Spawned", gui.Fmt.Clear().Append(spawned.Count).Append(" / ").Append(40));
			gui.TextDim("Local only, on the Default layer (you can climb them).");
		}

		public override void OnShutdown()
		{
			// Rebuilt from native code (token 0x060011B9, RVA 0x307A1A0)
			Clear();
		}

		private void Spawn()
		{
			// Rebuilt from native code (token 0x060011BA, RVA 0x3079C18)
			float x;
			float y;
			float z;
			var headTransform = Panel.HeadTransform;
			if (headTransform != null) {
				var forward = headTransform.forward;
				if (!(forward.x * forward.x + forward.z * forward.z > 1e-04f)) {
					x = Vector3.forward.x;
					y = Vector3.forward.y;
					z = Vector3.forward.z;
				} else if (!(Mathf.Sqrt(forward.x * forward.x + forward.z * forward.z) > 1e-05f)) {
					x = Vector3.zero.x;
					y = Vector3.zero.y;
					z = Vector3.zero.z;
				} else {
					x = forward.x / Mathf.Sqrt(forward.x * forward.x + forward.z * forward.z);
					y = 0f / Mathf.Sqrt(forward.x * forward.x + forward.z * forward.z);
					z = forward.z / Mathf.Sqrt(forward.x * forward.x + forward.z * forward.z);
				}
				var gameObject = GrahamAdminShapes.Create(Panel, ((PrimitiveType)(shape == 1 ? 0 : 3)), TestObjectsModule.ObjectColor, "GrahamAdminPanel Test " + TestObjectsModule.ShapeNames[shape], true);
				var transform = gameObject.transform;
				var position = headTransform.position;
				var num = size;
				var quaternion = Quaternion.LookRotation(new Vector3(x, y, z));
				transform.SetPositionAndRotation(new Vector3(position.x + x * (num + 0.6f), position.y + y * (num + 0.6f), position.z + z * (num + 0.6f)), quaternion);
				gameObject.transform.localScale = new Vector3(size * Vector3.one.x, size * Vector3.one.y, Vector3.one.z * size);
				var rigidbody = gameObject.AddComponent<Rigidbody>();
				rigidbody.mass = mass;
				rigidbody.interpolation = RigidbodyInterpolation.Interpolate;
				spawned.Add(gameObject);
			}
		}

		private void Clear()
		{
			// Rebuilt from native code (token 0x060011BB, RVA 0x307A0A4)
			for (int local = 0; local < spawned.Count; local++) {
				GrahamAdminShapes.Destroy(spawned[local]);
			}
			var count = spawned.Count;
			spawned.Clear();
			if (count < 1) return;
		}

		public TestObjectsModule()
		{
			// Rebuilt from native code (token 0x060011BC, RVA 0x307A1A4)
			spawned = new List<GameObject>();
			size = 0.3f; mass = 1f;
		}

		static TestObjectsModule()
		{
			// Rebuilt from native code (token 0x060011BD, RVA 0x307A238)
			TestObjectsModule.ShapeNames = new string[] { "Cube", "Sphere" };
			TestObjectsModule.ObjectColor = new Color32(200, 170, 0xFF, 0xEB);
		}
	}
}
