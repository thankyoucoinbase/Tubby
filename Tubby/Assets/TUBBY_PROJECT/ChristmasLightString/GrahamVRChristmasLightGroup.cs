using UnityEngine;

namespace GrahamVR.Company
{
	[AddComponentMenu("Graham Company/Christmas Light Group")]
	public class GrahamVRChristmasLightGroup : MonoBehaviour
	{
		private void Start()
		{
			// Rebuilt from native code (token 0x06001330, RVA 0x309439C)
			if (!UnityEngine.Application.isPlaying) return;
			var componentsInChildren = GetComponentsInChildren<GrahamVRChristmasLightString>(true);
			for (int local = 0; local < componentsInChildren.Length; local++) {
				componentsInChildren[local].ClearLightmap();
			}
			StaticBatchingUtility.Combine(this.gameObject);
		}

		public GrahamVRChristmasLightGroup()
		{
			// Rebuilt from native code (token 0x06001331, RVA 0x3094584): base constructor only
		}
	}
}
