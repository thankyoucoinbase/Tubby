using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Photon.Pun.Demo.Cockpit
{
	public class StringInputField : MonoBehaviour
	{
		[Serializable]
		public class OnSubmitEvent : UnityEvent<string>
		{
		}

		public InputField PropertyValueInput;

		public OnSubmitEvent OnSubmit;

		private bool registered;

		private void OnEnable()
		{
			// Rebuilt from native code (token 0x060000A6, RVA 0x576D054)
			if (!registered) {
				registered = true;
				var onDidEndEdit = PropertyValueInput.onEndEdit;
				var unityAction = new UnityAction<string>(EndEditOnEnter);
				onDidEndEdit.AddListener(unityAction);
			}
		}

		private void OnDisable()
		{
			// Rebuilt from native code (token 0x060000A7, RVA 0x576D114)
			registered = false;
			PropertyValueInput.onEndEdit.RemoveListener(new UnityAction<string>(EndEditOnEnter));
		}

		public void SetValue(string value)
		{
			// Rebuilt from native code (token 0x060000A8, RVA 0x5766B20)
			PropertyValueInput.text = value.ToString();
		}

		public void EndEditOnEnter(string value)
		{
			// Rebuilt from native code (token 0x060000A9, RVA 0x576D1BC)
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
			// Rebuilt from native code (token 0x060000AA, RVA 0x576D228)
			OnSubmit.Invoke(value);
		}
	}
}
