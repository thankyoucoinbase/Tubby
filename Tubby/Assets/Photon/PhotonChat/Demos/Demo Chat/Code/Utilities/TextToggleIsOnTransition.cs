using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Photon.Chat.DemoChat.Utilities
{
	[RequireComponent(typeof(Text))]
	public class TextToggleIsOnTransition : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
	{
		public Toggle toggle;

		private Text _text;

		public Color NormalOnColor;

		public Color NormalOffColor;

		public Color HoverOnColor;

		public Color HoverOffColor;

		private bool isHover;

		public void OnEnable()
		{
			// Rebuilt from native code (token 0x0600173F, RVA 0x30EEC84)
			_text = GetComponent<Text>();
			toggle.onValueChanged.AddListener(new UnityEngine.Events.UnityAction<bool>(OnValueChanged));
		}

		public void OnDisable()
		{
			// Rebuilt from native code (token 0x06001740, RVA 0x30EED5C)
			toggle.onValueChanged.RemoveListener(new UnityEngine.Events.UnityAction<bool>(OnValueChanged));
		}

		public void OnValueChanged(bool isOn)
		{
			// Rebuilt from native code (token 0x06001741, RVA 0x30EEE00)
			float g;
			float b;
			float a;
			float r;
			if (!isOn) {
				if (!isHover) {
					g = NormalOffColor.g;
					b = NormalOffColor.b;
					a = NormalOffColor.a;
					r = NormalOffColor.r;
				} else {
					g = NormalOnColor.g;
					b = NormalOnColor.b;
					a = NormalOnColor.a;
					r = NormalOnColor.r;
				}
			} else if (!isHover) {
				g = HoverOffColor.g;
				b = HoverOffColor.b;
				a = HoverOffColor.a;
				r = HoverOffColor.r;
			} else {
				g = HoverOnColor.g;
				b = HoverOnColor.b;
				a = HoverOnColor.a;
				r = HoverOnColor.r;
			}
			_text.color = new Color(r, g, b, a);
		}

		public void OnPointerEnter(PointerEventData eventData)
		{
			// Rebuilt from native code (token 0x06001742, RVA 0x30EEE90)
			isHover = true;
			float g;
			float b;
			float a;
			float r;
			if (!toggle.isOn) {
				g = HoverOffColor.g;
				b = HoverOffColor.b;
				a = HoverOffColor.a;
				r = HoverOffColor.r;
			} else {
				g = HoverOnColor.g;
				b = HoverOnColor.b;
				a = HoverOnColor.a;
				r = HoverOnColor.r;
			}
			_text.color = new Color(r, g, b, a);
		}

		public void OnPointerExit(PointerEventData eventData)
		{
			// Rebuilt from native code (token 0x06001743, RVA 0x30EEF04)
			isHover = false;
			float g;
			float b;
			float a;
			float r;
			if (!toggle.isOn) {
				g = NormalOffColor.g;
				b = NormalOffColor.b;
				a = NormalOffColor.a;
				r = NormalOffColor.r;
			} else {
				g = NormalOnColor.g;
				b = NormalOnColor.b;
				a = NormalOnColor.a;
				r = NormalOnColor.r;
			}
			_text.color = new Color(r, g, b, a);
		}

		public TextToggleIsOnTransition()
		{
			// Rebuilt from native code (token 0x06001744, RVA 0x30EEF74)
			HoverOnColor = new Color(0f, 0f, 0f, 1f); HoverOffColor = new Color(0f, 0f, 0f, 1f);
			NormalOnColor = new Color(1f, 1f, 1f, 1f); NormalOffColor = new Color(0f, 0f, 0f, 1f);
		}
	}
}
