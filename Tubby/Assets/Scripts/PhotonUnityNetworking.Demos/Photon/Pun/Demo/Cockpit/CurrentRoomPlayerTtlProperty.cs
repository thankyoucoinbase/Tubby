using UnityEngine.UI;

namespace Photon.Pun.Demo.Cockpit
{
	public class CurrentRoomPlayerTtlProperty : PropertyListenerBase
	{
		public Text Text;

		private int _cache;

		private void Update()
		{
			// Rebuilt from native code (token 0x06000193, RVA 0x57749F8)
			if (PhotonNetwork.CurrentRoom == null) {
				if (_cache == -1) return;
				_cache = -1;
				Text.text = "n/a"; return;
			}
			if (PhotonNetwork.CurrentRoom.PlayerTtl == _cache) return;
			var text = Text;
			_cache = PhotonNetwork.CurrentRoom.PlayerTtl;
			text.text = _cache.ToString();
			StartCoroutine(FadeOut(UpdateIndicator));
		}

		public CurrentRoomPlayerTtlProperty()
		{
			// Rebuilt from native code (token 0x06000194, RVA 0x5774B48)
			_cache = -1;
		}
	}
}
