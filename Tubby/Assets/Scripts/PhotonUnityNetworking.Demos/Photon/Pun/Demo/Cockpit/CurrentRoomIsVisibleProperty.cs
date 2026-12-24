using UnityEngine.UI;

namespace Photon.Pun.Demo.Cockpit
{
	public class CurrentRoomIsVisibleProperty : PropertyListenerBase
	{
		public Text Text;

		private int _cache;

		private void Update()
		{
			// Rebuilt from native code (token 0x06000189, RVA 0x57742A0)
			if (PhotonNetwork.CurrentRoom == null) {
				if (_cache == -1) return;
				_cache = -1;
				Text.text = "n/a"; return;
			}
			if (!PhotonNetwork.CurrentRoom.IsVisible || !(_cache != 1)) {
				if (PhotonNetwork.CurrentRoom.IsVisible) return;
				if (_cache == 0) return;
			}
			_cache = (PhotonNetwork.CurrentRoom.IsVisible ? 1 : 0);
			Text.text = (!PhotonNetwork.CurrentRoom.IsVisible ? "false" : "true");
			StartCoroutine(FadeOut(UpdateIndicator));
		}

		public CurrentRoomIsVisibleProperty()
		{
			// Rebuilt from native code (token 0x0600018A, RVA 0x5774464)
			_cache = -1;
		}
	}
}
