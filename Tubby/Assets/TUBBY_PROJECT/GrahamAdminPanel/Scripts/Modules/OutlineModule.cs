using System.Collections.Generic;
using GrahamVR.Networking;
using UnityEngine;

namespace GrahamVR.Admin.Modules
{
	public sealed class OutlineModule : GrahamVRAdminModule
	{
		private static readonly string[] ColorNames;

		private static readonly Color[] Colors;

		private readonly List<Material> scratch;

		private Material outline;

		private bool on;

		private bool xray;

		private int colorIndex;

		private float width;

		private float nextScan;

		public override string Tab
		{
			get
			{
				// Rebuilt from native code (token 0x060012FB, RVA 0x3091444)
				return "Visuals";
			}
		}

		public override string Name
		{
			get
			{
				// Rebuilt from native code (token 0x060012FC, RVA 0x3091484)
				return "Player Outlines";
			}
		}

		public override int Order
		{
			get
			{
				// Rebuilt from native code (token 0x060012FD, RVA 0x30914C4)
				return 20;
			}
		}

		public override void OnGUI(GrahamVRAdminGui gui)
		{
			// Rebuilt from native code (token 0x060012FE, RVA 0x30914CC)
			if (Panel.outlineMaterial != null) {
				var flag = on;
				if (gui.Toggle("Outline other players", ref flag)) {
					SetOn(flag);
				}
				var flag2 = gui.Dropdown("Color##outline", ref colorIndex, OutlineModule.ColorNames, -1);
				var flag3 = gui.Slider("Width", ref width, 0.002f, 0.04f, 3, " m");
				var flag4 = gui.Toggle("See through walls", ref xray);
				if (flag2 || flag3 || flag4) {
					ApplyLook();
				}
				gui.TextDim("One extra draw call per outlined avatar mesh.");
				return;
			}
			gui.TextDim("Assign an outline material on the GrahamAdminPanel.");
		}

		public override void OnUpdate()
		{
			// Rebuilt from native code (token 0x060012FF, RVA 0x30919C8)
			if (!(Time.unscaledTime < nextScan)) {
				nextScan = Time.unscaledTime + 2f;
				ApplyAll(true);
			}
		}

		public override void OnShutdown()
		{
			// Rebuilt from native code (token 0x06001300, RVA 0x3091C10)
			SetOn(false);
			if (outline == null) return;
			Object.Destroy(outline);
			outline = null;
		}

		private void SetOn(bool value)
		{
			// Rebuilt from native code (token 0x06001301, RVA 0x30916E0)
			if (on != value) {
				on = value;
				if (value) {
					if (outline == null) {
						if (Panel.outlineMaterial != null) {
							outline = new Material(Panel.outlineMaterial);
							outline.name = "GrahamAdminPanel Outline (Instance)";
							ApplyLook();
						}
					}
				}
				ApplyAll(on);
				nextScan = Time.unscaledTime + 2f;
				this.Ticking = on;
			}
		}

		private void ApplyLook()
		{
			// Rebuilt from native code (token 0x06001302, RVA 0x3091858)
			if (outline != null) {
				outline.SetColor("_Color", new Color(OutlineModule.Colors[(int)(colorIndex < 0 ? 0 : (colorIndex < OutlineModule.Colors.Length - 1 ? colorIndex : OutlineModule.Colors.Length - 1))].r, OutlineModule.Colors[(int)(colorIndex < 0 ? 0 : (colorIndex < OutlineModule.Colors.Length - 1 ? colorIndex : OutlineModule.Colors.Length - 1))].g, OutlineModule.Colors[(int)(colorIndex < 0 ? 0 : (colorIndex < OutlineModule.Colors.Length - 1 ? colorIndex : OutlineModule.Colors.Length - 1))].b, OutlineModule.Colors[(int)(colorIndex < 0 ? 0 : (colorIndex < OutlineModule.Colors.Length - 1 ? colorIndex : OutlineModule.Colors.Length - 1))].a));
				outline.SetFloat("_Width", width);
				outline.SetFloat("_ZTest", (!xray ? 4f : 8f));
			}
		}

		private void ApplyAll(bool add)
		{
			// Rebuilt from native code (token 0x06001303, RVA 0x3091A10)
			if (outline == null)
			{
				return;
			}
			var players = Object.FindObjectsByType<GrahamVRNetworkPlayer>(FindObjectsSortMode.None);
			for (int i = 0; i < players.Length; i++)
			{
				var player = players[i];
				if (player == null || (add && player.photonView.IsMine))
				{
					continue;
				}
				var renderers = player.GetComponentsInChildren<SkinnedMeshRenderer>(true);
				for (int j = 0; j < renderers.Length; j++)
				{
					if (renderers[j].gameObject.name != "GrahamAdminPanel FX")
					{
						Patch(renderers[j], add);
					}
				}
			}
		}

		private void Patch(SkinnedMeshRenderer renderer, bool add)
		{
			// Rebuilt from native code (token 0x06001304, RVA 0x3091CBC)
			scratch.Clear();
			renderer.GetSharedMaterials(scratch);
			bool found = false;
			for (int i = scratch.Count - 1; i >= 0; i--)
			{
				if (scratch[i] == null || scratch[i].shader != outline.shader)
				{
					continue;
				}
				found = true;
				if (!add)
				{
					scratch.RemoveAt(i);
				}
			}
			if (add && !found)
			{
				scratch.Add(outline);
				renderer.SetSharedMaterials(scratch);
			}
			else if (!add && found)
			{
				renderer.SetSharedMaterials(scratch);
			}
		}

		public OutlineModule()
		{
			// Rebuilt from native code (token 0x06001305, RVA 0x3091F48)
			scratch = new List<Material>();
			xray = true;
			width = 0.012f;
		}

		static OutlineModule()
		{
			// Rebuilt from native code (token 0x06001306, RVA 0x3091FE4)
			OutlineModule.ColorNames = new string[] { "Purple", "White", "Cyan", "Red", "Yellow" };
			var colorArray = new Color[5];
			colorArray[0].r = 0.7f;
			colorArray[0].g = 0.5f;
			colorArray[0].b = 1f;
			colorArray[0].a = 0.9f;
			colorArray[1].r = 1f;
			colorArray[1].g = 1f;
			colorArray[1].b = 1f;
			colorArray[1].a = 0.9f;
			colorArray[2].r = 0.3f;
			colorArray[2].g = 0.9f;
			colorArray[2].b = 1f;
			colorArray[2].a = 0.9f;
			colorArray[3].r = 1f;
			colorArray[3].g = 0.35f;
			colorArray[3].b = 0.35f;
			colorArray[3].a = 0.9f;
			colorArray[4].r = 1f;
			colorArray[4].g = 0.85f;
			colorArray[4].b = 0.3f;
			colorArray[4].a = 0.9f;
			OutlineModule.Colors = colorArray;
		}
	}
}
