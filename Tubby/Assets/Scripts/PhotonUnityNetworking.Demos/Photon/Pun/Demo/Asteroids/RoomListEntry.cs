using UnityEngine;
using UnityEngine.UI;

namespace Photon.Pun.Demo.Asteroids
{
	public class RoomListEntry : MonoBehaviour
	{
		public Text RoomNameText;

		public Text RoomPlayersText;

		public Button JoinRoomButton;

		private string roomName;

		public void Start()
		{
			// Rebuilt from native code (token 0x060002F1, RVA 0x5785EB0)
			JoinRoomButton.onClick.AddListener(() => {
				if (PhotonNetwork.InLobby) {
					PhotonNetwork.LeaveLobby();
				}
				PhotonNetwork.JoinRoom(roomName, null);
			});
		}

		public void Initialize(string name, byte currentPlayers, byte maxPlayers)
		{
			// Rebuilt from native code (token 0x060002F2, RVA 0x5785748)
			roomName = name;
			RoomNameText.text = name;
			RoomPlayersText.text = currentPlayers.ToString() + " / " + maxPlayers.ToString();
		}
	}
}
