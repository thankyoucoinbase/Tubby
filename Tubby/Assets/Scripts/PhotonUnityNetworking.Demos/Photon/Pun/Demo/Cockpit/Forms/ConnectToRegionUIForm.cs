using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Photon.Pun.Demo.Cockpit.Forms
{
	public class ConnectToRegionUIForm : MonoBehaviour
	{
		[Serializable]
		public class OnSubmitEvent : UnityEvent<string>
		{
		}

		public InputField RegionInput;

		public Dropdown RegionListInput;

		public OnSubmitEvent OnSubmit;

		public void Start()
		{
			// Rebuilt from native code (token 0x060001BB, RVA 0x5775E64)

		}

		public void EndEditOnEnter()
		{
			// Rebuilt from native code (token 0x060001BC, RVA 0x5775E68)
			if (!Input.GetKey(KeyCode.Return)) {
				if (!Input.GetKey(KeyCode.KeypadEnter)) return;
			}
			SubmitForm();
		}

		public void SetRegionFromDropDown(int index)
		{
			// Rebuilt from native code (token 0x060001BD, RVA 0x5775F00)
			if (index == 0) return;
			RegionInput.text = RegionListInput.options[index].text;
			RegionListInput.value = 0;
		}

		public void SubmitForm()
		{
			// Rebuilt from native code (token 0x060001BE, RVA 0x5775EA4)
			OnSubmit.Invoke(RegionInput.text);
		}
	}
}
