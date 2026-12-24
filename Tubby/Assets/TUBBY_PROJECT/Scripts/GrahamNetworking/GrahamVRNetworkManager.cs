using System;
using System.Collections;
using System.Collections.Generic;
using ExitGames.Client.Photon;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

namespace GrahamVR.Networking
{
	public class GrahamVRNetworkManager : MonoBehaviourPunCallbacks
	{
		[Header("Player (local rig transforms the network player copies)")]
		public Transform Head;

		public Transform LeftHand;

		public Transform RightHand;

		public Color Colour;

		public List<SkinnedMeshRenderer> OfflineColourObjects;

		[Header("Networking")]
		public string Region;

		public string DefaultQueue;

		public int DefaultRoomLimit;

		public const int MainRoomLimit = 20;

		public const string BtmQueue = "BTM";

		public bool ConnectOnStart;

		public bool JoinRoomOnConnect;

		[NonSerialized]
		public GrahamVRNetworkPlayer LocalPlayer;

		[NonSerialized]
		public readonly List<GrahamVRNetworkPlayer> Players;

		private static readonly int ColourId;

		private static readonly int BaseColourId;

		private static readonly int ColourMapId;

		private MaterialPropertyBlock offlineBlock;

		private RoomOptions options;

		private bool hasJoinedRoomOnConnect;

		private bool hasEverJoinedRoom;

		private static string pendingRoomCode;

		private static bool pendingPublicRoom;

		private float nextColourSend;

		private const int MaxReconnectTries = 5;

		private static string lastRoomName;

		private static string rejoinRoomName;

		private int reconnectTries;

		private Coroutine reconnect;

		public static GrahamVRNetworkManager Manager { get; private set; }

		public static GrahamVRNetworkManager Instance
		{
			get
			{
				// Rebuilt from native code (token 0x060009A7, RVA 0x2FAD458)
				return GrahamVRNetworkManager.Manager;
			}
		}

		public GrahamVRCosmeticsData Cosmetics { get; private set; }

		public ConnectionState State { get; private set; }

		public string CurrentUsername
		{
			get
			{
				// Rebuilt from native code (token 0x060009B3, RVA 0x2FAEB1C)
				return PlayerPrefs.GetString("Username");
			}
		}

		public static string LocalPlayerName
		{
			get
			{
				// Rebuilt from native code (token 0x060009B4, RVA 0x2FAEB60)
				string string2;
				var instance = GrahamVRMetaAuth.Instance;
				if (instance == null || String.IsNullOrEmpty(instance.MetaDisplayName)) {
					if (instance == null || String.IsNullOrEmpty(instance.MetaUserName)) {
						string2 = PlayerPrefs.GetString("Username", "Player");
					} else {
						string2 = instance.MetaUserName;
					}
				} else {
					string2 = instance.MetaDisplayName;
				}
				var text = (string2 == null ? "" : string2).Trim();
				if ((text.Length == 0 ? "Player" : text).Length < 25) {
					return (text.Length == 0 ? "Player" : text);
				}
				return (text.Length == 0 ? "Player" : text).Substring(0, 24);
			}
		}

		public static string LocalAvatarUrl
		{
			get
			{
				// Rebuilt from native code (token 0x060009B5, RVA 0x2FAECF4)
				string metaSmallImageUrl;
				var instance = GrahamVRMetaAuth.Instance;
				if (instance != null) {
					if (!String.IsNullOrEmpty(instance.MetaSmallImageUrl)) {
						metaSmallImageUrl = instance.MetaSmallImageUrl;
					} else {
						metaSmallImageUrl = (instance.MetaImageUrl == null ? "" : instance.MetaImageUrl);
					}
				} else {
					metaSmallImageUrl = "";
				}
				return metaSmallImageUrl;
			}
		}

		public static bool HasSecureLogin
		{
			get
			{
				// Rebuilt from native code (token 0x060009CB, RVA 0x2FAE0D0)
				bool flag;
				if (PhotonNetwork.AuthValues == null) {
					flag = false;
				} else {
					flag = PhotonNetwork.AuthValues.AuthType == Photon.Realtime.CustomAuthenticationType.Custom;
				}
				return flag;
			}
		}

