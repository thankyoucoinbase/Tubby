using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using ExitGames.Client.Photon;
using Photon.Realtime;
using UnityEngine;
using UnityEngine.UI;

namespace Photon.Pun.Demo.Cockpit
{
	public class PunCockpit : MonoBehaviourPunCallbacks
	{
		[CompilerGenerated]
		private sealed class _003COnDropdownConnectAs_CB_003Ed__99 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public PunCockpit _003C_003E4__this;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003COnDropdownConnectAs_CB_003Ed__99(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		public static PunCockpit Instance;

		public static bool Embedded;

		public static string EmbeddedGameTitle;

		public bool debug;

		public Text Title;

		public Text StateText;

		public Text UserIdText;

		[Header("Demo Integration")]
		public CanvasGroup MinimalCanvasGroup;

		public CanvasGroup MaximalCanvasGroup;

		public GameObject MinimizeButton;

		public GameObject MinimalUIEmbeddHelp;

		[Header("Connection UI")]
		public GameObject ConnectingLabel;

		public GameObject ConnectionPanel;

		public GameObject AdvancedConnectionPanel;

		public Dropdown ConnectAsDropDown;

		[Header("Common UI")]
		public GameObject InfosPanel;

		public GameObject MinimalUiInfosPanel;

		[Header("Lobby UI")]
		public GameObject LobbyPanel;

		public Selectable JoinLobbyButton;

		public RoomListView RoomListManager;

		public FriendListView FriendListManager;

		public GameObject RoomListMatchMakingForm;

		[Header("Game UI")]
		public GameObject GamePanel;

		public PlayerListView PlayerListManager;

		public PlayerDetailsController PlayerDetailsManager;

		public InputField RoomCustomPropertyInputfield;

		[Header("Photon Settings")]
		public string GameVersionOverride;

		public bool ResetBestRegionCodeInPreferences;

		[Header("Room Options")]
		public int MaxPlayers;

		public int PlayerTtl;

		public int EmptyRoomTtl;

		public string Plugins;

		public bool PublishUserId;

		public bool IsVisible;

		public bool IsOpen;

		public bool CleanupCacheOnLeave;

		public bool DeleteNullProperties;

		[Header("Room Options UI")]
		public IntInputField PlayerTtlField;

		public IntInputField EmptyRoomTtlField;

		public IntInputField MaxPlayersField;

		public StringInputField PluginsField;

		public BoolInputField PublishUserIdField;

		public BoolInputField IsVisibleField;

		public BoolInputField IsOpenField;

		public BoolInputField CleanupCacheOnLeaveField;

		public BoolInputField DeleteNullPropertiesField;

		[Header("Friends Options")]
		public FriendListView.FriendDetail[] FriendsList;

		[Header("Modal window")]
		public CanvasGroup ModalWindow;

		public RegionListView RegionListView;

		public Text RegionListLoadingFeedback;

		private LoadBalancingClient _lbc;

		private bool _regionPingProcessActive;

		private List<Region> RegionsList;

		private string roomNameToEnter;

		public string UserId { get; set; }

		public void Start()
		{
		}

		public void SwitchtoMinimalPanel()
		{
			// Rebuilt from native code (token 0x06000032, RVA 0x5766C48)
			MinimalCanvasGroup.gameObject.SetActive(true);
			MaximalCanvasGroup.alpha = 0;
			MaximalCanvasGroup.blocksRaycasts = false;
			MaximalCanvasGroup.interactable = false;
		}

		public void SwitchtoMaximalPanel()
		{
			// Rebuilt from native code (token 0x06000033, RVA 0x5766BC8)
			MinimalUIEmbeddHelp.SetActive(false);
			MinimalCanvasGroup.gameObject.SetActive(false);
			MaximalCanvasGroup.alpha = 1f;
			MaximalCanvasGroup.blocksRaycasts = true;
			MaximalCanvasGroup.interactable = true;
		}

		public void SwitchToAdvancedConnection()
		{
			// Rebuilt from native code (token 0x06000034, RVA 0x5766CB4)
			ConnectionPanel.gameObject.SetActive(false);
			AdvancedConnectionPanel.gameObject.SetActive(true);
		}

		public void SwitchToSimpleConnection()
		{
			// Rebuilt from native code (token 0x06000035, RVA 0x5766B78)
			ConnectionPanel.gameObject.SetActive(true);
			AdvancedConnectionPanel.gameObject.SetActive(false);
		}

		public void ToggleInfosInMinimalPanel()
		{
			// Rebuilt from native code (token 0x06000036, RVA 0x5766D04)
			MinimalUiInfosPanel.SetActive(!MinimalUiInfosPanel.activeSelf);
		}

		public void RequestInfosPanel(GameObject Parent)
		{
			// Rebuilt from native code (token 0x06000037, RVA 0x5766D38)
			if (Parent == null) return;
			InfosPanel.transform.SetParent(Parent.transform, false);
		}

		public void OnUserIdSubmited(string userId)
		{
			// Rebuilt from native code (token 0x06000038, RVA 0x5766DF4)
			UserId = userId;
			Connect();
		}

		public void SetPlayerTtlRoomOption(int value)
		{
			// Rebuilt from native code (token 0x06000039, RVA 0x5766F08)
			PlayerTtl = value;
			if (!debug) return;
			UnityEngine.Debug.Log("PunCockpit:PlayerTtl = " + PlayerTtl.ToString());
		}

		public void SetEmptyRoomTtlRoomOption(int value)
		{
			// Rebuilt from native code (token 0x0600003A, RVA 0x5766FB8)
			EmptyRoomTtl = value;
			if (!debug) return;
			UnityEngine.Debug.Log("PunCockpit:EmptyRoomTtl = " + EmptyRoomTtl.ToString());
		}

		public void SetMaxPlayersRoomOption(int value)
		{
			// Rebuilt from native code (token 0x0600003B, RVA 0x5767068)
			MaxPlayers = value;
			if (!debug) return;
			UnityEngine.Debug.Log("PunCockpit:MaxPlayers = " + MaxPlayers.ToString());
		}

		public void SetPluginsRoomOption(string value)
		{
			// Rebuilt from native code (token 0x0600003C, RVA 0x5767118)
			Plugins = value;
			if (!debug) return;
			UnityEngine.Debug.Log("PunCockpit:Plugins = " + Plugins);
		}

		public void SetPublishUserId(bool value)
		{
			// Rebuilt from native code (token 0x0600003D, RVA 0x57671C4)
			PublishUserId = value;
			if (!debug) return;
			UnityEngine.Debug.Log("PunCockpit:PublishUserId = " + PublishUserId.ToString());
		}

		public void SetIsVisible(bool value)
		{
			// Rebuilt from native code (token 0x0600003E, RVA 0x576728C)
			IsVisible = value;
			if (!debug) return;
			UnityEngine.Debug.Log("PunCockpit:IsVisible = " + IsVisible.ToString());
		}

		public void SetIsOpen(bool value)
		{
			// Rebuilt from native code (token 0x0600003F, RVA 0x5767354)
			IsOpen = value;
			if (!debug) return;
			UnityEngine.Debug.Log("PunCockpit:IsOpen = " + IsOpen.ToString());
		}

		public void SetResetBestRegionCodeInPreferences(bool value)
		{
			// Rebuilt from native code (token 0x06000040, RVA 0x576741C)
			ResetBestRegionCodeInPreferences = value;
			if (!debug) return;
			UnityEngine.Debug.Log("PunCockpit:ResetBestRegionCodeInPreferences = " + ResetBestRegionCodeInPreferences.ToString());
		}

		public void SetCleanupCacheOnLeave(bool value)
		{
			// Rebuilt from native code (token 0x06000041, RVA 0x57674E4)
			CleanupCacheOnLeave = value;
			if (!debug) return;
			UnityEngine.Debug.Log("PunCockpit:CleanupCacheOnLeave = " + CleanupCacheOnLeave.ToString());
		}

		public void SetDeleteNullProperties(bool value)
		{
			// Rebuilt from native code (token 0x06000042, RVA 0x57675AC)
			DeleteNullProperties = value;
			if (!debug) return;
			UnityEngine.Debug.Log("PunCockpit:DeleteNullProperties = " + DeleteNullProperties.ToString());
		}

		public void PingRegions()
		{
			// Rebuilt from native code (token 0x06000043, RVA 0x5767674)
			ModalWindow.gameObject.SetActive(true);
			RegionListLoadingFeedback.text = "Connecting to NameServer...";
			_regionPingProcessActive = true;
			if (debug) {
				UnityEngine.Debug.Log("PunCockpit:PingRegions:ConnectToNameServer");
			}
			_lbc = new LoadBalancingClient(ConnectionProtocol.Udp);
			_lbc.AddCallbackTarget(this);
			_lbc.StateChanged += OnStateChanged;
			_lbc.AppId = PhotonNetwork.PhotonServerSettings.AppSettings.AppIdRealtime;
			_lbc.ConnectToNameServer();
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x06000044, RVA 0x5767858)
			if (_lbc != null) {
				_lbc.Service();
			}
			if (RegionsList == null) return;
			if (ModalWindow.gameObject.activeInHierarchy) {
				if (PunCockpit.Instance.debug) {
					UnityEngine.Debug.Log("PunCockpit:OnRegionsPinged");
				}
				RegionListView.OnRegionListUpdate(RegionsList);
			}
			_lbc = null;
			RegionListLoadingFeedback.text = string.Empty;
			RegionsList = null;
		}

