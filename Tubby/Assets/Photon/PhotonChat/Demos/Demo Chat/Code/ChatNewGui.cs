using System.Collections.Generic;
using ExitGames.Client.Photon;
using UnityEngine;
using UnityEngine.UI;

namespace Photon.Chat.DemoChat
{
	public class ChatNewGui : MonoBehaviour, IChatClientListener
	{
		public string[] ChannelsToJoinOnConnect;

		public string[] FriendsList;

		public int HistoryLengthToFetch;

		private string selectedChannelName;

		public ChatClient chatClient;

		public GameObject ConnectingLabel;

		public RectTransform ChatPanel;

		public GameObject UserIdFormPanel;

		public InputField InputFieldChat;

		public Text CurrentChannelText;

		public Toggle ChannelToggleToInstantiate;

		public GameObject FriendListUiItemtoInstantiate;

		private readonly Dictionary<string, Toggle> channelToggles;

		private readonly Dictionary<string, FriendItem> friendListItemLUT;

		public bool ShowState;

		public GameObject Title;

		public Text StateText;

		public Text UserIdText;

		private static string HelpText;

		public int TestLength;

		private byte[] testBytes;

		public string UserName { get; set; }

		public void Start()
		{
			// Rebuilt from native code (token 0x06001707, RVA 0x30EBA14)
			Object.DontDestroyOnLoad(this.gameObject);
			UserIdText.text = "";
			StateText.text = "";
			StateText.gameObject.SetActive(true);
			UserIdText.gameObject.SetActive(true);
			Title.SetActive(true);
			ChatPanel.gameObject.SetActive(false);
			ConnectingLabel.SetActive(false);
			if (System.String.IsNullOrEmpty(UserName)) {
				var num = System.Environment.TickCount % 99;
				UserName = "user" + num.ToString();
			}
			UserIdFormPanel.gameObject.SetActive(true);
			if (!System.String.IsNullOrEmpty(ChatSettings.Instance.AppId)) return;
			Debug.LogError("You need to set the chat app ID in the PhotonServerSettings file in order to continue.");
		}

		public void Connect()
		{
			// Rebuilt from native code (token 0x06001708, RVA 0x30EBD8C)
			UserIdFormPanel.gameObject.SetActive(false);
			chatClient = new ChatClient(this, ConnectionProtocol.Udp);
			var chatClient2 = chatClient;
			chatClient2.UseBackgroundWorkerForSending = true;
			var flag = chatClient2.Connect(ChatSettings.Instance.AppId, "1.0", new Photon.Chat.AuthenticationValues(UserName));
			ChannelToggleToInstantiate.gameObject.SetActive(false);
			Debug.Log("Connecting as: " + UserName);
			ConnectingLabel.SetActive(true);
		}

		public void OnDestroy()
		{
			// Rebuilt from native code (token 0x06001709, RVA 0x30EBF34)
			if (chatClient == null) return;
			chatClient.Disconnect(ChatDisconnectCause.DisconnectByClientLogic);
		}

		public void OnApplicationQuit()
		{
			// Rebuilt from native code (token 0x0600170A, RVA 0x30EBF4C)
			if (chatClient == null) return;
			chatClient.Disconnect(ChatDisconnectCause.DisconnectByClientLogic);
		}

		public void Update()
		{
			// Rebuilt from native code (token 0x0600170B, RVA 0x30EBF64)
			if (chatClient != null) {
				chatClient.Service();
			}
			if (StateText != null) {
				StateText.gameObject.SetActive(ShowState); return;
			}
			Destroy(this.gameObject);
		}

		public void OnEnterSend()
		{
			// Rebuilt from native code (token 0x0600170C, RVA 0x30EC034)
			if (!Input.GetKey(KeyCode.Return)) {
				if (!Input.GetKey(KeyCode.KeypadEnter)) return;
			}
			SendChatMessage(InputFieldChat.text);
			InputFieldChat.text = "";
		}

