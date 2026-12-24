using UnityEngine;

namespace GrahamVR
{
	public class GrahamGoreBloodPool : MonoBehaviour
	{
		public float seconds;

		private float t;

		private float next;

		private float nextDrip;

		private Vector3 poolAt;

		private float size;

		private Vector3 lastPos;

		private Vector3 lastDrip;

		private bool started;

		private void Update()
		{
			// Rebuilt from native code (token 0x06000079, RVA 0x2F5006C)
			t += Time.deltaTime;
			if (t > seconds * 3f)
			{
				Destroy(this);
				return;
			}
			float fade = Mathf.Clamp01(1f - t / (seconds * 3f));
			Vector3 pos = transform.position;
			if (!started)
			{
				lastPos = pos;
				lastDrip = pos;
				started = true;
			}
			Vector3 vel = (pos - lastPos) / Mathf.Max(Time.deltaTime, 0.0001f);
			lastPos = pos;
			float speed = vel.magnitude;
			if (t >= nextDrip && fade > 0.08f && (pos - lastDrip).sqrMagnitude > 0.0025f)
			{
				float quick = Mathf.Lerp(0f, 0.2f, Mathf.Clamp01(speed * 0.5f));
				lastDrip = pos;
				nextDrip = t + (0.25f - quick) / Mathf.Max(fade, 0.2f);
				if (GrahamVRGoreFX.Floor(pos, out RaycastHit hit))
				{
					GrahamVRGoreFX.Decal(hit.point + Random.insideUnitSphere * 0.03f, hit.normal, (fade + 0.5f) * Random.Range(0.03f, 0.09f), false, vel + Vector3.down * Mathf.Sqrt(Mathf.Max(pos.y - hit.point.y, 0.01f) * 19.6f));
					if (speed > 1.5f && Random.value < 0.5f)
					{
						GrahamVRGoreFX.Burst(pos, Vector3.down + Random.insideUnitSphere * 0.3f, 6, 0.4f);
					}
				}
			}
			if (t > seconds || t < next) return;
			next = t + 0.3f;
			if (speed > 0.3f) return;
			if (!GrahamVRGoreFX.Floor(pos, out RaycastHit floor)) return;
			if (size <= 0f || (poolAt - floor.point).sqrMagnitude > 0.0144f)
			{
				size = 0.1f;
				poolAt = floor.point;
			}
			size = Mathf.Min(size + (1f - t / seconds) * 0.05f, 0.8f);
			GrahamVRGoreFX.Decal(floor.point, floor.normal, size, true);
			if (Random.value < 0.2f)
			{
				Vector2 side = Random.insideUnitCircle.normalized * size;
				Vector3 offset = Vector3.ProjectOnPlane(new Vector3(side.x, 0f, side.y) * Random.Range(0.35f, 0.6f), floor.normal);
				GrahamVRGoreFX.Decal(floor.point + offset, floor.normal, Random.Range(0.06f, 0.18f) * (size * 0.3f + 0.6f));
			}
		}

		public GrahamGoreBloodPool()
		{
			// Rebuilt from native code (token 0x0600007A, RVA 0x2F507E0)
			seconds = 12f;
		}
	}
}
