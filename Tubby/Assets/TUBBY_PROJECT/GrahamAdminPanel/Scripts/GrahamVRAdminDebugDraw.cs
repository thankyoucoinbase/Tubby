using System;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace GrahamVR.Admin
{
	public sealed class GrahamVRAdminDebugDraw
	{
		private const int MaxVertices = 60000;

		private const MeshUpdateFlags UploadFlags = MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontResetBoneBounds | MeshUpdateFlags.DontNotifyMeshUsers | MeshUpdateFlags.DontRecalculateBounds;

		private readonly GameObject gameObject;

		private readonly Mesh mesh;

		private readonly Material material;

		private GrahamAdminVertex[] verts;

		private int count;

		private int meshCapacity;

		private bool xray;

		public int LineCount
		{
			get
			{
				// Rebuilt from native code (token 0x06000F4E, RVA 0x3037DB8)
				return (count < 0 ? count + 1 : count) >> 1;
			}
		}

		public bool XRay
		{
			get
			{
				// Rebuilt from native code (token 0x06000F4F, RVA 0x3037DCC)
				return xray;
			}
			set
			{
				// Rebuilt from native code (token 0x06000F50, RVA 0x3037DD4)
				xray = value;
				material.SetFloat("_ZTest", (value ? 8f : 4f));
			}
		}

		public GrahamVRAdminDebugDraw(Material source, int layer)
		{
			// Rebuilt from native code (token 0x06000F4D, RVA 0x3037B30)
			verts = new GrahamAdminVertex[0x800];
			gameObject = new GameObject("GrahamAdminPanel Debug Lines");
			gameObject.layer = layer;
			mesh = new UnityEngine.Mesh();
			mesh.name = "GrahamAdminPanel Debug Lines";
			mesh.MarkDynamic();
			material = new Material(source);
			material.name = "GrahamAdminPanel Debug Lines";
			material.renderQueue = 3090;
			material.SetFloat("_ZTest", 4f);
			gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
			var meshRenderer = gameObject.AddComponent<MeshRenderer>();
			meshRenderer.sharedMaterial = material;
			GrahamVRAdminPanel.ConfigureRenderer(meshRenderer);
			gameObject.SetActive(false);
		}

		public void Line(Vector3 a, Vector3 b, Color32 color)
		{
			// Rebuilt from native code (token 0x06000F51, RVA 0x3037E4C)
			if (count + 2 > verts.Length)
			{
				if (verts.Length >= MaxVertices)
				{
					return;
				}
				Array.Resize(ref verts, Mathf.Min(verts.Length * 2, MaxVertices));
			}
			verts[count++] = new GrahamAdminVertex { position = a, color = color, uv = Vector4.zero };
			verts[count++] = new GrahamAdminVertex { position = b, color = color, uv = Vector4.zero };
		}

		public void Ray(Vector3 origin, Vector3 vector, Color32 color)
		{
			// Rebuilt from native code (token 0x06000F52, RVA 0x3037FC4)
			Line(origin, new Vector3(origin.x + vector.x, origin.y + vector.y, origin.z + vector.z), color);
		}

		public void Circle(Vector3 center, Vector3 axisA, Vector3 axisB, float radius, Color32 color, int segments = 20)
		{
			// Rebuilt from native code (token 0x06000F53, RVA 0x3037FD8)
			if (segments < 1) return;
			var num2 = center.y + axisA.y * radius;
			var num3 = center.z + axisA.z * radius;
			var num4 = center.x + axisA.x * radius;
			var local = 1;
			float num;
			while (true) {
				var num5 = ((float)local * 3.1415927f + (float)local * 3.1415927f) / (float)segments;
				var sinResult = Mathf.Sin(num5);
				num = Mathf.Cos(num5);
				var local2 = center.x + (axisA.x * num + axisB.x * sinResult) * radius;
				var local3 = center.y + (axisA.y * num + axisB.y * sinResult) * radius;
				var local4 = center.z + (axisA.z * num + axisB.z * sinResult) * radius;
				Line(new Vector3(num4, num2, num3), new Vector3(local2, local3, local4), color);
				if (local + 1 <= segments) {
					num2 = local3;
					num3 = local4;
					num4 = local2;
					local++;
					continue;
				}
				break;
			}
		}

		public void WireSphere(Vector3 center, float radius, Color32 color, int segments = 20)
		{
			// Rebuilt from native code (token 0x06000F54, RVA 0x3038138)
			Circle(center, Vector3.right, Vector3.forward, radius, color, segments);
			Circle(center, Vector3.right, Vector3.up, radius, color, segments);
			Circle(center, Vector3.forward, Vector3.up, radius, color, segments);
		}

		public void WireBox(Vector3 center, Quaternion rotation, Vector3 size, Color32 color)
		{
			// Rebuilt from native code (token 0x06000F55, RVA 0x303834C)
			var vector3 = rotation * new Vector3(size.x * 0.5f, 0, 0);
			var vector32 = rotation * new Vector3(0, size.y * 0.5f, 0);
			var vector33 = rotation * new Vector3(0, 0, size.z * 0.5f);
			Line(new Vector3(center.x - vector3.x - vector32.x - vector33.x, center.y - vector3.y - vector32.y - vector33.y, center.z - vector3.z - vector32.z - vector33.z), new Vector3(center.x + vector3.x - vector32.x - vector33.x, center.y + vector3.y - vector32.y - vector33.y, center.z + vector3.z - vector32.z - vector33.z), color);
			Line(new Vector3(center.x + vector3.x - vector32.x - vector33.x, center.y + vector3.y - vector32.y - vector33.y, center.z + vector3.z - vector32.z - vector33.z), new Vector3(center.x + vector3.x - vector32.x + vector33.x, center.y + vector3.y - vector32.y + vector33.y, center.z + vector3.z - vector32.z + vector33.z), color);
			Line(new Vector3(center.x + vector3.x - vector32.x + vector33.x, center.y + vector3.y - vector32.y + vector33.y, center.z + vector3.z - vector32.z + vector33.z), new Vector3(center.x - vector3.x - vector32.x + vector33.x, center.y - vector3.y - vector32.y + vector33.y, center.z - vector3.z - vector32.z + vector33.z), color);
			Line(new Vector3(center.x - vector3.x - vector32.x + vector33.x, center.y - vector3.y - vector32.y + vector33.y, center.z - vector3.z - vector32.z + vector33.z), new Vector3(center.x - vector3.x - vector32.x - vector33.x, center.y - vector3.y - vector32.y - vector33.y, center.z - vector3.z - vector32.z - vector33.z), color);
			Line(new Vector3(center.x - vector3.x + vector32.x - vector33.x, center.y - vector3.y + vector32.y - vector33.y, center.z - vector3.z + vector32.z - vector33.z), new Vector3(center.x + vector3.x + vector32.x - vector33.x, center.y + vector3.y + vector32.y - vector33.y, center.z + vector3.z + vector32.z - vector33.z), color);
			Line(new Vector3(center.x + vector3.x + vector32.x - vector33.x, center.y + vector3.y + vector32.y - vector33.y, center.z + vector3.z + vector32.z - vector33.z), new Vector3(center.x + vector3.x + vector32.x + vector33.x, center.y + vector3.y + vector32.y + vector33.y, center.z + vector3.z + vector32.z + vector33.z), color);
			Line(new Vector3(center.x + vector3.x + vector32.x + vector33.x, center.y + vector3.y + vector32.y + vector33.y, center.z + vector3.z + vector32.z + vector33.z), new Vector3(center.x - vector3.x + vector32.x + vector33.x, center.y - vector3.y + vector32.y + vector33.y, center.z - vector3.z + vector32.z + vector33.z), color);
			Line(new Vector3(center.x - vector3.x + vector32.x + vector33.x, center.y - vector3.y + vector32.y + vector33.y, center.z - vector3.z + vector32.z + vector33.z), new Vector3(center.x - vector3.x + vector32.x - vector33.x, center.y - vector3.y + vector32.y - vector33.y, center.z - vector3.z + vector32.z - vector33.z), color);
			Line(new Vector3(center.x - vector3.x - vector32.x - vector33.x, center.y - vector3.y - vector32.y - vector33.y, center.z - vector3.z - vector32.z - vector33.z), new Vector3(center.x - vector3.x + vector32.x - vector33.x, center.y - vector3.y + vector32.y - vector33.y, center.z - vector3.z + vector32.z - vector33.z), color);
			Line(new Vector3(center.x + vector3.x - vector32.x - vector33.x, center.y + vector3.y - vector32.y - vector33.y, center.z + vector3.z - vector32.z - vector33.z), new Vector3(center.x + vector3.x + vector32.x - vector33.x, center.y + vector3.y + vector32.y - vector33.y, center.z + vector3.z + vector32.z - vector33.z), color);
			Line(new Vector3(center.x + vector3.x - vector32.x + vector33.x, center.y + vector3.y - vector32.y + vector33.y, center.z + vector3.z - vector32.z + vector33.z), new Vector3(center.x + vector3.x + vector32.x + vector33.x, center.y + vector3.y + vector32.y + vector33.y, center.z + vector3.z + vector32.z + vector33.z), color);
			Line(new Vector3(center.x - vector3.x - vector32.x + vector33.x, center.y - vector3.y - vector32.y + vector33.y, center.z - vector3.z - vector32.z + vector33.z), new Vector3(center.x - vector3.x + vector32.x + vector33.x, center.y - vector3.y + vector32.y + vector33.y, center.z - vector3.z + vector32.z + vector33.z), color);
		}

		public void WireCapsule(Vector3 a, Vector3 b, float radius, Color32 color)
		{
			// Rebuilt from native code (token 0x06000F56, RVA 0x30386E8)
			Vector3 delta = b - a;
			Vector3 axis = delta.sqrMagnitude > 1e-08f ? delta.normalized : Vector3.up;
			Vector3 reference = Mathf.Abs(axis.y) < 0.9f ? Vector3.up : Vector3.right;
			Vector3 u = Vector3.Cross(axis, reference).normalized;
			Vector3 v = Vector3.Cross(axis, u);
			Circle(a, u, v, radius, color, 16);
			Circle(b, u, v, radius, color, 16);
			Line(a + u * radius, b + u * radius, color);
			Line(a - u * radius, b - u * radius, color);
			Line(a + v * radius, b + v * radius, color);
			Line(a - v * radius, b - v * radius, color);
			HalfCircle(b, u, axis, radius, color);
			HalfCircle(b, v, axis, radius, color);
			HalfCircle(a, u, -axis, radius, color);
			HalfCircle(a, v, -axis, radius, color);
		}

		public void Collider(Collider collider, Color32 color)
		{
			// Rebuilt from native code (token 0x06000F57, RVA 0x3038D60)
			if (collider == null)
			{
				return;
			}
			Transform transform = collider.transform;
			Vector3 lossyScale = transform.lossyScale;
			if (collider is BoxCollider box)
			{
				WireBox(transform.TransformPoint(box.center), transform.rotation, Vector3.Scale(box.size, lossyScale), color);
				return;
			}
			if (collider is SphereCollider sphere)
			{
				float scale = Mathf.Max(Mathf.Abs(lossyScale.x), Mathf.Max(Mathf.Abs(lossyScale.y), Mathf.Abs(lossyScale.z)));
				WireSphere(transform.TransformPoint(sphere.center), scale * sphere.radius, color, 16);
				return;
			}
			if (collider is CapsuleCollider capsule)
			{
				Vector3 direction = capsule.direction == 0 ? Vector3.right : (capsule.direction == 1 ? Vector3.up : Vector3.forward);
				float axisScale = capsule.direction == 0 ? lossyScale.x : (capsule.direction == 1 ? lossyScale.y : lossyScale.z);
				float radiusScale = capsule.direction == 0
					? Mathf.Max(Mathf.Abs(lossyScale.y), Mathf.Abs(lossyScale.z))
					: (capsule.direction == 1
						? Mathf.Max(Mathf.Abs(lossyScale.x), Mathf.Abs(lossyScale.z))
						: Mathf.Max(Mathf.Abs(lossyScale.x), Mathf.Abs(lossyScale.y)));
				float radius = radiusScale * capsule.radius;
				Vector3 center = transform.TransformPoint(capsule.center);
				Vector3 offset = transform.rotation * direction * Mathf.Max(0f, Mathf.Abs(axisScale) * capsule.height * 0.5f - radius);
				WireCapsule(center - offset, center + offset, radius, color);
				return;
			}
			Bounds bounds = collider.bounds;
			WireBox(bounds.center, Quaternion.identity, bounds.size, color);
		}

		internal void Flush()
		{
			// Rebuilt from native code (token 0x06000F58, RVA 0x30392E8)
			if (count == 0)
			{
				if (gameObject.activeSelf)
				{
					gameObject.SetActive(false);
				}
				return;
			}
			if (count > meshCapacity)
			{
				int capacity = Math.Max(meshCapacity, 1024);
				while (capacity < count)
				{
					capacity <<= 1;
				}
				capacity = Mathf.Min(capacity, MaxVertices);
				var indices = new ushort[capacity];
				for (int i = 0; i < capacity; i++)
				{
					indices[i] = (ushort)i;
				}
				mesh.SetVertexBufferParams(capacity, GrahamVRAdminDrawList.Layout);
				mesh.SetIndexBufferParams(capacity, IndexFormat.UInt16);
				mesh.SetIndexBufferData(indices, 0, 0, capacity, UploadFlags);
				mesh.subMeshCount = 1;
				meshCapacity = capacity;
			}
			mesh.SetVertexBufferData(verts, 0, 0, count, 0, UploadFlags);
			mesh.SetSubMesh(0, new SubMeshDescriptor(0, count, MeshTopology.Lines), UploadFlags);
			mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 100000f);
			if (!gameObject.activeSelf)
			{
				gameObject.SetActive(true);
			}
			count = 0;
		}

		internal void Destroy()
		{
			// Rebuilt from native code (token 0x06000F59, RVA 0x3039650)
			Object.Destroy(gameObject);
			Object.Destroy(mesh);
			Object.Destroy(material);
		}

		private void HalfCircle(Vector3 center, Vector3 axisA, Vector3 axisB, float radius, Color32 color)
		{
			// Rebuilt from native code (token 0x06000F5A, RVA 0x3038C24)
			float num;
			var num2 = center.y + axisA.y * radius;
			var num3 = center.z + axisA.z * radius;
			var num4 = center.x + axisA.x * radius;
			var local = 1;
			while (true) {
				var num5 = (float)local * 3.1415927f * 0.125f;
				var sinResult = Mathf.Sin(num5);
				num = Mathf.Cos(num5);
				var local2 = center.x + (axisA.x * num + axisB.x * sinResult) * radius;
				var local3 = center.y + (axisA.y * num + axisB.y * sinResult) * radius;
				var local4 = center.z + (axisA.z * num + axisB.z * sinResult) * radius;
				Line(new Vector3(num4, num2, num3), new Vector3(local2, local3, local4), color);
				if (local + 1 != 9) {
					num2 = local3;
					num3 = local4;
					num4 = local2;
					local++;
					continue;
				}
				break;
			}
		}
	}
}
