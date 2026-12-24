using UnityEngine;

namespace GrahamVR.Admin.Modules
{
	public static class GrahamAdminShapes
	{
		private static readonly Vector3 LightDirection;

		public static GameObject Create(GrahamVRAdminPanel panel, PrimitiveType type, Color32 color, string name, bool collider)
		{
			// Rebuilt from native code (token 0x0600119C, RVA 0x3077BD8)
			UnityEngine.Mesh sphere;
			var gameObject = new GameObject(name) { layer = 0 };
			if (type == PrimitiveType.Sphere) {
				sphere = GrahamAdminShapes.BuildSphere(color, 16, 10);
			} else {
				sphere = GrahamAdminShapes.BuildCube(color);
			}
			sphere.name = name;
			gameObject.AddComponent<MeshFilter>().sharedMesh = sphere;
			var meshRenderer = gameObject.AddComponent<MeshRenderer>();
			meshRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
			meshRenderer.sharedMaterial = panel.SharedShapeMaterial;
			if (collider) {
				if (type == PrimitiveType.Sphere) {
					gameObject.AddComponent<SphereCollider>().radius = 0.5f;
				} else {
					gameObject.AddComponent<BoxCollider>();
				}
			}
			return gameObject;
		}

		public static void Destroy(GameObject go)
		{
			// Rebuilt from native code (token 0x0600119D, RVA 0x3077A84)
			if (go != null) {
				var meshFilter = go.GetComponent<MeshFilter>();
				if (meshFilter != null) {
					if (meshFilter.sharedMesh != null) {
						Object.Destroy(meshFilter.sharedMesh);
					}
				}
				Object.Destroy(go);
			}
		}

		private static Material SharedMaterial(GrahamVRAdminPanel panel)
		{
			// Rebuilt from native code (token 0x0600119E, RVA 0x307899C)
			return panel.SharedShapeMaterial;
		}

		private static Color32 Shade(Color32 color, Vector3 normal)
		{
			// Rebuilt from native code (token 0x0600119F, RVA 0x30789B0)
			float light = Mathf.Max(0f, Vector3.Dot(normal, LightDirection)) * 0.45f + 0.55f;
			return new Color32((byte)(color.r * light), (byte)(color.g * light), (byte)(color.b * light), color.a);
		}

		private static Mesh BuildCube(Color32 color)
		{
			// Rebuilt from native code (token 0x060011A0, RVA 0x307801C)
			var normals = new Vector3[]
			{
				Vector3.right,
				Vector3.left,
				Vector3.up,
				Vector3.down,
				Vector3.forward,
				Vector3.back
			};
			var vertices = new Vector3[24];
			var colors = new Color32[24];
			var triangles = new int[36];
			for (int f = 0; f < normals.Length; f++)
			{
				Vector3 n = normals[f];
				Vector3 u = Mathf.Abs(n.y) > 0.5f ? Vector3.right : Vector3.up;
				Vector3 v = Vector3.Cross(n, u);
				int b = f * 4;
				vertices[b] = (n - u - v) * 0.5f;
				vertices[b + 1] = (n + u - v) * 0.5f;
				vertices[b + 2] = (n + u + v) * 0.5f;
				vertices[b + 3] = (n - u + v) * 0.5f;
				Color32 shade = Shade(color, n);
				for (int i = 0; i < 4; i++)
				{
					colors[b + i] = shade;
				}
				int t = f * 6;
				triangles[t] = b;
				triangles[t + 1] = b + 1;
				triangles[t + 2] = b + 2;
				triangles[t + 3] = b;
				triangles[t + 4] = b + 2;
				triangles[t + 5] = b + 3;
			}
			var mesh = new Mesh
			{
				vertices = vertices,
				colors32 = colors,
				triangles = triangles
			};
			mesh.RecalculateBounds();
			return mesh;
		}

		private static Mesh BuildSphere(Color32 color, int segments, int rings)
		{
			// Rebuilt from native code (token 0x060011A1, RVA 0x307861C)
			int num;
			int num2;
			float num6;
			var vector3Array = new Vector3[segments + 1 + (segments + 1) * rings];
			var color32Array = new Color32[vector3Array.Length];
			if (rings >= 0) {
				var local = 0;
				var local2 = 0;
				while (true) {
					if (segments < 0) {
						num = local;
						num2 = local2;
					} else {
						var num8 = (float)local2 * 3.1415927f / (float)rings;
						var sinResult = Mathf.Sin(num8);
						var local3 = Mathf.Cos(num8);
						var local4 = sinResult;
						var local5 = local;
						var local6 = local2;
						var local7 = 0;
						do {
							var num9 = (float)local7 * 6.2831855f / (float)segments;
							var sinResult2 = Mathf.Sin(num9);
							num6 = Mathf.Cos(num9);
							vector3Array[(int)(local5 + local7)].x = local4 * num6 * 0.5f;
							vector3Array[(int)(local5 + local7)].y = local3 * 0.5f;
							vector3Array[(int)(local5 + local7)].z = local4 * sinResult2 * 0.5f;
							color32Array[(int)(local5 + local7)] = GrahamAdminShapes.Shade(color, new Vector3(local4 * num6, local3, local4 * sinResult2));
							local7++;
						} while (local7 <= segments);
						num = local5;
						num2 = local6;
					}
					if (num2 + 1 <= rings) {
						local = num + (segments + 1);
						local2 = num2 + 1;
						continue;
					}
					break;
				}
			}
			var array = new int[(segments * rings + (segments * rings << 1) << 1)];
			int num3;
			int num4;
			int num5;
			if (!(rings < 1)) {
				var local8 = 0;
				var local9 = 0;
				var local10 = 1;
				while (true) {
					if (segments < 1) {
						num3 = local8;
						num4 = local9;
						num5 = local10;
					} else {
						var local11 = 0;
						var length = array.Length;
						var local12 = local10;
						var local13 = local8;
						var local14 = local9;
						var local15 = local10;
						while (true) {
							array[(int)local13] = local12 - 1;
							array[(int)(local13 + 1)] = local12;
							array[(int)(local13 + 2)] = segments + local12;
							array[(int)(local13 + 3)] = local12;
							array[(int)(local13 + 4)] = segments + local12 + 1;
							array[(int)(local13 + 5)] = segments + local12;
							if (segments != local11 + 1) {
								local11++;
								local12++;
								local13 = local13 + 1 + 1 + 1 + 1 + 1 + 1;
								continue;
							}
							break;
						}
						num3 = local13 + 6;
						num4 = local14;
						num5 = local15;
					}
					if (num4 + 1 != rings) {
						local8 = num3;
						local9 = num4 + 1;
						local10 = num5 + (segments + 1);
						continue;
					}
					break;
				}
			}
			var mesh = new UnityEngine.Mesh { vertices = vector3Array, colors32 = color32Array, triangles = array };
			mesh.RecalculateBounds();
			return mesh;
		}

		static GrahamAdminShapes()
		{
			// Rebuilt from native code (token 0x060011A2, RVA 0x3078AD8)
			GrahamAdminShapes.LightDirection = new Vector3(0.34912828f, 0.847883f, 0.39900374f);
		}
	}
}
