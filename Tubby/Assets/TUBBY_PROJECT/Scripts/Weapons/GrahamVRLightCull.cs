using UnityEngine;

namespace GrahamVR.Company
{
	public class GrahamVRLightCull : MonoBehaviour
	{
		public float disableDistance;

		private Light dzv;

		private Transform dzw;

		private void Start()
		{
			// Rebuilt from native code (token 0x060015C8, RVA 0x30D2240)
			dzv = GetComponent<Light>();
			if (!(dzv == null)) {
				if (Camera.main != null) {
					dzw = Camera.main.transform;
					return;
				}
			}
			Debug.LogWarning("...");
			this.enabled = false;
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x060015C9, RVA 0x30D239C)
			if (dzw == null) return;
			if (dzv != null) {
				var position = this.transform.position;
				var position2 = dzw.position;
				var local = (position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y));
				dzv.enabled = Mathf.Sqrt(local) <= disableDistance;
			}
		}

		public GrahamVRLightCull()
		{
			// Rebuilt from native code (token 0x060015CA, RVA 0x30D24C4): base constructor only
		}
	}
}
