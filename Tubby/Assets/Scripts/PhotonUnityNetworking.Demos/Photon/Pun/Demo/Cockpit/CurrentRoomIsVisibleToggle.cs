using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Photon.Pun.Demo.Cockpit
{
	[RequireComponent(typeof(Toggle))]
	public class CurrentRoomIsVisibleToggle : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
	{
		private Toggle _toggle;

		private void OnEnable()
		{
			// Rebuilt from native code (token 0x0600008B, RVA 0x576C3F8)
			_toggle = GetComponent<UnityEngine.UI.Toggle>();
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x0600008C, RVA 0x576C450)
			bool num;
			bool isVisible;
			if (PhotonNetwork.CurrentRoom == null && _toggle.interactable) {
				num = false;
				_toggle.interactable = num;
				if (PhotonNetwork.CurrentRoom == null) return;
				if ((PhotonNetwork.CurrentRoom.IsVisible ? 1 : 0) == (_toggle.isOn ? 1 : 0)) return;
				isVisible = PhotonNetwork.CurrentRoom.IsVisible;
			} else if (PhotonNetwork.CurrentRoom == null || _toggle.interactable) {
				if (PhotonNetwork.CurrentRoom == null) return;
				if ((PhotonNetwork.CurrentRoom.IsVisible ? 1 : 0) == (_toggle.isOn ? 1 : 0)) return;
				isVisible = PhotonNetwork.CurrentRoom.IsVisible;
			} else {
				num = true;
				_toggle.interactable = num;
				if (PhotonNetwork.CurrentRoom == null) return;
				if ((PhotonNetwork.CurrentRoom.IsVisible ? 1 : 0) == (_toggle.isOn ? 1 : 0)) return;
				isVisible = PhotonNetwork.CurrentRoom.IsVisible;
			}
			Debug.Log("Update toggle : PhotonNetwork.CurrentRoom.IsVisible = " + isVisible.ToString(), this);
			_toggle.isOn = PhotonNetwork.CurrentRoom.IsVisible;
		}

		public void ToggleValue(bool value)
		{
			// Rebuilt from native code (token 0x0600008D, RVA 0x576C640)
			if (PhotonNetwork.CurrentRoom == null) return;
			Debug.Log("PhotonNetwork.CurrentRoom.IsVisible = " + value.ToString(), this);
			PhotonNetwork.CurrentRoom.IsVisible = value;
		}

		public void OnPointerClick(PointerEventData eventData)
		{
			// Rebuilt from native code (token 0x0600008E, RVA 0x576C75C)
			ToggleValue(_toggle.isOn);
		}
	}
}
