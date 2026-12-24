using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Photon.Chat.DemoChat.Utilities
{
	[RequireComponent(typeof(Text))]
	public class TextButtonTransition : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
	{
		private Text _text;

		public Color NormalColor;

		public Color HoverColor;

		public void Awake()
		{
			// Rebuilt from native code (token 0x0600173B, RVA 0x30EEBB8)
			_text = GetComponent<Text>();
		}

		public void OnPointerEnter(PointerEventData eventData)
		{
			// Rebuilt from native code (token 0x0600173C, RVA 0x30EEC10)
			_text.color = HoverColor;
		}

		public void OnPointerExit(PointerEventData eventData)
		{
			// Rebuilt from native code (token 0x0600173D, RVA 0x30EEC3C)
			_text.color = NormalColor;
		}

		public TextButtonTransition()
		{
			// Rebuilt from native code (token 0x0600173E, RVA 0x30EEC68)
			HoverColor = new Color(0f, 0f, 0f, 1f);
			NormalColor = new Color(1f, 1f, 1f, 1f);
		}
	}
}
