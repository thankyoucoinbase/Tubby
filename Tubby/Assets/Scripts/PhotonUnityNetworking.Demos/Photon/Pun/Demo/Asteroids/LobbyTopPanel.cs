using UnityEngine;
using UnityEngine.UI;

namespace Photon.Pun.Demo.Asteroids
{
	public class LobbyTopPanel : MonoBehaviour
	{
		private readonly string connectionStatusMessage;

		[Header("UI References")]
		public Text ConnectionStatusText;

		public void Update()
		{
			// Rebuilt from native code (token 0x060002E7, RVA 0x5785828)
			ConnectionStatusText.text = connectionStatusMessage + ((Photon.Realtime.ClientState)PhotonNetwork.NetworkClientState).ToString();
		}

		public LobbyTopPanel()
		{
			// Rebuilt from native code (token 0x060002E8, RVA 0x57858EC)
			connectionStatusMessage = "    Connection Status: ";
		}
	}
}
