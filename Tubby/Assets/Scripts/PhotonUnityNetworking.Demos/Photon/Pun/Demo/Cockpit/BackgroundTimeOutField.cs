using UnityEngine;
using UnityEngine.UI;

namespace Photon.Pun.Demo.Cockpit
{
	public class BackgroundTimeOutField : MonoBehaviour
	{
		public InputField PropertyValueInput;

		private float _cache;

		private bool registered;

		private void OnEnable()
		{
			// Rebuilt from native code (token 0x0600007B, RVA 0x576BA58)
			if (!registered) {
				registered = true;
				var onDidEndEdit = PropertyValueInput.onEndEdit;
				var unityAction = new UnityEngine.Events.UnityAction<string>(OnEndEdit);
				onDidEndEdit.AddListener(unityAction);
			}
		}

		private void OnDisable()
		{
			// Rebuilt from native code (token 0x0600007C, RVA 0x576BB18)
			registered = false;
			PropertyValueInput.onEndEdit.RemoveListener(new UnityEngine.Events.UnityAction<string>(OnEndEdit));
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x0600007D, RVA 0x576BBC0)
			if (PhotonNetwork.KeepAliveInBackground != _cache) {
				var inputField = PropertyValueInput;
				_cache = PhotonNetwork.KeepAliveInBackground;
				var text = _cache.ToString("F1");
				inputField.text = text;
			}
		}

		public void OnEndEdit(string value)
		{
			// Rebuilt from native code (token 0x0600007E, RVA 0x576BC8C)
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
			// Rebuilt from native code (token 0x0600007F, RVA 0x576BCF8)
			var num = System.Single.Parse(value);
			_cache = num;
			PhotonNetwork.KeepAliveInBackground = num;
		}
	}
}
