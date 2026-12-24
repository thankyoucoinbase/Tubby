using System;
using System.Collections.Generic;
using UnityEngine;

namespace GrahamVR
{
	public static class GrahamVRGoreMeshes
	{
		private static readonly Dictionary<string, Mesh> cache;

		private static float Noise3(Vector3 p, float seed)
		{
			// Rebuilt from native code (token 0x0600010B, RVA 0x30EFD00)
			return (Mathf.PerlinNoise(p.x * 3.1f + seed, p.y * 3.1f + seed * 0.7f) + Mathf.PerlinNoise(p.y * 3.7f + seed * 1.3f, p.z * 3.7f + seed) + Mathf.PerlinNoise(p.z * 2.9f + seed * 0.4f, p.x * 2.9f + seed * 1.9f)) / 3f;
		}

		public static Mesh Blob(int variant, float lumpiness = 0.35f, Vector3? stretch = null)
		{
			// Rebuilt from native code (token 0x0600010C, RVA 0x30EFDDC)
			var s = stretch ?? Vector3.one;
			var key = string.Format("blob{0}_{1:0.00}_{2}", variant, lumpiness, s);
			if (cache.TryGetValue(key, out var cached)) {
				return cached;
			}
			var v = new List<Vector3>();
			var uv = new List<Vector2>();
			var tr = new List<int>();
			var faces = new Vector3[] { Vector3.right, Vector3.left, Vector3.up, Vector3.down, Vector3.forward, Vector3.back };
			foreach (var n in faces) {
				int start = v.Count;
				var a = new Vector3(n.y, n.z, n.x);
				var b = Vector3.Cross(n, a);
				for (int y = 0; y <= 8; y++) {
					for (int x = 0; x <= 8; x++) {
						var p = (n + a * ((float)x / 8f * 2f - 1f) + b * ((float)y / 8f * 2f - 1f)).normalized;
						float noise = Noise3(p, variant * 7.3f);
						v.Add(Vector3.Scale(p * (1f + (noise - 0.5f) * 2f * lumpiness) * 0.5f, s));
						uv.Add(new Vector2(Mathf.Atan2(p.z, p.x) / (Mathf.PI * 2f) + 0.5f, p.y * 0.5f + 0.5f));
					}
				}
				for (int y = 0; y < 8; y++) {
					for (int x = 0; x < 8; x++) {
						int i = start + y * 9 + x;
						tr.AddRange(new int[] { i, i + 1, i + 9, i + 1, i + 10, i + 9 });
					}
				}
			}
			return Build(key, v, uv, tr);
		}

		public static Mesh PooLog(int variant)
		{
			// Rebuilt from native code (token 0x0600010D, RVA 0x30F07CC)
			var key = "poo" + variant;
			if (cache.TryGetValue(key, out var cached)) {
				return cached;
			}
			var v = new List<Vector3>();
			var uv = new List<Vector2>();
			var tr = new List<int>();
			float bend = variant * 0.03f + 0.08f;
			for (int i = 0; i < 15; i++) {
				float t = (float)i / 14f;
				float y = t - 0.5f;
				float end = Mathf.Pow(Mathf.Abs(t * 2f - 1f), 3f);
				float arc = Mathf.Sin(t * Mathf.PI);
				float u = t * 6f;
				float ridge = Mathf.Sin(t * 26f);
				float vCoord = t * 3f;
				for (int j = 0; j < 11; j++) {
					float a = (float)j / 10f * Mathf.PI * 2f;
					float noise = Mathf.PerlinNoise(u + variant * 3f, j * 0.7f);
					float scale = 1f + (noise - 0.5f) * 0.5f + ridge * 0.05f;
					v.Add(new Vector3(bend * arc, y, 0f) + new Vector3(Mathf.Cos(a) * 0.2f, 0f, Mathf.Sin(a) * 0.2f) * Mathf.Sqrt(Mathf.Clamp01(1f - end)) * scale);
					uv.Add(new Vector2((float)j / 10f, vCoord));
				}
			}
			for (int i = 0; i < 14; i++) {
				for (int j = 0; j < 10; j++) {
					int b = i * 11 + j;
					tr.AddRange(new int[] { b, b + 11, b + 1, b + 1, b + 11, b + 12 });
				}
			}
			return Build(key, v, uv, tr);
		}

