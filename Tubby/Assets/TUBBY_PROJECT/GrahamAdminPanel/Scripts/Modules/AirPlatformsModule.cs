using UnityEngine;

namespace GrahamVR.Admin.Modules
{
	public sealed class AirPlatformsModule : GrahamVRAdminModule
	{
		private static readonly Color32 PlatformColor;

		private readonly GameObject[] platforms;

		private bool on;

		private bool visible;

		private Vector3 size;

		private float width;

		public override string Tab
		{
			get
			{
				// Rebuilt from native code (token 0x060011A3, RVA 0x3078B64)
				return "Experimental";
			}
		}

		public override string Name
		{
			get
			{
				// Rebuilt from native code (token 0x060011A4, RVA 0x3078BA4)
				return "Air Platforms";
			}
		}

		public override int Order
		{
			get
			{
				// Rebuilt from native code (token 0x060011A5, RVA 0x3078BE4)
				return 0;
			}
		}

		public override void OnGUI(GrahamVRAdminGui gui)
		{
			// Rebuilt from native code (token 0x060011A6, RVA 0x3078BEC)
			if (gui.Toggle("Platform under the hand while grip is held", ref on)) {
				this.Ticking = on;
				if (!on) {
					Hide();
				}
			}
			if (gui.Slider("Size", ref width, 0.15f, 1f, 2, " m")) {
				size = new Vector3(width, 0.025f, width);
				for (int local = 4; (local - 4) < (int)platforms.Length; local++) {
					if (platforms[local - 4] != null) {
						platforms[local - 4].transform.localScale = size;
					}
				}
			}
			if (!gui.Toggle("Visible", ref visible)) return;
			for (int local2 = 4; (local2 - 4) < (int)platforms.Length; local2++) {
				if (platforms[local2 - 4] != null) {
					platforms[local2 - 4].GetComponent<MeshRenderer>().enabled = visible;
				}
			}
		}

		public override void OnUpdate()
		{
			// Rebuilt from native code (token 0x060011A7, RVA 0x3078F3C)
			if (!this.Rig.Refresh()) return;
			UpdateHand(GrahamAdminHand.Left, 0);
			UpdateHand(GrahamAdminHand.Right, 1);
		}

		public override void OnShutdown()
		{
			// Rebuilt from native code (token 0x060011A8, RVA 0x307937C)
			on = false;
			this.Ticking = false;
			var local = 4;
			var local2 = 32;
			while (local - 4 < (int)platforms.Length) {
				GrahamAdminShapes.Destroy(platforms[local - 4]);
				platforms[local - 4] = null;
				local++;
				local2 += 8;
			}
		}

		private void UpdateHand(GrahamAdminHand hand, int index)
		{
			// Rebuilt from native code (token 0x060011A9, RVA 0x3078F8C)
			GameObject gameObject;
			GameObject gameObject2;
			bool num;
			var num2 = GrahamVRAdminInput.Grip(hand);
			var gameObject3 = platforms[(int)index];
			if (!(num2 > 0.6f)) {
				if (gameObject3 == null) return;
				if (!gameObject3.activeSelf) return;
				gameObject2 = gameObject3;
				num = false;
			} else {
				if (gameObject3 != null) {
					if (gameObject3.activeSelf) return;
				}
				var transform = this.Rig.HandFollower(hand);
				if (transform == null) return;
				if (gameObject3 != null) {
					gameObject = gameObject3;
				} else {
					var gameObject4 = GrahamAdminShapes.Create(Panel, PrimitiveType.Cube, AirPlatformsModule.PlatformColor, "GrahamAdminPanel Platform", true);
					gameObject4.transform.localScale = size;
					gameObject4.GetComponent<MeshRenderer>().enabled = visible;
					platforms[(int)index] = gameObject4;
					gameObject = gameObject4;
				}
				var y = size.y;
				var transform2 = gameObject.transform;
				var position = transform.position;
				var x = Vector3.down.x;
				var y_2 = Vector3.down.y;
				var z = Vector3.down.z;
				var quaternion = Quaternion.Euler(0f, transform.eulerAngles.y, 0f);
				transform2.SetPositionAndRotation(new Vector3(position.x + (y * 0.5f + 0.06f + 0.01f) * x, position.y + (y * 0.5f + 0.06f + 0.01f) * y_2, position.z + (y * 0.5f + 0.06f + 0.01f) * z), quaternion);
				gameObject2 = gameObject;
				num = true;
			}
			gameObject2.SetActive(num);
		}

		private void Hide()
		{
			// Rebuilt from native code (token 0x060011AA, RVA 0x3078E6C)
			for (int local = 4; local - 4 < (int)platforms.Length; local++) {
				if (platforms[local - 4] != null) {
					platforms[local - 4].SetActive(false);
				}
			}
		}

		public AirPlatformsModule()
		{
			// Rebuilt from native code (token 0x060011AB, RVA 0x3079460)
			platforms = new GameObject[2];
			visible = true;
			size = new Vector3(0.3f, 0.025f, 0.3f); width = 0.3f;
		}

		static AirPlatformsModule()
		{
			// Rebuilt from native code (token 0x060011AC, RVA 0x30794D8)
			AirPlatformsModule.PlatformColor = new Color32(150, 110, 240, 200);
		}
	}
}
