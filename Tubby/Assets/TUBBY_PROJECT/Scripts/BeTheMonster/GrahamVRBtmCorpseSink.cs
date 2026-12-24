using UnityEngine;

namespace GrahamVR.BTM
{
	public class GrahamVRBtmCorpseSink : MonoBehaviour
	{
		public float lifetime;

		public const float MaxLifetime = 15f;

		public float sinkSeconds;

		public float sinkDepth;

		private float born;

		private float sinkStart;

		private Transform[] roots;

		public static GrahamVRBtmCorpseSink Sink(GameObject go, float after)
		{
			// Rebuilt from native code (token 0x06000CAC, RVA 0x2FE7CD0)
			float num;
			GrahamVRBtmCorpseSink grahamVRBtmCorpseSink;
			if (!(bool)go) {
				grahamVRBtmCorpseSink = null;
			} else {
				var grahamVRBtmCorpseSink2 = go.GetComponent<GrahamVRBtmCorpseSink>();
				if (!(bool)grahamVRBtmCorpseSink2) {
					var grahamVRBtmCorpseSink3 = go.AddComponent<GrahamVRBtmCorpseSink>();
					grahamVRBtmCorpseSink3.lifetime = after;
					grahamVRBtmCorpseSink = grahamVRBtmCorpseSink3;
				} else if (!(grahamVRBtmCorpseSink2.sinkStart < 0)) {
					grahamVRBtmCorpseSink = grahamVRBtmCorpseSink2;
				} else {
					if (grahamVRBtmCorpseSink2.born < 0) {
						num = 0;
					} else {
						num = Time.time - grahamVRBtmCorpseSink2.born;
					}
					grahamVRBtmCorpseSink2.lifetime = (grahamVRBtmCorpseSink2.lifetime < num + after ? grahamVRBtmCorpseSink2.lifetime : num + after);
					grahamVRBtmCorpseSink = grahamVRBtmCorpseSink2;
				}
			}
			return grahamVRBtmCorpseSink;
		}

		private void Start()
		{
			// Rebuilt from native code (token 0x06000CAD, RVA 0x2FE7E08)
			if (!(born < 0)) return;
			born = Time.time;
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x06000CAE, RVA 0x2FE7E30)
			if (born < 0f)
			{
				born = Time.time;
			}
			if (sinkStart < 0f)
			{
				if (Time.time - born < Mathf.Min(lifetime, MaxLifetime)) return;
				sinkStart = Time.time;
				GrahamVRGoreRagdoll ragdoll = GetComponent<GrahamVRGoreRagdoll>();
				Transform debris = (bool)ragdoll ? ragdoll.DebrisRoot : null;
				roots = !(bool)debris || transform.IsChildOf(debris) ? new Transform[] { transform } : new Transform[] { transform, debris };
				if ((bool)ragdoll)
				{
					ragdoll.enabled = false;
				}
				foreach (Transform root in roots)
				{
					if (!(bool)root) continue;
					foreach (Joint joint in root.GetComponentsInChildren<Joint>())
					{
						if ((bool)joint.connectedBody && !joint.connectedBody.transform.IsChildOf(root))
						{
							Destroy(joint);
						}
					}
					foreach (Rigidbody rb in root.GetComponentsInChildren<Rigidbody>())
					{
						rb.isKinematic = true;
						rb.detectCollisions = false;
						rb.interpolation = RigidbodyInterpolation.None;
					}
					foreach (Collider col in root.GetComponentsInChildren<Collider>())
					{
						col.enabled = false;
					}
					foreach (GrahamVRGrabData grab in root.GetComponentsInChildren<GrahamVRGrabData>())
					{
						grab.canGrab = false;
					}
				}
				foreach (GrahamVRBtmGoreBody body in FindObjectsByType<GrahamVRBtmGoreBody>(FindObjectsSortMode.None))
				{
					body.DropAllIn(roots);
				}
			}
			float step = sinkDepth / sinkSeconds * Time.deltaTime;
			foreach (Transform root in roots)
			{
				if ((bool)root)
				{
					root.position += step * Vector3.down;
				}
			}
			if (Time.time - sinkStart < sinkSeconds) return;
			Destroy(gameObject);
			foreach (Transform root in roots)
			{
				if ((bool)root && root != transform && !root.IsChildOf(transform))
				{
					Destroy(root.gameObject);
				}
			}
		}

		public GrahamVRBtmCorpseSink()
		{
			// Rebuilt from native code (token 0x06000CAF, RVA 0x2FE8600)
			sinkStart = -1f;
			lifetime = 30f; sinkSeconds = 2.5f; sinkDepth = 0.8f; born = -1f;
		}
	}
}
