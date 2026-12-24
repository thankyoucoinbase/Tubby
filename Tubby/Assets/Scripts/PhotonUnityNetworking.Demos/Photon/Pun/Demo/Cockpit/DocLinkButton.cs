using Photon.Pun.Demo.Shared;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Photon.Pun.Demo.Cockpit
{
	public class DocLinkButton : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
	{
		public DocLinks.DocTypes Type;

		public string Reference;

		public void Start()
		{
			// Rebuilt from native code (token 0x06000090, RVA 0x576C77C)

		}

		public void OnPointerClick(PointerEventData pointerEventData)
		{
			// Rebuilt from native code (token 0x06000091, RVA 0x576C780)
			UnityEngine.Application.OpenURL(DocLinks.GetLink(Type, Reference));
		}

		public DocLinkButton()
		{
			// Rebuilt from native code (token 0x06000092, RVA 0x576C818)
			Reference = "getting-started/pun-intro";
		}
	}
}
