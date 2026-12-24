using Photon.Realtime;
using UnityEngine;
using UnityEngine.UI;

namespace Photon.Pun.Demo.PunBasics
{
	public class Launcher : MonoBehaviourPunCallbacks
	{
		[Tooltip("The Ui Panel to let the user enter name, connect and play")]
		[SerializeField]
		private GameObject controlPanel;

		[Tooltip("The Ui Text to inform the user about the connection progress")]
		[SerializeField]
		private Text feedbackText;

		[Tooltip("The maximum number of players per room")]
		[SerializeField]
		private byte maxPlayersPerRoom;

		[Tooltip("The UI Loader Anime")]
		[SerializeField]
		private LoaderAnime loaderAnime;

		private bool isConnecting;

		private string gameVersion;

		private void Awake()
		{
			// Rebuilt from native code (token 0x060001E8, RVA 0x5777668)
			if (loaderAnime == null) {
				Debug.LogError("<Color=Red><b>Missing</b></Color> loaderAnime Reference.", this);
			}
			PhotonNetwork.AutomaticallySyncScene = true;
		}

		public void Connect()
		{
			// Rebuilt from native code (token 0x060001E9, RVA 0x5777744)
			feedbackText.text = "";
			isConnecting = true;
			controlPanel.SetActive(false);
			if (loaderAnime != null) {
				loaderAnime.StartLoaderAnimation();
			}
			if (!PhotonNetwork.IsConnected) {
				LogFeedback("Connecting...");
				PhotonNetwork.ConnectUsingSettings();
				PhotonNetwork.GameVersion = gameVersion; return;
			}
			LogFeedback("Joining Room...");
			PhotonNetwork.JoinRandomRoom();
		}

		private void LogFeedback(string message)
		{
			// Rebuilt from native code (token 0x060001EA, RVA 0x5777954)
			if (feedbackText != null) {
				var text = feedbackText;
				var text2 = text.text + System.Environment.NewLine + message;
				text.text = text2;
			}
		}

		public override void OnConnectedToMaster()
		{
			// Rebuilt from native code (token 0x060001EB, RVA 0x5777A2C)
			if (!isConnecting) return;
			LogFeedback("OnConnectedToMaster: Next -> try to Join Random Room");
			Debug.Log("PUN Basics Tutorial/Launcher: OnConnectedToMaster() was called by PUN. Now this client is connected and could join a room.\n Calling: PhotonNetwork.JoinRandomRoom(); Operation will fail if no room found");
			PhotonNetwork.JoinRandomRoom();
		}

		public override void OnJoinRandomFailed(short returnCode, string message)
		{
			// Rebuilt from native code (token 0x060001EC, RVA 0x5777B04)
			LogFeedback("<Color=Red>OnJoinRandomFailed</Color>: Next -> Create a new Room");
			Debug.Log("PUN Basics Tutorial/Launcher:OnJoinRandomFailed() was called by PUN. No random room available, so we create one.\nCalling: PhotonNetwork.CreateRoom");
			PhotonNetwork.CreateRoom(null, new RoomOptions { MaxPlayers = maxPlayersPerRoom }, null, null);
		}

		public override void OnDisconnected(DisconnectCause cause)
		{
			// Rebuilt from native code (token 0x060001ED, RVA 0x5777C0C)
			LogFeedback("<Color=Red>OnDisconnected</Color> " + ((DisconnectCause)cause).ToString());
			Debug.LogError("PUN Basics Tutorial/Launcher:Disconnected");
			loaderAnime.StopLoaderAnimation();
			isConnecting = false;
			controlPanel.SetActive(true);
		}

		public override void OnJoinedRoom()
		{
			// Rebuilt from native code (token 0x060001EE, RVA 0x5777DB0)
			var playerCount = PhotonNetwork.CurrentRoom.PlayerCount;
			LogFeedback("<Color=Green>OnJoinedRoom</Color> with " + playerCount.ToString() + " Player(s)");
			Debug.Log("PUN Basics Tutorial/Launcher: OnJoinedRoom() called by PUN. Now this client is in a room.\nFrom here on, your game would be running.");
			if (PhotonNetwork.CurrentRoom.PlayerCount != 1) return;
			Debug.Log("We load the 'Room for 1' ");
			PhotonNetwork.LoadLevel("PunBasics-Room for 1");
		}

		public Launcher()
		{
			// Rebuilt from native code (token 0x060001EF, RVA 0x5777F48)
			maxPlayersPerRoom = (byte)4;
			gameVersion = "1";
		}
	}
}