		public void OnClickSend()
		{
			// Rebuilt from native code (token 0x0600170D, RVA 0x30ECEF4)
			if (InputFieldChat == null) return;
			SendChatMessage(InputFieldChat.text);
			InputFieldChat.text = "";
		}

		private void SendChatMessage(string inputLine)
		{
			// Rebuilt from native code (token 0x0600170E, RVA 0x30EC0C8)
			if (string.IsNullOrEmpty(inputLine))
			{
				return;
			}
			if ("test".Equals(inputLine))
			{
				if (TestLength != testBytes.Length)
				{
					testBytes = new byte[TestLength];
				}
				chatClient.SendPrivateMessage(chatClient.AuthValues.UserId, testBytes, true);
			}
			bool doingPrivateChat = chatClient.PrivateChannels.ContainsKey(selectedChannelName);
			string privateChatTarget = string.Empty;
			if (doingPrivateChat)
			{
				string[] splitNames = selectedChannelName.Split(':');
				privateChatTarget = splitNames[1];
			}
			if (inputLine[0].Equals('\\'))
			{
				string[] tokens = inputLine.Split(new char[] { ' ' }, 2);
				if (tokens[0].Equals("\\help"))
				{
					PostHelpToCurrentChannel();
				}
				if (tokens[0].Equals("\\state"))
				{
					int newState = 0;
					List<string> messages = new List<string>();
					messages.Add("i am state " + newState);
					string[] subtokens = tokens[1].Split(' ', ',');
					if (subtokens.Length > 0)
					{
						newState = int.Parse(subtokens[0]);
					}
					if (subtokens.Length > 1)
					{
						messages.Add(subtokens[1]);
					}
					chatClient.SetOnlineStatus(newState, messages.ToArray());
				}
				else if ((tokens[0].Equals("\\subscribe") || tokens[0].Equals("\\s")) && !string.IsNullOrEmpty(tokens[1]))
				{
					chatClient.Subscribe(tokens[1].Split(' ', ','));
				}
				else if ((tokens[0].Equals("\\unsubscribe") || tokens[0].Equals("\\u")) && !string.IsNullOrEmpty(tokens[1]))
				{
					chatClient.Unsubscribe(tokens[1].Split(' ', ','));
				}
				else if (tokens[0].Equals("\\clear"))
				{
					if (doingPrivateChat)
					{
						chatClient.PrivateChannels.Remove(selectedChannelName);
					}
					else if (chatClient.TryGetChannel(selectedChannelName, doingPrivateChat, out ChatChannel channel))
					{
						channel.ClearMessages();
					}
				}
				else if (tokens[0].Equals("\\msg") && !string.IsNullOrEmpty(tokens[1]))
				{
					string[] subtokens = tokens[1].Split(new char[] { ' ', ',' }, 2);
					if (subtokens.Length < 2)
					{
						return;
					}
					string targetUser = subtokens[0];
					string message = subtokens[1];
					chatClient.SendPrivateMessage(targetUser, message);
				}
				else if ((tokens[0].Equals("\\join") || tokens[0].Equals("\\j")) && !string.IsNullOrEmpty(tokens[1]))
				{
					string[] subtokens = tokens[1].Split(new char[] { ' ', ',' }, 2);
					if (channelToggles.ContainsKey(subtokens[0]))
					{
						ShowChannel(subtokens[0]);
					}
					else
					{
						chatClient.Subscribe(new string[] { subtokens[0] });
					}
				}
				else if (tokens[0].Equals("\\friend") && !string.IsNullOrEmpty(tokens[1]))
				{
					string[] friends = tokens[1].Split(' ', ',');
					Debug.Log("Adding friends (" + friends.Length + "): " + string.Join(",", friends));
					chatClient.AddFriends(friends);
					foreach (string friend in friends)
					{
						if (FriendListUiItemtoInstantiate != null && friend != UserName)
						{
							InstantiateFriendButton(friend);
						}
					}
				}
				else if (tokens[0].Equals("\\unfriend") && !string.IsNullOrEmpty(tokens[1]))
				{
					string[] friends = tokens[1].Split(' ', ',');
					Debug.Log("Removing friends (" + friends.Length + "): " + string.Join(",", friends));
					chatClient.RemoveFriends(friends);
					foreach (string friend in friends)
					{
						if (FriendListUiItemtoInstantiate != null && friend != UserName)
						{
							DestroyFriendButton(friend);
						}
					}
				}
				else
				{
					Debug.Log("The command '" + tokens[0] + "' is invalid.");
				}
			}
			else if (doingPrivateChat)
			{
				chatClient.SendPrivateMessage(privateChatTarget, inputLine);
			}
			else
			{
				chatClient.PublishMessage(selectedChannelName, inputLine);
			}
		}

