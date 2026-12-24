using UnityEngine.UI;

namespace Photon.Pun.Demo.Cockpit
{
	public class CurrentRoomExpectedUsersProperty : PropertyListenerBase
	{
		public Text Text;

		private string[] _cache;

		private void Update()
		{
			// Rebuilt from native code (token 0x06000183, RVA 0x5773D08)
			if (PhotonNetwork.CurrentRoom == null || PhotonNetwork.CurrentRoom.ExpectedUsers == null) {
				if (_cache == null) return;
				_cache = null;
				Text.text = "n/a"; return;
			}
			if (!(_cache == null || !(PhotonNetwork.CurrentRoom.ExpectedUsers == null || !(!System.Linq.Enumerable.SequenceEqual<string>(PhotonNetwork.CurrentRoom.ExpectedUsers, _cache))))) {
				if (PhotonNetwork.CurrentRoom.ExpectedUsers != null) return;
				if (_cache == null) return;
			}
			Text.text = System.String.Join("\n", PhotonNetwork.CurrentRoom.ExpectedUsers);
			StartCoroutine(FadeOut(UpdateIndicator));
		}
	}
}
