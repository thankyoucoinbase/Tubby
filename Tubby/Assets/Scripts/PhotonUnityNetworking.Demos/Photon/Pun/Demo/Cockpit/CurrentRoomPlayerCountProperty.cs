using UnityEngine.UI;

namespace Photon.Pun.Demo.Cockpit
{
	public class CurrentRoomPlayerCountProperty : PropertyListenerBase
	{
		public Text Text;

		private int _cache;

		private void Update()
		{
			// Rebuilt from native code (token 0x06000191, RVA 0x5774894)
			if (PhotonNetwork.CurrentRoom == null) {
				if (_cache == -1) return;
				_cache = -1;
				Text.text = "n/a"; return;
			}
			if (PhotonNetwork.CurrentRoom.PlayerCount == _cache) return;
			var text = Text;
			_cache = PhotonNetwork.CurrentRoom.PlayerCount;
			text.text = _cache.ToString();
			StartCoroutine(FadeOut(UpdateIndicator));
		}

		public CurrentRoomPlayerCountProperty()
		{
			// Rebuilt from native code (token 0x06000192, RVA 0x57749EC)
			_cache = -1;
		}
	}
}