		private void OnStateChanged(ClientState previousState, ClientState state)
		{
			// Rebuilt from native code (token 0x06000045, RVA 0x5767CC4)
			if (state != ClientState.ConnectedToNameServer) return;
			_lbc.StateChanged -= OnStateChanged;
			if (debug) {
				UnityEngine.Debug.Log("PunCockpit:OnStateChanged: ClientState.ConnectedToNameServer. Waiting for OnRegionListReceived callback.");
			}
			RegionListLoadingFeedback.text = "Waiting for application Region List...";
		}

		public override void OnRegionListReceived(RegionHandler regionHandler)
		{
			// Rebuilt from native code (token 0x06000046, RVA 0x5767DE0)
			string text;
			if (PunCockpit.Instance.debug) {
				if (regionHandler == null) {
					text = null;
				} else {
					text = regionHandler.ToString();
				}
				UnityEngine.Debug.Log("PunCockpit:OnRegionListReceived: " + text);
			}
			if (!_regionPingProcessActive) return;
			RegionListLoadingFeedback.text = "Pinging Regions...";
			_regionPingProcessActive = false;
			regionHandler.PingMinimumOfRegions(new Action<RegionHandler>(OnRegionsPinged), null);
		}

		private void OnRegionsPinged(RegionHandler regionHandler)
		{
			// Rebuilt from native code (token 0x06000047, RVA 0x5767F78)
			var enabledRegions = regionHandler.EnabledRegions;
			RegionsList = System.Linq.Enumerable.ToList<Photon.Realtime.Region>(System.Linq.Enumerable.OrderBy<Photon.Realtime.Region, int>(enabledRegions, x => x.Ping));
		}

