using UnityEngine.UI;

namespace Photon.Pun.Demo.Cockpit
{
	public class CountOfPlayersProperty : PropertyListenerBase
	{
		public Text Text;

		private int _cache;

		private void Update()
		{
			// Rebuilt from native code (token 0x0600017B, RVA 0x5773710)
			if (PhotonNetwork.NetworkingClient.Server == Photon.Realtime.ServerConnection.MasterServer) {
				if (PhotonNetwork.CountOfPlayers != _cache) {
					var text = Text;
					_cache = PhotonNetwork.CountOfPlayers;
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

		public CountOfPlayersProperty()
		{
			// Rebuilt from native code (token 0x0600017C, RVA 0x5773858)
			_cache = -1;
		}
	}
}
