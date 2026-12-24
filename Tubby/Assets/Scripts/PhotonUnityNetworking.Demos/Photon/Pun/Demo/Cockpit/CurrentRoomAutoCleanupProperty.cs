using UnityEngine.UI;

namespace Photon.Pun.Demo.Cockpit
{
	public class CurrentRoomAutoCleanupProperty : PropertyListenerBase
	{
		public Text Text;

		private int _cache;

		private void Update()
		{
			// Rebuilt from native code (token 0x0600017F, RVA 0x57739B8)
			if (PhotonNetwork.CurrentRoom != null) {
				if (PhotonNetwork.CurrentRoom.AutoCleanUp) {
					if (!PhotonNetwork.CurrentRoom.AutoCleanUp || !(_cache != 1)) {
						if (PhotonNetwork.CurrentRoom.AutoCleanUp) return;
						if (_cache == 0) return;
					}
					_cache = (PhotonNetwork.CurrentRoom.AutoCleanUp ? 1 : 0);
					Text.text = (!PhotonNetwork.CurrentRoom.AutoCleanUp ? "false" : "true");
					StartCoroutine(FadeOut(UpdateIndicator));
					return;
				}
			}
			if (_cache == -1) return;
			_cache = -1;
			Text.text = "n/a";
		}

		public CurrentRoomAutoCleanupProperty()
		{
			// Rebuilt from native code (token 0x06000180, RVA 0x5773BA0)
			_cache = -1;
		}
	}
}
