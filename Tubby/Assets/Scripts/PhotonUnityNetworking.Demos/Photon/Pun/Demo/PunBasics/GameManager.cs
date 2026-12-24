using Photon.Realtime;
using UnityEngine;

namespace Photon.Pun.Demo.PunBasics
{
	public class GameManager : MonoBehaviourPunCallbacks
	{
		public static GameManager Instance;

		private GameObject instance;

		[Tooltip("The prefab to use for representing the player")]
		[SerializeField]
		private GameObject playerPrefab;

		private void Start()
		{
			// Rebuilt from native code (token 0x060001DE, RVA 0x5776A10)
			GameManager.Instance = this;
			if (!PhotonNetwork.IsConnected) {
				UnityEngine.SceneManagement.SceneManager.LoadScene("PunBasics-Launcher");
				return;
			}
			if (playerPrefab != null) {
				if (PhotonNetwork.InRoom) {
					if (PlayerManager.LocalPlayerInstance == null) {
						Debug.LogFormat("We are Instantiating LocalPlayer from {0}", new object[] { SceneManagerHelper.ActiveSceneName });
						PhotonNetwork.Instantiate(playerPrefab.name, new Vector3(0, 5f, 0), Quaternion.identity, (byte)0, null);
						return;
					}
				}
				Debug.LogFormat("Ignoring scene load for {0}", new object[] { SceneManagerHelper.ActiveSceneName });
				return;
			}
			Debug.LogError("<Color=Red><b>Missing</b></Color> playerPrefab Reference. Please set it up in GameObject 'Game Manager'", this);
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x060001DF, RVA 0x5776DE8)
			if (!Input.GetKeyDown(KeyCode.Escape)) return;
			QuitApplication();
		}

		public override void OnJoinedRoom()
		{
			// Rebuilt from native code (token 0x060001E0, RVA 0x5776E5C)
			if (PlayerManager.LocalPlayerInstance != null) return;
			Debug.LogFormat("We are Instantiating LocalPlayer from {0}", new object[] { SceneManagerHelper.ActiveSceneName });
			PhotonNetwork.Instantiate(playerPrefab.name, new Vector3(0, 5f, 0), Quaternion.identity, (byte)0, null);
		}

		public override void OnPlayerEnteredRoom(Player other)
		{
			// Rebuilt from native code (token 0x060001E1, RVA 0x577706C)
			Debug.Log("OnPlayerEnteredRoom() " + other.NickName);
			if (!PhotonNetwork.IsMasterClient) return;
			Debug.LogFormat("OnPlayerEnteredRoom IsMasterClient {0}", new object[] { PhotonNetwork.IsMasterClient });
			LoadArena();
		}

		public override void OnPlayerLeftRoom(Player other)
		{
			// Rebuilt from native code (token 0x060001E2, RVA 0x5777400)
			Debug.Log("OnPlayerLeftRoom() " + other.NickName);
			if (!PhotonNetwork.IsMasterClient) return;
			Debug.LogFormat("OnPlayerEnteredRoom IsMasterClient {0}", new object[] { PhotonNetwork.IsMasterClient });
			LoadArena();
		}

		public override void OnLeftRoom()
		{
			// Rebuilt from native code (token 0x060001E3, RVA 0x57775A4)
			UnityEngine.SceneManagement.SceneManager.LoadScene("PunBasics-Launcher");
		}

		public void LeaveRoom()
		{
			// Rebuilt from native code (token 0x060001E4, RVA 0x577760C)
			PhotonNetwork.LeaveRoom(true);
		}

		public void QuitApplication()
		{
			// Rebuilt from native code (token 0x060001E5, RVA 0x5776E0C)
			UnityEngine.Application.Quit();
		}

		private void LoadArena()
		{
			// Rebuilt from native code (token 0x060001E6, RVA 0x5777210)
			if (!PhotonNetwork.IsMasterClient) {
				Debug.LogError("PhotonNetwork : Trying to Load a level but we are not the master Client");
				return;
			}
			Debug.LogFormat("PhotonNetwork : Loading Level : {0}", new object[] { PhotonNetwork.CurrentRoom.PlayerCount });
			int playerCount = PhotonNetwork.CurrentRoom.PlayerCount;
			PhotonNetwork.LoadLevel("PunBasics-Room for " + playerCount.ToString());
		}
	}
}
