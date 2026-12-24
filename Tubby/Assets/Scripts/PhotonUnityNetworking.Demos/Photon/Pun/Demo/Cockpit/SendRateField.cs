using UnityEngine;
using UnityEngine.UI;

namespace Photon.Pun.Demo.Cockpit
{
	public class SendRateField : MonoBehaviour
	{
		public InputField PropertyValueInput;

		private int _cache;

		private bool registered;

		private void OnEnable()
		{
			// Rebuilt from native code (token 0x060000BA, RVA 0x576D83C)
			if (!registered) {
				registered = true;
				var onDidEndEdit = PropertyValueInput.onEndEdit;
				var unityAction = new UnityEngine.Events.UnityAction<string>(OnEndEdit);
				onDidEndEdit.AddListener(unityAction);
			}
		}

		private void OnDisable()
		{
			// Rebuilt from native code (token 0x060000BB, RVA 0x576D8FC)
			registered = false;
			PropertyValueInput.onEndEdit.RemoveListener(new UnityEngine.Events.UnityAction<string>(OnEndEdit));
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x060000BC, RVA 0x576D9A4)
			if (PhotonNetwork.SendRate != _cache) {
				var inputField = PropertyValueInput;
				_cache = PhotonNetwork.SendRate;
				var text = _cache.ToString();
				inputField.text = text;
			}
		}

		public void OnEndEdit(string value)
		{
			// Rebuilt from native code (token 0x060000BD, RVA 0x576DA58)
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
			// Rebuilt from native code (token 0x060000BE, RVA 0x576DAC4)
			var num = System.Int32.Parse(value);
			_cache = num;
			PhotonNetwork.SendRate = num;
		}
	}
}
