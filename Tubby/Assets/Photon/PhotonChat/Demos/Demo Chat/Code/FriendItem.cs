using UnityEngine;
using UnityEngine.UI;

namespace Photon.Chat.DemoChat
{
	public class FriendItem : MonoBehaviour
	{
		public Text NameLabel;

		public Text StatusLabel;

		public Text Health;

		[HideInInspector]
		public string FriendId
		{
			get
			{
				// Rebuilt from native code (token 0x0600172A, RVA 0x30EE728)
				return NameLabel.text;
			}
			set
			{
				// Rebuilt from native code (token 0x06001729, RVA 0x30ED938)
				NameLabel.text = value;
			}
		}

		public void Awake()
		{
			// Rebuilt from native code (token 0x0600172B, RVA 0x30EE748)
			Health.text = string.Empty;
		}

		public void OnFriendStatusUpdate(int status, bool gotMessage, object message)
		{
			// Rebuilt from native code (token 0x0600172C, RVA 0x30EE0A8)
			string text = default;
			string empty = default;
			switch (status) {
				case 1:
					text = "Invisible";
					break;
				case 2:
					text = "Online";
					break;
				case 3:
					text = "Away";
					break;
				case 4:
					text = "Do not disturb";
					break;
				case 5:
					text = "Looking For Game/Group";
					break;
				case 6:
					text = "Playing";
					break;
				default:
					text = "Offline";
					break;
			}
			StatusLabel.text = text;
			if (!gotMessage) return;
			if (message == null) {
				empty = string.Empty;
			} else {
				var array = message as string[];
				if (array == null) {
					empty = string.Empty;
				} else if (array.Length < 2) {
					empty = string.Empty;
				} else {
					empty = array[1] + "%";
				}
			}
			Health.text = empty;
		}
	}
}