		public void CloseRegionListView()
		{
			// Rebuilt from native code (token 0x06000048, RVA 0x57680B8)
			RegionsList = null;
			if (_lbc != null) {
				_lbc.Disconnect();
				_lbc = null;
			}
			_regionPingProcessActive = false;
			RegionListView.ResetList();
			ModalWindow.gameObject.SetActive(false);
		}

		public void LoadLevel(string level)
		{
			// Rebuilt from native code (token 0x06000049, RVA 0x5768328)
			if (debug) {
				UnityEngine.Debug.Log("PunCockpit:LoadLevel(" + level + ")");
			}
			PhotonNetwork.LoadLevel(level);
		}

		public void SetRoomCustomProperty(string value)
		{
			// Rebuilt from native code (token 0x0600004A, RVA 0x5768400)
			if (debug) {
				UnityEngine.Debug.Log("PunCockpit:SetRoomCustomProperty() c0 = " + value);
			}
			var currentRoom = PhotonNetwork.CurrentRoom;
			var hashtable = new ExitGames.Client.Photon.Hashtable();
			hashtable.Add("C0", value);
			currentRoom.SetCustomProperties(hashtable, null, null);
		}

		public void JoinRoom(string roomName)
		{
			// Rebuilt from native code (token 0x0600004B, RVA 0x5768550)
			RoomListManager.ResetList();
			LobbyPanel.gameObject.SetActive(false);
			ConnectingLabel.SetActive(true);
			roomNameToEnter = roomName;
			PhotonNetwork.JoinRoom(roomName, null);
		}

