using UnityEngine;

namespace GrahamVR.Interface
{
	[RequireComponent(typeof(Canvas))]
	public class GrahamVRProximityCanvas : MonoBehaviour
	{
		public float showDistance;

		public float hideDistance;

		public float fadeTime;

		private Canvas canvas;

		private CanvasGroup group;

		private Transform head;

		private float alpha;

		private bool shown;

		private float nextFarCheck;

		private void Awake()
		{
			// Rebuilt from native code (token 0x06000693, RVA 0x2F68E14)
			canvas = GetComponent<Canvas>();
			group = GetComponent<CanvasGroup>();
			if (group == null) {
				group = this.gameObject.AddComponent<CanvasGroup>();
			}
			alpha = 0f;
			group.alpha = 0;
			canvas.enabled = false;
		}

		private void OnEnable()
		{
			// Rebuilt from native code (token 0x06000694, RVA 0x2F68F54)
			nextFarCheck = 0f;
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x06000695, RVA 0x2F68F5C)
			if (!(!(alpha <= 0))) {
				if (Time.unscaledTime < nextFarCheck) return;
			}
			Transform transform;
			if (head == null || !head.gameObject.activeInHierarchy) {
				var main = Camera.main;
				if (main == null) {
					transform = null;
				} else {
					transform = main.transform;
				}
				head = transform;
				if (head == null) return;
			}
			var position = head.position;
			var position2 = this.transform.position;
			var local = (position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y));
			float num;
			if (!(Mathf.Sqrt(local) < showDistance)) {
				if (!(Mathf.Sqrt(local) > hideDistance)) {
					num = (!shown ? 0 : 1f);
				} else {
					shown = false;
					num = 0;
				}
			} else {
				shown = true;
				num = 1f;
			}
			var unscaledDeltaTime = Time.unscaledDeltaTime;
			var local2 = (!(Mathf.Abs(num - alpha) <= unscaledDeltaTime / (fadeTime < 0.01f ? 0.01f : fadeTime)) ? alpha + (!(num - alpha >= 0) ? -(unscaledDeltaTime / (fadeTime < 0.01f ? 0.01f : fadeTime)) : unscaledDeltaTime / (fadeTime < 0.01f ? 0.01f : fadeTime)) : num);
			alpha = local2;
			if (!((local2 > 0) == canvas.enabled)) {
				canvas.enabled = local2 > 0;
			}
			if (!(group.alpha == alpha)) {
				group.alpha = alpha;
			}
			if (local2 > 0) return;
			nextFarCheck = Time.unscaledTime + 0.2f;
		}

		public GrahamVRProximityCanvas()
		{
			// Rebuilt from native code (token 0x06000696, RVA 0x2F69264)
			showDistance = 3f; hideDistance = 5f;
			fadeTime = 0.35f;
		}
	}
}