		public void PostHelpToCurrentChannel()
		{
			// Rebuilt from native code (token 0x0600170F, RVA 0x30ECFA4)
			CurrentChannelText.text = CurrentChannelText.text + ChatNewGui.HelpText;
		}

		public void DebugReturn(DebugLevel level, string message)
		{
			// Rebuilt from native code (token 0x06001710, RVA 0x30ED29C)
			if (level == DebugLevel.WARNING) {
				Debug.LogWarning(message); return;
			}
			if (level != DebugLevel.ERROR) {
				Debug.Log(message); return;
			}
			Debug.LogError(message);
		}

		public void OnConnected()
		{
			// Rebuilt from native code (token 0x06001711, RVA 0x30ED354)
			if (!(ChannelsToJoinOnConnect == null || ChannelsToJoinOnConnect.Length == 0)) {
				chatClient.Subscribe(ChannelsToJoinOnConnect, HistoryLengthToFetch);
			}
			ConnectingLabel.SetActive(false);
			UserIdText.text = "Connected as " + UserName;
			ChatPanel.gameObject.SetActive(true);
			if (!(FriendsList == null || FriendsList.Length == 0)) {
				chatClient.AddFriends(FriendsList);
				var array = FriendsList;
				if (!(array.Length < 1)) {
					var local = 0;
					var num = array.Length & 0xFFFFFFFF;
					while (true) {
						var text = array[local];
						if (FriendListUiItemtoInstantiate != null) {
							if (text != UserName) {
								InstantiateFriendButton(text);
							}
						}
						if (local + 1 < (int)array.Length) {
							local++;
							num = array.Length;
							continue;
						}
						break;
					}
				}
			}
			if (FriendListUiItemtoInstantiate != null) {
				FriendListUiItemtoInstantiate.SetActive(false);
			}
			chatClient.SetOnlineStatus(2);
		}

		public void OnDisconnected()
		{
			// Rebuilt from native code (token 0x06001712, RVA 0x30ED538)
			ConnectingLabel.SetActive(false);
		}

		public void OnChatStateChange(ChatState state)
		{
			// Rebuilt from native code (token 0x06001713, RVA 0x30ED554)
			StateText.text = ((ChatState)state).ToString();
		}

		public void OnSubscribed(string[] channels, bool[] results)
		{
			// Rebuilt from native code (token 0x06001714, RVA 0x30ED5E8)
			if (!(channels.Length < 1)) {
				var local = 0;
				var num = channels.Length & 0xFFFFFFFF;
				while (true) {
					var text = channels[local];
					var flag = chatClient.PublishMessage(text, "says 'hi'.", false);
					if (ChannelToggleToInstantiate != null) {
						InstantiateChannelButton(text);
					}
					if (local + 1 < (int)channels.Length) {
						local++;
						num = channels.Length;
						continue;
					}
					break;
				}
			}
			Debug.Log("OnSubscribed: " + System.String.Join(", ", channels));
			ShowChannel(channels[0]);
		}

