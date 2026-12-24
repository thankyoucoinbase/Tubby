using GrahamVR.Networking;
using Photon.Pun;
using UnityEngine;

namespace GrahamVR.Admin.Modules
{
	public sealed class ModeratorAccessModule : GrahamVRAdminModule
	{
		public override string Tab
		{
			get
			{
				// Rebuilt from native code (token 0x06001242, RVA 0x3083B4C)
				return "Players";
			}
		}

		public override string Name
		{
			get
			{
				// Rebuilt from native code (token 0x06001243, RVA 0x3083B8C)
				return "Moderator Access";
			}
		}

		public override int Order
		{
			get
			{
				// Rebuilt from native code (token 0x06001244, RVA 0x3083BCC)
				return 30;
			}
		}

		public override bool DefaultOpen
		{
			get
			{
				// Rebuilt from native code (token 0x06001245, RVA 0x3083BD4)
				return false;
			}
		}

		public override void OnGUI(GrahamVRAdminGui gui)
		{
			// Rebuilt from native code (token 0x06001246, RVA 0x3083BDC)
			var style = gui.Style;
			string userId = PhotonNetwork.LocalPlayer != null ? PhotonNetwork.LocalPlayer.UserId : null;
			if (string.IsNullOrEmpty(userId) && PhotonNetwork.AuthValues != null)
			{
				userId = PhotonNetwork.AuthValues.UserId;
			}
			gui.Value("Your user id", string.IsNullOrEmpty(userId) ? "(not connected)" : userId);
			if (gui.Button("Print my user id to the log") && !string.IsNullOrEmpty(userId))
			{
				Debug.Log("[GrahamAdminPanel] Your Photon UserId: " + userId);
			}
			bool moderator = Panel.Net.LocalIsModerator;
			gui.Value("Moderator now", moderator ? "yes" : "no", moderator ? style.good : style.textDim);
			gui.Value("Role", GrahamVRModPass.LocalRole ?? "none");
			if (GrahamVRModPass.LocalRole != null)
			{
				bool shown = GrahamVRStaffTag.LocalShown;
				if (gui.ToggleButton(shown ? "Staff name tag: SHOWN" : "Staff name tag: HIDDEN", shown))
				{
					GrahamVRStaffTag.LocalShown = !shown;
				}
			}
			gui.TextWrapped("Moderators are set in PlayFab: Players > player > Player Data > Internal data, key Role = moderator, admin or owner. The server signs a mod pass on connect, and every game checks it before obeying anything.");
		}
	}
}
