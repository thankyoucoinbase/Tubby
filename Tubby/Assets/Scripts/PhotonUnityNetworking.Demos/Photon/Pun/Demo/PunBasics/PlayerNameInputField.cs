using UnityEngine;
using UnityEngine.UI;

namespace Photon.Pun.Demo.PunBasics
{
	[RequireComponent(typeof(InputField))]
	public class PlayerNameInputField : MonoBehaviour
	{
		private const string playerNamePrefKey = "PlayerName";

		private void Start()
		{
			// Rebuilt from native code (token 0x06000204, RVA 0x5778EB0)
			string text;
			var empty = string.Empty;
			var inputField = GetComponent<InputField>();
			if (inputField == null) {
				text = empty;
			} else if (!PlayerPrefs.HasKey("PlayerName")) {
				text = empty;
			} else {
				var string2 = PlayerPrefs.GetString("PlayerName");
				inputField.text = string2;
				text = string2;
			}
			PhotonNetwork.NickName = text;
		}

		public void SetPlayerName(string value)
		{
			// Rebuilt from native code (token 0x06000205, RVA 0x5778FD0)
			if (!System.String.IsNullOrEmpty(value)) {
				PhotonNetwork.NickName = value;
				PlayerPrefs.SetString("PlayerName", value); return;
			}
			Debug.LogError("Player Name is null or empty");
		}
	}
}
