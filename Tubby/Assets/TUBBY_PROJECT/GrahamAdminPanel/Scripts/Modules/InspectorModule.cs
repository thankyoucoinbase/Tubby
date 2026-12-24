using System.Text;
using Photon.Pun;
using UnityEngine;

namespace GrahamVR.Admin.Modules
{
	public sealed class InspectorModule : GrahamVRAdminModule
	{
		private static readonly Color32 HoverColor;

		private static readonly Color32 SelectColor;

		private static readonly Color32 MissColor;

		private const float MaxDistance = 80f;

		internal bool picking;

		private bool triggers;

		private GameObject selected;

		private Collider selectedCollider;

		private Vector3 selectedPoint;

		private float selectedDistance;

		private GameObject hidden;

		private string path;

		private string layer;

		private string components;

		private string rendererInfo;

		private string colliderInfo;

		public override string Tab
		{
			get
			{
				// Rebuilt from native code (token 0x060012C6, RVA 0x308D6A0)
				return "Debug";
			}
		}

		public override string Name
		{
			get
			{
				// Rebuilt from native code (token 0x060012C7, RVA 0x308D6E0)
				return "Inspector";
			}
		}

		public override int Order
		{
			get
			{
				// Rebuilt from native code (token 0x060012C8, RVA 0x308D720)
				return 25;
			}
		}

		public override bool Wide
		{
			get
			{
				// Rebuilt from native code (token 0x060012C9, RVA 0x308D728)
				return true;
			}
		}

		public override string Description
		{
			get
			{
				// Rebuilt from native code (token 0x060012CA, RVA 0x308D730)
				return "Point the ray at an object in the world to inspect it.";
			}
		}

		public bool Picking
		{
			get
			{
				// Rebuilt from native code (token 0x060012CB, RVA 0x308D770)
				return picking;
			}
		}

		public void SetPicking(bool on)
		{
			// Rebuilt from native code (token 0x060012CC, RVA 0x308D778)
			picking = on;
			if (!on) return;
			var module = Panel.GetModule<MeasureModule>();
			if (module == null) return;
			module.measuring = false;
		}

		public override void OnGUI(GrahamVRAdminGui gui)
		{
			// Rebuilt from native code (token 0x060012CD, RVA 0x308D8A8)
			bool pick = picking;
			if (gui.Toggle("Pick with the pointer##inspect", ref pick))
			{
				SetPicking(pick);
			}
			gui.SameLine(16f);
			gui.Toggle("Hit triggers##inspect", ref triggers);
			var draw = Panel.DebugDraw;
			if (picking)
			{
				gui.TextDim("Aim off the panel at anything and pull the trigger to select it.");
				if (WorldPointer.Raycast(Panel, MaxDistance, triggers, out RaycastHit hit))
				{
					if (draw != null)
					{
						draw.Line(Panel.PointerRay.origin, hit.point, HoverColor);
						draw.Collider(hit.collider, HoverColor);
					}
					if (Panel.PointerClickedOffPanel)
					{
						Select(hit.collider.gameObject, hit.collider, hit.point, hit.distance);
					}
				}
				else if (draw != null && Panel.HasPointer && !Panel.PointerOverPanel)
				{
					draw.Ray(Panel.PointerRay.origin, Panel.PointerRay.direction * 6f, MissColor);
				}
			}
			if (selected == null)
			{
				gui.TextDim(picking ? "Nothing selected yet." : "Nothing selected.");
				ShowHiddenButton(gui);
				return;
			}
			if (draw != null)
			{
				if (selectedCollider != null)
				{
					draw.Collider(selectedCollider, SelectColor);
				}
				WorldPointer.Cross(draw, selectedPoint, 0.06f, SelectColor);
			}
			gui.Value("Name", selected.name);
			gui.Value("Path", path);
			gui.Value("Layer / tag", layer);
			gui.Value("Active", selected.activeInHierarchy);
			gui.Value("Distance", selectedDistance, 2, " m");
			gui.Value("Collider", colliderInfo);
			var body = selectedCollider != null ? selectedCollider.attachedRigidbody : null;
			if (body != null)
			{
				gui.Value("Mass", body.mass, 2, " kg");
				gui.Value("Kinematic", body.isKinematic);
				gui.Value("Velocity", body.linearVelocity, 2);
			}
			var view = selected.GetComponentInParent<PhotonView>();
			if (view != null)
			{
				gui.Value("PhotonView", gui.Fmt.Clear().Append('#').Append(view.ViewID).Append(view.IsMine ? "  mine" : "  ").Append(view.Owner != null ? view.Owner.NickName : "scene"));
			}
			gui.Value("Renderer", rendererInfo);
			gui.TextWrapped(components);
			float third = gui.SplitWidth(3);
			if (gui.Button("Teleport here", third))
			{
				Rig.TeleportFeet(selectedPoint);
			}
			gui.SameLine();
			gui.BeginDisabled(selected.transform.parent == null);
			if (gui.Button("Select parent", third) && selected.transform.parent != null)
			{
				var parent = selected.transform.parent;
				Select(parent.gameObject, parent.GetComponent<Collider>(), selectedPoint, selectedDistance);
			}
			gui.EndDisabled();
			gui.SameLine();
			if (gui.Button("Log details", third))
			{
				Debug.Log("[GrahamAdminPanel] " + path + "\n" + layer + "\n" + colliderInfo + "\n" + rendererInfo + "\n" + components, selected);
			}
			float half = gui.SplitWidth(2);
			if (gui.ConfirmButton("Hide object (local)", half))
			{
				hidden = selected;
				selected.SetActive(false);
				selected = null;
			}
			gui.SameLine();
			if (gui.Button("Clear selection", half))
			{
				selected = null;
			}
			ShowHiddenButton(gui);
		}

