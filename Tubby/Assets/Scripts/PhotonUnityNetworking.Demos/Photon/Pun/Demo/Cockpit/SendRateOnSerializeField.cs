using UnityEngine;
using UnityEngine.UI;

namespace Photon.Pun.Demo.Cockpit
{
	public class SendRateOnSerializeField : MonoBehaviour
	{
		public InputField PropertyValueInput;

		private int _cache;

		private bool registered;

		private void OnEnable()
		{
			// Rebuilt from native code (token 0x060000C0, RVA 0x576DB48)
			if (!registered) {
				registered = true;
				var onDidEndEdit = PropertyValueInput.onEndEdit;
				var unityAction = new UnityEngine.Events.UnityAction<string>(OnEndEdit);
				onDidEndEdit.AddListener(unityAction);
			}
		}

		private void OnDisable()
		{
			// Rebuilt from native code (token 0x060000C1, RVA 0x576DC08)
			registered = false;
			PropertyValueInput.onEndEdit.RemoveListener(new UnityEngine.Events.UnityAction<string>(OnEndEdit));
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x060000C2, RVA 0x576DCB0)
			if (PhotonNetwork.SerializationRate != _cache) {
				var inputField = PropertyValueInput;
				_cache = PhotonNetwork.SerializationRate;
				var text = _cache.ToString();
				inputField.text = text;
			}
		}

		public void OnEndEdit(string value)
		{
			// Rebuilt from native code (token 0x060000C3, RVA 0x576DD64)
			if (!Input.GetKey(KeyCode.Return)) {
				if (!Input.GetKey(KeyCode.KeypadEnter)) {
					if (!Input.GetKey(KeyCode.Tab)) {
						SubmitForm(null); return;
					}
				}
			}
			value.Trim();
			SubmitForm(null);
		}

		public void SubmitForm(string value)
		{
			// Rebuilt from native code (token 0x060000C4, RVA 0x576DDC8)
			var num = System.Int32.Parse(PropertyValueInput.text);
			_cache = num;
			PhotonNetwork.SerializationRate = num;
		}
	}
}
