using GrahamVR.Networking;
using Photon.Pun;
using Photon.Realtime;

namespace GrahamVR.Admin.Modules
{
	public sealed class ConnectionModule : GrahamVRAdminModule
	{
		private ClientState lastState;

		private string stateName;

		public override string Tab
		{
			get
			{
				// Rebuilt from native code (token 0x060011F2, RVA 0x307E808)
				return "Network";
			}
		}

		public override string Name
		{
			get
			{
				// Rebuilt from native code (token 0x060011F3, RVA 0x307E848)
				return "Connection";
			}
		}

		public override int Order
		{
			get
			{
				// Rebuilt from native code (token 0x060011F4, RVA 0x307E888)
				return 0;
			}
		}

		public override void OnGUI(GrahamVRAdminGui gui)
		{
			// Rebuilt from native code (token 0x060011F5, RVA 0x307E890)
			var style = gui.Style;
			ClientState state = PhotonNetwork.NetworkClientState;
			if (state != lastState)
			{
				lastState = state;
				stateName = state.ToString();
			}
			gui.Value("State", stateName, PhotonNetwork.IsConnected ? style.good : style.warning);
			gui.Value("Region", string.IsNullOrEmpty(PhotonNetwork.CloudRegion) ? "-" : PhotonNetwork.CloudRegion);
			gui.Value("Ping", PhotonNetwork.GetPing(), " ms");
			var room = PhotonNetwork.CurrentRoom;
			if (PhotonNetwork.InRoom && room != null)
			{
				gui.Value("Room", room.Name);
				gui.Value("Players", gui.Fmt.Clear().Append(room.PlayerCount).Append(" / ").Append(room.MaxPlayers));
				var master = PhotonNetwork.MasterClient;
				string masterName;
				if (master == null)
				{
					masterName = "-";
				}
				else if (!string.IsNullOrEmpty(master.NickName))
				{
					masterName = master.NickName;
				}
				else
				{
					masterName = "#" + master.ActorNumber.ToString();
				}
				gui.Value("Master client", masterName);
				gui.Value("I am master", PhotonNetwork.IsMasterClient);
			}
			gui.Value("Server time", PhotonNetwork.ServerTimestamp, " ms");
			float width = gui.SplitWidth(3);
			if (PhotonNetwork.InRoom)
			{
				if (gui.ConfirmButton("Leave room", width))
				{
					PhotonNetwork.LeaveRoom();
				}
			}
			else
			{
				gui.BeginDisabled(!PhotonNetwork.IsConnectedAndReady);
				if (gui.Button("Join random", width))
				{
					PhotonNetwork.JoinRandomRoom();
				}
				gui.EndDisabled();
			}
			gui.SameLine();
			if (PhotonNetwork.IsConnected)
			{
				if (gui.ConfirmButton("Disconnect", width))
				{
					PhotonNetwork.Disconnect();
				}
			}
			else if (gui.Button("Reconnect", width) && !PhotonNetwork.Reconnect() && GrahamVRNetworkManager.Instance != null)
			{
				GrahamVRNetworkManager.Connect();
			}
			gui.SameLine();
			gui.BeginDisabled(PhotonNetwork.IsConnected);
			if (gui.Button("Rejoin room", width))
			{
				PhotonNetwork.ReconnectAndRejoin();
			}
			gui.EndDisabled();
		}

		public ConnectionModule()
		{
			// Rebuilt from native code (token 0x060011F6, RVA 0x307EF7C)
			lastState = (ClientState)(-1);
			stateName = string.Empty;
		}
	}
}