		public static event Action<string> OnQueueChanged;

		private void Awake()
		{
			// Rebuilt from native code (token 0x060009AE, RVA 0x2FAD6E8)
			if (GrahamVRNetworkManager.Manager != null) {
				if (GrahamVRNetworkManager.Manager != this) {
					UnityEngine.Debug.LogError("[Graham Networking] There can only be one GrahamNetworkManager in a scene.");
					Destroy(this.gameObject);
					return;
				}
			}
			GrahamVRNetworkManager.Manager = this;
			int num;
			if (DefaultQueue != "BTM") {
				num = 20;
			} else {
				num = (System.Math.Min(DefaultRoomLimit, 20) > 2 ? System.Math.Min(DefaultRoomLimit, 20) : 2);
			}
			DefaultRoomLimit = num;
			int num2;
			if (String.IsNullOrEmpty(PlayerPrefs.GetString("Username"))) {
				num2 = UnityEngine.Random.Range(1000, 0x270F);
				PlayerPrefs.SetString("Username", "TUBBY" + num2.ToString());
			}
			if (!String.IsNullOrEmpty(PlayerPrefs.GetString("Colour"))) {
				Colour = JsonUtility.FromJson<Color>(PlayerPrefs.GetString("Colour"));
			}
			var string2 = PlayerPrefs.GetString("Cosmetics");
			GrahamVRCosmeticsData grahamVRCosmeticsData;
			if (!String.IsNullOrEmpty(string2)) {
				if (string2.TrimStart().StartsWith("{")) {
					try {
						var grahamVRCosmeticsData2 = JsonUtility.FromJson<GrahamVRCosmeticsData>(string2);
						if (grahamVRCosmeticsData2 != null) {
							grahamVRCosmeticsData = grahamVRCosmeticsData2;
						} else {
							grahamVRCosmeticsData = new GrahamVRCosmeticsData();
						}
						Cosmetics = grahamVRCosmeticsData;
					} catch {
						Cosmetics = new GrahamVRCosmeticsData();
					}
				}
			}
			if (Cosmetics == null) return;
			if (GrahamVRAntennaColour.Fits(Cosmetics.Head, Colour, Cosmetics.Skin)) return;
			Cosmetics.Head = "";
		}

		private void Start()
		{
			// Rebuilt from native code (token 0x060009AF, RVA 0x2FADC1C)
			ApplyOfflineColour(Colour);
			if (!ConnectOnStart) return;
			if (!GrahamVRNetworkManager.HasSecureLogin) return;
			if (PhotonNetwork.IsConnectedAndReady) {
				if (!PhotonNetwork.InRoom) {
					if (!(PhotonNetwork.NetworkClientState != ClientState.ConnectedToMasterServer || !JoinRoomOnConnect)) {
						State = GrahamVR.Networking.ConnectionState.Connected;
						hasJoinedRoomOnConnect = true;
						GrahamVRNetworkManager.JoinRandomRoom(DefaultQueue, DefaultRoomLimit); return;
					}
				}
			}
			GrahamVRNetworkManager.Connect();
		}

		private void OnDestroy()
		{
			// Rebuilt from native code (token 0x060009B0, RVA 0x2FAE7F4)
			if (IsInvoking("SendColour")) {
				SendColour();
			}
			if (GrahamVRNetworkManager.Manager != this) return;
			GrahamVRNetworkManager.Manager = null;
		}

