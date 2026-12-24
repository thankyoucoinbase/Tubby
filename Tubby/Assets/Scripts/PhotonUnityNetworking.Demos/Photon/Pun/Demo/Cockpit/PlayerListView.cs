using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using ExitGames.Client.Photon;
using Photon.Realtime;
using UnityEngine.UI;

namespace Photon.Pun.Demo.Cockpit
{
	public class PlayerListView : MonoBehaviourPunCallbacks
	{
		[CompilerGenerated]
		private sealed class _003CUpdateUIPing_003Ed__13 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public PlayerListView _003C_003E4__this;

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
			public _003CUpdateUIPing_003Ed__13(int _003C_003E1__state)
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

		public PlayerDetailsController PlayerDetailManager;

		public PlayerListCell CellPrototype;

		public Text PlayerCountsText;

		public Text UpdateStatusText;

		private Dictionary<int, PlayerListCell> playerCellList;

		private void Awake()
		{
			// Rebuilt from native code (token 0x06000109, RVA 0x57701C8)
			CellPrototype.gameObject.SetActive(false);
		}

		public override void OnEnable()
		{
			// Rebuilt from native code (token 0x0600010A, RVA 0x57701F4)
			base.OnEnable();
			UpdateStatusText.text = string.Empty;
			if (PhotonNetwork.CurrentRoom == null) return;
			RefreshCount();
			foreach (var current in PhotonNetwork.CurrentRoom.Players) {
				var key = current.Key;
				var value2 = current.Value;
				if (playerCellList.ContainsKey(key)) {
					continue;
				}
				playerCellList[key] = Instantiate(CellPrototype);
				playerCellList[key].transform.SetParent(CellPrototype.transform.parent, false);
				playerCellList[key].gameObject.SetActive(true);
				playerCellList[key].AddToList(value2, false);
			}
		}

		public void SelectPlayer(Player player)
		{
			// Rebuilt from native code (token 0x0600010B, RVA 0x576FD58)
			PlayerDetailManager.SetPlayerTarget(player);
		}

		public override void OnPlayerEnteredRoom(Player newPlayer)
		{
			// Rebuilt from native code (token 0x0600010C, RVA 0x57706BC)
			var containsKey = playerCellList.ContainsKey(newPlayer.ActorNumber);
			var dictionary = playerCellList;
			if (!containsKey) {
				var actorNumber = newPlayer.ActorNumber;
				dictionary[actorNumber] = Instantiate(CellPrototype.gameObject).GetComponent<PlayerListCell>();
				playerCellList[newPlayer.ActorNumber].transform.SetParent(CellPrototype.transform.parent, false);
				playerCellList[newPlayer.ActorNumber].gameObject.SetActive(true);
				playerCellList[newPlayer.ActorNumber].AddToList(newPlayer, true);
			} else {
				dictionary[newPlayer.ActorNumber].UpdateInfo();
			}
			StartCoroutine("UpdateUIPing");
		}

		public override void OnMasterClientSwitched(Player newMasterClient)
		{
			// Rebuilt from native code (token 0x0600010D, RVA 0x57708E4)
			foreach (var current in PhotonNetwork.CurrentRoom.Players) {
				playerCellList[current.Key].UpdateInfo();
			}
		}

		public override void OnPlayerPropertiesUpdate(Player target, ExitGames.Client.Photon.Hashtable changedProps)
		{
			// Rebuilt from native code (token 0x0600010E, RVA 0x5770A84)
			if (!playerCellList.ContainsKey(target.ActorNumber)) {
				UnityEngine.Debug.LogWarning("PlayerListView: missing Player Ui Cell for " + target.ToString(), this);
			} else {
				playerCellList[target.ActorNumber].UpdateInfo();
			}
			StartCoroutine("UpdateUIPing");
		}

		public override void OnPlayerLeftRoom(Player otherPlayer)
		{
			// Rebuilt from native code (token 0x0600010F, RVA 0x5770BB0)
			if (!System.Linq.Enumerable.Contains<Photon.Realtime.Player>(PhotonNetwork.PlayerListOthers, otherPlayer)) {
				playerCellList[otherPlayer.ActorNumber].RemoveFromList();
				playerCellList.Remove(otherPlayer.ActorNumber);
			} else {
				playerCellList[otherPlayer.ActorNumber].UpdateInfo();
			}
			StartCoroutine("UpdateUIPing");
		}

		private void RefreshCount()
		{
			// Rebuilt from native code (token 0x06000110, RVA 0x57705E4)
			if (PhotonNetwork.CurrentRoom == null) return;
			var playerCount = PhotonNetwork.CurrentRoom.PlayerCount;
			PlayerCountsText.text = playerCount.ToString("00");
		}

		[IteratorStateMachine(typeof(_003CUpdateUIPing_003Ed__13))]
		private IEnumerator UpdateUIPing()
		{
			// Rebuilt from native code (token 0x06000111, RVA 0x5770CE4)
			// Iterator rebuilt from _UpdateUIPing_d__13.MoveNext.
			this.UpdateStatusText.text = "Updated";
			yield return new UnityEngine.WaitForSeconds(1f);
			this.UpdateStatusText.text = string.Empty;
		}

		public void ResetList()
		{
			// Rebuilt from native code (token 0x06000112, RVA 0x5768EF0)
			foreach (var current in playerCellList) {
				var value2 = current.Value;
				if (value2 == null) {
					continue;
				}
				UnityEngine.Object.Destroy(value2.gameObject);
			}
			playerCellList = new Dictionary<int, PlayerListCell>();
		}

		public PlayerListView()
		{
			// Rebuilt from native code (token 0x06000113, RVA 0x5770D78)
			playerCellList = new Dictionary<int, PlayerListCell>();
		}
	}
}
