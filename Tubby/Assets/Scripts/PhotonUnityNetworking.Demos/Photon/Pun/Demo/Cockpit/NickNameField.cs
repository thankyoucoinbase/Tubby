using UnityEngine;
using UnityEngine.UI;

namespace Photon.Pun.Demo.Cockpit
{
	public class NickNameField : MonoBehaviour
	{
		public InputField PropertyValueInput;

		private string _cache;

		private bool registered;

		private void OnEnable()
		{
			// Rebuilt from native code (token 0x060000B2, RVA 0x576D480)
			if (!registered) {
				registered = true;
				var onDidEndEdit = PropertyValueInput.onEndEdit;
				var unityAction = new UnityEngine.Events.UnityAction<string>(OnEndEdit);
				onDidEndEdit.AddListener(unityAction);
			}
		}

		private void OnDisable()
		{
			// Rebuilt from native code (token 0x060000B3, RVA 0x576D540)
			registered = false;
			PropertyValueInput.onEndEdit.RemoveListener(new UnityEngine.Events.UnityAction<string>(OnEndEdit));
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x060000B4, RVA 0x576D5E8)
			if (PhotonNetwork.NickName == _cache) return;
			_cache = PhotonNetwork.NickName;
			PropertyValueInput.text = _cache;
		}

		public void OnEndEdit(string value)
		{
			// Rebuilt from native code (token 0x060000B5, RVA 0x576D69C)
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
			// Rebuilt from native code (token 0x060000B6, RVA 0x576D708)
			_cache = value;
			PhotonNetwork.NickName = _cache;
		}
	}
}
