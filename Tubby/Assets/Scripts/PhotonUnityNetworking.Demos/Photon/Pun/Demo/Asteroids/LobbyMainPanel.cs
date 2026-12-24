using System.Collections.Generic;
using ExitGames.Client.Photon;
using Photon.Realtime;
using UnityEngine;
using UnityEngine.UI;

namespace Photon.Pun.Demo.Asteroids
{
	public class LobbyMainPanel : MonoBehaviourPunCallbacks
	{
		[Header("Login Panel")]
		public GameObject LoginPanel;

		public InputField PlayerNameInput;

		[Header("Selection Panel")]
		public GameObject SelectionPanel;

		[Header("Create Room Panel")]
		public GameObject CreateRoomPanel;

		public InputField RoomNameInputField;

		public InputField MaxPlayersInputField;

		[Header("Join Random Room Panel")]
		public GameObject JoinRandomRoomPanel;

		[Header("Room List Panel")]
		public GameObject RoomListPanel;

		public GameObject RoomListContent;

		public GameObject RoomListEntryPrefab;

		[Header("Inside Room Panel")]
		public GameObject InsideRoomPanel;

		public Button StartGameButton;

		public GameObject PlayerListEntryPrefab;

		private Dictionary<string, RoomInfo> cachedRoomList;

		private Dictionary<string, GameObject> roomListEntries;

		private Dictionary<int, GameObject> playerListEntries;

		public void Awake()
		{
			// Rebuilt from native code (token 0x060002CB, RVA 0x5783890)
			PhotonNetwork.AutomaticallySyncScene = true;
			cachedRoomList = new Dictionary<string, RoomInfo>();
			roomListEntries = new Dictionary<string, GameObject>();
			var inputField = PlayerNameInput;
			var num = UnityEngine.Random.Range(1000, 10000);
			inputField.text = "Player " + num.ToString();
		}

		public override void OnConnectedToMaster()
		{
			// Rebuilt from native code (token 0x060002CC, RVA 0x5783A04)
			SetActivePanel(SelectionPanel.name);
		}

		public override void OnRoomListUpdate(List<RoomInfo> roomList)
		{
			// Rebuilt from native code (token 0x060002CD, RVA 0x5783B8C)
			ClearRoomListView();
			UpdateCachedRoomList(roomList);
			UpdateRoomListView();
		}

		public override void OnJoinedLobby()
		{
			// Rebuilt from native code (token 0x060002CE, RVA 0x57842E8)
			cachedRoomList.Clear();
			ClearRoomListView();
		}

		public override void OnLeftLobby()
		{
			// Rebuilt from native code (token 0x060002CF, RVA 0x5784340)
			cachedRoomList.Clear();
			ClearRoomListView();
		}

		public override void OnCreateRoomFailed(short returnCode, string message)
		{
			// Rebuilt from native code (token 0x060002D0, RVA 0x5784398)
			SetActivePanel(SelectionPanel.name);
		}

		public override void OnJoinRoomFailed(short returnCode, string message)
		{
			// Rebuilt from native code (token 0x060002D1, RVA 0x57843C4)
			SetActivePanel(SelectionPanel.name);
		}

		public override void OnJoinRandomFailed(short returnCode, string message)
		{
			// Rebuilt from native code (token 0x060002D2, RVA 0x57843F0)
			var num = UnityEngine.Random.Range(1000, 10000);
			var room = PhotonNetwork.CreateRoom("Room " + num.ToString(), new RoomOptions { MaxPlayers = 8 }, null, null);
		}

		public override void OnJoinedRoom()
		{
		}

		public override void OnLeftRoom()
		{
			// Rebuilt from native code (token 0x060002D4, RVA 0x5784B40)
			SetActivePanel(SelectionPanel.name);
			foreach (var current in playerListEntries.Values) {
				Object.Destroy(current.gameObject);
			}
			playerListEntries.Clear();
			playerListEntries = null;
		}

		public override void OnPlayerEnteredRoom(Player newPlayer)
		{
			// Rebuilt from native code (token 0x060002D5, RVA 0x5784D1C)
			var spawned = Instantiate(PlayerListEntryPrefab);
			spawned.transform.SetParent(InsideRoomPanel.transform);
			spawned.transform.localScale = Vector3.one;
			var playerListEntry = spawned.GetComponent<PlayerListEntry>();
			playerListEntry.ownerId = newPlayer.ActorNumber;
			playerListEntry.PlayerNameText.text = newPlayer.NickName;
			playerListEntries.Add(newPlayer.ActorNumber, spawned);
			StartGameButton.gameObject.SetActive(CheckPlayersReady());
		}

		public override void OnPlayerLeftRoom(Player otherPlayer)
		{
			// Rebuilt from native code (token 0x060002D6, RVA 0x5784ED8)
			Object.Destroy(playerListEntries[otherPlayer.ActorNumber].gameObject);
			playerListEntries.Remove(otherPlayer.ActorNumber);
			StartGameButton.gameObject.SetActive(CheckPlayersReady());
		}

		public override void OnMasterClientSwitched(Player newMasterClient)
		{
			// Rebuilt from native code (token 0x060002D7, RVA 0x5784FCC)
			if (PhotonNetwork.LocalPlayer.ActorNumber != newMasterClient.ActorNumber) return;
			StartGameButton.gameObject.SetActive(CheckPlayersReady());
		}

