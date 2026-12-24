using System.Collections.Generic;
using GrahamVR.Networking;
using UnityEngine;

namespace GrahamVR.Admin.Modules
{
	public sealed class DebugLinesModule : GrahamVRAdminModule
	{
		private static readonly Color32 OwnColor;

		private static readonly Color32 TouchColor;

		private static readonly Color32 SolidColor;

		private static readonly Color32 OtherColor;

		private static readonly Color32 TriggerColor;

		private static readonly Color32 PlayerColor;

		private static readonly Color32 VelocityColor;

		private readonly Collider[] hits;

		private readonly List<GrahamVRNetworkPlayer> avatars;

		private readonly List<Collider> ownColliders;

		private float nextAvatarScan;

		private bool ownHitboxes;

		private bool worldColliders;

		private bool triggers;

		private bool playerBoxes;

		private bool velocity;

		private bool xray;

		private float radius;

		public override string Tab
		{
			get
			{
				// Rebuilt from native code (token 0x060012F1, RVA 0x3090570)
				return "Visuals";
			}
		}

		public override string Name
		{
			get
			{
				// Rebuilt from native code (token 0x060012F2, RVA 0x30905B0)
				return "Hitboxes & Debug Lines";
			}
		}

		public override int Order
		{
			get
			{
				// Rebuilt from native code (token 0x060012F3, RVA 0x30905F0)
				return 10;
			}
		}

		public override void OnGUI(GrahamVRAdminGui gui)
		{
			// Rebuilt from native code (token 0x060012F4, RVA 0x30905F8)
			var flag = gui.Toggle("My hitboxes (head, body, hands)", ref ownHitboxes);
			var flag2 = gui.Toggle("World colliders nearby", ref worldColliders);
			if (worldColliders) {
				gui.Indent();
				var flag3 = gui.Slider("Radius", ref radius, 1f, 20f, 1, " m");
				var flag4 = gui.Toggle("Include triggers", ref triggers);
				gui.TextDim("Green = climbable (locomotion layers), blue = other, yellow = trigger.");
				gui.Unindent();
			}
			var flag5 = gui.Toggle("Other players (head + hands)", ref playerBoxes);
			var flag6 = gui.Toggle("Velocity vector", ref velocity);
			var flag7 = gui.Toggle("Draw through walls", ref xray);
			bool num;
			if ((flag | flag2) | flag5 || flag6) {
				if (ownHitboxes || worldColliders || playerBoxes) {
					num = true;
				} else {
					num = velocity;
				}
				this.Ticking = num;
			}
			var debugDraw = Panel.DebugDraw;
			if (debugDraw == null) return;
			if (!this.Ticking) return;
			gui.Value("Lines last frame", debugDraw.LineCount, null);
		}

		public override void OnUpdate()
		{
			// Rebuilt from native code (token 0x060012F5, RVA 0x309088C)
			var draw = Panel.DebugDraw;
			if (draw == null || !Rig.Refresh())
			{
				return;
			}
			draw.XRay = xray;
			if (ownHitboxes)
			{
				Rig.GetColliders(ownColliders);
				for (int i = 0; i < ownColliders.Count; i++)
				{
					draw.Collider(ownColliders[i], OwnColor);
				}
				DrawHand(draw, GrahamAdminHand.Left);
				DrawHand(draw, GrahamAdminHand.Right);
			}
			if (worldColliders)
			{
				int walkLayers = Rig.WalkLayers;
				int hitCount = Physics.OverlapSphereNonAlloc(Rig.Head.position, radius, hits, -1, triggers ? QueryTriggerInteraction.Collide : QueryTriggerInteraction.Ignore);
				for (int i = 0; i < hitCount; i++)
				{
					var hit = hits[i];
					if (hit == null || hit.transform.IsChildOf(Rig.Root))
					{
						continue;
					}
					Color32 color;
					if (hit.isTrigger)
					{
						color = TriggerColor;
					}
					else if ((walkLayers >> hit.gameObject.layer & 1) != 0)
					{
						color = SolidColor;
					}
					else
					{
						color = OtherColor;
					}
					draw.Collider(hit, color);
				}
			}
			if (playerBoxes)
			{
				ScanAvatars();
				for (int i = 0; i < avatars.Count; i++)
				{
					var avatar = avatars[i];
					if (avatar == null || avatar.photonView.IsMine || avatar.Head == null)
					{
						continue;
					}
					draw.WireSphere(avatar.Head.position, 0.16f, PlayerColor, 14);
					if (avatar.LeftHand != null)
					{
						draw.Line(avatar.Head.position, avatar.LeftHand.position, PlayerColor);
						draw.WireSphere(avatar.LeftHand.position, 0.06f, PlayerColor, 10);
					}
					if (avatar.RightHand != null)
					{
						draw.Line(avatar.Head.position, avatar.RightHand.position, PlayerColor);
						draw.WireSphere(avatar.RightHand.position, 0.06f, PlayerColor, 10);
					}
				}
			}
			if (velocity)
			{
				Vector3 rigVelocity = Rig.Velocity;
				draw.Ray(Rig.Head.position + Vector3.down * 0.3f, rigVelocity * 0.25f, VelocityColor);
			}
		}

		public override void OnShutdown()
		{
			// Rebuilt from native code (token 0x060012F6, RVA 0x309126C)
			playerBoxes = false; velocity = false;
			ownHitboxes = false; worldColliders = false;
			this.Ticking = false;
		}

		private void DrawHand(GrahamVRAdminDebugDraw lines, GrahamAdminHand hand)
		{
			// Rebuilt from native code (token 0x060012F7, RVA 0x3091030)
			var transform = this.Rig.HandFollower(hand);
			if (transform == null) return;
			lines.WireSphere(transform.position, 0.06f, DebugLinesModule.OwnColor, 12);
		}

		private void ScanAvatars()
		{
			// Rebuilt from native code (token 0x060012F8, RVA 0x3091164)
			List<GrahamVRNetworkPlayer> list;
			if (!(Time.unscaledTime < nextAvatarScan)) {
				var list2 = avatars;
				nextAvatarScan = Time.unscaledTime + 2f;
				var count = list2.Count;
				list2.Clear();
				if (count < 1) {
					list = list2;
				} else {
					list = avatars;
				}
				var objectsByType = Object.FindObjectsByType<GrahamVRNetworkPlayer>(FindObjectsSortMode.None);
				list.AddRange(objectsByType);
			}
		}

		public DebugLinesModule()
		{
			// Rebuilt from native code (token 0x060012F9, RVA 0x3091280)
			hits = new Collider[0x100];
			avatars = new List<GrahamVRNetworkPlayer>();
			ownColliders = new List<Collider>();
			radius = 5f;
		}

		static DebugLinesModule()
		{
			// Rebuilt from native code (token 0x060012FA, RVA 0x3091394)
			DebugLinesModule.OwnColor = new Color32(90, 220, 0xFF, 0xFF);
			DebugLinesModule.TouchColor = new Color32(120, 0xFF, 140, 0xFF);
			DebugLinesModule.SolidColor = new Color32(120, 230, 150, 200);
			DebugLinesModule.OtherColor = new Color32(140, 150, 200, 170);
			DebugLinesModule.TriggerColor = new Color32(0xFF, 210, 90, 190);
			DebugLinesModule.PlayerColor = new Color32(200, 150, 0xFF, 0xFF);
			DebugLinesModule.VelocityColor = new Color32(0xFF, 110, 200, 0xFF);
		}
	}
}
