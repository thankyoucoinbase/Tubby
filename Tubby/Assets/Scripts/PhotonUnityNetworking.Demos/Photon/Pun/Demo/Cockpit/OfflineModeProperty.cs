using UnityEngine.UI;

namespace Photon.Pun.Demo.Cockpit
{
	public class OfflineModeProperty : PropertyListenerBase
	{
		public Text Text;

		private int _cache;

		private void Update()
		{
			// Rebuilt from native code (token 0x0600019D, RVA 0x5775108)
			if (!PhotonNetwork.OfflineMode || !(_cache != 1)) {
				if (!(!PhotonNetwork.OfflineMode && _cache != 0)) {
					return;
				}
			}
			_cache = (PhotonNetwork.OfflineMode ? 1 : 0);
			Text.text = (!PhotonNetwork.OfflineMode ? "false" : "true");
			StartCoroutine(FadeOut(UpdateIndicator));
		}

		public OfflineModeProperty()
		{
			// Rebuilt from native code (token 0x0600019E, RVA 0x5775304)
			_cache = -1;
		}
	}
}
