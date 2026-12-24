using UnityEngine;
using UnityEngine.UI;

namespace Photon.Pun.Demo.Asteroids
{
	public class PlayerListEntry : MonoBehaviour
	{
		[Header("UI References")]
		public Text PlayerNameText;

		public Image PlayerColorImage;

		public Button PlayerReadyButton;

		public Image PlayerReadyImage;

		internal int ownerId;

		private bool isPlayerReady;

		public void OnEnable()
		{
			// Rebuilt from native code (token 0x060002E9, RVA 0x5785944)
			Photon.Pun.UtilityScripts.PlayerNumbering.OnPlayerNumberingChanged += OnPlayerNumberingChanged;
		}

		public void Start()
		{
			// Rebuilt from native code (token 0x060002EA, RVA 0x57859C4)
			if (PhotonNetwork.LocalPlayer.ActorNumber != ownerId) {
				PlayerReadyButton.gameObject.SetActive(false); return;
			}
			var hashtable = new ExitGames.Client.Photon.Hashtable();
			hashtable.Add("IsPlayerReady", (object)isPlayerReady);
			hashtable.Add("PlayerLives", (object)3);
			PhotonNetwork.LocalPlayer.SetCustomProperties(hashtable, null, null);
			Photon.Pun.UtilityScripts.ScoreExtensions.SetScore(PhotonNetwork.LocalPlayer, 0);
			PlayerReadyButton.onClick.AddListener(() => {
				var local = !isPlayerReady;
				isPlayerReady = !isPlayerReady;
				SetPlayerReady(local);
				var hashtable = new ExitGames.Client.Photon.Hashtable();
				hashtable.Add("IsPlayerReady", (object)isPlayerReady);
				PhotonNetwork.LocalPlayer.SetCustomProperties(hashtable, null, null);
				if (!PhotonNetwork.IsMasterClient) return;
				Object.FindFirstObjectByType<LobbyMainPanel>().LocalPlayerPropertiesUpdated();
			});
		}

		public void OnDisable()
		{
			// Rebuilt from native code (token 0x060002EB, RVA 0x5785BDC)
			Photon.Pun.UtilityScripts.PlayerNumbering.OnPlayerNumberingChanged -= OnPlayerNumberingChanged;
		}

		public void Initialize(int playerId, string playerName)
		{
			// Rebuilt from native code (token 0x060002EC, RVA 0x5784910)
			ownerId = playerId;
			PlayerNameText.text = playerName;
		}

		private void OnPlayerNumberingChanged()
		{
			// Rebuilt from native code (token 0x060002ED, RVA 0x5785C5C)
			var playerList = PhotonNetwork.PlayerList;
			for (int local = 0; local < playerList.Length; local++) {
				if (!(playerList[(int)local].ActorNumber != ownerId)) {
					PlayerColorImage.color = AsteroidsGame.GetColor(Photon.Pun.UtilityScripts.PlayerNumberingExtensions.GetPlayerNumber(playerList[(int)local]));
				}
			}
		}

		public void SetPlayerReady(bool playerReady)
		{
			// Rebuilt from native code (token 0x060002EE, RVA 0x5784940)
			var text = PlayerReadyButton.GetComponentInChildren<Text>();
			text.text = (playerReady ? "Ready!" : "Ready?");
			PlayerReadyImage.enabled = playerReady;
		}
	}
}
