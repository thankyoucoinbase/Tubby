using UnityEngine.UI;

namespace Photon.Pun.Demo.Cockpit
{
	public class CurrentRoomIsOpenProperty : PropertyListenerBase
	{
		public Text Text;

		private int _cache;

		private void Update()
		{
			// Rebuilt from native code (token 0x06000187, RVA 0x57740D0)
			if (PhotonNetwork.CurrentRoom == null) {
				if (_cache == -1) return;
				_cache = -1;
				Text.text = "n/a"; return;
			}
			if (!PhotonNetwork.CurrentRoom.IsOpen || !(_cache != 1)) {
				if (PhotonNetwork.CurrentRoom.IsOpen) return;
				if (_cache == 0) return;
			}
			_cache = (PhotonNetwork.CurrentRoom.IsOpen ? 1 : 0);
			Text.text = (!PhotonNetwork.CurrentRoom.IsOpen ? "false" : "true");
			StartCoroutine(FadeOut(UpdateIndicator));
		}

		public CurrentRoomIsOpenProperty()
		{
			// Rebuilt from native code (token 0x06000188, RVA 0x5774294)
			_cache = -1;
		}
	}
}
