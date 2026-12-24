using UnityEngine.UI;

namespace Photon.Pun.Demo.Cockpit
{
	public class PingProperty : PropertyListenerBase
	{
		public Text Text;

		private int _cache;

		private void Update()
		{
			// Rebuilt from native code (token 0x0600019F, RVA 0x5775310)
			if (!PhotonNetwork.IsConnectedAndReady) {
				if (_cache == -1) return;
				_cache = -1;
				Text.text = "n/a"; return;
			}
			if (PhotonNetwork.GetPing() == _cache) return;
			var ping = PhotonNetwork.GetPing();
			var text = Text;
			_cache = ping;
			text.text = _cache.ToString() + " ms";
			StartCoroutine(FadeOut(UpdateIndicator));
		}

		public PingProperty()
		{
			// Rebuilt from native code (token 0x060001A0, RVA 0x5775470)
			_cache = -1;
		}
	}
}
