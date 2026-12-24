using UnityEngine;

namespace Photon.Pun.Demo.Cockpit
{
	public class InfosPanelPlaceholder : MonoBehaviour
	{
		public PunCockpit Manager;

		private void OnEnable()
		{
			// Rebuilt from native code (token 0x060000DC, RVA 0x576EF20)
			Manager.RequestInfosPanel(this.gameObject);
		}
	}
}
