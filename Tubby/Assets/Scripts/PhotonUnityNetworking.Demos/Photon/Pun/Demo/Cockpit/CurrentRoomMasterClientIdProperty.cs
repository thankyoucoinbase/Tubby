using UnityEngine.UI;

namespace Photon.Pun.Demo.Cockpit
{
	public class CurrentRoomMasterClientIdProperty : PropertyListenerBase
	{
		public Text Text;

		private int _cache;

		private void Update()
		{
			// Rebuilt from native code (token 0x0600018B, RVA 0x5774470)
			if (PhotonNetwork.CurrentRoom == null) {
				if (_cache == -1) return;
				_cache = -1;
				Text.text = "n/a"; return;
			}
			if (PhotonNetwork.CurrentRoom.masterClientId == _cache) return;
			var text = Text;
			_cache = PhotonNetwork.CurrentRoom.masterClientId;
			text.text = _cache.ToString();
			StartCoroutine(FadeOut(UpdateIndicator));
		}

		public CurrentRoomMasterClientIdProperty()
		{
			// Rebuilt from native code (token 0x0600018C, RVA 0x57745C0)
			_cache = -1;
		}
	}
}
