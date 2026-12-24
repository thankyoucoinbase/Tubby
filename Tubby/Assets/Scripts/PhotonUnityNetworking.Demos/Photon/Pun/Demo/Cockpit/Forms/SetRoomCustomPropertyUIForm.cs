using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Photon.Pun.Demo.Cockpit.Forms
{
	public class SetRoomCustomPropertyUIForm : MonoBehaviour
	{
		[Serializable]
		public class OnSubmitEvent : UnityEvent<string>
		{
		}

		public InputField PropertyValueInput;

		public OnSubmitEvent OnSubmit;

		public void Start()
		{
			// Rebuilt from native code (token 0x060001CE, RVA 0x5776408)

		}

		public void EndEditOnEnter()
		{
			// Rebuilt from native code (token 0x060001CF, RVA 0x577640C)
			if (!Input.GetKey(KeyCode.Return)) {
				if (!Input.GetKey(KeyCode.KeypadEnter)) return;
			}
			SubmitForm();
		}

		public void SubmitForm()
		{
			// Rebuilt from native code (token 0x060001D0, RVA 0x5776448)
			OnSubmit.Invoke(PropertyValueInput.text);
		}
	}
}