		public static bool Connect()
		{
			// Rebuilt from native code (token 0x060009B1, RVA 0x2FAE4A0)
			bool flag;
			if (GrahamVRNetworkManager.Manager != null) {
				if (PhotonNetwork.IsConnected) {
					flag = true;
					return flag;
				}
				if (!GrahamVRNetworkManager.HasSecureLogin) {
					UnityEngine.Debug.Log("[Graham Networking] Waiting for secure login before connecting.");
				} else {
					var appSettings = PhotonNetwork.PhotonServerSettings.AppSettings;
					if (String.IsNullOrEmpty(appSettings.AppIdRealtime)) {
						UnityEngine.Debug.LogError("[Graham Networking] No Photon App Id. Put it in Window > Photon Unity Networking > Highlight Server Settings.");
					}
					if (String.IsNullOrEmpty(GrahamVRNetworkManager.Manager.Region)) {
						GrahamVRNetworkManager.Manager.State = GrahamVR.Networking.ConnectionState.Connecting;
						PhotonNetwork.ConnectUsingSettings();
						UnityEngine.Debug.Log("[Graham Networking] Connecting...");
						flag = true;
					} else {
						appSettings.FixedRegion = GrahamVRNetworkManager.Manager.Region;
						GrahamVRNetworkManager.Manager.State = GrahamVR.Networking.ConnectionState.Connecting;
						PhotonNetwork.ConnectUsingSettings();
						UnityEngine.Debug.Log("[Graham Networking] Connecting...");
						flag = true;
					}
					return flag;
				}
			} else {
				UnityEngine.Debug.LogError("[Graham Networking] Connect() called before the manager was ready.");
			}
			flag = false;
			return flag;
		}

		public void Disconnect()
		{
			// Rebuilt from native code (token 0x060009B2, RVA 0x2FAEACC)
			PhotonNetwork.Disconnect();
		}

		public static void SyncLocalName()
		{
			// Rebuilt from native code (token 0x060009B6, RVA 0x2FAEDD4)
			if (!PhotonNetwork.IsConnected) return;
			if (PhotonNetwork.LocalPlayer == null) return;
			var localPlayerName = GrahamVRNetworkManager.LocalPlayerName;
			var localAvatarUrl = GrahamVRNetworkManager.LocalAvatarUrl;
			object obj;
			bool flag;
			object obj2 = default;
			if (!PhotonNetwork.LocalPlayer.CustomProperties.TryGetValue("Avatar", out obj2)) {
				flag = false;
			} else {
				if (obj2 == null) {
					obj = null;
				} else {
					obj = (obj2.GetType() == typeof(string) ? obj2 : null);
				}
				flag = obj == localAvatarUrl;
			}
			if (flag & (PhotonNetwork.LocalPlayer.NickName == localPlayerName)) return;
			PhotonNetwork.LocalPlayer.NickName = localPlayerName;
			if (!flag) {
				var localPlayer = PhotonNetwork.LocalPlayer;
				var hashtable = new ExitGames.Client.Photon.Hashtable();
				hashtable["Avatar"] = localAvatarUrl;
				localPlayer.SetCustomProperties(hashtable, null, null);
			}
			if (!PhotonNetwork.InRoom) return;
			GrahamVRNetworkManager.RefreshLocal();
		}

		public static void SetUsername(string name)
		{
			// Rebuilt from native code (token 0x060009B7, RVA 0x2FAF21C)
			PlayerPrefs.SetString("Username", name);
			PlayerPrefs.Save();
			GrahamVRNetworkManager.SyncLocalName();
		}

		public static void SetColour(Color colour)
		{
			// Rebuilt from native code (token 0x060009B8, RVA 0x2FAF2A0)
			GrahamVRNetworkManager.Manager.Colour.r = colour.r; GrahamVRNetworkManager.Manager.Colour.g = colour.g;
			GrahamVRNetworkManager.Manager.Colour.b = colour.b; GrahamVRNetworkManager.Manager.Colour.a = colour.a;
			if (GrahamVRNetworkManager.Manager.Cosmetics != null) {
				if (!GrahamVRAntennaColour.Fits(GrahamVRNetworkManager.Manager.Cosmetics.Head, colour, GrahamVRNetworkManager.Manager.Cosmetics.Skin)) {
					GrahamVRNetworkManager.Manager.Cosmetics.Head = "";
					GrahamVRNetworkManager.SaveAndSendCosmetics();
				}
			}
			PlayerPrefs.SetString("Colour", JsonUtility.ToJson((object)colour));
			GrahamVRNetworkManager.Manager.ApplyOfflineColour(colour);
			if (GrahamVRNetworkManager.Manager.IsInvoking("SendColour")) return;
			var time = Time.time;
			GrahamVRNetworkManager.Manager.Invoke("SendColour", (GrahamVRNetworkManager.Manager.nextColourSend - time < 0 ? 0 : GrahamVRNetworkManager.Manager.nextColourSend - time));
		}

