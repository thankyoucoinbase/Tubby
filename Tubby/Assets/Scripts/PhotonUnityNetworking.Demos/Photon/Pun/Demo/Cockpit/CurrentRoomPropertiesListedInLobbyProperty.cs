using UnityEngine.UI;

namespace Photon.Pun.Demo.Cockpit
{
	public class CurrentRoomPropertiesListedInLobbyProperty : PropertyListenerBase
	{
		public Text Text;

		private string[] _cache;

		private void Update()
		{
			// Rebuilt from native code (token 0x06000195, RVA 0x5774B54)
			if (PhotonNetwork.CurrentRoom == null) {
				if (_cache == null) return;
				_cache = null;
				Text.text = "n/a"; return;
			}
			if (_cache != null) {
				if (System.Linq.Enumerable.SequenceEqual<string>(PhotonNetwork.CurrentRoom.PropertiesListedInLobby, _cache)) return;
			}
			var obj = PhotonNetwork.CurrentRoom.PropertiesListedInLobby.Clone();
			_cache = obj as string[];
			var array = obj as string[];
			Text.text = System.String.Join("\n", PhotonNetwork.CurrentRoom.PropertiesListedInLobby);
			StartCoroutine(FadeOut(UpdateIndicator));
		}
	}
}
