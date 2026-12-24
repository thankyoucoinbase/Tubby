using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Photon.Pun.Demo.Cockpit
{
	[RequireComponent(typeof(Toggle))]
	public class CurrentRoomIsOpenToggle : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
	{
		private Toggle _toggle;

		private void OnEnable()
		{
			// Rebuilt from native code (token 0x06000086, RVA 0x576C074)
			_toggle = GetComponent<UnityEngine.UI.Toggle>();
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x06000087, RVA 0x576C0CC)
			bool num;
			bool isOpen;
			if (PhotonNetwork.CurrentRoom == null && _toggle.interactable) {
				num = false;
				_toggle.interactable = num;
				if (PhotonNetwork.CurrentRoom == null) return;
				if ((PhotonNetwork.CurrentRoom.IsOpen ? 1 : 0) == (_toggle.isOn ? 1 : 0)) return;
				isOpen = PhotonNetwork.CurrentRoom.IsOpen;
			} else if (PhotonNetwork.CurrentRoom == null || _toggle.interactable) {
				if (PhotonNetwork.CurrentRoom == null) return;
				if ((PhotonNetwork.CurrentRoom.IsOpen ? 1 : 0) == (_toggle.isOn ? 1 : 0)) return;
				isOpen = PhotonNetwork.CurrentRoom.IsOpen;
			} else {
				num = true;
				_toggle.interactable = num;
				if (PhotonNetwork.CurrentRoom == null) return;
				if ((PhotonNetwork.CurrentRoom.IsOpen ? 1 : 0) == (_toggle.isOn ? 1 : 0)) return;
				isOpen = PhotonNetwork.CurrentRoom.IsOpen;
			}
			Debug.Log("Update toggle : PhotonNetwork.CurrentRoom.IsOpen = " + isOpen.ToString(), this);
			_toggle.isOn = PhotonNetwork.CurrentRoom.IsOpen;
		}

		public void ToggleValue(bool value)
		{
			// Rebuilt from native code (token 0x06000088, RVA 0x576C2BC)
			if (PhotonNetwork.CurrentRoom == null) return;
			Debug.Log("PhotonNetwork.CurrentRoom.IsOpen = " + value.ToString(), this);
			PhotonNetwork.CurrentRoom.IsOpen = value;
		}

		public void OnPointerClick(PointerEventData eventData)
		{
			// Rebuilt from native code (token 0x06000089, RVA 0x576C3D8)
			ToggleValue(_toggle.isOn);
		}
	}
}