		public static Mesh Vertebra()
		{
			// Rebuilt from native code (token 0x0600010E, RVA 0x30F0D18)
			UnityEngine.Mesh mesh;
			UnityEngine.Mesh mesh2 = default;
			if (!GrahamVRGoreMeshes.cache.TryGetValue("vertebra", out mesh2)) {
				var list = new List<Vector3>();
				var list2 = new List<Vector2>();
				var list3 = new List<int>();
				GrahamVRGoreMeshes.Cylinder(list, list2, list3, new Vector3(0, 0, 0.08f), 0.42f, 0.5f, 12);
				GrahamVRGoreMeshes.Box(list, list2, list3, new Vector3(0, 0.02f, -0.42f), new Vector3(0.22f, 0.3f, 0.36f));
				GrahamVRGoreMeshes.Box(list, list2, list3, new Vector3(0, -0.05f, -0.82f), new Vector3(0.14f, 0.26f, 0.55f));
				GrahamVRGoreMeshes.Box(list, list2, list3, new Vector3(0.5f, 0.02f, -0.35f), new Vector3(0.5f, 0.16f, 0.16f));
				GrahamVRGoreMeshes.Box(list, list2, list3, new Vector3(-0.5f, 0.02f, -0.35f), new Vector3(0.5f, 0.16f, 0.16f));
				mesh = GrahamVRGoreMeshes.Build("vertebra", list, list2, list3);
			} else {
				mesh = mesh2;
			}
			return mesh;
		}

		public static Mesh Rib(bool left)
		{
			// Rebuilt from native code (token 0x0600010F, RVA 0x30F1C74)
			UnityEngine.Mesh mesh = default;
			float num = default;
			UnityEngine.Mesh mesh2 = default;
			var local = (left ? "ribL" : "ribR");
			if (!GrahamVRGoreMeshes.cache.TryGetValue(local, out mesh2)) {
				var list = new List<Vector3>();
				var list2 = new List<float>();
				for (int local2 = 0; local2 < 11; local2++) {
					var num2 = (float)local2 / 10f * 3.1415927f * 0.62f;
					var sinResult = Mathf.Sin(num2); num = Mathf.Cos(num2);
					var local3 = (left ? -sinResult : sinResult);
					var local4 = num;
					list.Add(new Vector3(local3 * 0.5f, (float)local2 / 10f * -0.12f, 0.5f - local4 * 0.5f));
					list2.Add((((float)local2 / 10f) < 0 ? 0.05f : ((float)local2 / 10f > 1f ? 1f : (float)local2 / 10f) * -0.025f + 0.05f));
				}
				var mesh3 = new UnityEngine.Mesh { name = local };
				GrahamVRGoreMeshes.Tube(mesh3, list, list2, 6, false);
				GrahamVRGoreMeshes.cache[local] = mesh3;
				mesh = mesh3;
			} else {
				mesh = mesh2;
			}
			return mesh;
		}

		public static void Tube(Mesh mesh, IList<Vector3> pts, IList<float> radius, int sides, bool dynamic)
		{
			// Rebuilt from native code (token 0x06000110, RVA 0x30F2008)
			int n = pts.Count;
			var verts = new Vector3[n * (sides + 1)];
			var uvs = new Vector2[verts.Length];
			var normals = new Vector3[verts.Length];
			var up = Vector3.up;
			float along = 0f;
			for (int i = 0; i < n; i++) {
				var dir = i < n - 1 ? pts[i + 1] - pts[i] : pts[i] - pts[i - 1];
				if (dir.sqrMagnitude < 1e-10f) {
					dir = Vector3.forward;
				}
				dir = dir.normalized;
				var side = Vector3.Cross(dir, up);
				if (side.sqrMagnitude < 1e-6f) {
					side = Vector3.Cross(dir, Vector3.right);
				}
				side = side.normalized;
				if (i > 0) {
					along += Vector3.Distance(pts[i], pts[i - 1]);
				}
				up = Vector3.Cross(side, dir);
				for (int j = 0; j <= sides; j++) {
					float a = (float)j / sides * Mathf.PI * 2f;
					var o = up * Mathf.Cos(a) + side * Mathf.Sin(a);
					int k = i * (sides + 1) + j;
					verts[k] = pts[i] + o * radius[i];
					normals[k] = o;
					uvs[k] = new Vector2((float)j / sides, along * 6f);
				}
			}
			var tris = new int[sides * (n - 1) * 6];
			int t = 0;
			for (int i = 0; i < n - 1; i++) {
				for (int j = 0; j < sides; j++) {
					int b = i * (sides + 1) + j;
					tris[t++] = b;
					tris[t++] = b + 1;
					tris[t++] = b + sides + 1;
					tris[t++] = b + 1;
					tris[t++] = b + sides + 2;
					tris[t++] = b + sides + 1;
				}
			}
			if (dynamic) {
				mesh.MarkDynamic();
			}
			mesh.Clear();
			mesh.vertices = verts;
			mesh.normals = normals;
			mesh.uv = uvs;
			mesh.triangles = tris;
			mesh.RecalculateBounds();
			if (!dynamic) {
				mesh.RecalculateTangents();
			}
		}