		private void SendColour()
		{
			// Rebuilt from native code (token 0x060009B9, RVA 0x2FAE950)
			nextColourSend = Time.time + 0.2f;
			PlayerPrefs.Save();
			if (!PhotonNetwork.IsConnected) return;
			var localPlayer = PhotonNetwork.LocalPlayer;
			var hashtable = new ExitGames.Client.Photon.Hashtable();
			hashtable["Colour"] = JsonUtility.ToJson((object)Colour);
			localPlayer.SetCustomProperties(hashtable, null, null);
			GrahamVRNetworkManager.RefreshLocal();
		}

		public static void SetCosmetics(GrahamVRCosmeticsData cosmetics)
		{
			// Rebuilt from native code (token 0x060009BA, RVA 0x2FAF830)
			GrahamVRCosmeticsData grahamVRCosmeticsData;
			var manager = GrahamVRNetworkManager.Manager;
			if (cosmetics != null) {
				grahamVRCosmeticsData = cosmetics;
			} else {
				grahamVRCosmeticsData = new GrahamVRCosmeticsData();
			}
			manager.Cosmetics = grahamVRCosmeticsData;
			GrahamVRNetworkManager.SaveAndSendCosmetics();
		}

		public static void SetCosmetic(CosmeticType type, string cosmeticId)
		{
			// Rebuilt from native code (token 0x060009BB, RVA 0x2FAF910)
			string text;
			if (type == CosmeticType.Skin) {
				if (GrahamVRNetworkManager.Manager.Cosmetics != null) {
					if (!GrahamVRAntennaColour.Fits(GrahamVRNetworkManager.Manager.Cosmetics.Head, GrahamVRNetworkManager.Manager.Colour, cosmeticId)) {
						GrahamVRNetworkManager.Manager.Cosmetics.Head = "";
					}
				}
			} else if (type == CosmeticType.Head) {
				if (GrahamVRAntennaColour.MyProblem(cosmeticId) != null) {
					var flag = GrahamVRAntennaColour.PlainFur(GrahamVRNetworkManager.Manager.Cosmetics.Skin);
					var local = (flag ? "WRONG FUR COLOUR" : "TAKE OFF YOUR SKIN");
					if (!flag) {
						text = "Antennas only go with normal fur";
					} else {
						text = "This antenna needs " + GrahamVRAntennaColour.Needs(cosmeticId) + " fur";
					}
					GrahamVRPurchaseNotice.Show(local, text, GrahamVRPurchaseNotice.Kind.Info, default(Nullable<Vector3>));
					return;
				}
			}
			GrahamVRNetworkManager.Manager.Cosmetics.Set(type, cosmeticId);
			GrahamVRNetworkManager.SaveAndSendCosmetics();
		}

		public static void SetCosmetic(string slotName, string cosmeticId)
		{
			// Rebuilt from native code (token 0x060009BC, RVA 0x2FAFC84)
			CosmeticType cosmeticType = default;
			if (!String.IsNullOrEmpty(slotName)) {
				if (!Char.IsDigit(slotName[0])) {
					if (Enum.TryParse<CosmeticType>(slotName, true, out cosmeticType)) {
						if (Enum.IsDefined(typeof(CosmeticType), (object)cosmeticType)) {
							GrahamVRNetworkManager.SetCosmetic(cosmeticType, cosmeticId);
							return;
						}
					}
				}
			}
			UnityEngine.Debug.LogWarning("[Graham Networking] Unknown cosmetic slot \"" + slotName + "\".");
		}

		private static void SaveAndSendCosmetics()
		{
			// Rebuilt from native code (token 0x060009BD, RVA 0x2FAF6B0)
			var text = JsonUtility.ToJson(GrahamVRNetworkManager.Manager.Cosmetics);
			PlayerPrefs.SetString("Cosmetics", text);
			PlayerPrefs.Save();
			if (!PhotonNetwork.IsConnected) return;
			var customProperties = PhotonNetwork.LocalPlayer.CustomProperties;
			customProperties["Cosmetics"] = text;
			PhotonNetwork.LocalPlayer.SetCustomProperties(customProperties, null, null);
			GrahamVRNetworkManager.RefreshLocal();
		}

