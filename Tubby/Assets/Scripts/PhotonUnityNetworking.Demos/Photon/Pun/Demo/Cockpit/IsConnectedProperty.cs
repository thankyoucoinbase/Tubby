using UnityEngine.UI;

namespace Photon.Pun.Demo.Cockpit
{
	public class IsConnectedProperty : PropertyListenerBase
	{
		public Text Text;

		private int _cache;

		private void Update()
		{
			// Rebuilt from native code (token 0x0600019B, RVA 0x5774FBC)
			if (!PhotonNetwork.IsConnected || !(_cache != 1)) {
				if (PhotonNetwork.IsConnected) return;
				if (_cache == 0) return;
			}
			_cache = (PhotonNetwork.IsConnected ? 1 : 0);
			Text.text = (PhotonNetwork.IsConnected ? "true" : "false");
			StartCoroutine(FadeOut(UpdateIndicator));
		}

		public IsConnectedProperty()
		{
			// Rebuilt from native code (token 0x0600019C, RVA 0x57750FC)
			_cache = -1;
		}
	}
}
