using UnityEngine.UI;

namespace Photon.Pun.Demo.Cockpit
{
	public class CountOfRoomsProperty : PropertyListenerBase
	{
		public Text Text;

		private int _cache;

		private void Update()
		{
			// Rebuilt from native code (token 0x0600017D, RVA 0x5773864)
			if (PhotonNetwork.NetworkingClient.Server == Photon.Realtime.ServerConnection.MasterServer) {
				if (PhotonNetwork.CountOfRooms != _cache) {
					var text = Text;
					_cache = PhotonNetwork.CountOfRooms;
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

		public CountOfRoomsProperty()
		{
			// Rebuilt from native code (token 0x0600017E, RVA 0x57739AC)
			_cache = -1;
		}
	}
}
