using UnityEngine.UI;

namespace Photon.Pun.Demo.Cockpit
{
	public class CountOfPlayersOnMasterProperty : PropertyListenerBase
	{
		public Text Text;

		private int _cache;

		private void Update()
		{
			// Rebuilt from native code (token 0x06000179, RVA 0x57735BC)
			if (PhotonNetwork.NetworkingClient.Server == Photon.Realtime.ServerConnection.MasterServer) {
				if (PhotonNetwork.CountOfPlayersOnMaster != _cache) {
					var text = Text;
					_cache = PhotonNetwork.CountOfPlayersOnMaster;
					text.text = _cache.ToString();
					StartCoroutine(FadeOut(UpdateIndicator));
					return;
				}
				return;
			}
			if (_cache == -1) return;
			_cache = -1;
			Text.text = "n/a";
		}

		public CountOfPlayersOnMasterProperty()
		{
			// Rebuilt from native code (token 0x0600017A, RVA 0x5773704)
			_cache = -1;
		}
	}
}
