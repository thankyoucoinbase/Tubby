using UnityEngine;
using UnityEngine.UI;

namespace Photon.Pun.Demo.Cockpit
{
	public class UserIdField : MonoBehaviour
	{
		public PunCockpit Manager;

		public InputField PropertyValueInput;

		private string _cache;

		private bool registered;

		private void OnEnable()
		{
			// Rebuilt from native code (token 0x0600016B, RVA 0x5772E78)
			if (!registered) {
				registered = true;
				var onDidEndEdit = PropertyValueInput.onEndEdit;
				var unityAction = new UnityEngine.Events.UnityAction<string>(OnEndEdit);
				onDidEndEdit.AddListener(unityAction);
			}
		}

		private void OnDisable()
		{
			// Rebuilt from native code (token 0x0600016C, RVA 0x5772F38)
			registered = false;
			PropertyValueInput.onEndEdit.RemoveListener(new UnityEngine.Events.UnityAction<string>(OnEndEdit));
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x0600016D, RVA 0x5772FE0)
			if (Manager.UserId == _cache) return;
			_cache = Manager.UserId;
			PropertyValueInput.text = _cache;
		}

		public void OnEndEdit(string value)
		{
			// Rebuilt from native code (token 0x0600016E, RVA 0x5773050)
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
			// Rebuilt from native code (token 0x0600016F, RVA 0x57730BC)
			_cache = value;
			Manager.UserId = _cache;
		}
	}
}