		public void CreateRoom()
		{
			// Rebuilt from native code (token 0x0600004C, RVA 0x576880C)
			CreateRoom(null, null, LobbyType.Default, null);
		}

		public void CreateRoom(string roomName, string lobbyName = "MyLobby", LobbyType lobbyType = LobbyType.SqlLobby, string[] expectedUsers = null)
		{
			// Rebuilt from native code (token 0x0600004D, RVA 0x5768820)
			string text;
			if (debug) {
				var array = new string[8];
				array[0] = "PunCockpit:CreateRoom roomName:";
				array[1] = roomName;
				array[2] = " lobbyName:";
				array[3] = lobbyName;
				array[4] = " lobbyType:";
				array[5] = ((LobbyType)lobbyType).ToString();
				array[6] = " expectedUsers:";
				if (expectedUsers == null) {
					text = "null";
				} else {
					text = Photon.Realtime.Extensions.ToStringFull(expectedUsers);
				}
				array[7] = text;
				UnityEngine.Debug.Log(string.Concat(array));
			}
			RoomListManager.ResetList();
			LobbyPanel.gameObject.SetActive(false);
			ConnectingLabel.SetActive(true);
			var roomOptions = GetRoomOptions();
			string text2;
			if (debug) {
				if (roomOptions == null) {
					text2 = null;
				} else {
					text2 = roomOptions.ToString();
				}
				UnityEngine.Debug.Log("PunCockpit:Room options  <" + text2 + ">");
			}
			bool room = PhotonNetwork.CreateRoom(roomName, roomOptions, new TypedLobby(lobbyName, lobbyType), expectedUsers);
			if (!debug) return;
			UnityEngine.Debug.Log("PunCockpit:CreateRoom() -> " + room.ToString());
		}

		public void JoinRandomRoom()
		{
			// Rebuilt from native code (token 0x0600004E, RVA 0x5768E04)
			PhotonNetwork.JoinRandomRoom();
		}

		public void LeaveRoom()
		{
			// Rebuilt from native code (token 0x0600004F, RVA 0x5768E54)
			PlayerListManager.ResetList();
			GamePanel.gameObject.SetActive(false);
			ConnectingLabel.SetActive(true);
			PhotonNetwork.LeaveRoom(true);
		}

		public void Connect()
		{
			// Rebuilt from native code (token 0x06000050, RVA 0x5766E10)
			ConnectionPanel.gameObject.SetActive(false);
			AdvancedConnectionPanel.gameObject.SetActive(false);
			PhotonNetwork.AuthValues = new Photon.Realtime.AuthenticationValues();
			PhotonNetwork.AuthValues.UserId = UserId;
			ConnectingLabel.SetActive(true);
			PhotonNetwork.ConnectUsingSettings();
		}

		public void ReConnect()
		{
			// Rebuilt from native code (token 0x06000051, RVA 0x57690F0)
			ConnectionPanel.gameObject.SetActive(false);
			AdvancedConnectionPanel.gameObject.SetActive(false);
			PhotonNetwork.AuthValues = new Photon.Realtime.AuthenticationValues();
			PhotonNetwork.AuthValues.UserId = UserId;
			ConnectingLabel.SetActive(true);
			PhotonNetwork.Reconnect();
		}

