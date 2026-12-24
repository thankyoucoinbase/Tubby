using UnityEngine;

namespace Photon.Pun.Demo.SlotRacer.Utils
{
	[ExecuteInEditMode]
	public class SplineWalker : MonoBehaviour
	{
		public BezierSpline spline;

		public float Speed;

		public bool lookForward;

		public bool reverse;

		private float progress;

		public float currentDistance;

		public float currentClampedDistance;

		public void SetPositionOnSpline(float position)
		{
			// Rebuilt from native code (token 0x0600023F, RVA 0x5779E5C)
			currentDistance = position;
			ExecutePositioning();
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x06000240, RVA 0x577B870)
			currentDistance = currentDistance + Speed * Time.deltaTime;
			ExecutePositioning();
		}

		public void ExecutePositioning()
		{
			// Rebuilt from native code (token 0x06000241, RVA 0x57799CC)
			if (spline == null) return;
			this.transform.position = spline.GetPositionAtDistance(currentDistance, reverse);
			currentDistance = currentDistance + Speed * Time.deltaTime;
			if (!lookForward) return;
			this.transform.LookAt(spline.GetPositionAtDistance(currentDistance + 1f, reverse));
		}
	}
}
