using UnityEngine.UI;

namespace Photon.Pun.Demo.Cockpit
{
	public class CurrentRoomEmptyRoomTtlProperty : PropertyListenerBase
	{
		public Text Text;

		private int _cache;

		private void Update()
		{
			// Rebuilt from native code (token 0x06000181, RVA 0x5773BAC)
			if (PhotonNetwork.CurrentRoom == null) {
				if (_cache == -1) return;
				_cache = -1;
				Text.text = "n/a"; return;
			}
			if (PhotonNetwork.CurrentRoom.EmptyRoomTtl == _cache) return;
			var text = Text;
			_cache = PhotonNetwork.CurrentRoom.EmptyRoomTtl;
			text.text = _cache.ToString();
			StartCoroutine(FadeOut(UpdateIndicator));
		}

		public CurrentRoomEmptyRoomTtlProperty()
		{
			// Rebuilt from native code (token 0x06000182, RVA 0x5773CFC)
			_cache = -1;
		}
	}
}