		public void ReconnectAndRejoin()
		{
			// Rebuilt from native code (token 0x06000052, RVA 0x57691E8)
			ConnectionPanel.gameObject.SetActive(false);
			AdvancedConnectionPanel.gameObject.SetActive(false);
			PhotonNetwork.AuthValues = new Photon.Realtime.AuthenticationValues();
			PhotonNetwork.AuthValues.UserId = UserId;
			ConnectingLabel.SetActive(true);
			PhotonNetwork.ReconnectAndRejoin();
		}

		public void ConnectToBestCloudServer()
		{
			// Rebuilt from native code (token 0x06000053, RVA 0x57692E0)
			PhotonNetwork.NetworkingClient.AppId = PhotonNetwork.PhotonServerSettings.AppSettings.AppIdRealtime;
			ConnectionPanel.gameObject.SetActive(false);
			AdvancedConnectionPanel.gameObject.SetActive(false);
			PhotonNetwork.AuthValues = new Photon.Realtime.AuthenticationValues();
			PhotonNetwork.AuthValues.UserId = UserId;
			ConnectingLabel.SetActive(true);
			if (ResetBestRegionCodeInPreferences) {
				ServerSettings.ResetBestRegionCodeInPreferences();
			}
			PhotonNetwork.ConnectToBestCloudServer();
			if (GameVersionOverride == string.Empty) return;
			PhotonNetwork.GameVersion = GameVersionOverride;
		}

		public void ConnectToRegion(string region)
		{
			// Rebuilt from native code (token 0x06000054, RVA 0x576947C)
			if (debug) {
				UnityEngine.Debug.Log("PunCockpit:ConnectToRegion(" + region + ")");
			}
			PhotonNetwork.NetworkingClient.AppId = PhotonNetwork.PhotonServerSettings.AppSettings.AppIdRealtime;
			ConnectionPanel.gameObject.SetActive(false);
			AdvancedConnectionPanel.gameObject.SetActive(false);
			PhotonNetwork.AuthValues = new Photon.Realtime.AuthenticationValues();
			PhotonNetwork.AuthValues.UserId = UserId;
			ConnectingLabel.SetActive(true);
			var flag = PhotonNetwork.ConnectToRegion(region);
			if (GameVersionOverride != string.Empty) {
				PhotonNetwork.GameVersion = GameVersionOverride;
			}
			if (!debug) return;
			UnityEngine.Debug.Log("PunCockpit:ConnectToRegion(" + region + ") ->" + flag.ToString());
		}

		public void ConnectOffline()
		{
			// Rebuilt from native code (token 0x06000055, RVA 0x5769710)
			if (debug) {
				UnityEngine.Debug.Log("PunCockpit:ConnectOffline()");
			}
			PhotonNetwork.OfflineMode = true;
		}

		public void JoinLobby()
		{
			// Rebuilt from native code (token 0x06000056, RVA 0x57697B4)
			if (debug) {
				UnityEngine.Debug.Log("PunCockpit:JoinLobby()");
			}
			if (!PhotonNetwork.JoinLobby()) {
				UnityEngine.Debug.LogError("PunCockpit: Could not joinLobby");
			}
		}

		public void Disconnect()
		{
			// Rebuilt from native code (token 0x06000057, RVA 0x5769894)
			if (debug) {
				UnityEngine.Debug.Log("PunCockpit:Disconnect()");
			}
			PhotonNetwork.Disconnect();
		}

		public void OpenDashboard()
		{
			// Rebuilt from native code (token 0x06000058, RVA 0x5769934)
			UnityEngine.Application.OpenURL("https://dashboard.photonengine.com");
		}

