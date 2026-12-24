using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace GrahamVR
{
	public class GrahamVRGoreIntestine : MonoBehaviour
	{
		private Rigidbody[] nodes;

		private readonly List<Vector3> pts;

		private readonly List<float> rad;

		private Mesh mesh;

		private float radius;

		private Transform[] lumps;

		private int[] lumpNode;

		private float born;

		private readonly bool[] endFree;

		public static GrahamVRGoreIntestine Create(Rigidbody a, Vector3 aPoint, Rigidbody b, Vector3 bPoint, int segments, float radius, Transform container)
		{
			// Rebuilt from native code (token 0x060000E3, RVA 0x2F61540)
			var fx = GrahamVRGoreFX.A;
			var go = new GameObject("Intestines");
			go.transform.SetParent(container, false);
			go.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
			var gut = go.AddComponent<GrahamVRGoreIntestine>();
			gut.radius = radius;
			gut.born = Time.time;
			gut.mesh = new Mesh { name = "Intestine" };
			go.AddComponent<MeshFilter>().sharedMesh = gut.mesh;
			var renderer = go.AddComponent<MeshRenderer>();
			renderer.sharedMaterial = fx != null ? fx.intestine : null;
			renderer.shadowCastingMode = ShadowCastingMode.Off;
			gut.nodes = new Rigidbody[segments];
			float seg = Vector3.Distance(aPoint, bPoint) * 1.6f / segments;
			Vector3 dir = (bPoint - aPoint).normalized;
			Vector3 side = Vector3.Cross(dir, Vector3.up);
			if (side.sqrMagnitude < 1e-4f)
			{
				side = Vector3.right;
			}
			var cols = new List<Collider>();
			for (int i = 0; i < segments; i++)
			{
				float t = (float)i / (segments - 1);
				float sag = Mathf.Sin(t * Mathf.PI);
				Vector3 sideDir = side.normalized;
				float wiggle = Mathf.Sin(t * Mathf.PI * 3f);
				var node = new GameObject("Gut " + i);
				node.transform.SetParent(go.transform, false);
				node.transform.position = Vector3.Lerp(aPoint, bPoint, t) + Vector3.down * sag * Vector3.Distance(aPoint, bPoint) * 0.35f + sideDir * wiggle * 0.04f;
				var col = node.AddComponent<SphereCollider>();
				col.radius = radius * 0.9f;
				cols.Add(col);
				var rb = node.AddComponent<Rigidbody>();
				rb.mass = 0.04f;
				rb.linearDamping = 0.6f;
				rb.angularDamping = 2f;
				rb.interpolation = RigidbodyInterpolation.Interpolate;
				var grab = node.AddComponent<GrahamVRGrabData>();
				grab.canGrab = true;
				grab.allowTwoHanded = true;
				gut.nodes[i] = rb;
				if (i > 0)
				{
					Link(rb, gut.nodes[i - 1], Mathf.Max(seg, 0.035f), 0f, Vector3.zero);
				}
			}
			for (int i = 0; i < cols.Count; i++)
			{
				for (int j = i + 1; j < cols.Count; j++)
				{
					Physics.IgnoreCollision(cols[i], cols[j]);
				}
			}
			if (a != null)
			{
				Link(gut.nodes[0], a, 0.004f, 220f, a.transform.InverseTransformPoint(aPoint));
				IgnoreAll(cols, a);
			}
			if (b != null)
			{
				Link(gut.nodes[segments - 1], b, 0.004f, 220f, b.transform.InverseTransformPoint(bPoint));
				IgnoreAll(cols, b);
			}
			if (fx != null)
			{
				var lumpList = new List<Transform>();
				var lumpNodes = new List<int>();
				for (int i = 2; i < segments - 2; i += 3)
				{
					var lump = new GameObject("Poo inside");
					lump.transform.SetParent(go.transform, false);
					lump.AddComponent<MeshFilter>().sharedMesh = GrahamVRGoreMeshes.PooLog(i % 3);
					lump.AddComponent<MeshRenderer>().sharedMaterial = fx.poo;
					lump.transform.localScale = new Vector3(radius * 3.2f, Mathf.Max(seg, 0.035f) * 1.6f, radius * 3.2f);
					lumpList.Add(lump.transform);
					lumpNodes.Add(i);
				}
				gut.lumps = lumpList.ToArray();
				gut.lumpNode = lumpNodes.ToArray();
			}
			return gut;
		}

		private static void IgnoreAll(List<Collider> cols, Rigidbody body)
		{
			// Rebuilt from native code (token 0x060000E4, RVA 0x2F62768)
			var componentsInChildren = body.GetComponentsInChildren<Collider>();
			if (componentsInChildren.Length < 1) return;
			var local = 0;
			var num = componentsInChildren.Length & 0xFFFFFFFF;
			while (true) {
				var collider = componentsInChildren[local];
				var local2 = local;
				foreach (var current in cols) {
					Physics.IgnoreCollision(collider, current);
				}
				if (local2 + 1 < (int)componentsInChildren.Length) {
					local = local2 + 1; num = componentsInChildren.Length;
					continue;
				}
				break;
			}
		}

		private static ConfigurableJoint Link(Rigidbody rb, Rigidbody to, float length, float breakForce, Vector3 anchorOnTo)
		{
			// Rebuilt from native code (token 0x060000E5, RVA 0x2F62550)
			var configurableJoint = rb.gameObject.AddComponent<ConfigurableJoint>();
			configurableJoint.connectedBody = to;
			configurableJoint.autoConfigureConnectedAnchor = false;
			configurableJoint.anchor = Vector3.zero;
			configurableJoint.connectedAnchor = anchorOnTo;
			configurableJoint.zMotion = ConfigurableJointMotion.Limited;
			configurableJoint.yMotion = ConfigurableJointMotion.Limited;
			configurableJoint.xMotion = ConfigurableJointMotion.Limited;
			SoftJointLimit softJointLimit = default;
			softJointLimit.limit = (length < 0.002f ? 0.002f : length);
			configurableJoint.linearLimit = softJointLimit;
			configurableJoint.angularZMotion = ConfigurableJointMotion.Free;
			configurableJoint.angularYMotion = ConfigurableJointMotion.Free;
			configurableJoint.angularXMotion = ConfigurableJointMotion.Free;
			configurableJoint.projectionMode = JointProjectionMode.PositionAndRotation;
			configurableJoint.projectionDistance = 0.05f;
			configurableJoint.enableCollision = false;
			if (!(!(breakForce > 0))) {
				configurableJoint.breakForce = breakForce;
				configurableJoint.breakTorque = breakForce;
			}
			return configurableJoint;
		}

		private void FixedUpdate()
		{
			// Rebuilt from native code (token 0x060000E6, RVA 0x2F62954)
			int num;
			int num2;
			int num3;
			int num4;
			UnityEngine.AudioClip[] squelch;
			int num5;
			var local = 0;
			while (true) {
				if (local == 0) {
					num = 0;
				} else {
					num = (int)(nodes.Length - 1);
				}
				var rigidbody = nodes[num];
				if (rigidbody == null) {
					num5 = local;
				} else {
					var components = rigidbody.GetComponents<ConfigurableJoint>();
					if (components.Length < 1) {
						num3 = 0;
						num4 = local;
					} else {
						var local2 = 0;
						var local3 = local;
						var local4 = 0;
						while (true) {
							var configurableJoint = components[(int)local4];
							if (configurableJoint.connectedBody == null) {
								num2 = local2;
							} else {
								num2 = (System.Array.IndexOf<Rigidbody>(nodes, configurableJoint.connectedBody) < 0 ? 1 : 0) | local2;
							}
							if (local4 + 1 < components.Length) {
								local2 = num2;
								local4++;
								continue;
							}
							break;
						}
						num3 = num2;
						num4 = local3;
					}
					if ((num3 & (1L << 0)) == 0) {
						if (endFree[num4]) {
							num5 = num4;
						} else if (!(Time.time - born > 0.5f)) {
							num5 = num4;
						} else {
							endFree[num4] = true;
							if (GrahamVRGoreFX.A == null) {
								squelch = null;
							} else {
								squelch = GrahamVRGoreFX.A.squelch;
							}
							GrahamVRGoreFX.Sound(squelch, rigidbody.position, 0.9f, 0.08f, 14f);
							GrahamVRGoreFX.Poo(rigidbody.position, Vector3.down, 2, this.transform.parent);
							GrahamVRGoreFX.Burst(rigidbody.position, Vector3.down, 10, 0.5f, this.transform.parent);
							num5 = num4;
						}
					} else {
						endFree[num4] = false;
						num5 = num4;
					}
				}
				if (num5 + 1 != 2) {
					local = num5 + 1;
					continue;
				}
				break;
			}
		}

		private void OnDestroy()
		{
			// Rebuilt from native code (token 0x060000E7, RVA 0x2F62DB4)
			if (mesh == null) return;
			Destroy(mesh);
		}

		private void LateUpdate()
		{
			// Rebuilt from native code (token 0x060000E8, RVA 0x2F62E44)
			pts.Clear();
			rad.Clear();
			int alive = 0;
			for (int i = 0; i < nodes.Length; i++)
			{
				if (nodes[i] != null)
				{
					alive++;
				}
			}
			if (alive < 2)
			{
				Destroy(gameObject);
				return;
			}
			for (int i = 0; i < nodes.Length - 1; i++)
			{
				Vector3 p0 = nodes[Mathf.Max(i, 1) - 1].position;
				Vector3 p1 = nodes[i].position;
				Vector3 p2 = nodes[i + 1].position;
				Vector3 p3 = nodes[Mathf.Min(i + 2, nodes.Length - 1)].position;
				for (int s = 0; s < 3; s++)
				{
					float t = s / 3f;
					float t2 = t * t;
					float t3 = t * t2;
					pts.Add(0.5f * (2f * p1 + (p2 - p0) * t + (2f * p0 - 5f * p1 + 4f * p2 - p3) * t2 + (3f * p1 - p0 - 3f * p2 + p3) * t3));
					float r = 1f + Mathf.Sin((s + i * 3) * 1.3f) * 0.18f;
					for (int k = 0; k < lumpNode.Length; k++)
					{
						if (Mathf.Abs(i - lumpNode[k]) <= 1)
						{
							r += (1f - Mathf.Abs(i + t - lumpNode[k])) * 0.25f;
						}
					}
					rad.Add(r * radius);
				}
			}
			pts.Add(nodes[nodes.Length - 1].position);
			rad.Add(radius * 0.8f);
			GrahamVRGoreMeshes.Tube(mesh, pts, rad, 8, true);
			for (int i = 0; i < lumps.Length; i++)
			{
				int n = lumpNode[i];
				if (lumps[i] == null || nodes[n] == null)
				{
					continue;
				}
				Vector3 d = nodes[Mathf.Min(n + 1, nodes.Length - 1)].position - nodes[Mathf.Max(n - 1, 0)].position;
				lumps[i].SetPositionAndRotation(nodes[n].position, Quaternion.FromToRotation(Vector3.up, d.sqrMagnitude > 1e-6f ? d : Vector3.up));
			}
			if (Time.time - born > 90f)
			{
				Destroy(gameObject);
			}
		}

		public GrahamVRGoreIntestine()
		{
			// Rebuilt from native code (token 0x060000E9, RVA 0x2F63794)
			nodes = new Rigidbody[0];
			pts = new List<Vector3>();
			rad = new List<float>();
			lumps = new Transform[0];
			lumpNode = new int[0];
			endFree = new bool[2];
		}
	}
}