		private static void Cylinder(List<Vector3> v, List<Vector2> uv, List<int> tr, Vector3 c, float r, float h, int sides)
		{
			// Rebuilt from native code (token 0x06000111, RVA 0x30F0FBC)
			int start = v.Count;
			for (int i = 0; i <= sides; i++) {
				float a = (float)i / sides * Mathf.PI * 2f;
				var p = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * r;
				v.Add(c + p + Vector3.up * h * 0.5f);
				uv.Add(new Vector2((float)i / sides, 1f));
				v.Add(c + p + Vector3.up * h * -0.5f);
				uv.Add(new Vector2((float)i / sides, 0f));
			}
			for (int i = 0; i < sides; i++) {
				int b = start + i * 2;
				tr.AddRange(new int[] { b, b + 2, b + 1, b + 1, b + 2, b + 3 });
			}
			foreach (float y in new float[] { h * 0.5f, h * -0.5f }) {
				int centre = v.Count;
				v.Add(c + Vector3.up * y);
				uv.Add(new Vector2(0.5f, 0.5f));
				for (int i = 0; i <= sides; i++) {
					float a = (float)i / sides * Mathf.PI * 2f;
					float cos = Mathf.Cos(a);
					float sin = Mathf.Sin(a);
					v.Add(c + new Vector3(cos * r, y, sin * r));
					uv.Add(new Vector2(cos * 0.5f + 0.5f, sin * 0.5f + 0.5f));
				}
				for (int i = 0; i < sides; i++) {
					if (y > 0f) {
						tr.AddRange(new int[] { centre, centre + i + 2, centre + i + 1 });
					} else {
						tr.AddRange(new int[] { centre, centre + i + 1, centre + i + 2 });
					}
				}
			}
		}

		private static void Box(List<Vector3> v, List<Vector2> uv, List<int> tr, Vector3 c, Vector3 size)
		{
			// Rebuilt from native code (token 0x06000112, RVA 0x30F1768)
			var faces = new Vector3[] { Vector3.right, Vector3.left, Vector3.up, Vector3.down, Vector3.forward, Vector3.back };
			foreach (var n in faces) {
				int start = v.Count;
				var a = new Vector3(n.y, n.z, n.x);
				var b = Vector3.Cross(n, a);
				for (int i = 0; i < 4; i++) {
					float sa = (i & 1) == 0 ? -1f : 1f;
					float sb = i < 2 ? -1f : 1f;
					v.Add(c + Vector3.Scale(n + a * sa + b * sb, size * 0.5f));
					uv.Add(new Vector2(sa * 0.5f + 0.5f, sb * 0.5f + 0.5f));
				}
				tr.AddRange(new int[] { start, start + 1, start + 2, start + 1, start + 3, start + 2 });
			}
		}