		public void OnDropdownConnectAs(int dropdownIndex)
		{
			// Rebuilt from native code (token 0x06000059, RVA 0x576999C)
			if (debug) {
				UnityEngine.Debug.Log("PunCockpit:OnDropdownConnectAs(" + dropdownIndex.ToString() + ")");
			}
			UserId = FriendsList[dropdownIndex].UserId;
			PlayerPrefs.SetString("PunUserId", UserId);
			StartCoroutine(OnDropdownConnectAs_CB());
		}

		[IteratorStateMachine(typeof(_003COnDropdownConnectAs_CB_003Ed__99))]
		private IEnumerator OnDropdownConnectAs_CB()
		{
			// Rebuilt from native code (token 0x0600005A, RVA 0x5769ADC)
			// Iterator rebuilt from _OnDropdownConnectAs_CB_d__99.MoveNext.
			yield return new WaitForSeconds(0.2f);
			this.Connect();
		}

		public void OnLobbyToolsViewTabChanged(string tabId)
		{
			// Rebuilt from native code (token 0x0600005B, RVA 0x5769B70)

		}

		public void OnSelectPlayer()
		{
			// Rebuilt from native code (token 0x0600005C, RVA 0x5769B74)

		}

		public override void OnConnected()
		{
			// Rebuilt from native code (token 0x0600005D, RVA 0x5769B78)
			if (debug) {
				UnityEngine.Debug.Log("PunCockpit:OnConnected()");
			}
			ConnectingLabel.SetActive(false);
			UserIdText.text = "UserId:" + UserId + " Nickname:" + PhotonNetwork.NickName;
		}

		public override void OnDisconnected(DisconnectCause cause)
		{
			// Rebuilt from native code (token 0x0600005E, RVA 0x5769CA0)
			if (debug) {
				UnityEngine.Debug.Log("PunCockpit:OnDisconnected(" + ((DisconnectCause)cause).ToString() + ")");
			}
			ConnectingLabel.SetActive(false);
			UserIdText.text = string.Empty;
			StateText.text = string.Empty;
			GamePanel.gameObject.SetActive(false);
			LobbyPanel.gameObject.SetActive(false);
			ConnectionPanel.gameObject.SetActive(true);
		}

		public override void OnConnectedToMaster()
		{
			// Rebuilt from native code (token 0x0600005F, RVA 0x5769E5C)
			if (debug) {
				UnityEngine.Debug.Log("PunCockpit:OnConnectedToMaster()");
			}
			StateText.text = "Connected to Master" + (!PhotonNetwork.OfflineMode ? "" : " <Color=Red><b>Offline</b></color>");
			SetUpLobbyGenericUI();
		}

		public override void OnJoinedLobby()
		{
			// Rebuilt from native code (token 0x06000060, RVA 0x576A210)
			StateText.text = "Connected to Lobby";
			if (debug) {
				UnityEngine.Debug.Log("PunCockpit:OnJoinedLobby()");
			}
			SetUpLobbyGenericUI();
		}

		private void SetUpLobbyGenericUI()
		{
			// Rebuilt from native code (token 0x06000061, RVA 0x5769FC0)
			ConnectingLabel.gameObject.SetActive(false);
			AdvancedConnectionPanel.gameObject.SetActive(false);
			LobbyPanel.gameObject.SetActive(true);
			RoomListManager.OnJoinedLobbyCallBack();
			FriendListManager.SetFriendDetails(FriendsList);
			bool num;
			if (!PhotonNetwork.InLobby) {
				num = !PhotonNetwork.OfflineMode;
			} else {
				num = false;
			}
			JoinLobbyButton.interactable = num;
			RoomListManager.gameObject.SetActive(!PhotonNetwork.OfflineMode);
			FriendListManager.gameObject.SetActive(!PhotonNetwork.OfflineMode);
			RoomListMatchMakingForm.SetActive(!PhotonNetwork.InLobby);
		}

