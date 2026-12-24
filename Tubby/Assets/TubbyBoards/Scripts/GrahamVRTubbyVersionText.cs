using TMPro;
using UnityEngine;

namespace GrahamVR
{
	public class GrahamVRTubbyVersionText : MonoBehaviour
	{
		public TMP_Text target;

		public string format;

		private void Start()
		{
			// Rebuilt from native code (token 0x0600068E, RVA 0x2F68580)
			if (!((bool)target)) {
				target = GetComponent<TMP_Text>();
			}
			if (!(bool)target) return;
			target.text = System.String.Format(format, UnityEngine.Application.version);
		}

		public GrahamVRTubbyVersionText()
		{
			// Rebuilt from native code (token 0x0600068F, RVA 0x2F686B0)
			format = "Version {0}";
		}
	}
}
