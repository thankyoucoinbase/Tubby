using UnityEngine;

namespace GrahamVR
{
	public class GrahamGoreOrgan : MonoBehaviour
	{
		public float beat;

		private Vector3 size;

		private float squash;

		private float speed;

		private float born;

		private void Start()
		{
			// Rebuilt from native code (token 0x0600007B, RVA 0x2F507F0)
			size = this.transform.localScale;
			born = Time.time;
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x0600007C, RVA 0x2F5082C)
			var local = speed + Time.deltaTime * (squash * -260f + speed * -9f);
			speed = local;
			var deltaTime = Time.deltaTime;
			squash = ((squash + local * deltaTime) < -0.3f ? -0.3f : (squash + local * deltaTime > 0.3f ? 0.3f : squash + local * deltaTime));
			var time = Time.time;
			float num;
			if (!(beat > 0)) {
				num = 0;
			} else {
				var num2 = Mathf.Sin((time - born) * 9f);
				num = (num2 < 0 ? 0 : num2) * 0.09f * ((1f - (time - born) / beat) < 0 ? 0 : (1f - (time - born) / beat > 1f ? 1f : 1f - (time - born) / beat));
			}
			this.transform.localScale = new Vector3(size.x * (num + (squash * 0.5f + 1f)), size.y * (1f - squash), size.z * (num + (squash * 0.5f + 1f)));
		}

		private void OnCollisionEnter(Collision c)
		{
			// Rebuilt from native code (token 0x0600007D, RVA 0x2F50958)
			var relativeVelocity = c.relativeVelocity;
			speed = speed + System.Math.Min(Mathf.Sqrt(relativeVelocity.z * relativeVelocity.z + (relativeVelocity.x * relativeVelocity.x + relativeVelocity.y * relativeVelocity.y)), 5f) * 1.6f;
		}
	}
}