		public override void OnRoomPropertiesUpdate(ExitGames.Client.Photon.Hashtable propertiesThatChanged)
		{
			// Rebuilt from native code (token 0x06000062, RVA 0x576A5FC)
			if (debug) {
				UnityEngine.Debug.Log("PunCockpit:OnRoomPropertiesUpdate() " + Photon.Realtime.Extensions.ToStringFull(propertiesThatChanged));
			}
			if (!propertiesThatChanged.ContainsKey("C0")) return;
			RoomCustomPropertyInputfield.text = propertiesThatChanged["C0"].ToString();
		}

		public override void OnLeftLobby()
		{
			// Rebuilt from native code (token 0x06000063, RVA 0x576A754)
			if (debug) {
				UnityEngine.Debug.Log("PunCockpit:OnLeftLobby()");
			}
			RoomListManager.ResetList();
			LobbyPanel.gameObject.SetActive(false);
		}

		public override void OnCreateRoomFailed(short returnCode, string message)
		{
			// Rebuilt from native code (token 0x06000064, RVA 0x576A7F8)
			if (!debug) return;
			UnityEngine.Debug.Log("PunCockpit:OnCreateRoomFailed(" + returnCode.ToString() + "," + message + ")");
		}

		public override void OnJoinRandomFailed(short returnCode, string message)
		{
			// Rebuilt from native code (token 0x06000065, RVA 0x576A990)
			if (!debug) return;
			UnityEngine.Debug.Log("PunCockpit:OnJoinRandomFailed(" + returnCode.ToString() + "," + message + ")");
		}

		public override void OnJoinedRoom()
		{
			// Rebuilt from native code (token 0x06000066, RVA 0x576AB28)
			StateText.text = "Connected to GameServer " + (!PhotonNetwork.OfflineMode ? "" : " <Color=Red><b>Offline</b></color>");
			if (debug) {
				UnityEngine.Debug.Log("PunCockpit:OnJoinedRoom()");
			}
			ConnectingLabel.gameObject.SetActive(false);
			PlayerListManager.ResetList();
			GamePanel.gameObject.SetActive(true);
			PlayerDetailsManager.SetPlayerTarget(PhotonNetwork.LocalPlayer);
		}

		public override void OnJoinRoomFailed(short returnCode, string message)
		{
			// Rebuilt from native code (token 0x06000067, RVA 0x576B0D4)
			if (0x7FED != (ushort)returnCode) return;
			if (!String.IsNullOrEmpty(roomNameToEnter)) {
				PhotonNetwork.RejoinRoom(roomNameToEnter);
				roomNameToEnter = null;
			}
		}

		public override void OnLeftRoom()
		{
			// Rebuilt from native code (token 0x06000068, RVA 0x576B16C)
			if (debug) {
				UnityEngine.Debug.Log("PunCockpit:OnLeftRoom()");
			}
			GamePanel.gameObject.SetActive(false);
			if (!PhotonNetwork.OfflineMode) return;
			ConnectingLabel.gameObject.SetActive(false);
			ConnectionPanel.gameObject.SetActive(true);
		}

		private RoomOptions GetRoomOptions()
		{
			return null;
		}

		public PunCockpit()
		{
			// Rebuilt from native code (token 0x0600006A, RVA 0x576B2B4)
			GameVersionOverride = string.Empty;
			MaxPlayers = 4;
			Plugins = "";
			PublishUserId = true; IsVisible = true; IsOpen = true; CleanupCacheOnLeave = true;
			var friendDetailArray = new FriendListView.FriendDetail[3];
			var friendDetail = new FriendListView.FriendDetail("Joe", "Joe");
			friendDetailArray[0] = friendDetail;
			var friendDetail2 = new FriendListView.FriendDetail("Jane", "Jane");
			friendDetailArray[1] = friendDetail2;
			var friendDetail3 = new FriendListView.FriendDetail("Bob", "Bob");
			friendDetailArray[2] = friendDetail3;
			FriendsList = friendDetailArray;
		}

		static PunCockpit()
		{
			// Rebuilt from native code (token 0x0600006B, RVA 0x576B514)
			PunCockpit.EmbeddedGameTitle = "";
		}
	}
}
