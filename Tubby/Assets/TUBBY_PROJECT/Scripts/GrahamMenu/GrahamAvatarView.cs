using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GrahamVR.Company
{
	[Serializable]
	public class GrahamAvatarView
	{
		public RectTransform root;

		public Image picture;

		public TextMeshProUGUI initials;

		public GrahamAvatarView()
		{
			// Rebuilt from native code (token 0x06001428, RVA 0x30ABDE8): base constructor only
		}

		public void Show(GrahamVRMenu menu, string url, string displayName)
		{
			// Rebuilt from native code (token 0x06001427, RVA 0x30AADBC)
			if (root == null) return;
			Sprite sprite;
			if (menu.Avatars == null) {
				sprite = null;
			} else {
				sprite = menu.Avatars.Get(url);
			}
			var flag = sprite != null;
			if (picture != null) {
				picture.enabled = flag;
				if (flag) {
					if (picture.sprite != sprite) {
						picture.sprite = sprite;
					}
				}
			}
			if (initials == null) return;
			initials.enabled = !flag;
			string text;
			if (!String.IsNullOrEmpty(displayName)) {
				text = displayName.Substring(0, 1).ToUpperInvariant();
			} else {
				text = "?";
			}
			if (initials.text == text) return;
			initials.text = text;
		}
	}
}
