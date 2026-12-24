using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Photon.Pun.Demo.Cockpit.Forms
{
	public class UserIdUiForm : MonoBehaviour
	{
		[Serializable]
		public class OnSubmitEvent : UnityEvent<string>
		{
		}

		public const string UserIdPlayerPref = "PunUserId";

		public InputField idInput;

		public OnSubmitEvent OnSubmit;

		public void Start()
		{
			// Rebuilt from native code (token 0x060001D3, RVA 0x57764F4)
			var string2 = PlayerPrefs.GetString("PunUserId");
			if (!String.IsNullOrEmpty(string2)) {
				idInput.text = string2;
			}
		}

		public void EndEditOnEnter()
		{
			// Rebuilt from native code (token 0x060001D4, RVA 0x5776570)
			if (!Input.GetKey(KeyCode.Return)) {
				if (!Input.GetKey(KeyCode.KeypadEnter)) return;
			}
			SubmitForm();
		}

		public void SubmitForm()
		{
			// Rebuilt from native code (token 0x060001D5, RVA 0x57765AC)
			PlayerPrefs.SetString("PunUserId", idInput.text);
			OnSubmit.Invoke(idInput.text);
		}
	}
}
