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
	public class FriendListView : MonoBehaviourPunCallbacks
	{
		[Serializable]
		public class FriendDetail
		{
			public string NickName;

			public string UserId;

			public FriendDetail(string NickName, string UserId)
			{
				// Rebuilt from native code (token 0x060000ED, RVA 0x576B4D0)
				this.NickName = NickName;
				this.UserId = UserId;
			}
		}

		[Serializable]
		public class OnJoinRoomEvent : UnityEvent<string>
		{
		}

		[CompilerGenerated]
		private sealed class _003CUpdateUIPing_003Ed__15 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public FriendListView _003C_003E4__this;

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
			public _003CUpdateUIPing_003Ed__15(int _003C_003E1__state)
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

		public FriendListCell CellPrototype;

		public Text ContentFeedback;

		public Text UpdateStatusText;

		public OnJoinRoomEvent OnJoinRoom;

		private Dictionary<string, FriendListCell> FriendCellList;

		private string[] FriendsLUT;

		private void Awake()
		{
			// Rebuilt from native code (token 0x060000E3, RVA 0x576F140)
			CellPrototype.gameObject.SetActive(false);
		}

		public override void OnEnable()
		{
			// Rebuilt from native code (token 0x060000E4, RVA 0x576F16C)
			base.OnEnable();
			UpdateStatusText.text = string.Empty;
			ContentFeedback.text = string.Empty;
		}

		public void SetFriendDetails(FriendDetail[] friendList)
		{
			// Rebuilt from native code (token 0x060000E5, RVA 0x576A300)
			ResetList();
			var list = new List<string>();
			for (int local = 0; local < friendList.Length; local++) {
				var friendDetail = friendList[(int)local];
				if (friendDetail.UserId != PhotonNetwork.LocalPlayer.UserId) {
					FriendCellList[friendDetail.UserId] = Instantiate(CellPrototype);
					FriendCellList[friendDetail.UserId].transform.SetParent(CellPrototype.transform.parent, false);
					FriendCellList[friendDetail.UserId].gameObject.SetActive(true);
					FriendCellList[friendDetail.UserId].RefreshInfo(friendDetail);
					list.Add(friendDetail.UserId);
				}
			}
			FriendsLUT = System.Linq.Enumerable.ToArray<string>(list);
			FindFriends();
		}

		public void FindFriends()
		{
			// Rebuilt from native code (token 0x060000E6, RVA 0x576F3DC)
			PhotonNetwork.FindFriends(FriendsLUT);
			ContentFeedback.text = "Finding Friends...";
		}

		public override void OnFriendListUpdate(List<FriendInfo> friendList)
		{
			// Rebuilt from native code (token 0x060000E7, RVA 0x576F46C)
			string text;
			var coroutine = StartCoroutine("UpdateUIPing");
			if (friendList.Count == 0) {
				text = "No Friends Found";
			} else {
				text = string.Empty;
			}
			ContentFeedback.text = text;
			foreach (var current in friendList) {
				if (!FriendCellList.ContainsKey(current.UserId)) {
					continue;
				}
				FriendCellList[current.UserId].RefreshInfo(current);
			}
		}

		public void OnRoomListUpdateCallBack(List<RoomInfo> roomList)
		{
			// Rebuilt from native code (token 0x060000E8, RVA 0x576F6B8)
			PhotonNetwork.FindFriends(FriendsLUT);
		}

		public void JoinFriendRoom(string RoomName)
		{
			// Rebuilt from native code (token 0x060000E9, RVA 0x576F074)
			OnJoinRoom.Invoke(RoomName);
		}

		[IteratorStateMachine(typeof(_003CUpdateUIPing_003Ed__15))]
		private IEnumerator UpdateUIPing()
		{
			// Rebuilt from native code (token 0x060000EA, RVA 0x576F714)
			// Iterator rebuilt from _UpdateUIPing_d__15.MoveNext.
			this.UpdateStatusText.text = "Updated";
			yield return new UnityEngine.WaitForSeconds(1f);
			this.UpdateStatusText.text = string.Empty;
		}

		public void ResetList()
		{
			// Rebuilt from native code (token 0x060000EB, RVA 0x576F1DC)
			foreach (var current in FriendCellList) {
				var value2 = current.Value;
				if (value2 == null) {
					continue;
				}
				UnityEngine.Object.Destroy(value2.gameObject);
			}
			FriendCellList = new Dictionary<string, FriendListCell>();
		}

		public FriendListView()
		{
			// Rebuilt from native code (token 0x060000EC, RVA 0x576F7A8)
			FriendCellList = new Dictionary<string, FriendListCell>();
			FriendsLUT = new string[0];
		}
	}
}
