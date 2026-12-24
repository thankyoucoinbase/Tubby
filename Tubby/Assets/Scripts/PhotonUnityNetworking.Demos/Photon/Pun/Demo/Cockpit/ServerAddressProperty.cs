using UnityEngine;
using UnityEngine.UI;

namespace Photon.Pun.Demo.Cockpit
{
	public class ServerAddressProperty : MonoBehaviour
	{
		public Text Text;

		private string _cache;

		private void Update()
		{
			// Rebuilt from native code (token 0x060001AA, RVA 0x5775678)
			if (!PhotonNetwork.IsConnectedAndReady) {
				if (_cache == "n/a") return;
				_cache = "n/a";
			} else {
				if (PhotonNetwork.ServerAddress == _cache) return;
				_cache = PhotonNetwork.ServerAddress;
			}
			Text.text = _cache;
		}
	}
}