		private static void RefreshLocal()
		{
			// Rebuilt from native code (token 0x060009BE, RVA 0x2FAF044)
			if (!PhotonNetwork.InRoom) return;
			if (GrahamVRNetworkManager.Manager == null) return;
			if (GrahamVRNetworkManager.Manager.LocalPlayer == null) return;
			GrahamVRNetworkManager.Manager.LocalPlayer.RefreshPlayerValues();
		}

		public void ApplyOfflineColour(Color colour)
		{
			// Rebuilt from native code (token 0x060009BF, RVA 0x2FADD58)
			if (OfflineColourObjects == null) return;
			if (offlineBlock == null) {
				offlineBlock = new MaterialPropertyBlock();
			}
			offlineBlock.SetColor(GrahamVRNetworkManager.ColourId, colour);
			offlineBlock.SetColor(GrahamVRNetworkManager.BaseColourId, colour);
			foreach (var current in OfflineColourObjects) {
				if (current == null) {
					continue;
				}
				var sharedMaterials = current.sharedMaterials;
				if (sharedMaterials.Length < 1) {
					continue;
				}
				var local = 0;
				var num = sharedMaterials.Length & 0xFFFFFFFF;
				while (true) {
					if (sharedMaterials[local] != null) {
						if (sharedMaterials[local].HasProperty(GrahamVRNetworkManager.ColourMapId)) {
							current.SetPropertyBlock(offlineBlock, local);
						}
					}
					if (local + 1 < (int)sharedMaterials.Length) {
						local++;
						num = sharedMaterials.Length;
						continue;
					}
					break;
				}
			}
		}

		public static void JoinRandomRoom(string queue)
		{
			// Rebuilt from native code (token 0x060009C0, RVA 0x2FAFF60)
			GrahamVRNetworkManager.JoinRandomRoom(queue, GrahamVRNetworkManager.Manager.DefaultRoomLimit);
		}

		public static void JoinRandomRoom(string queue, int maxPlayers)
		{
			// Rebuilt from native code (token 0x060009C1, RVA 0x2FAE154)
			Manager.State = ConnectionState.JoiningRoom;
			ExitGames.Client.Photon.Hashtable props = new ExitGames.Client.Photon.Hashtable();
			props.Add("queue", queue);
			props.Add("version", Application.version);
			int limit = Math.Max(Math.Min(maxPlayers, MainRoomLimit), 1);
			Manager.options = new RoomOptions {
				CustomRoomProperties = props,
				IsVisible = true,
				IsOpen = true,
				MaxPlayers = limit,
				PublishUserId = true,
				CustomRoomPropertiesForLobby = new string[] { "queue", "version" }
			};
			PhotonNetwork.JoinRandomRoom(props, limit, MatchmakingMode.RandomMatching, null, null);
			Debug.Log("[Graham Networking] Joining a random '" + queue + "' room");
		}

		public static void JoinPrivateRoom(string roomId)
		{
			// Rebuilt from native code (token 0x060009C2, RVA 0x2FAFFFC)
			GrahamVRNetworkManager.JoinPrivateRoom(roomId, GrahamVRNetworkManager.Manager.DefaultRoomLimit);
		}

		public static void JoinPrivateRoom(string roomId, int maxPlayers)
		{
			// Rebuilt from native code (token 0x060009C3, RVA 0x2FB0098)
			PhotonNetwork.JoinOrCreateRoom(roomId, new RoomOptions {
				IsVisible = false,
				IsOpen = true,
				PublishUserId = true,
				MaxPlayers = Math.Max(Math.Min(maxPlayers, MainRoomLimit), 1)
			}, null);
			Debug.Log("[Graham Networking] Joining private room " + roomId);
		}

