using Photon.Pun;

namespace GrahamVR.Admin.Modules
{
	public sealed class RoomModerationModule : GrahamVRAdminModule
	{
		public override string Tab
		{
			get
			{
				// Rebuilt from native code (token 0x0600123B, RVA 0x3083668)
				return "Players";
			}
		}

		public override string Name
		{
			get
			{
				// Rebuilt from native code (token 0x0600123C, RVA 0x30836A8)
				return "Room";
			}
		}

		public override int Order
		{
			get
			{
				// Rebuilt from native code (token 0x0600123D, RVA 0x30836E8)
				return 20;
			}
		}

		public override bool DefaultOpen
		{
			get
			{
				// Rebuilt from native code (token 0x0600123E, RVA 0x30836F0)
				return false;
			}
		}

		public override void OnGUI(GrahamVRAdminGui gui)
		{
			// Rebuilt from native code (token 0x0600123F, RVA 0x30836F8)
			var currentRoom = Photon.Pun.PhotonNetwork.CurrentRoom;
			if (!Photon.Pun.PhotonNetwork.InRoom || currentRoom == null) {
				gui.TextDim("Not in a room."); return;
			}
			var localIsModerator = Panel.Net.LocalIsModerator;
			gui.BeginDisabled(!localIsModerator);
			var isOpen = currentRoom.IsOpen;
			if (gui.Toggle("Open (others can join)", ref isOpen)) {
				currentRoom.IsOpen = isOpen;
			}
			var isVisible = currentRoom.IsVisible;
			if (gui.Toggle("Listed (public matchmaking)", ref isVisible)) {
				currentRoom.IsVisible = isVisible;
			}
			gui.EndDisabled();
			if (!Panel.LocalFullAccess) return;
			gui.BeginDisabled(!localIsModerator);
			var num = gui.SplitWidth(2);
			if (gui.ConfirmButton("Freeze everyone", num)) {
				SendToAll(GrahamAdminModAction.Freeze);
			}
			gui.SameLine(-1f);
			if (gui.Button("Unfreeze everyone", num)) {
				SendToAll(GrahamAdminModAction.Unfreeze);
			}
			gui.EndDisabled();
		}

		private void SendToAll(GrahamAdminModAction action)
		{
			// Rebuilt from native code (token 0x06001240, RVA 0x308394C)
			foreach (var pair in PhotonNetwork.CurrentRoom.Players)
			{
				var player = pair.Value;
				if (player == null || player.IsLocal || Panel.Net.IsModerator(player))
				{
					continue;
				}
				Panel.Net.Send(action, player);
			}
		}
	}
}
