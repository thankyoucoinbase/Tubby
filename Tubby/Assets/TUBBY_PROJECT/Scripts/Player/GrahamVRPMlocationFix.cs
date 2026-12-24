using UnityEngine;

namespace GrahamVR
{
	public class GrahamVRPMlocationFix : MonoBehaviour
	{
		public Transform head;

		public LayerMask layerMask;

		private void Update()
		{
			// Rebuilt from native code (token 0x06000276, RVA 0x31153F8)
			if (!(bool)head) return;
			var num = (int)layerMask;
			if (!Physics.Raycast(head.position, new Vector3(Vector3.down.x, Vector3.down.y, Vector3.down.z), out var raycastHit, float.PositiveInfinity, num)) return;
			if (!(bool)this.transform) return;
			var position = head.position;
			this.transform.position = new Vector3(position.x, raycastHit.point.y, position.z);
		}
	}
}