		public static void JoinRoomByCode(string roomCode)
		{
			// Rebuilt from native code (token 0x060009C4, RVA 0x2FB01BC)
			if (GrahamVRNetworkManager.Manager == null) return;
			if (!String.IsNullOrWhiteSpace(roomCode)) {
				var text = roomCode.Trim().ToUpperInvariant();
				GrahamVRNetworkManager.pendingPublicRoom = false;
				if (!PhotonNetwork.InRoom) {
					if (PhotonNetwork.NetworkClientState != ClientState.ConnectedToMasterServer) {
						GrahamVRNetworkManager.pendingRoomCode = text;
						if (PhotonNetwork.IsConnected) {
							return;
						}
						GrahamVRNetworkManager.Connect();
						return;
					}
					GrahamVRNetworkManager.pendingRoomCode = null;
					GrahamVRNetworkManager.Manager.State = GrahamVR.Networking.ConnectionState.JoiningRoom;
					GrahamVRNetworkManager.JoinPrivateRoom(text);
					return;
				}
				if (PhotonNetwork.CurrentRoom.Name == text) {
					return;
				}
				GrahamVRNetworkManager.pendingRoomCode = text;
				GrahamVRNetworkManager.Manager.State = GrahamVR.Networking.ConnectionState.JoiningRoom;
				PhotonNetwork.LeaveRoom(true);
			}
		}

		public static void JoinPublicRoom()
		{
			// Rebuilt from native code (token 0x060009C5, RVA 0x2FB04C4)
			if (GrahamVRNetworkManager.Manager != null) {
				GrahamVRNetworkManager.pendingRoomCode = null;
				if (!PhotonNetwork.InRoom) {
					if (PhotonNetwork.NetworkClientState != ClientState.ConnectedToMasterServer) {
						GrahamVRNetworkManager.pendingPublicRoom = true;
						if (PhotonNetwork.IsConnected) {
							return;
						}
						GrahamVRNetworkManager.Connect();
						return;
					}
					GrahamVRNetworkManager.pendingPublicRoom = false;
					GrahamVRNetworkManager.JoinRandomRoom(GrahamVRNetworkManager.Manager.DefaultQueue);
					return;
				}
				GrahamVRNetworkManager.pendingPublicRoom = true;
				GrahamVRNetworkManager.Manager.State = GrahamVR.Networking.ConnectionState.JoiningRoom;
				PhotonNetwork.LeaveRoom(true);
			}
		}

		public static void GoOffline()
		{
			// Rebuilt from native code (token 0x060009C6, RVA 0x2FB0750)
			GrahamVRNetworkManager.pendingRoomCode = null;
			GrahamVRNetworkManager.rejoinRoomName = null;
			GrahamVRNetworkManager.pendingPublicRoom = false;
			if (!PhotonNetwork.IsConnected) return;
			PhotonNetwork.Disconnect();
		}

		public override void OnConnectedToMaster()
		{
			// Rebuilt from native code (token 0x060009C7, RVA 0x2FB0818)
			State = GrahamVR.Networking.ConnectionState.Connected;
			UnityEngine.Debug.Log("[Graham Networking] Connected (" + PhotonNetwork.CloudRegion + ")");
			PhotonNetwork.LocalPlayer.NickName = GrahamVRNetworkManager.LocalPlayerName;
			var localPlayer = PhotonNetwork.LocalPlayer;
			var hashtable = new ExitGames.Client.Photon.Hashtable();
			hashtable["Colour"] = JsonUtility.ToJson((object)Colour);
			hashtable["Cosmetics"] = JsonUtility.ToJson(Cosmetics);
			hashtable["Avatar"] = GrahamVRNetworkManager.LocalAvatarUrl;
			localPlayer.SetCustomProperties(hashtable, null, null);
			if (!String.IsNullOrEmpty(GrahamVRNetworkManager.pendingRoomCode)) {
				var pendingRoomCode2 = GrahamVRNetworkManager.pendingRoomCode;
				GrahamVRNetworkManager.pendingRoomCode = null;
				GrahamVRNetworkManager.rejoinRoomName = null;
				State = GrahamVR.Networking.ConnectionState.JoiningRoom;
				GrahamVRNetworkManager.JoinPrivateRoom(pendingRoomCode2);
				return;
			}
			if (!String.IsNullOrEmpty(GrahamVRNetworkManager.rejoinRoomName)) {
				var rejoinRoomName2 = GrahamVRNetworkManager.rejoinRoomName;
				GrahamVRNetworkManager.rejoinRoomName = null;
				hasJoinedRoomOnConnect = true;
				State = GrahamVR.Networking.ConnectionState.JoiningRoom;
				UnityEngine.Debug.Log("[Graham Networking] Reconnected, going back to room " + rejoinRoomName2);
				PhotonNetwork.JoinRoom(rejoinRoomName2, null);
				return;
			}
			if (!GrahamVRNetworkManager.pendingPublicRoom) {
				if (!JoinRoomOnConnect || hasJoinedRoomOnConnect) {
					return;
				}
			}
			GrahamVRNetworkManager.pendingPublicRoom = false;
			hasJoinedRoomOnConnect = true;
			GrahamVRNetworkManager.JoinRandomRoom(DefaultQueue, DefaultRoomLimit);
		}

