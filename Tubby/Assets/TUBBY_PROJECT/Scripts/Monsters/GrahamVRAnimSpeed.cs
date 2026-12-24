using UnityEngine;

namespace GrahamVR.Bots
{
	public class GrahamVRAnimSpeed : MonoBehaviour
	{
		private static readonly int SpeedId;

		private Vector3 lastPos;

		public float speedMultiplier;

		public Animator animator;

		private void Start()
		{
			// Rebuilt from native code (token 0x0600075F, RVA 0x2F778C0)
			lastPos = this.transform.position;
			if (animator != null) return;
			animator = GetComponentInChildren<Animator>();
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x06000760, RVA 0x2F77994)
			float num;
			var position = this.transform.position;
			if (!(Time.deltaTime > 0)) {
				num = 0;
			} else {
				var deltaTime = Time.deltaTime;
				num = Mathf.Sqrt((position.x - lastPos.x) * (position.x - lastPos.x) + (position.z - lastPos.z) * (position.z - lastPos.z)) / deltaTime;
			}
			if (animator != null) {
				if (animator.runtimeAnimatorController != null) {
					animator.SetFloat(GrahamVRAnimSpeed.SpeedId, num * speedMultiplier, 0.15f, Time.deltaTime);
				}
			}
			lastPos = this.transform.position;
		}

		public GrahamVRAnimSpeed()
		{
			// Rebuilt from native code (token 0x06000761, RVA 0x2F77B70)
			speedMultiplier = 1f;
		}

		static GrahamVRAnimSpeed()
		{
			// Rebuilt from native code (token 0x06000762, RVA 0x2F77B80)
			GrahamVRAnimSpeed.SpeedId = Animator.StringToHash("Speed");
		}
	}
}
