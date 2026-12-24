using System.Collections.Generic;
using ExitGames.Client.Photon;
using Photon.Realtime;
using UnityEngine;

namespace Photon.Pun.Demo.Asteroids
{
	public class PlayerOverviewPanel : MonoBehaviourPunCallbacks
	{
		public GameObject PlayerOverviewEntryPrefab;

		private Dictionary<int, GameObject> playerListEntries;

		public void Awake()
		{
			// Rebuilt from native code (token 0x060002B7, RVA 0x5781F5C)
			playerListEntries = new Dictionary<int, GameObject>();
			var playerList = PhotonNetwork.PlayerList;
			for (int local = 0; local < playerList.Length; local++) {
				var player = playerList[(int)local];
				var spawned = Instantiate(PlayerOverviewEntryPrefab);
				spawned.transform.SetParent(this.gameObject.transform);
				spawned.transform.localScale = Vector3.one;
				spawned.GetComponent<UnityEngine.UI.Text>().color = AsteroidsGame.GetColor(Photon.Pun.UtilityScripts.PlayerNumberingExtensions.GetPlayerNumber(player));
				spawned.GetComponent<UnityEngine.UI.Text>().text = System.String.Format("{0}\nScore: {1}\nLives: {2}", player.NickName, Photon.Pun.UtilityScripts.ScoreExtensions.GetScore(player), 3);
				playerListEntries.Add(player.ActorNumber, spawned);
			}
		}

		public override void OnPlayerLeftRoom(Player otherPlayer)
		{
			// Rebuilt from native code (token 0x060002B8, RVA 0x578226C)
			GameObject gameObject = default;
			if (!playerListEntries.TryGetValue(otherPlayer.ActorNumber, out gameObject)) return;
			Object.Destroy(playerListEntries[otherPlayer.ActorNumber]);
			playerListEntries.Remove(otherPlayer.ActorNumber);
		}

		public override void OnPlayerPropertiesUpdate(Player targetPlayer, Hashtable changedProps)
		{
			// Rebuilt from native code (token 0x060002B9, RVA 0x5782368)
			GameObject gameObject = default;
			if (!playerListEntries.TryGetValue(targetPlayer.ActorNumber, out gameObject)) return;
			gameObject.GetComponent<UnityEngine.UI.Text>().text = System.String.Format("{0}\nScore: {1}\nLives: {2}", targetPlayer.NickName, Photon.Pun.UtilityScripts.ScoreExtensions.GetScore(targetPlayer), targetPlayer.CustomProperties["PlayerLives"]);
		}
	}
}
