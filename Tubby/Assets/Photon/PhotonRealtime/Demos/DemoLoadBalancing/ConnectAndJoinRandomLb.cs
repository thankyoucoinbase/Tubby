using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Photon.Realtime.Demo
{
	public class ConnectAndJoinRandomLb : MonoBehaviour, IConnectionCallbacks, IMatchmakingCallbacks, ILobbyCallbacks
	{
		[SerializeField]
		private AppSettings appSettings;

		private LoadBalancingClient lbc;

		private ConnectionHandler ch;

		public Text StateUiText;

		public void Start()
		{
			// Rebuilt from native code (token 0x060016ED, RVA 0x30EAE84)
			lbc = new LoadBalancingClient(ExitGames.Client.Photon.ConnectionProtocol.Udp);
			lbc.AddCallbackTarget(this);
			if (!lbc.ConnectUsingSettings(appSettings)) {
				Debug.LogError("Error while connecting");
			}
			ch = this.gameObject.GetComponent<ConnectionHandler>();
			if (ch == null) return;
			ch.Client = lbc;
			ch.StartFallbackSendAckThread();
		}

		public void Update()
		{
			// Rebuilt from native code (token 0x060016EE, RVA 0x30EB00C)
			var loadBalancingClient = lbc;
			if (loadBalancingClient == null) return;
			loadBalancingClient.Service();
			var text = StateUiText;
			var text2 = ((ClientState)loadBalancingClient.State).ToString();
			if (text == null) return;
			if (text.text.Equals(text2)) return;
			text.text = "State: " + text2;
		}

		public void OnConnected()
		{
			// Rebuilt from native code (token 0x060016EF, RVA 0x30EB140)

		}

		public void OnConnectedToMaster()
		{
			// Rebuilt from native code (token 0x060016F0, RVA 0x30EB144)
			Debug.Log("OnConnectedToMaster");
			lbc.OpJoinRandomRoom(null);
		}

		public void OnDisconnected(DisconnectCause cause)
		{
			// Rebuilt from native code (token 0x060016F1, RVA 0x30EB1C8)
			Debug.Log("OnDisconnected(" + ((DisconnectCause)cause).ToString() + ")");
		}

		public void OnCustomAuthenticationResponse(Dictionary<string, object> data)
		{
			// Rebuilt from native code (token 0x060016F2, RVA 0x30EB2B4)

		}

		public void OnCustomAuthenticationFailed(string debugMessage)
		{
			// Rebuilt from native code (token 0x060016F3, RVA 0x30EB2B8)

		}

		public void OnRegionListReceived(RegionHandler regionHandler)
		{
			// Rebuilt from native code (token 0x060016F4, RVA 0x30EB2BC)
			Debug.Log("OnRegionListReceived");
			regionHandler.PingMinimumOfRegions(new System.Action<RegionHandler>(OnRegionPingCompleted), null);
		}

		public void OnRoomListUpdate(List<RoomInfo> roomList)
		{
			// Rebuilt from native code (token 0x060016F5, RVA 0x30EB394)

		}

		public void OnLobbyStatisticsUpdate(List<TypedLobbyInfo> lobbyStatistics)
		{
			// Rebuilt from native code (token 0x060016F6, RVA 0x30EB398)

		}

		public void OnJoinedLobby()
		{
			// Rebuilt from native code (token 0x060016F7, RVA 0x30EB39C)

		}

		public void OnLeftLobby()
		{
			// Rebuilt from native code (token 0x060016F8, RVA 0x30EB3A0)

		}

		public void OnFriendListUpdate(List<FriendInfo> friendList)
		{
			// Rebuilt from native code (token 0x060016F9, RVA 0x30EB3A4)

		}

		public void OnCreatedRoom()
		{
			// Rebuilt from native code (token 0x060016FA, RVA 0x30EB3A8)

		}

		public void OnCreateRoomFailed(short returnCode, string message)
		{
			// Rebuilt from native code (token 0x060016FB, RVA 0x30EB3AC)

		}

		public void OnJoinedRoom()
		{
			// Rebuilt from native code (token 0x060016FC, RVA 0x30EB3B0)
			Debug.Log("OnJoinedRoom");
		}

		public void OnJoinRoomFailed(short returnCode, string message)
		{
			// Rebuilt from native code (token 0x060016FD, RVA 0x30EB418)

		}

		public void OnJoinRandomFailed(short returnCode, string message)
		{
			// Rebuilt from native code (token 0x060016FE, RVA 0x30EB41C)
			Debug.Log("OnJoinRandomFailed");
			lbc.OpCreateRoom(new EnterRoomParams());
		}

		public void OnLeftRoom()
		{
			// Rebuilt from native code (token 0x060016FF, RVA 0x30EB4CC)

		}

		private void OnRegionPingCompleted(RegionHandler regionHandler)
		{
			// Rebuilt from native code (token 0x06001700, RVA 0x30EB4D0)
			string text;
			var bestRegion = regionHandler.BestRegion;
			if (bestRegion == null) {
				text = null;
			} else {
				text = bestRegion.ToString();
			}
			Debug.Log("OnRegionPingCompleted " + text);
			Debug.Log("RegionPingSummary: " + regionHandler.SummaryToCache);
			lbc.ConnectToRegionMaster(regionHandler.BestRegion.Code);
		}

		public ConnectAndJoinRandomLb()
		{
			// Rebuilt from native code (token 0x06001701, RVA 0x30EB5F4)
			appSettings = new AppSettings();
		}
	}
}
