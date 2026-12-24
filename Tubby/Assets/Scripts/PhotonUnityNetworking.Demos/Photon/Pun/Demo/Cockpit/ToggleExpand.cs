using UnityEngine;
using UnityEngine.UI;

namespace Photon.Pun.Demo.Cockpit
{
	public class ToggleExpand : MonoBehaviour
	{
		public GameObject Content;

		public Toggle Toggle;

		private bool _init;

		private void OnEnable()
		{
			// Rebuilt from native code (token 0x060000AD, RVA 0x576D2D0)
			Content.SetActive(Toggle.isOn);
			if (!_init) {
				_init = true;
				Toggle.onValueChanged.AddListener(new UnityEngine.Events.UnityAction<bool>(HandleToggleOnValudChanged));
			}
			Content.SetActive(Toggle.isOn);
		}

		private void HandleToggleOnValudChanged(bool value)
		{
			// Rebuilt from native code (token 0x060000AE, RVA 0x576D3BC)
			Content.SetActive(value);
		}
	}
}
