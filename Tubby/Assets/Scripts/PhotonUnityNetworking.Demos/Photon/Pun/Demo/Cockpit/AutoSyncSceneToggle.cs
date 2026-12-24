using UnityEngine;
using UnityEngine.UI;

namespace Photon.Pun.Demo.Cockpit
{
	[RequireComponent(typeof(Toggle))]
	public class AutoSyncSceneToggle : MonoBehaviour
	{
		private Toggle _toggle;

		private bool registered;

		private void OnEnable()
		{
			// Rebuilt from native code (token 0x06000076, RVA 0x576B708)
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
			// Rebuilt from native code (token 0x06000077, RVA 0x576B7FC)
			if (_toggle == null) return;
			registered = false;
			_toggle.onValueChanged.RemoveListener(new UnityEngine.Events.UnityAction<bool>(ToggleValue));
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x06000078, RVA 0x576B8EC)
			if ((PhotonNetwork.AutomaticallySyncScene ? 1 : 0) == (_toggle.isOn ? 1 : 0)) return;
			_toggle.isOn = PhotonNetwork.AutomaticallySyncScene;
		}

		public void ToggleValue(bool value)
		{
			// Rebuilt from native code (token 0x06000079, RVA 0x576B9F8)
			PhotonNetwork.AutomaticallySyncScene = value;
		}
	}
}