		public static Mesh WoundPlug(int variant, bool bone)
		{
			// Rebuilt from native code (token 0x06000113, RVA 0x30F2B44)
			var key = string.Format("wound{0}_{1}", variant, bone);
			if (cache.TryGetValue(key, out var cached)) {
				return cached;
			}
			var v = new List<Vector3>();
			var uv = new List<Vector2>();
			var flesh = new List<int>();
			var boneTris = new List<int>();
			float seed = variant * 17.3f + 3f;
			for (int i = 0; i < 8; i++) {
				float t = (float)i / 7f;
				float b = t * Mathf.PI * 0.5f;
				float depth = Mathf.Sin(b) * 0.38f;
				float ring = Mathf.Cos(b);
				float ringInner = ring * 0.95f;
				float row = seed * 0.3f + i * 0.6f;
				for (int j = 0; j < 29; j++) {
					float a = (float)j / 28f * Mathf.PI * 2f;
					float noise = Mathf.PerlinNoise(seed + j * 0.45f, row);
					float lip;
					float r;
					if (i == 0) {
						float m = Mathf.PerlinNoise(seed + j * 1.7f, seed);
						lip = m * 0.25f * 0.4f - 0.05f;
						r = (noise * 0.3f + 0.85f) * (ring * (m * 0.25f + 0.95f));
					} else {
						lip = 0f;
						r = (noise * 0.3f + 0.85f) * ringInner;
					}
					v.Add(new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f) * r + Vector3.forward * (depth * (noise * 0.6f + 0.7f) + lip));
					uv.Add(new Vector2((float)j / 28f * 2f, t));
				}
			}
			for (int i = 0; i < 7; i++) {
				for (int j = 0; j < 28; j++) {
					int k = i * 29 + j;
					flesh.AddRange(new int[] { k, k + 29, k + 1, k + 1, k + 29, k + 30 });
				}
			}
			if (bone) {
				int start = v.Count;
				var height = new float[13];
				for (int k = 0; k < 13; k++) {
					height[k] = (k % 3 == 0 ? 0.15f : 0f) + (Mathf.PerlinNoise(seed + k * 1.3f, 7f) * 0.35f + 0.75f);
				}
				height[12] = height[0];
				for (int ring = 0; ring < 3; ring++) {
					float scale = ring == 0 ? 1.15f : 1f;
					float z = ring == 0 ? -0.1f : 0.4f;
					float vCoord = (float)ring / 2f;
					for (int k = 0; k < 13; k++) {
						float h = ring < 2 ? z : height[k];
						float a = (float)k / 12f * Mathf.PI * 2f;
						v.Add(new Vector3(scale * (Mathf.Cos(a) * 0.3f), scale * (Mathf.Sin(a) * 0.3f), h));
						uv.Add(new Vector2((float)k / 12f, vCoord));
					}
				}
				for (int ring = 0; ring < 2; ring++) {
					for (int k = 0; k < 12; k++) {
						int q = start + ring * 13 + k;
						boneTris.AddRange(new int[] { q, q + 13, q + 1, q + 1, q + 13, q + 14 });
					}
				}
				int marrow = v.Count;
				for (int k = 0; k < 13; k++) {
					float a = (float)k / 12f * Mathf.PI * 2f;
					v.Add(new Vector3(Mathf.Cos(a) * 0.3f * 0.55f, Mathf.Sin(a) * 0.3f * 0.55f, height[k] - 0.12f));
					uv.Add(new Vector2((float)k / 12f, 1f));
				}
				int tip = v.Count;
				v.Add(new Vector3(0f, 0f, 0.6f));
				uv.Add(new Vector2(0.5f, 0.5f));
				for (int k = 0; k < 12; k++) {
					int rim = start + k + 26;
					boneTris.AddRange(new int[] { rim, marrow + k, rim + 1, rim + 1, marrow + k, marrow + k + 1 });
					boneTris.AddRange(new int[] { marrow + k, tip, marrow + k + 1 });
				}
			}
			OrientFaces(v, flesh, c => new Vector3(c.x, c.y, 0f) * 0.3f + Vector3.forward);
			OrientFaces(v, boneTris, c => c.z > 0.7f && new Vector2(c.x, c.y).magnitude < 0.29f ? Vector3.forward : new Vector3(c.x, c.y, 0f));
			var mesh = new Mesh { name = key };
			mesh.SetVertices(v);
			mesh.SetUVs(0, uv);
			mesh.subMeshCount = 2;
			mesh.SetTriangles(flesh, 0);
			mesh.SetTriangles(boneTris, 1);
			mesh.RecalculateNormals();
			mesh.RecalculateTangents();
			mesh.RecalculateBounds();
			cache[key] = mesh;
			return mesh;
		}

		private static void OrientFaces(List<Vector3> v, List<int> tr, Func<Vector3, Vector3> outward)
		{
			// Rebuilt from native code (token 0x06000114, RVA 0x30F391C)
			for (int i = 0; i < tr.Count; i += 3) {
				var a = v[tr[i]];
				var b = v[tr[i + 1]];
				var c = v[tr[i + 2]];
				if (Vector3.Dot(Vector3.Cross(b - a, c - a), outward((a + b + c) / 3f)) < 0f) {
					int swap = tr[i + 1];
					tr[i + 1] = tr[i + 2];
					tr[i + 2] = swap;
				}
			}
		}

		private static Mesh Build(string key, List<Vector3> v, List<Vector2> uv, List<int> tr)
		{
			// Rebuilt from native code (token 0x06000115, RVA 0x30F068C)
			var mesh = new UnityEngine.Mesh { name = key };
			mesh.SetVertices(v);
			mesh.SetUVs(0, uv);
			mesh.SetTriangles(tr, 0);
			mesh.RecalculateNormals();
			mesh.RecalculateTangents();
			mesh.RecalculateBounds();
			GrahamVRGoreMeshes.cache[key] = mesh;
			return mesh;
		}

		static GrahamVRGoreMeshes()
		{
			// Rebuilt from native code (token 0x06000116, RVA 0x30F3B60)
			GrahamVRGoreMeshes.cache = new Dictionary<string, UnityEngine.Mesh>();
		}
	}
}
