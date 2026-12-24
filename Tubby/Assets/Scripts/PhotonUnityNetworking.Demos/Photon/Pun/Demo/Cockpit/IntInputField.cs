using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Photon.Pun.Demo.Cockpit
{
	public class IntInputField : MonoBehaviour
	{
		[Serializable]
		public class OnSubmitEvent : UnityEvent<int>
		{
		}

		public InputField PropertyValueInput;

		public OnSubmitEvent OnSubmit;

		private bool registered;

		private void OnEnable()
		{
			// Rebuilt from native code (token 0x0600009F, RVA 0x576CDB8)
			if (!registered) {
				registered = true;
				var onDidEndEdit = PropertyValueInput.onEndEdit;
				var unityAction = new UnityAction<string>(EndEditOnEnter);
				onDidEndEdit.AddListener(unityAction);
			}
		}

		private void OnDisable()
		{
			// Rebuilt from native code (token 0x060000A0, RVA 0x576CE78)
			registered = false;
			PropertyValueInput.onEndEdit.RemoveListener(new UnityAction<string>(EndEditOnEnter));
		}

		public void SetValue(int value)
		{
			// Rebuilt from native code (token 0x060000A1, RVA 0x5766AE0)
			PropertyValueInput.text = value.ToString();
		}

		public void EndEditOnEnter(string value)
		{
			// Rebuilt from native code (token 0x060000A2, RVA 0x576CF20)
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
			// Rebuilt from native code (token 0x060000A3, RVA 0x576CF8C)
			int num = 0;
			Int32.TryParse(value, out num);
			OnSubmit.Invoke(num);
		}
	}
}
