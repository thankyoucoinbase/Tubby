using UnityEngine;

namespace GrahamVR
{
	public class GrahamVRUIFadeByDistance : MonoBehaviour
	{
		public Transform cameraTransform;

		public Transform targetObject;

		public CanvasGroup canvasGroup;

		public float minDistance;

		public float maxDistance;

		public GameObject enableWhenInvisible;

		private bool lastInactive;

		private float lastAlpha;

		private float checkInterval;

		private float checkTimer;

		private Vector3 lastCamPos;

		private Vector3 lastTargetPos;

		private void Start()
		{
			// Rebuilt from native code (token 0x06000690, RVA 0x2F68708)
			Transform transform;
			if (!((bool)cameraTransform)) {
				var main = Camera.main;
				if ((object)main == null) {
					transform = null;
				} else {
					transform = main.transform;
				}
				cameraTransform = transform;
			}
			float x;
			float y;
			float z;
			if (!(bool)cameraTransform) {
				x = Vector3.zero.x;
				y = Vector3.zero.y;
				z = Vector3.zero.z;
			} else {
				var position = cameraTransform.position;
				x = position.x;
				y = position.y;
				z = position.z;
			}
			lastCamPos = new Vector3(x, y, z);
			float x_2;
			float y_2;
			float z_2;
			if (!(bool)targetObject) {
				x_2 = Vector3.zero.x;
				y_2 = Vector3.zero.y;
				z_2 = Vector3.zero.z;
			} else {
				var position2 = targetObject.position;
				x_2 = position2.x;
				y_2 = position2.y;
				z_2 = position2.z;
			}
			lastTargetPos = new Vector3(x_2, y_2, z_2);
			if (!(bool)enableWhenInvisible) return;
			enableWhenInvisible.SetActive(true);
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x06000691, RVA 0x2F688D4)
			int num;
			if (!(bool)cameraTransform) {
				num = 0;
			} else {
				var position = cameraTransform.position;
				num = (!((position.z - lastCamPos.z) * (position.z - lastCamPos.z) + ((position.x - lastCamPos.x) * (position.x - lastCamPos.x) + (position.y - lastCamPos.y) * (position.y - lastCamPos.y)) < 9.9999994e-11f) ? 1 : 0);
			}
			int num2;
			if (!(bool)targetObject) {
				num2 = 0;
			} else {
				var position2 = targetObject.position;
				num2 = (!((position2.z - lastTargetPos.z) * (position2.z - lastTargetPos.z) + ((position2.x - lastTargetPos.x) * (position2.x - lastTargetPos.x) + (position2.y - lastTargetPos.y) * (position2.y - lastTargetPos.y)) < 9.9999994e-11f) ? 1 : 0);
			}
			var local = checkTimer + Time.unscaledDeltaTime;
			checkTimer = local;
			if ((num | num2) == 0) {
				if (!(local >= checkInterval)) return;
			}
			float x;
			float y;
			float z;
			if (!(bool)cameraTransform) {
				x = lastCamPos.x;
				y = lastCamPos.y;
				z = lastCamPos.z;
				lastCamPos = new Vector3(x, y, z);
			} else {
				var position3 = cameraTransform.position;
				x = position3.x;
				y = position3.y;
				z = position3.z;
				lastCamPos = new Vector3(x, y, z);
			}
			float z_2;
			float y_2;
			float x_2;
			if (!(bool)targetObject) {
				z_2 = lastTargetPos.z;
				y_2 = lastTargetPos.y;
				x_2 = lastTargetPos.x;
			} else {
				var position4 = targetObject.position;
				z_2 = position4.z;
				y_2 = position4.y;
				x_2 = position4.x;
			}
			var y_3 = lastCamPos.y;
			var x_3 = lastCamPos.x;
			lastTargetPos.x = x_2;
			lastTargetPos.y = y_2;
			var z_3 = lastCamPos.z;
			lastTargetPos.z = z_2;
			checkTimer = 0f;
			float num3;
			float num4;
			if (minDistance == maxDistance) {
				num3 = 0;
				num4 = maxDistance;
			} else {
				var local2 = (z_3 - z_2) * (z_3 - z_2) + ((x_3 - x_2) * (x_3 - x_2) + (y_3 - y_2) * (y_3 - y_2));
				num3 = (((Mathf.Sqrt(local2) - minDistance) / (maxDistance - minDistance)) < 0 ? 0 : ((Mathf.Sqrt(local2) - minDistance) / (maxDistance - minDistance) > 1f ? 1f : (Mathf.Sqrt(local2) - minDistance) / (maxDistance - minDistance)));
				num4 = ((Mathf.Sqrt(local2) - minDistance) / (maxDistance - minDistance) > 1f ? 1f : (Mathf.Sqrt(local2) - minDistance) / (maxDistance - minDistance));
			}
			if (!(Mathf.Abs(lastAlpha - (1f - num3)) < ((Mathf.Abs(1f - num3) > Mathf.Abs(lastAlpha) ? Mathf.Abs(1f - num3) : Mathf.Abs(lastAlpha)) * 1e-06f > (Mathf.Epsilon * 8f) ? (Mathf.Abs(1f - num3) > Mathf.Abs(lastAlpha) ? Mathf.Abs(1f - num3) : Mathf.Abs(lastAlpha)) * 1e-06f : Mathf.Epsilon * 8f))) {
				if (!(bool)canvasGroup) {
					lastAlpha = 1f - num3;
				} else {
					canvasGroup.alpha = 1f - num3;
					lastAlpha = 1f - num3;
				}
			}
			bool num5;
			if (!(1f - num3 <= 0) || lastInactive) {
				if (!(1f - num3 > 0.001f) || !lastInactive) {
					if (!(bool)enableWhenInvisible) return;
					if ((Mathf.Abs(0 - (1f - num3)) < (System.Math.Max(Mathf.Abs(1f - num3), 0) * 1e-06f > (Mathf.Epsilon * 8f) ? System.Math.Max(Mathf.Abs(1f - num3), 0) * 1e-06f : Mathf.Epsilon * 8f)) == enableWhenInvisible.activeSelf) return;
					enableWhenInvisible.SetActive(Mathf.Abs(0 - (1f - num3)) < (System.Math.Max(Mathf.Abs(1f - num3), 0) * 1e-06f > (Mathf.Epsilon * 8f) ? System.Math.Max(Mathf.Abs(1f - num3), 0) * 1e-06f : Mathf.Epsilon * 8f));
					return;
				}
				if (!(bool)canvasGroup || canvasGroup.gameObject.activeSelf) {
					num5 = false;
					lastInactive = num5;
					if (!(bool)enableWhenInvisible) return;
					if ((Mathf.Abs(0 - (1f - num3)) < (System.Math.Max(Mathf.Abs(1f - num3), 0) * 1e-06f > (Mathf.Epsilon * 8f) ? System.Math.Max(Mathf.Abs(1f - num3), 0) * 1e-06f : Mathf.Epsilon * 8f)) == enableWhenInvisible.activeSelf) return;
					enableWhenInvisible.SetActive(Mathf.Abs(0 - (1f - num3)) < (System.Math.Max(Mathf.Abs(1f - num3), 0) * 1e-06f > (Mathf.Epsilon * 8f) ? System.Math.Max(Mathf.Abs(1f - num3), 0) * 1e-06f : Mathf.Epsilon * 8f));
					return;
				}
				canvasGroup.gameObject.SetActive(true);
				num5 = false;
				lastInactive = num5;
				if (!(bool)enableWhenInvisible) return;
				if ((Mathf.Abs(0 - (1f - num3)) < (System.Math.Max(Mathf.Abs(1f - num3), 0) * 1e-06f > (Mathf.Epsilon * 8f) ? System.Math.Max(Mathf.Abs(1f - num3), 0) * 1e-06f : Mathf.Epsilon * 8f)) == enableWhenInvisible.activeSelf) return;
				enableWhenInvisible.SetActive(Mathf.Abs(0 - (1f - num3)) < (System.Math.Max(Mathf.Abs(1f - num3), 0) * 1e-06f > (Mathf.Epsilon * 8f) ? System.Math.Max(Mathf.Abs(1f - num3), 0) * 1e-06f : Mathf.Epsilon * 8f));
				return;
			}
			if (!(!((bool)canvasGroup) || !canvasGroup.gameObject.activeSelf)) {
				canvasGroup.gameObject.SetActive(false);
			}
			num5 = true;
			lastInactive = num5;
			if (!(bool)enableWhenInvisible) return;
			if ((Mathf.Abs(0 - (1f - num3)) < (System.Math.Max(Mathf.Abs(1f - num3), 0) * 1e-06f > (Mathf.Epsilon * 8f) ? System.Math.Max(Mathf.Abs(1f - num3), 0) * 1e-06f : Mathf.Epsilon * 8f)) == enableWhenInvisible.activeSelf) return;
			enableWhenInvisible.SetActive(Mathf.Abs(0 - (1f - num3)) < (System.Math.Max(Mathf.Abs(1f - num3), 0) * 1e-06f > (Mathf.Epsilon * 8f) ? System.Math.Max(Mathf.Abs(1f - num3), 0) * 1e-06f : Mathf.Epsilon * 8f));
		}

		public GrahamVRUIFadeByDistance()
		{
			// Rebuilt from native code (token 0x06000692, RVA 0x2F68DF4)
			minDistance = 5f; maxDistance = 20f;
			lastAlpha = -1f; checkInterval = 0.1f;
		}
	}
}