		public override void OnPlayerPropertiesUpdate(Player targetPlayer, Hashtable changedProps)
		{
		}

		public void OnBackButtonClicked()
		{
			// Rebuilt from native code (token 0x060002D9, RVA 0x5785234)
			if (PhotonNetwork.InLobby) {
				PhotonNetwork.LeaveLobby();
			}
			SetActivePanel(SelectionPanel.name);
		}

		public void OnCreateRoomButtonClicked()
		{
			// Rebuilt from native code (token 0x060002DA, RVA 0x57852C4)
			string text;
			var text2 = RoomNameInputField.text;
			if (!text2.Equals(string.Empty)) {
				text = text2;
			} else {
				var num2 = UnityEngine.Random.Range(1000, 10000);
				text = "Room " + num2.ToString();
			}
			byte num = 0;
			System.Byte.TryParse(MaxPlayersInputField.text, out num);
			num = (byte)((ulong)num < (ulong)2 ? 2 : (num < 8 ? num : 8));
			PhotonNetwork.CreateRoom(text, new RoomOptions { MaxPlayers = num, PlayerTtl = 10000 }, null, null);
		}

		public void OnJoinRandomRoomButtonClicked()
		{
			// Rebuilt from native code (token 0x060002DB, RVA 0x5785428)
			SetActivePanel(JoinRandomRoomPanel.name);
			PhotonNetwork.JoinRandomRoom();
		}

		public void OnLeaveGameButtonClicked()
		{
			// Rebuilt from native code (token 0x060002DC, RVA 0x578549C)
			PhotonNetwork.LeaveRoom(true);
		}

		public void OnLoginButtonClicked()
		{
			// Rebuilt from native code (token 0x060002DD, RVA 0x57854F0)
			var text = PlayerNameInput.text;
			if (!text.Equals("")) {
				PhotonNetwork.LocalPlayer.NickName = text;
				PhotonNetwork.ConnectUsingSettings(); return;
			}
			Debug.LogError("Player Name is invalid.");
		}

		public void OnRoomListButtonClicked()
		{
			// Rebuilt from native code (token 0x060002DE, RVA 0x57855E4)
			if (!PhotonNetwork.InLobby) {
				PhotonNetwork.JoinLobby();
			}
			SetActivePanel(RoomListPanel.name);
		}

		public void OnStartGameButtonClicked()
		{
			// Rebuilt from native code (token 0x060002DF, RVA 0x5785674)
			PhotonNetwork.CurrentRoom.IsOpen = false;
			PhotonNetwork.CurrentRoom.IsVisible = false;
			PhotonNetwork.LoadLevel("DemoAsteroids-GameScene");
		}

		private bool CheckPlayersReady()
		{
			return false;
		}

		private void ClearRoomListView()
		{
			// Rebuilt from native code (token 0x060002E1, RVA 0x5783BBC)
			foreach (var current in roomListEntries.Values) {
				Object.Destroy(current.gameObject);
			}
			roomListEntries.Clear();
		}

		public void LocalPlayerPropertiesUpdated()
		{
			// Rebuilt from native code (token 0x060002E2, RVA 0x5785710)
			StartGameButton.gameObject.SetActive(CheckPlayersReady());
		}

		private void SetActivePanel(string activePanel)
		{
			// Rebuilt from native code (token 0x060002E3, RVA 0x5783A30)
			LoginPanel.SetActive(activePanel.Equals(LoginPanel.name));
			SelectionPanel.SetActive(activePanel.Equals(SelectionPanel.name));
			CreateRoomPanel.SetActive(activePanel.Equals(CreateRoomPanel.name));
			JoinRandomRoomPanel.SetActive(activePanel.Equals(JoinRandomRoomPanel.name));
			RoomListPanel.SetActive(activePanel.Equals(RoomListPanel.name));
			InsideRoomPanel.SetActive(activePanel.Equals(InsideRoomPanel.name));
		}

		private void UpdateCachedRoomList(List<RoomInfo> roomList)
		{
			// Rebuilt from native code (token 0x060002E4, RVA 0x5783D6C)
			foreach (var current in roomList) {
				if (!current.IsOpen || !current.IsVisible || !(!current.RemovedFromList)) {
					if (!cachedRoomList.ContainsKey(current.Name)) {
						continue;
					}
					cachedRoomList.Remove(current.Name);
					continue;
				}
				if (!cachedRoomList.ContainsKey(current.Name)) {
					cachedRoomList.Add(current.Name, current);
					continue;
				}
				cachedRoomList[current.Name] = current;
			}
		}

		private void UpdateRoomListView()
		{
			// Rebuilt from native code (token 0x060002E5, RVA 0x5783FDC)
			foreach (var current in cachedRoomList.Values) {
				var spawned = Instantiate(RoomListEntryPrefab);
				spawned.transform.SetParent(RoomListContent.transform);
				spawned.transform.localScale = Vector3.one;
				spawned.GetComponent<RoomListEntry>().Initialize(current.Name, (byte)current.PlayerCount, (byte)current.MaxPlayers);
				roomListEntries.Add(current.Name, spawned);
			}
		}
	}
}
