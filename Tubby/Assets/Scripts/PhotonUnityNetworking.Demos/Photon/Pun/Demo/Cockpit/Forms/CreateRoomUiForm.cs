using System;
using Photon.Realtime;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Photon.Pun.Demo.Cockpit.Forms
{
	public class CreateRoomUiForm : MonoBehaviour
	{
		[Serializable]
		public class OnSubmitEvent : UnityEvent<string, string, LobbyType, string[]>
		{
		}

		public InputField RoomNameInput;

		public InputField LobbyNameInput;

		public InputField ExpectedUsersInput;

		public Dropdown LobbyTypeInput;

		public OnSubmitEvent OnSubmit;

		public void Start()
		{
			// Rebuilt from native code (token 0x060001C1, RVA 0x5775FF4)

		}

		public void EndEditOnEnter()
		{
			// Rebuilt from native code (token 0x060001C2, RVA 0x5775FF8)
			if (!Input.GetKey(KeyCode.Return)) {
				if (!Input.GetKey(KeyCode.KeypadEnter)) return;
			}
			SubmitForm();
		}

		public void SubmitForm()
		{
		}
	}
}
