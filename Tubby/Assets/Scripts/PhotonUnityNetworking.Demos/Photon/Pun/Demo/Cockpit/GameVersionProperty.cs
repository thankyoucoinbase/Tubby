using UnityEngine;
using UnityEngine.UI;

namespace Photon.Pun.Demo.Cockpit
{
	public class GameVersionProperty : MonoBehaviour
	{
		public Text Text;

		private string _cache;

		private void Update()
		{
			// Rebuilt from native code (token 0x06000197, RVA 0x5774D40)
			if (PhotonNetwork.GameVersion == _cache) return;
			_cache = PhotonNetwork.GameVersion;
			Text.text = _cache;
		}
	}
}
