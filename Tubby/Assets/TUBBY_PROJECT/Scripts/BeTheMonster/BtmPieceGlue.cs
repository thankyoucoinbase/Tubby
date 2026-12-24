using UnityEngine;

namespace GrahamVR.BTM
{
	[DefaultExecutionOrder(32100)]
	public class BtmPieceGlue : MonoBehaviour
	{
		private Transform body;

		private Transform limb;

		private Vector3 pos;

		private Quaternion rot;

		public void Init(Transform body, Transform limb)
		{
			// Rebuilt from native code (token 0x06000D17, RVA 0x2FF9ED8)
			this.body = body;
			this.limb = limb;
			pos = limb.InverseTransformPoint(body.position);
			var quaternion = Quaternion.Inverse(limb.rotation);
			var rotation = body.rotation;
			rot = new Quaternion(rotation.x * quaternion.w + rotation.w * quaternion.x + rotation.z * quaternion.y - rotation.y * quaternion.z, rotation.y * quaternion.w + quaternion.y * rotation.w + quaternion.z * rotation.x - quaternion.x * rotation.z, rotation.z * quaternion.w + quaternion.z * rotation.w + quaternion.x * rotation.y - quaternion.y * rotation.x, rotation.w * quaternion.w - quaternion.x * rotation.x - quaternion.y * rotation.y - quaternion.z * rotation.z);
		}

		private void LateUpdate()
		{
			// Rebuilt from native code (token 0x06000D18, RVA 0x2FFA008)
			if (!(bool)body) return;
			if (!(bool)limb) return;
			var transform = body;
			var vector3 = limb.TransformPoint(pos);
			var rotation = limb.rotation;
			transform.SetPositionAndRotation(vector3, new Quaternion(rotation.x * rot.w + rotation.w * rot.x + rotation.y * rot.z - rotation.z * rot.y, rotation.z * rot.x + (rotation.y * rot.w + rotation.w * rot.y) - rotation.x * rot.z, rotation.x * rot.y + (rotation.z * rot.w + rotation.w * rot.z) - rotation.y * rot.x, rotation.w * rot.w - rotation.x * rot.x - rotation.y * rot.y - rotation.z * rot.z));
		}
	}
}
