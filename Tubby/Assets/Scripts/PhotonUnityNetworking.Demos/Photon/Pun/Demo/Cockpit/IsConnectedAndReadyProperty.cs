using UnityEngine.UI;

namespace Photon.Pun.Demo.Cockpit
{
	public class IsConnectedAndReadyProperty : PropertyListenerBase
	{
		public Text Text;

		private int _cache;

		private void Update()
		{
			// Rebuilt from native code (token 0x06000199, RVA 0x5774E70)
			if (!PhotonNetwork.IsConnectedAndReady || !(_cache != 1)) {
				if (PhotonNetwork.IsConnectedAndReady) return;
				if (_cache == 0) return;
			}
			_cache = (PhotonNetwork.IsConnectedAndReady ? 1 : 0);
			Text.text = (PhotonNetwork.IsConnectedAndReady ? "true" : "false");
			StartCoroutine(FadeOut(UpdateIndicator));
		}

		public IsConnectedAndReadyProperty()
		{
			// Rebuilt from native code (token 0x0600019A, RVA 0x5774FB0)
			_cache = -1;
		}
	}
}
