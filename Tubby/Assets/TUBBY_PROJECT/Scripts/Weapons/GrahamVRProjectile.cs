using UnityEngine;

namespace GrahamVR.Company
{
	public class GrahamVRProjectile : MonoBehaviour
	{
		public Vector3 velocity;

		public bool useLocalVelocity;

		private Rigidbody eap;

		private void Awake()
		{
			// Rebuilt from native code (token 0x060015CE, RVA 0x30D278C)
			eap = GetComponent<Rigidbody>();
			if (eap == null) {
				eap = this.gameObject.GetComponentInParent<Rigidbody>();
			}
			if (!(bool)eap) return;
			eap.useGravity = true;
		}

		private void Start()
		{
			// Rebuilt from native code (token 0x060015CF, RVA 0x30D28B4)
			float x;
			float y;
			float z;
			if (eap != null) {
				var rigidbody = eap;
				if (!useLocalVelocity) {
					x = velocity.x;
					y = velocity.y;
					z = velocity.z;
				} else {
					var vector3 = this.transform.TransformDirection(velocity);
					x = vector3.x;
					y = vector3.y;
					z = vector3.z;
				}
				rigidbody.linearVelocity = new Vector3(x, y, z);
			}
		}
	}
}