		public override void OnJoinedRoom()
		{
			// Rebuilt from native code (token 0x060009C8, RVA 0x2FB0C08)
			if (!String.IsNullOrEmpty(GrahamVRNetworkManager.pendingRoomCode)) {
				if (PhotonNetwork.CurrentRoom.Name != GrahamVRNetworkManager.pendingRoomCode) {
					PhotonNetwork.LeaveRoom(true);
					return;
				}
			}
			GrahamVRNetworkManager.pendingRoomCode = null;
			State = GrahamVR.Networking.ConnectionState.InRoom;
			hasEverJoinedRoom = true;
			GrahamVRNetworkManager.lastRoomName = PhotonNetwork.CurrentRoom.Name;
			reconnectTries = 0;
			UnityEngine.Debug.Log("[Graham Networking] Joined room " + PhotonNetwork.CurrentRoom.Name + " (" + PhotonNetwork.CurrentRoom.PlayerCount.ToString() + " players)");
			GrahamVRNetworkManager.OnQueueChanged?.Invoke(GrahamVRNetworkManager.GetCurrentQueue());
		}

		public override void OnJoinRandomFailed(short returnCode, string message)
		{
			// Rebuilt from native code (token 0x060009C9, RVA 0x2FB1010)
			var roomCode = CreateRoomCode();
			UnityEngine.Debug.Log("[Graham Networking] No open room, creating " + roomCode);
			PhotonNetwork.CreateRoom(roomCode, options, null, null);
		}

		public override void OnJoinRoomFailed(short returnCode, string message)
		{
			// Rebuilt from native code (token 0x060009CA, RVA 0x2FB11C8)
			UnityEngine.Debug.LogWarning("[Graham Networking] Join room failed (" + returnCode.ToString() + "): " + message);
			State = GrahamVR.Networking.ConnectionState.Connected;
			if (!JoinRoomOnConnect) return;
			GrahamVRNetworkManager.JoinRandomRoom(DefaultQueue, DefaultRoomLimit);
		}

		public override void OnCustomAuthenticationResponse(Dictionary<string, object> data)
		{
			// Rebuilt from native code (token 0x060009CC, RVA 0x2FB12DC)
			GrahamVRModPass.OnAuthResponse(data);
		}

		public override void OnCustomAuthenticationFailed(string debugMessage)
		{
			// Rebuilt from native code (token 0x060009CD, RVA 0x2FB1334)
			UnityEngine.Debug.LogWarning("[Graham Networking] Server refused login: " + debugMessage);
			if ((object)GrahamVRSecureLogin.Instance == null) return;
			GrahamVRSecureLogin.Instance.OnPhotonAuthFailed(debugMessage);
		}

		public override void OnDisconnected(DisconnectCause cause)
		{
			// Rebuilt from native code (token 0x060009CE, RVA 0x2FB1414)
			State = GrahamVR.Networking.ConnectionState.Disconnected;
			UnityEngine.Debug.Log("[Graham Networking] Disconnected: " + ((DisconnectCause)cause).ToString());
			if (!hasEverJoinedRoom) {
				hasJoinedRoomOnConnect = false;
			}
			GrahamVRNetworkManager.OnQueueChanged?.Invoke("");
			if (cause is not (DisconnectCause.ExceptionOnConnect or DisconnectCause.DnsExceptionOnConnect or DisconnectCause.Exception or DisconnectCause.SendException or DisconnectCause.ReceiveException or DisconnectCause.ServerTimeout or DisconnectCause.ClientTimeout or DisconnectCause.DisconnectByServerReasonUnknown)) return;
			if (!this.isActiveAndEnabled) return;
			if (reconnectTries > 4) return;
			if (reconnect != null) {
				StopCoroutine(reconnect);
			}
			reconnect = StartCoroutine(Reconnect());
		}

