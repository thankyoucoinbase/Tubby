using System.Collections.Generic;
using GrahamVR.Networking;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

namespace GrahamVR.Admin.Modules
{
	public sealed class SelectedPlayerModule : GrahamVRAdminModule
	{
		private readonly Dictionary<int, GrahamVRNetworkPlayer> avatars;

		private float nextAvatarScan;

		private PlayerListModule list;

		public override string Tab
		{
			get
			{
				// Rebuilt from native code (token 0x06001233, RVA 0x3082738)
				return "Players";
			}
		}

		public override string Name
		{
			get
			{
				// Rebuilt from native code (token 0x06001234, RVA 0x3082778)
				return "Selected Player";
			}
		}

		public override int Order
		{
			get
			{
				// Rebuilt from native code (token 0x06001235, RVA 0x30827B8)
				return 10;
			}
		}

		protected override void OnInit()
		{
			// Rebuilt from native code (token 0x06001236, RVA 0x30827C0)
			list = Panel.GetModule<PlayerListModule>();
		}

		public override void OnGUI(GrahamVRAdminGui gui)
		{
			// Rebuilt from native code (token 0x06001237, RVA 0x3082820)
			if (list == null)
			{
				list = Panel.GetModule<PlayerListModule>();
			}
			var selected = list != null ? list.Selected : null;
			if (selected == null)
			{
				gui.TextDim("Select a player in the list above.");
				return;
			}
			var style = gui.Style;
			gui.Value("Name", string.IsNullOrEmpty(selected.NickName) ? "(no name)" : selected.NickName);
			gui.Value("Actor", selected.ActorNumber);
			gui.Value("User id", string.IsNullOrEmpty(selected.UserId) ? "(hidden)" : selected.UserId);
			var ping = gui.Fmt.Clear();
			PlayerListModule.AppendPing(ping, selected);
			gui.Value("Ping", ping);
			gui.Value("Master client", selected.IsMasterClient);
			gui.Value("Moderator", Panel.Net.IsModerator(selected));
			var avatar = FindAvatar(selected);
			gui.SeparatorText("Local");
			gui.BeginDisabled(avatar == null || selected.IsLocal);
			float third = gui.SplitWidth(3);
			if (gui.Button("Teleport to", third) && avatar != null && avatar.Head != null)
			{
				Rig.TeleportHead(avatar.Head.position + avatar.Head.forward * 0.8f);
			}
			gui.SameLine();
			var voice = avatar != null ? avatar.GetComponentInChildren<AudioSource>(true) : null;
			bool muted = voice != null && voice.mute;
			if (gui.ToggleButton(muted ? "Unmute voice" : "Mute voice", muted, third) && voice != null)
			{
				voice.mute = !muted;
			}
			gui.SameLine();
			if (gui.Button("Hide / show", third) && avatar != null)
			{
				var renderers = avatar.GetComponentsInChildren<Renderer>(true);
				if (renderers.Length != 0)
				{
					bool visible = renderers[0].enabled;
					for (int i = 0; i < renderers.Length; i++)
					{
						renderers[i].enabled = !visible;
					}
				}
			}
			gui.EndDisabled();
			if (avatar == null && !selected.IsLocal)
			{
				gui.TextDim("Avatar not found yet.");
			}
			gui.SeparatorText("Moderation");
			bool moderator = Panel.Net.LocalIsModerator;
			if (!moderator)
			{
				gui.Text("You're not a moderator here (see Moderator Access).", style.warning);
			}
			gui.BeginDisabled(!moderator || selected.IsLocal);
			float width = gui.SplitWidth(3);
			if (gui.ConfirmButton("Kick", width))
			{
				Send(GrahamAdminModAction.Kick, selected, "Kick sent to ");
			}
			gui.SameLine();
			if (gui.Button("Unfreeze", width))
			{
				Send(GrahamAdminModAction.Unfreeze, selected, "Unfreeze sent to ");
			}
			if (gui.Button("Bring to me", width) && Rig.Refresh())
			{
				Vector3 forward = Rig.Head.forward;
				Vector3 flat = new Vector3(forward.x, 0f, forward.z).normalized;
				Panel.Net.Send(GrahamAdminModAction.Bring, selected, Rig.Head.position + flat * 0.9f);
			}
			gui.SameLine();
			if (gui.Button("Send to spawn", width))
			{
				Send(GrahamAdminModAction.Respawn, selected, "Respawn sent to ");
			}
			gui.SameLine();
			if (gui.Button("Warn", width))
			{
				Send(GrahamAdminModAction.Warn, selected, "Warning sent to ");
			}
			gui.EndDisabled();
			if (Panel.LocalFullAccess && PhotonNetwork.IsMasterClient && !selected.IsLocal && gui.ConfirmButton("Make master client"))
			{
				PhotonNetwork.SetMasterClient(selected);
			}
			gui.TextDim("Players only obey if their build has the GrahamAdminPanel in the scene.");
		}

		private void Send(GrahamAdminModAction action, Player target, string message)
		{
			// Rebuilt from native code (token 0x06001238, RVA 0x3083568)
			if (Panel.Net.Send(action, target))
			{
				Notify(message + target.NickName);
			}
		}

		private GrahamVRNetworkPlayer FindAvatar(Player p)
		{
			// Rebuilt from native code (token 0x06001239, RVA 0x3083344)
			if (avatars.TryGetValue(p.ActorNumber, out var avatar) && avatar != null)
			{
				return avatar;
			}
			if (Time.unscaledTime < nextAvatarScan)
			{
				return null;
			}
			nextAvatarScan = Time.unscaledTime + 1f;
			avatars.Clear();
			var all = Object.FindObjectsByType<GrahamVRNetworkPlayer>(FindObjectsSortMode.None);
			for (int i = 0; i < all.Length; i++)
			{
				var view = all[i].photonView;
				if (view != null && view.Owner != null)
				{
					avatars[view.Owner.ActorNumber] = all[i];
				}
			}
			avatars.TryGetValue(p.ActorNumber, out avatar);
			return avatar;
		}

		public SelectedPlayerModule()
		{
			// Rebuilt from native code (token 0x0600123A, RVA 0x30835E0)
			avatars = new Dictionary<int, GrahamVRNetworkPlayer>();
		}
	}
}
