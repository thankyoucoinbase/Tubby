using UnityEngine;
using UnityEngine.UI;

namespace Photon.Pun.Demo.Cockpit
{
	public class AppVersionProperty : MonoBehaviour
	{
		public Text Text;

		private string _cache;

		private void Update()
		{
			// Rebuilt from native code (token 0x06000171, RVA 0x57730F4)
			if (PhotonNetwork.AppVersion == _cache) return;
			_cache = PhotonNetwork.AppVersion;
			Text.text = _cache;
		}
	}
}
