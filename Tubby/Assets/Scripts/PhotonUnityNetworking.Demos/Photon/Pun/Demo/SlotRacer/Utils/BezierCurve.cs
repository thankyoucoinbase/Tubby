using UnityEngine;

namespace Photon.Pun.Demo.SlotRacer.Utils
{
	public class BezierCurve : MonoBehaviour
	{
		public Vector3[] points;

		public Vector3 GetPoint(float t)
		{
			return default;
		}

		public Vector3 GetVelocity(float t)
		{
			return default;
		}

		public Vector3 GetDirection(float t)
		{
			// Rebuilt from native code (token 0x06000225, RVA 0x577A534)
			float x;
			float y;
			float z;
			var velocity = GetVelocity(t);
			if (!(Mathf.Sqrt(velocity.z * velocity.z + (velocity.x * velocity.x + velocity.y * velocity.y)) > 1e-05f)) {
				x = Vector3.zero.x;
				y = Vector3.zero.y;
				z = Vector3.zero.z;
			} else {
				x = velocity.x / Mathf.Sqrt(velocity.z * velocity.z + (velocity.x * velocity.x + velocity.y * velocity.y));
				y = velocity.y / Mathf.Sqrt(velocity.z * velocity.z + (velocity.x * velocity.x + velocity.y * velocity.y));
				z = velocity.z / Mathf.Sqrt(velocity.z * velocity.z + (velocity.x * velocity.x + velocity.y * velocity.y));
			}
			return new Vector3(x, y, z);
		}

		public void Reset()
		{
			// Rebuilt from native code (token 0x06000226, RVA 0x577A608)
			var vector3Array = new Vector3[4];
			vector3Array[0].z = 0f;
			vector3Array[0].x = 1f; vector3Array[0].y = 0f;
			vector3Array[1].z = 0f;
			vector3Array[1].x = 2f; vector3Array[1].y = 0f;
			vector3Array[2].z = 0f;
			vector3Array[2].x = 3f; vector3Array[2].y = 0f;
			vector3Array[3].z = 0f;
			vector3Array[3].x = 4f; vector3Array[3].y = 0f;
			points = vector3Array;
		}
	}
}
