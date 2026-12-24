using UnityEngine;
using UnityEngine.UI;

namespace GrahamVR.BTM
{
	[RequireComponent(typeof(RectTransform))]
	public class GrahamVRBtmTintGroup : MaskableGraphic
	{
		public override Color color
		{
			get
			{
				// Rebuilt from native code (token 0x06000F43, RVA 0x3036878)
				return base.color;
			}
			set
			{
				// Rebuilt from native code (token 0x06000F44, RVA 0x3036884)
				base.color = value;
				foreach (var current in this.transform) {
					var graphic = ((Transform)current).GetComponent<Graphic>();
					if ((bool)graphic) {
						if (graphic != this) {
							graphic.color = value;
						}
					}
				}
			}
		}

		protected override void OnPopulateMesh(VertexHelper vh)
		{
			// Rebuilt from native code (token 0x06000F45, RVA 0x3036C20)
			vh.Clear();
		}

		public override bool Raycast(Vector2 sp, Camera eventCamera)
		{
			// Rebuilt from native code (token 0x06000F46, RVA 0x3036C38)
			return false;
		}
	}
}
