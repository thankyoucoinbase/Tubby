using UnityEngine;

namespace GrahamVR.Networking
{
	public class GrahamVRAwayPanel : MonoBehaviour
	{
		public Transform head;

		public float distance;

		public float heightOffset;

		public float tiltDegrees;

		private void OnEnable()
		{
			// Rebuilt from native code (token 0x0600089A, RVA 0x2F9C098)
			LateUpdate();
		}

		private void LateUpdate()
		{
			// Rebuilt from native code (token 0x0600089B, RVA 0x2F9C09C)
			float z;
			float x;
			float y;
			float num;
			float num2;
			float num3;
			float z_2;
			float x_2;
			float y_2;
			if (head != null) {
				var forward = head.forward;
				var local = Vector3.up.z * Vector3.up.z + (Vector3.up.x * Vector3.up.x + Vector3.up.y * Vector3.up.y);
				if (local < Mathf.Epsilon) {
					z = forward.z;
					x = forward.x;
					y = forward.y;
				} else {
					z = forward.z - Vector3.up.z * (forward.z * Vector3.up.z + (forward.x * Vector3.up.x + forward.y * Vector3.up.y)) / local;
					x = forward.x - Vector3.up.x * (forward.z * Vector3.up.z + (forward.x * Vector3.up.x + forward.y * Vector3.up.y)) / local;
					y = forward.y - Vector3.up.y * (forward.z * Vector3.up.z + (forward.x * Vector3.up.x + forward.y * Vector3.up.y)) / local;
				}
				if (!(x * x + y * y + z * z < 0.001f)) {
					num = z;
					num2 = x;
					num3 = y;
				} else {
					var up = head.up;
					var local2 = Vector3.up.z * Vector3.up.z + (Vector3.up.x * Vector3.up.x + Vector3.up.y * Vector3.up.y);
					if (local2 < Mathf.Epsilon) {
						num = up.z;
						num2 = up.x;
						num3 = up.y;
					} else {
						num = up.z - Vector3.up.z * (up.z * Vector3.up.z + (up.x * Vector3.up.x + up.y * Vector3.up.y)) / local2;
						num2 = up.x - Vector3.up.x * (up.z * Vector3.up.z + (up.x * Vector3.up.x + up.y * Vector3.up.y)) / local2;
						num3 = up.y - Vector3.up.y * (up.z * Vector3.up.z + (up.x * Vector3.up.x + up.y * Vector3.up.y)) / local2;
					}
				}
				if (!(Mathf.Sqrt(num * num + (num2 * num2 + num3 * num3)) > 1e-05f)) {
					z_2 = Vector3.zero.z;
					x_2 = Vector3.zero.x;
					y_2 = Vector3.zero.y;
				} else {
					z_2 = num / Mathf.Sqrt(num * num + (num2 * num2 + num3 * num3));
					x_2 = num2 / Mathf.Sqrt(num * num + (num2 * num2 + num3 * num3));
					y_2 = num3 / Mathf.Sqrt(num * num + (num2 * num2 + num3 * num3));
				}
				var lossyScale = head.lossyScale;
				var transform = this.transform;
				var position = head.position;
				var num4 = distance;
				var num5 = heightOffset;
				var z_3 = Vector3.up.z;
				var y_3 = Vector3.up.y;
				var x_3 = Vector3.up.x;
				var quaternion = Quaternion.LookRotation(new Vector3(x_2, y_2, z_2), new Vector3(Vector3.up.x, Vector3.up.y, z_3));
				var quaternion2 = Quaternion.Euler(tiltDegrees, 0f, 0f);
				transform.SetPositionAndRotation(new Vector3(position.x + lossyScale.y * (x_2 * num4 + x_3 * num5), position.y + lossyScale.y * (y_2 * num4 + y_3 * num5), position.z + lossyScale.y * (z_2 * num4 + z_3 * num5)), new Quaternion(quaternion.y * quaternion2.z + (quaternion.w * quaternion2.x + quaternion.x * quaternion2.w) - quaternion.z * quaternion2.y, quaternion.z * quaternion2.x + (quaternion.w * quaternion2.y + quaternion.y * quaternion2.w) - quaternion.x * quaternion2.z, quaternion.x * quaternion2.y + (quaternion.w * quaternion2.z + quaternion.z * quaternion2.w) - quaternion.y * quaternion2.x, quaternion.w * quaternion2.w - quaternion.x * quaternion2.x - quaternion.y * quaternion2.y - quaternion.z * quaternion2.z));
			}
		}

		public GrahamVRAwayPanel()
		{
			// Rebuilt from native code (token 0x0600089C, RVA 0x2F9C554)
			tiltDegrees = 15f;
			distance = 0.55f; heightOffset = -0.15f;
		}
	}
}