		public override void OnShutdown()
		{
			// Rebuilt from native code (token 0x060012CE, RVA 0x308EF18)
			picking = false;
			if (hidden == null) return;
			hidden.SetActive(true);
			hidden = null;
		}

		private void ShowHiddenButton(GrahamVRAdminGui gui)
		{
			// Rebuilt from native code (token 0x060012CF, RVA 0x308EE08)
			if (hidden == null) return;
			gui.Value("Hidden", hidden.name);
			if (!gui.Button("Show it again##inspect", 0)) return;
			hidden.SetActive(true);
			hidden = null;
		}

		private void Select(GameObject go, Collider collider, Vector3 point, float distance)
		{
			// Rebuilt from native code (token 0x060012D0, RVA 0x308E564)
			selected = go;
			selectedCollider = collider;
			selectedPoint = point;
			selectedDistance = distance;
			var builder = new StringBuilder();
			for (var t = go.transform; t != null; t = t.parent)
			{
				builder.Insert(0, t.parent == null ? t.name : "/" + t.name);
			}
			path = builder.ToString();
			layer = LayerMask.LayerToName(go.layer) + " (" + go.layer.ToString() + ") / " + go.tag + (go.isStatic ? " / static" : string.Empty);
			colliderInfo = collider != null
				? collider.GetType().Name + (collider.isTrigger ? " (trigger)" : string.Empty) + "  " + FormatSize(collider.bounds.size)
				: "none";
			var renderer = go.GetComponent<Renderer>();
			if (renderer != null && renderer.sharedMaterial != null)
			{
				var material = renderer.sharedMaterial;
				rendererInfo = renderer.GetType().Name + ": " + material.name + " (" + (material.shader != null ? material.shader.name : "no shader") + ")";
			}
			else
			{
				rendererInfo = renderer != null ? renderer.GetType().Name : "none";
			}
			builder.Length = 0;
			var all = go.GetComponents<Component>();
			for (int i = 0; i < all.Length; i++)
			{
				if (all[i] != null)
				{
					builder.Append(i == 0 ? "Components: " : ", ").Append(all[i].GetType().Name);
				}
			}
			components = builder.ToString();
		}

		private static string FormatSize(Vector3 size)
		{
			// Rebuilt from native code (token 0x060012D1, RVA 0x308EFB4)
			return size.x.ToString("0.00") + " x " + size.y.ToString("0.00") + " x " + size.z.ToString("0.00") + " m";
		}

		public InspectorModule()
		{
			// Rebuilt from native code (token 0x060012D2, RVA 0x308F158)
			path = string.Empty;
			layer = string.Empty;
			components = string.Empty;
			rendererInfo = string.Empty;
			colliderInfo = string.Empty;
		}

		static InspectorModule()
		{
			// Rebuilt from native code (token 0x060012D3, RVA 0x308F1F4)
			InspectorModule.HoverColor = new Color32(0xFF, 220, 90, 0xFF);
			InspectorModule.SelectColor = new Color32(120, 0xFF, 150, 0xFF);
			InspectorModule.MissColor = new Color32(0xFF, 0xFF, 0xFF, 60);
		}
	}
}
