using Photon.Realtime;
using UnityEngine.UI;

namespace Photon.Pun.Demo.Cockpit
{
	public class ServerProperty : PropertyListenerBase
	{
		public Text Text;

		private ServerConnection _cache;

		private void Update()
		{
			// Rebuilt from native code (token 0x060001AC, RVA 0x5775790)
			if (PhotonNetwork.Server == _cache) return;
			var text = Text;
			_cache = PhotonNetwork.Server;
			text.text = ((ServerConnection)PhotonNetwork.Server).ToString();
			StartCoroutine(FadeOut(UpdateIndicator));
		}
	}
}
