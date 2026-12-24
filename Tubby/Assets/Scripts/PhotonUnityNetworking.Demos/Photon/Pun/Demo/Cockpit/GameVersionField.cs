using UnityEngine;
using UnityEngine.UI;

namespace Photon.Pun.Demo.Cockpit
{
	public class GameVersionField : MonoBehaviour
	{
		public InputField PropertyValueInput;

		private string _cache;

		private bool registered;

		private void OnEnable()
		{
			// Rebuilt from native code (token 0x06000093, RVA 0x576C870)
			if (!registered) {
				registered = true;
				var onDidEndEdit = PropertyValueInput.onEndEdit;
				var unityAction = new UnityEngine.Events.UnityAction<string>(OnEndEdit);
				onDidEndEdit.AddListener(unityAction);
			}
		}

		private void OnDisable()
		{
			// Rebuilt from native code (token 0x06000094, RVA 0x576C930)
			registered = false;
			PropertyValueInput.onEndEdit.RemoveListener(new UnityEngine.Events.UnityAction<string>(OnEndEdit));
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x06000095, RVA 0x576C9D8)
			if (PhotonNetwork.PhotonServerSettings.AppSettings.AppVersion == _cache) return;
			_cache = PhotonNetwork.PhotonServerSettings.AppSettings.AppVersion;
			PropertyValueInput.text = _cache;
		}

		public void OnEndEdit(string value)
		{
			// Rebuilt from native code (token 0x06000096, RVA 0x576CAA8)
			if (!Input.GetKey(KeyCode.Return)) {
				if (!Input.GetKey(KeyCode.KeypadEnter)) {
					if (!Input.GetKey(KeyCode.Tab)) {
						SubmitForm(value);
						return;
					}
				}
			}
			SubmitForm(value.Trim());
		}

		public void SubmitForm(string value)
		{
			// Rebuilt from native code (token 0x06000097, RVA 0x576CB14)
			_cache = value;
			PunCockpit.Instance.GameVersionOverride = _cache;
		}
	}
}
