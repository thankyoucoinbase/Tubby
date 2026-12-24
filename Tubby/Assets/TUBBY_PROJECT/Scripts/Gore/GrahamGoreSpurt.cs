using UnityEngine;

namespace GrahamVR
{
	public class GrahamGoreSpurt : MonoBehaviour
	{
		public ParticleSystem ps;

		public float seconds;

		public float strength;

		private float t;

		private float beat;

		private float period;

		private float owed;

		private Vector3 last;

		private bool moved;

		private void Update()
		{
			// Rebuilt from native code (token 0x06000074, RVA 0x2F4F8B4)
			float dt = Time.deltaTime;
			t += dt;
			float life = Mathf.Clamp01(1f - t / (seconds * 2f));
			if (ps == null || life <= 0f)
			{
				if (t > seconds * 2f + 2.5f) Destroy(gameObject);
				return;
			}
			if (dt <= 0f) return;
			Vector3 pos = transform.position;
			Vector3 fwd = transform.forward;
			Vector3 carry = moved ? Vector3.ClampMagnitude((pos - last) / dt, 6f) : Vector3.zero;
			last = pos;
			moved = true;
			beat += dt;
			if (beat > period)
			{
				beat = 0f;
				period = Random.Range(0.5f, 0.68f);
			}
			float pulse = Mathf.Pow(Mathf.Clamp01(1f - beat / 0.28f), 1.6f);
			owed = Mathf.Min(owed + dt * (strength * (life * life * (pulse * 420f + (Application.isMobilePlatform ? 40f : 90f)))), 12f);
			var emit = new ParticleSystem.EmitParams();
			while (owed >= 1f)
			{
				owed -= 1f;
				float jitter = Random.Range(0.93f, 1.07f);
				Vector3 dir = (fwd + Random.insideUnitSphere * ((1f - pulse) * 0.14f + 0.05f)).normalized;
				float speed = ((life * 0.65f + 0.35f) * (pulse * 1.9f) + 0.3f) * strength * jitter;
				Vector3 v = carry + dir * speed;
				emit.velocity = v;
				emit.position = pos + fwd * 0.015f + v * (dt * Random.value);
				emit.startSize = (pulse * 0.45f + 0.85f) * Random.Range(0.0028f, 0.006f);
				ps.Emit(emit, 1);
			}
		}

		public GrahamGoreSpurt()
		{
			// Rebuilt from native code (token 0x06000075, RVA 0x2F4FF50)
			seconds = 6f; strength = 1f;
			period = 0.6f;
		}
	}
}
