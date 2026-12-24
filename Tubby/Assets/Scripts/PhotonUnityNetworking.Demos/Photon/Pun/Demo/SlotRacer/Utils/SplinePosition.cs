using UnityEngine;

namespace Photon.Pun.Demo.SlotRacer.Utils
{
	[ExecuteInEditMode]
	public class SplinePosition : MonoBehaviour
	{
		public BezierSpline Spline;

		public bool reverse;

		public bool lookForward;

		public float currentDistance;

		public float currentClampedDistance;

		private float LastDistance;

		public void SetPositionOnSpline(float position)
		{
			// Rebuilt from native code (token 0x0600023B, RVA 0x577B754)
			currentDistance = position;
			ExecutePositioning();
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x0600023C, RVA 0x577B864)
			ExecutePositioning();
		}

		private void ExecutePositioning()
		{
			// Rebuilt from native code (token 0x0600023D, RVA 0x577B75C)
			if (Spline == null) return;
			if (LastDistance != currentDistance) {
				LastDistance = currentDistance;
				this.transform.position = Spline.GetPositionAtDistance(currentDistance, reverse);
				if (!lookForward) {
					return;
				}
				var transform = this.transform;
				var positionAtDistance = Spline.GetPositionAtDistance(currentDistance + 1f, reverse);
				transform.LookAt(positionAtDistance);
			}
		}
	}
}
