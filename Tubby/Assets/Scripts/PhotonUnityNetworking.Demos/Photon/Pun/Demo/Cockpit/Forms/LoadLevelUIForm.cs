using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Photon.Pun.Demo.Cockpit.Forms
{
	public class LoadLevelUIForm : MonoBehaviour
	{
		[Serializable]
		public class OnSubmitEvent : UnityEvent<string>
		{
		}

		public InputField PropertyValueInput;

		public OnSubmitEvent OnSubmit;

		public void Start()
		{
			// Rebuilt from native code (token 0x060001C9, RVA 0x577631C)

		}

		public void EndEditOnEnter()
		{
			// Rebuilt from native code (token 0x060001CA, RVA 0x5776320)
			if (!Input.GetKey(KeyCode.Return)) {
				if (!Input.GetKey(KeyCode.KeypadEnter)) return;
			}
			SubmitForm();
		}

		public void SubmitForm()
		{
			// Rebuilt from native code (token 0x060001CB, RVA 0x577635C)
			OnSubmit.Invoke(PropertyValueInput.text);
		}
	}
}
