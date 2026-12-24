using UnityEngine;

namespace GrahamVR.Admin.Modules
{
	public sealed class TeleportModule : GrahamVRAdminModule
	{
		private const int SlotCount = 3;

		private static readonly string[] SaveLabels;

		private static readonly string[] GoLabels;

		private static readonly Color32 AimColor;

		private static readonly Color32 MissColor;

		private readonly Vector3[] slots;

		private readonly bool[] slotSet;

		private bool pointTeleport;

		private float maxDistance;

		private bool triggerWasDown;

		public override string Tab
		{
			get
			{
				// Rebuilt from native code (token 0x06001213, RVA 0x3080560)
				return "Player";
			}
		}

		public override string Name
		{
			get
			{
				// Rebuilt from native code (token 0x06001214, RVA 0x30805A0)
				return "Teleport";
			}
		}

		public override int Order
		{
			get
			{
				// Rebuilt from native code (token 0x06001215, RVA 0x30805E0)
				return 10;
			}
		}

		public override void OnGUI(GrahamVRAdminGui gui)
		{
			// Rebuilt from native code (token 0x06001216, RVA 0x30805E8)
			float z;
			float x;
			float y;
			string text;
			if (!this.Rig.Refresh()) {
				text = "No player.";
			} else {
				gui.Value("Position", this.Rig.Root.position, 2);
				var num = gui.SplitWidth(3);
				if (gui.Button("Forward 3 m", num)) {
					var forward = this.Rig.Head.forward;
					var rig = this.Rig;
					var position = this.Rig.Root.position;
					if (!(Mathf.Sqrt(forward.z * forward.z + forward.x * forward.x) > 1e-05f)) {
						z = Vector3.zero.z;
						x = Vector3.zero.x;
						y = Vector3.zero.y;
					} else {
						z = forward.z / Mathf.Sqrt(forward.z * forward.z + forward.x * forward.x);
						x = forward.x / Mathf.Sqrt(forward.z * forward.z + forward.x * forward.x);
						y = 0f / Mathf.Sqrt(forward.z * forward.z + forward.x * forward.x);
					}
					rig.TeleportRoot(new Vector3(position.x + x * 3f, position.y + y * 3f, position.z + z * 3f));
				}
				gui.SameLine(-1f);
				if (gui.Button("Up 5 m", num)) {
					var position2 = this.Rig.Root.position;
					this.Rig.TeleportRoot(new Vector3(position2.x + Vector3.up.x * 5f, position2.y + Vector3.up.y * 5f, position2.z + Vector3.up.z * 5f));
				}
				gui.SameLine(-1f);
				if (gui.Button("Spawn", num)) {
					this.Rig.TeleportRoot(this.Rig.Default.spawnPosition);
				}
				var num2 = gui.SplitWidth(3);
				var local = 0;
				var local2 = 0;
				while (true) {
					if (local2 != 0) {
						gui.SameLine(-1f);
					}
					if (gui.Button(TeleportModule.SaveLabels[local2], num2)) {
						var position3 = this.Rig.Root.position;
						var local3 = local;
						slots[local3 / 12].x = position3.x;
						slots[local3 / 12].y = position3.y;
						slots[local3 / 12].z = position3.z;
						slotSet[local2] = true;
					}
					if (local2 + 1 != 3) {
						local += 12;
						local2++;
						continue;
					}
					break;
				}
				var local4 = 0;
				var local5 = 0;
				while (true) {
					if (local5 != 0) {
						gui.SameLine(-1f);
					}
					gui.BeginDisabled(!slotSet[local5]);
					if (gui.Button(TeleportModule.GoLabels[local5], num2)) {
						this.Rig.TeleportRoot(new Vector3(slots[local4 / 12].x, slots[local4 / 12].y, slots[local4 / 12].z));
					}
					gui.EndDisabled();
					if (local5 + 1 != 3) {
						local4 += 12;
						local5++;
						continue;
					}
					break;
				}
				if (gui.Toggle("Point & teleport", ref pointTeleport)) {
					this.Ticking = pointTeleport;
				}
				if (!pointTeleport) return;
				var flag = gui.Slider("Max distance", ref maxDistance, 5f, 150f, 0, " m");
				text = "Panel closed: hold grip on the pointer hand, aim, pull the trigger.";
			}
			gui.TextDim(text);
		}

		public override void OnUpdate()
		{
			// Rebuilt from native code (token 0x06001217, RVA 0x3080C58)
			if (Panel.IsOpen || !Rig.Refresh())
			{
				triggerWasDown = true;
				return;
			}
			var hand = Panel.pointerHand;
			float trigger = GrahamVRAdminInput.Trigger(hand);
			bool pressed = trigger > 0.7f && !triggerWasDown;
			triggerWasDown = trigger > 0.7f;
			if (GrahamVRAdminInput.Grip(hand) < 0.6f)
			{
				return;
			}
			var aim = Rig.Hand(hand);
			if (aim == null)
			{
				return;
			}
			var draw = Panel.DebugDraw;
			if (!Physics.Raycast(aim.position, aim.forward, out RaycastHit hit, maxDistance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
			{
				if (draw != null)
				{
					draw.Ray(aim.position, aim.forward * maxDistance, MissColor);
				}
				return;
			}
			if (draw != null)
			{
				draw.Line(aim.position, hit.point, AimColor);
				draw.Circle(hit.point + hit.normal * 0.02f, Vector3.right, Vector3.forward, 0.3f, AimColor, 24);
			}
			if (pressed)
			{
				Rig.TeleportFeet(hit.point);
				GrahamVRAdminInput.Haptic(hand, 0.4f, 0.05f);
			}
		}

		public override void OnShutdown()
		{
			// Rebuilt from native code (token 0x06001218, RVA 0x30810AC)
			pointTeleport = false;
			this.Ticking = false;
		}

		public TeleportModule()
		{
			// Rebuilt from native code (token 0x06001219, RVA 0x30810BC)
			slots = new Vector3[3];
			slotSet = new bool[3];
			maxDistance = 40f;
		}

		static TeleportModule()
		{
			// Rebuilt from native code (token 0x0600121A, RVA 0x3081160)
			TeleportModule.SaveLabels = new string[] { "Save 1", "Save 2", "Save 3" };
			TeleportModule.GoLabels = new string[] { "Go 1", "Go 2", "Go 3" };
			TeleportModule.AimColor = new Color32(170, 130, 0xFF, 0xFF);
			TeleportModule.MissColor = new Color32(0xFF, 110, 110, 200);
		}
	}
}
