using UnityEngine.UI;

namespace Photon.Pun.Demo.Cockpit
{
	public class CurrentRoomIsOfflineProperty : PropertyListenerBase
	{
		public Text Text;

		private int _cache;

		private void Update()
		{
			// Rebuilt from native code (token 0x06000185, RVA 0x5773F00)
			if (PhotonNetwork.CurrentRoom == null) {
				if (_cache == -1) return;
				_cache = -1;
				Text.text = "n/a"; return;
			}
			if (!PhotonNetwork.CurrentRoom.IsOffline || !(_cache != 1)) {
				if (PhotonNetwork.CurrentRoom.IsOffline) return;
				if (_cache == 0) return;
			}
			_cache = (PhotonNetwork.CurrentRoom.IsOffline ? 1 : 0);
			Text.text = (!PhotonNetwork.CurrentRoom.IsOffline ? "false" : "true");
			StartCoroutine(FadeOut(UpdateIndicator));
		}

		public CurrentRoomIsOfflineProperty()
		{
			// Rebuilt from native code (token 0x06000186, RVA 0x57740C4)
			_cache = -1;
		}
	}
}
