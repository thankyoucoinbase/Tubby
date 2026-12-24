using UnityEngine;
using UnityEngine.EventSystems;

namespace Photon.Pun.Demo.Cockpit
{
	public class OnlineDocButton : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
	{
		public string Url;

		public void OnPointerClick(PointerEventData pointerEventData)
		{
			// Rebuilt from native code (token 0x060000B8, RVA 0x576D788)
			UnityEngine.Application.OpenURL(Url);
		}

		public OnlineDocButton()
		{
			// Rebuilt from native code (token 0x060000B9, RVA 0x576D7E4)
			Url = "https://doc.photonengine.com/en-us/pun/v2/getting-started/pun-intro";
		}
	}
}
