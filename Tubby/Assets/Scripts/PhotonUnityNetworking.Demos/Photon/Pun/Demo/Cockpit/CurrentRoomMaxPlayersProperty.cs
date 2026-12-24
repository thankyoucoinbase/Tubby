using UnityEngine.UI;

namespace Photon.Pun.Demo.Cockpit
{
	public class CurrentRoomMaxPlayersProperty : PropertyListenerBase
	{
		public Text Text;

		private int _cache;

		private void Update()
		{
			// Rebuilt from native code (token 0x0600018D, RVA 0x57745CC)
			if (PhotonNetwork.CurrentRoom == null) {
				if (_cache == -1) return;
				_cache = -1;
				Text.text = "n/a"; return;
			}
			if (PhotonNetwork.CurrentRoom.MaxPlayers == _cache) return;
			var text = Text;
			_cache = PhotonNetwork.CurrentRoom.MaxPlayers;
			text.text = _cache.ToString();
			StartCoroutine(FadeOut(UpdateIndicator));
		}

		public CurrentRoomMaxPlayersProperty()
		{
			// Rebuilt from native code (token 0x0600018E, RVA 0x577471C)
			_cache = -1;
		}
	}
}
