using Photon.Realtime;
using UnityEngine;
using UnityEngine.UI;

namespace Photon.Pun.Demo.Cockpit
{
	public class FriendListCell : MonoBehaviour
	{
		public FriendListView ListManager;

		public Text NameText;

		public GameObject OnlineFlag;

		public GameObject inRoomText;

		public GameObject JoinButton;

		private FriendInfo _info;

		public void RefreshInfo(FriendListView.FriendDetail details)
		{
			// Rebuilt from native code (token 0x060000DE, RVA 0x576EF50)
			NameText.text = details.NickName;
			OnlineFlag.SetActive(false);
			inRoomText.SetActive(false);
			JoinButton.SetActive(false);
		}

		public void RefreshInfo(FriendInfo info)
		{
			// Rebuilt from native code (token 0x060000DF, RVA 0x576EFBC)
			_info = info;
			OnlineFlag.SetActive(_info.IsOnline);
			inRoomText.SetActive(_info.IsInRoom);
			JoinButton.SetActive(_info.IsInRoom);
		}

		public void JoinFriendRoom()
		{
			// Rebuilt from native code (token 0x060000E0, RVA 0x576F050)
			ListManager.JoinFriendRoom(_info.Room);
		}

		public void RemoveFromList()
		{
			// Rebuilt from native code (token 0x060000E1, RVA 0x576F0CC)
			Destroy(this.gameObject);
		}
	}
}