		private void InstantiateChannelButton(string channelName)
		{
			// Rebuilt from native code (token 0x06001715, RVA 0x30ED77C)
			if (!channelToggles.ContainsKey(channelName)) {
				var spawned = Instantiate(ChannelToggleToInstantiate);
				spawned.gameObject.SetActive(true);
				spawned.GetComponentInChildren<ChannelSelector>().SetChannel(channelName);
				spawned.transform.SetParent(ChannelToggleToInstantiate.transform.parent, false);
				channelToggles.Add(channelName, spawned); return;
			}
			Debug.Log("Skipping creation for an existing channel toggle.");
		}

		private void InstantiateFriendButton(string friendId)
		{
			// Rebuilt from native code (token 0x06001716, RVA 0x30ED048)
			var spawned = Instantiate(FriendListUiItemtoInstantiate);
			spawned.gameObject.SetActive(true);
			var friendItem = spawned.GetComponent<FriendItem>();
			friendItem.NameLabel.text = friendId;
			spawned.transform.SetParent(FriendListUiItemtoInstantiate.transform.parent, false);
			friendListItemLUT[friendId] = friendItem;
		}

		private void DestroyFriendButton(string friendId)
		{
			// Rebuilt from native code (token 0x06001717, RVA 0x30ED1A0)
			if (!friendListItemLUT.ContainsKey(friendId)) return;
			Object.Destroy(friendListItemLUT[friendId].gameObject);
			friendListItemLUT.Remove(friendId);
		}

		public void OnUnsubscribed(string[] channels)
		{
			// Rebuilt from native code (token 0x06001718, RVA 0x30ED958)
			foreach (string channelName in channels)
			{
				if (channelToggles.ContainsKey(channelName))
				{
					Toggle t = channelToggles[channelName];
					Destroy(t.gameObject);
					channelToggles.Remove(channelName);
					Debug.Log("Unsubscribed from channel '" + channelName + "'.");
					if (channelName == selectedChannelName && channelToggles.Count > 0)
					{
						IEnumerator<KeyValuePair<string, Toggle>> firstEntry = channelToggles.GetEnumerator();
						firstEntry.MoveNext();
						ShowChannel(firstEntry.Current.Key);
						firstEntry.Current.Value.isOn = true;
					}
				}
				else
				{
					Debug.Log("Can't unsubscribe from channel '" + channelName + "' because you are currently not subscribed to it.");
				}
			}
		}

		public void OnGetMessages(string channelName, string[] senders, object[] messages)
		{
			// Rebuilt from native code (token 0x06001719, RVA 0x30EDDA0)
			if (!channelName.Equals(selectedChannelName)) return;
			ShowChannel(selectedChannelName);
		}

		public void OnPrivateMessage(string sender, object message, string channelName)
		{
			// Rebuilt from native code (token 0x0600171A, RVA 0x30EDDE0)
			InstantiateChannelButton(channelName);
			var array = message as byte[];
			if (array != null) {
				var length = array.Length;
				Debug.Log("Message with byte[].Length: " + length.ToString());
			}
			if (!selectedChannelName.Equals(channelName)) return;
			ShowChannel(channelName);
		}

		public void OnStatusUpdate(string user, int status, bool gotMessage, object message)
		{
			// Rebuilt from native code (token 0x0600171B, RVA 0x30EDEF4)
			Debug.LogWarning("status: " + System.String.Format("{0} is {1}. Msg:{2}", user, status, message));
			if (!friendListItemLUT.ContainsKey(user)) return;
			var friendItem = friendListItemLUT[user];
			if (friendItem == null) return;
			friendItem.OnFriendStatusUpdate(status, gotMessage, message);
		}

		public void OnUserSubscribed(string channel, string user)
		{
			// Rebuilt from native code (token 0x0600171C, RVA 0x30EE21C)

		}

		public void OnUserUnsubscribed(string channel, string user)
		{
			// Rebuilt from native code (token 0x0600171D, RVA 0x30EE220)

		}

