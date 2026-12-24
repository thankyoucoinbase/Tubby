using UnityEngine.UI;

namespace Photon.Pun.Demo.Cockpit
{
	public class CountOfPlayersInRoomProperty : PropertyListenerBase
	{
		public Text Text;

		private int _cache;

		private void Update()
		{
			// Rebuilt from native code (token 0x06000177, RVA 0x5773468)
			if (PhotonNetwork.NetworkingClient.Server == Photon.Realtime.ServerConnection.MasterServer) {
				if (PhotonNetwork.CountOfPlayersInRooms != _cache) {
					var text = Text;
					_cache = PhotonNetwork.CountOfPlayersInRooms;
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

		public CountOfPlayersInRoomProperty()
		{
			// Rebuilt from native code (token 0x06000178, RVA 0x57735B0)
			_cache = -1;
		}
	}
}