		private static bool Dropped(DisconnectCause cause)
		{
			// Rebuilt from native code (token 0x060009CF, RVA 0x2FB15E0)
			return (((ulong)cause < (ulong)11 ? 1 : 0) & (0x5F6 >> (int)cause)) != 0;
		}

		private IEnumerator Reconnect()
		{
			// Rebuilt from native code (token 0x060009D0, RVA 0x2FB15F8; MoveNext 0x2FB1B50)
			reconnectTries++;
			yield return new WaitForSecondsRealtime(Math.Min(reconnectTries * 2f, 8f));
			reconnect = null;
			if (PhotonNetwork.IsConnected || !HasSecureLogin) yield break;
			if (hasEverJoinedRoom && !String.IsNullOrEmpty(lastRoomName) && String.IsNullOrEmpty(pendingRoomCode)) {
				rejoinRoomName = lastRoomName;
			} else if (hasEverJoinedRoom) {
				pendingPublicRoom = true;
			}
			Debug.Log("[Graham Networking] Connection lost, reconnecting (try " + reconnectTries.ToString() + ")");
			Connect();
		}

		public override void OnRoomPropertiesUpdate(ExitGames.Client.Photon.Hashtable changed)
		{
			// Rebuilt from native code (token 0x060009D1, RVA 0x2FB168C)
			if (changed == null) return;
			if (!changed.ContainsKey("queue")) return;
			GrahamVRNetworkManager.OnQueueChanged?.Invoke(GrahamVRNetworkManager.GetCurrentQueue());
		}

		public string CreateRoomCode()
		{
			// Rebuilt from native code (token 0x060009D2, RVA 0x2FB10E8)
			const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
			char[] code = new char[5];
			for (int i = 0; i < code.Length; i++) {
				code[i] = chars[UnityEngine.Random.Range(0, chars.Length)];
			}
			return new string(code);
		}

		public GrahamVRNetworkPlayer GetPlayerByActorId(int actorId)
		{
			// Rebuilt from native code (token 0x060009D3, RVA 0x2FB1758)
			foreach (GrahamVRNetworkPlayer player in Players) {
				if (player != null && player.photonView.OwnerActorNr == actorId) {
					return player;
				}
			}
			return null;
		}

		public static string GetCurrentQueue()
		{
			// Rebuilt from native code (token 0x060009D4, RVA 0x2FB0F18)
			string text;
			object obj = default;
			if (PhotonNetwork.InRoom) {
				if (!(!PhotonNetwork.CurrentRoom.CustomProperties.TryGetValue("queue", out obj) || obj == null)) {
					if (obj.GetType() == typeof(string)) {
						text = (string)obj;
						return text;
					}
				}
			}
			text = "";
			return text;
		}

		public GrahamVRNetworkManager()
		{
			// Rebuilt from native code (token 0x060009D5, RVA 0x2FB1900)
			Colour = new Color(1f, 1f, 1f, 1f);
			Cosmetics = new GrahamVRCosmeticsData();
			OfflineColourObjects = new List<SkinnedMeshRenderer>();
			Region = "";
			DefaultQueue = "Default";
			DefaultRoomLimit = 10;
			ConnectOnStart = true; JoinRoomOnConnect = true;
			Players = new List<GrahamVRNetworkPlayer>();
		}

		static GrahamVRNetworkManager()
		{
			// Rebuilt from native code (token 0x060009D6, RVA 0x2FB1A7C)
			GrahamVRNetworkManager.ColourId = Shader.PropertyToID("_Color");
			GrahamVRNetworkManager.BaseColourId = Shader.PropertyToID("_BaseColor");
			GrahamVRNetworkManager.ColourMapId = Shader.PropertyToID("_ColorMap");
		}
	}
}
