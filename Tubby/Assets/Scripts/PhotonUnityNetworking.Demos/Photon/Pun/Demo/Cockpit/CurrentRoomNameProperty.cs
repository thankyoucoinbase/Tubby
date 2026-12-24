using UnityEngine.UI;

namespace Photon.Pun.Demo.Cockpit
{
	public class CurrentRoomNameProperty : PropertyListenerBase
	{
		public Text Text;

		private string _cache;

		private void Update()
		{
			// Rebuilt from native code (token 0x0600018F, RVA 0x5774728)
			if (PhotonNetwork.CurrentRoom == null) {
				if (_cache == null) {
					_cache = null;
					Text.text = "n/a"; return;
				}
				return;
			}
			if (PhotonNetwork.CurrentRoom.Name == _cache) return;
			_cache = PhotonNetwork.CurrentRoom.Name;
			Text.text = _cache.ToString();
			StartCoroutine(FadeOut(UpdateIndicator));
		}
	}
}
