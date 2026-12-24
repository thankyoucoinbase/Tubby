using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Photon.Pun.Demo.Cockpit
{
	public class BoolInputField : MonoBehaviour
	{
		[Serializable]
		public class OnSubmitEvent : UnityEvent<bool>
		{
		}

		public Toggle PropertyValueInput;

		public OnSubmitEvent OnSubmit;

		private bool registered;

		private void OnEnable()
		{
			// Rebuilt from native code (token 0x06000099, RVA 0x576CBA4)
			if (!registered) {
				registered = true;
				var onValueChanged = PropertyValueInput.onValueChanged;
				var unityAction = new UnityAction<bool>(OnValueChanged);
				onValueChanged.AddListener(unityAction);
			}
		}

		private void OnDisable()
		{
			// Rebuilt from native code (token 0x0600009A, RVA 0x576CC64)
			registered = false;
			PropertyValueInput.onValueChanged.RemoveListener(new UnityAction<bool>(OnValueChanged));
		}

		private void OnValueChanged(bool value)
		{
			// Rebuilt from native code (token 0x0600009B, RVA 0x576CD0C)
			OnSubmit.Invoke(PropertyValueInput.isOn);
		}

		public void SetValue(bool value)
		{
			// Rebuilt from native code (token 0x0600009C, RVA 0x5766B5C)
			PropertyValueInput.isOn = value;
		}
	}
}
