using UnityEngine;
using UnityEngine.UI;

namespace Photon.Pun.Demo.Cockpit
{
	[RequireComponent(typeof(Toggle))]
	public class CrcCheckToggle : MonoBehaviour
	{
		private Toggle _toggle;

		private bool registered;

		private void OnEnable()
		{
			// Rebuilt from native code (token 0x06000081, RVA 0x576BD80)
			_toggle = GetComponent<UnityEngine.UI.Toggle>();
			if (!registered) {
				registered = true;
				var onValueChanged = _toggle.onValueChanged;
				var unityAction = new UnityEngine.Events.UnityAction<bool>(ToggleValue);
				onValueChanged.AddListener(unityAction);
			}
		}

		private void OnDisable()
		{
			// Rebuilt from native code (token 0x06000082, RVA 0x576BE74)
			if (_toggle == null) return;
			registered = false;
			_toggle.onValueChanged.RemoveListener(new UnityEngine.Events.UnityAction<bool>(ToggleValue));
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x06000083, RVA 0x576BF64)
			if (PhotonNetwork.CrcCheckEnabled == _toggle.isOn) return;
			_toggle.isOn = PhotonNetwork.CrcCheckEnabled;
		}

		public void ToggleValue(bool value)
		{
			// Rebuilt from native code (token 0x06000084, RVA 0x576C014)
			PhotonNetwork.CrcCheckEnabled = value;
		}
	}
}
