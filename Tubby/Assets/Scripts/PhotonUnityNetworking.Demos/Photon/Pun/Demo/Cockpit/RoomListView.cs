using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Photon.Realtime;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Photon.Pun.Demo.Cockpit
{
	public class RoomListView : MonoBehaviourPunCallbacks
	{
		[Serializable]
		public class OnJoinRoomEvent : UnityEvent<string>
		{
		}

		[CompilerGenerated]
		private sealed class _003CclearStatus_003Ed__12 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public RoomListView _003C_003E4__this;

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
			public _003CclearStatus_003Ed__12(int _003C_003E1__state)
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

		public OnJoinRoomEvent OnJoinRoom;

		public RoomListCell CellPrototype;

		public Text UpdateStatusText;

		public Text ContentFeedback;

		public InputField LobbyNameInputField;

		public InputField SqlQueryInputField;

		private bool _firstUpdate;

		private Dictionary<string, RoomListCell> roomCellList;

		public override void OnEnable()
		{
			// Rebuilt from native code (token 0x0600015C, RVA 0x5772498)
			base.OnEnable();
			ResetList();
			CellPrototype.gameObject.SetActive(false);
			UpdateStatusText.text = string.Empty;
			ContentFeedback.text = string.Empty;
		}

		public void OnRoomCellJoinButtonClick(string roomName)
		{
			// Rebuilt from native code (token 0x0600015D, RVA 0x5771F04)
			OnJoinRoom.Invoke(roomName);
		}

		public override void OnRoomListUpdate(List<RoomInfo> roomList)
		{
			// Rebuilt from native code (token 0x0600015E, RVA 0x5772530)
			UpdateStatusText.text = "Updated";
			if (roomList.Count == 0) {
				if (!PhotonNetwork.InLobby) {
					ContentFeedback.text = "No Room found in lobby " + LobbyNameInputField.text + " Matching: " + SqlQueryInputField.text;
				}
			}
			foreach (var current in roomList) {
				if (!roomCellList.ContainsKey(current.Name)) {
					if (current.RemovedFromList) {
						continue;
					}
					var name = current.Name;
					roomCellList[name] = Instantiate(CellPrototype);
					roomCellList[current.Name].gameObject.SetActive(true);
					roomCellList[current.Name].transform.SetParent(CellPrototype.transform.parent, false);
					roomCellList[current.Name].AddToList(current, (!_firstUpdate));
					continue;
				}
				if (!current.RemovedFromList) {
					roomCellList[current.Name].RefreshInfo(current);
					continue;
				}
				roomCellList[current.Name].RemoveFromList();
				roomCellList.Remove(current.Name);
			}
			var coroutine = StartCoroutine("clearStatus");
			_firstUpdate = false;
		}

		[IteratorStateMachine(typeof(_003CclearStatus_003Ed__12))]
		private IEnumerator clearStatus()
		{
			// Rebuilt from native code (token 0x0600015F, RVA 0x5772A44)
			// Iterator rebuilt from _clearStatus_d__12.MoveNext.
			yield return new UnityEngine.WaitForSeconds(1f);
			this.UpdateStatusText.text = string.Empty;
		}

		public void OnJoinedLobbyCallBack()
		{
			// Rebuilt from native code (token 0x06000160, RVA 0x576A2C0)
			_firstUpdate = true;
			ContentFeedback.text = string.Empty;
		}

		public void GetRoomList()
		{
			// Rebuilt from native code (token 0x06000161, RVA 0x5772AD8)
			ResetList();
			var typedLobby = new TypedLobby(LobbyNameInputField.text, LobbyType.SqlLobby);
			UnityEngine.Debug.Log("Cockpit: GetCustomRoomList() matchmaking against '" + LobbyNameInputField.text + "' SqlLobby using query :  " + SqlQueryInputField.text);
			PhotonNetwork.GetCustomRoomList(typedLobby, SqlQueryInputField.text);
			ContentFeedback.text = "looking for Rooms in Lobby '" + LobbyNameInputField.text + "' Matching: '" + SqlQueryInputField.text;
		}

		public void ResetList()
		{
			// Rebuilt from native code (token 0x06000162, RVA 0x5768604)
			_firstUpdate = true;
			foreach (var current in roomCellList) {
				var value2 = current.Value;
				if (value2 == null) {
					continue;
				}
				UnityEngine.Object.Destroy(value2.gameObject);
			}
			roomCellList = new Dictionary<string, RoomListCell>();
		}

		public RoomListView()
		{
			// Rebuilt from native code (token 0x06000163, RVA 0x5772C80)
			_firstUpdate = true;
			roomCellList = new Dictionary<string, RoomListCell>();
		}
	}
}
