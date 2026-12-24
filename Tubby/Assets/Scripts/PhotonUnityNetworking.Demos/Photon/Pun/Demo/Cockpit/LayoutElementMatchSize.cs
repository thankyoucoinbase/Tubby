using UnityEngine;
using UnityEngine.UI;

namespace Photon.Pun.Demo.Cockpit
{
	public class LayoutElementMatchSize : MonoBehaviour
	{
		public LayoutElement layoutElement;

		public RectTransform Target;

		public bool MatchHeight;

		public bool MatchWidth;

		private void Update()
		{
			// Rebuilt from native code (token 0x060000B0, RVA 0x576D3E0)
			if (!MatchHeight) return;
			if (layoutElement.minHeight != Target.sizeDelta.y) {
				var sizeDelta = Target.sizeDelta;
				layoutElement.minHeight = sizeDelta.y;
			}
		}

		public LayoutElementMatchSize()
		{
			// Rebuilt from native code (token 0x060000B1, RVA 0x576D470)
			MatchHeight = true;
		}
	}
}