		public void OnReceiveBroadcastMessage(string channel, byte[] message)
		{
			// Rebuilt from native code (token 0x0600171E, RVA 0x30EE224)

		}

		public void AddMessageToSelectedChannel(string msg, int msgId)
		{
			// Rebuilt from native code (token 0x0600171F, RVA 0x30EE228)
			ChatChannel chatChannel = default;
			if (!chatClient.TryGetChannel(selectedChannelName, out chatChannel)) {
				Debug.Log("AddMessageToSelectedChannel failed to find channel: " + selectedChannelName);
				return;
			}
			if (chatChannel == null) return;
			chatChannel.Add("Bot", msg, msgId);
		}

		public void ShowChannel(string channelName)
		{
			// Rebuilt from native code (token 0x06001720, RVA 0x30EB75C)
			if (System.String.IsNullOrEmpty(channelName)) return;
			ChatChannel chatChannel = null;
			if (!chatClient.TryGetChannel(channelName, out chatChannel)) {
				Debug.Log("ShowChannel failed to find channel: " + channelName);
				return;
			}
			selectedChannelName = channelName;
			CurrentChannelText.text = chatChannel.ToStringMessages();
			Debug.Log("ShowChannel: " + selectedChannelName);
			foreach (var current in channelToggles) {
				current.Value.isOn = current.Key == channelName;
			}
		}

		public void OpenDashboard()
		{
			// Rebuilt from native code (token 0x06001721, RVA 0x30EE318)
			UnityEngine.Application.OpenURL("https://dashboard.photonengine.com");
		}

		public void OpenChatDocs()
		{
			// Rebuilt from native code (token 0x06001722, RVA 0x30EE380)
			UnityEngine.Application.OpenURL("https://doc.photonengine.com/chat");
		}

		public ChatNewGui()
		{
			// Rebuilt from native code (token 0x06001723, RVA 0x30EE3E8)
			channelToggles = new Dictionary<string, UnityEngine.UI.Toggle>();
			friendListItemLUT = new Dictionary<string, FriendItem>();
			ShowState = true;
			TestLength = 0x800;
			testBytes = new byte[0x800];
		}

		static ChatNewGui()
		{
			// Rebuilt from native code (token 0x06001724, RVA 0x30EE504)
			ChatNewGui.HelpText = "\n    -- HELP --\nTo subscribe to channel(s):\n\t<color=#E07B00>\\subscribe</color> <color=green><list of channelnames></color>\n\tor\n\t<color=#E07B00>\\s</color> <color=green><list of channelnames></color>\n\nTo leave channel(s):\n\t<color=#E07B00>\\unsubscribe</color> <color=green><list of channelnames></color>\n\tor\n\t<color=#E07B00>\\u</color> <color=green><list of channelnames></color>\n\nTo switch the active channel\n\t<color=#E07B00>\\join</color> <color=green><channelname></color>\n\tor\n\t<color=#E07B00>\\j</color> <color=green><channelname></color>\n\nTo send a private message:\n\t\\<color=#E07B00>msg</color> <color=green><username></color> <color=green><message></color>\n\nTo add friend(s):\n\t\\<color=#E07B00>friend</color> <color=green><username></color> [<color=green><username></color>]\n\nTo remove friend(s):\n\t\\<color=#E07B00>unfriend</color> <color=green><username></color> [<color=green><username></color>]\n\nTo change status:\n\t\\<color=#E07B00>state</color> <color=green><stateIndex></color> <color=green><message></color>\n<color=green>0</color> = Offline <color=green>1</color> = Invisible <color=green>2</color> = Online <color=green>3</color> = Away \n<color=green>4</color> = Do not disturb <color=green>5</color> = Looking For Group <color=green>6</color> = Playing\n\nTo clear the current chat tab (private chats get closed):\n\t<color=#E07B00>\\clear</color>";
		}
	}
}
