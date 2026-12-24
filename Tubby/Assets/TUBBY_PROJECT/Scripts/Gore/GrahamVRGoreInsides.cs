using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace GrahamVR
{
	public static class GrahamVRGoreInsides
	{
		private class Src
		{
			public Vector3[] v;

			public Vector3[] n;

			public Vector4[] t;

			public Vector2[] uv;

			public int[] tri;
		}

		private class Buf
		{
			public readonly List<Vector3> v;

			public readonly List<Vector3> n;

			public readonly List<Vector4> t;

			public readonly List<Vector2> uv;

			public readonly List<Color32> c;

			public readonly List<int> tri;

			public void Add(string name, Matrix4x4 place, Color32 paint)
			{
				// Rebuilt from native code (token 0x060000D0, RVA 0x2F5B768)
				Src src = Source(Kit.Get(name));
				if (src == null)
				{
					return;
				}
				Matrix4x4 m = place * Kit.axis;
				Matrix4x4 nm = m.inverse.transpose;
				float det = m.determinant;
				int start = v.Count;
				for (int i = 0; i < src.v.Length; i++)
				{
					v.Add(m.MultiplyPoint3x4(src.v[i]));
					n.Add(nm.MultiplyVector(src.n[i]).normalized);
					Vector3 tan = m.MultiplyVector(src.t[i]).normalized;
					t.Add(new Vector4(tan.x, tan.y, tan.z, det < 0f ? -src.t[i].w : src.t[i].w));
					uv.Add(src.uv[i]);
					c.Add(paint);
				}
				for (int i = 0; i < src.tri.Length; i += 3)
				{
					tri.Add(src.tri[i] + start);
					tri.Add(src.tri[i + (det < 0f ? 2 : 1)] + start);
					tri.Add(src.tri[i + (det < 0f ? 1 : 2)] + start);
				}
			}

			public void Bone(Vector3 foot, Quaternion lean, float radius, float length, System.Random rng)
			{
				// Rebuilt from native code (token 0x060000D1, RVA 0x2F5FAA0)
				float phase = Rand(0f, 6.28f);
				float amp = Rand(0.25f, 0.5f);
				Vector2 u0 = Vector2.zero;
				Vector2 ua = Vector2.zero;
				Vector2 ub = Vector2.zero;
				Src src = Source(Kit.Get("Ins_StubA"));
				if (src != null)
				{
					float best = 0f;
					for (int i = 0; i < src.tri.Length; i += 3)
					{
						Vector2 p0 = src.uv[src.tri[i]];
						Vector2 p1 = src.uv[src.tri[i + 1]];
						Vector2 p2 = src.uv[src.tri[i + 2]];
						float area = Mathf.Abs((p1.x - p0.x) * (p2.y - p0.y) - (p1.y - p0.y) * (p2.x - p0.x));
						if (area > best)
						{
							u0 = p0;
							ua = p1 - p0;
							ub = p2 - p0;
							best = area;
						}
					}
				}
				float[] top = new float[18];
				float[] wide = new float[18];
				for (int i = 0; i < 18; i++)
				{
					float ang = i * Mathf.PI * 2f / 18f;
					float wave = Mathf.Cos(ang - phase);
					top[i] = (0.7f + amp * 0.4f * wave + (i % 3 == 0 ? Rand(0.02f, 0.2f) : i % 3 == 1 ? Rand(-0.16f, 0f) : Rand(-0.07f, 0.07f))) * length;
					wide[i] = (1f + Mathf.Cos(phase + ang * 2f) * 0.12f) * Rand(0.9f, 1.1f);
				}
				Wall(radius * 1.15f, radius, radius * 1.06f, false, length * -0.35f);
				Wall(radius * 0.5f, radius * 0.6f, radius * 0.8f, true, length * 0.3f);

				float Rand(float a, float b) => (b - a) * (float)rng.NextDouble() + a;

				void Wall(float r0, float r1, float r2, bool inside, float bottom)
				{
					int first = v.Count;
					for (int ring = 0; ring < 4; ring++)
					{
						float k = ring / 3f;
						float rad = Mathf.Lerp(Mathf.Lerp(r0, r1, k), r2, k * k);
						Color32 shade = Shade(0.75f - 0.6f * k);
						float bend = k * 0.25f;
						for (int j = 0; j <= 18; j++)
						{
							int w = j == 18 ? 0 : j;
							float ang = j * Mathf.PI * 2f / 18f;
							Vector3 radial = new Vector3(Mathf.Cos(ang), Mathf.Sin(ang), 0f);
							v.Add(foot + lean * (radial * (rad * wide[w]) + Vector3.forward * Mathf.Lerp(bottom, top[w], k)));
							n.Add(lean * ((inside ? -radial : radial) + Vector3.forward * bend).normalized);
							Vector3 tan = lean * Vector3.forward;
							t.Add(new Vector4(tan.x, tan.y, tan.z, 1f));
							uv.Add(u0 + ua * (Mathf.PingPong(j * 2f / 18f, 1f) * 0.4f + 0.1f) + ub * (k * 0.4f + 0.08f));
							c.Add(inside ? shade : ring == 0 ? new Color32(110, 5, 60, 170) : new Color32(150, 88, 255, 140));
						}
					}
					for (int ring = 0; ring < 3; ring++)
					{
						int row = first + ring * 19;
						for (int j = 0; j < 18; j++)
						{
							int a = row + j;
							if (inside)
							{
								tri.Add(a);
								tri.Add(a + 20);
								tri.Add(a + 1);
								tri.Add(a);
								tri.Add(a + 19);
								tri.Add(a + 20);
							}
							else
							{
								tri.Add(a);
								tri.Add(a + 1);
								tri.Add(a + 20);
								tri.Add(a);
								tri.Add(a + 20);
								tri.Add(a + 19);
							}
						}
					}
				}
			}

			public Mesh ToMesh(string name)
			{
				// Rebuilt from native code (token 0x060000D2, RVA 0x2F5C508)
				var mesh = new UnityEngine.Mesh { name = name };
				if (!(v.Count < 0xFDE9)) {
					mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
				}
				mesh.SetVertices(v);
				mesh.SetNormals(n);
				mesh.SetTangents(t);
				mesh.SetUVs(0, uv);
				mesh.SetColors(c);
				mesh.SetTriangles(tri, 0);
				mesh.RecalculateBounds();
				mesh.UploadMeshData(true);
				return mesh;
			}

			public Buf()
			{
				// Rebuilt from native code (token 0x060000D3, RVA 0x2F5B1F8)
				v = new List<Vector3>();
				n = new List<Vector3>();
				t = new List<Vector4>();
				uv = new List<Vector2>();
				c = new List<Color32>();
				tri = new List<int>();
			}
		}

		private class Cavity
		{
			public readonly float[] r;

			public Vector2 c;

			public float dmax;

			public float sx;

			public float hy;

			public System.Random rng;

			public float Rand(float a, float b)
			{
				// Rebuilt from native code (token 0x060000D6, RVA 0x2F5B3EC)
				return (b - a) * (float)rng.NextDouble() + a;
			}

			public float R(float ang)
			{
				// Rebuilt from native code (token 0x060000D7, RVA 0x2F60538)
				var local = (int)((ang / 6.2831855f - Mathf.Floor(ang / 6.2831855f)) < 0 ? 0 : (ang / 6.2831855f - Mathf.Floor(ang / 6.2831855f) > 1f ? 1f : ang / 6.2831855f - Mathf.Floor(ang / 6.2831855f)) * 64f) & 0x3F;
				var local3 = (((ang / 6.2831855f - Mathf.Floor(ang / 6.2831855f)) < 0 ? 0 : (ang / 6.2831855f - Mathf.Floor(ang / 6.2831855f) > 1f ? 1f : ang / 6.2831855f - Mathf.Floor(ang / 6.2831855f)) * 64f) == float.PositiveInfinity ? 0 : (int)((ang / 6.2831855f - Mathf.Floor(ang / 6.2831855f)) < 0 ? 0 : (ang / 6.2831855f - Mathf.Floor(ang / 6.2831855f) > 1f ? 1f : ang / 6.2831855f - Mathf.Floor(ang / 6.2831855f)) * 64f) % 64) + 1;
				var local4 = ((ang / 6.2831855f - Mathf.Floor(ang / 6.2831855f)) < 0 ? 0 : (ang / 6.2831855f - Mathf.Floor(ang / 6.2831855f) > 1f ? 1f : ang / 6.2831855f - Mathf.Floor(ang / 6.2831855f)) * 64f) - Mathf.Floor(((ang / 6.2831855f - Mathf.Floor(ang / 6.2831855f)) < 0 ? 0 : (ang / 6.2831855f - Mathf.Floor(ang / 6.2831855f) > 1f ? 1f : ang / 6.2831855f - Mathf.Floor(ang / 6.2831855f)) * 64f));
				var num = r[(((ang / 6.2831855f - Mathf.Floor(ang / 6.2831855f)) < 0 ? 0 : (ang / 6.2831855f - Mathf.Floor(ang / 6.2831855f) > 1f ? 1f : ang / 6.2831855f - Mathf.Floor(ang / 6.2831855f)) * 64f) == float.PositiveInfinity ? 0 : (int)((ang / 6.2831855f - Mathf.Floor(ang / 6.2831855f)) < 0 ? 0 : (ang / 6.2831855f - Mathf.Floor(ang / 6.2831855f) > 1f ? 1f : ang / 6.2831855f - Mathf.Floor(ang / 6.2831855f)) * 64f) % 64)];
				return num + (local4 < 0 ? 0 : (local4 > 1f ? 1f : local4)) * (r[(sbyte)(local3 - (local3 + (((sbyte)local3 >> 9) & 0x3F) & 0xFFFFFFC0))] - num);
			}

			public float Depth(float x, float y)
			{
				// Rebuilt from native code (token 0x060000D8, RVA 0x2F5B698)
				float num;
				var local = x - c.x;
				var local2 = y - c.y;
				var num2 = R(Mathf.Atan2(local2, local));
				if (num2 - Mathf.Sqrt(local * local + local2 * local2) + -0.034f <= 0) {
					num = 0;
				} else {
					var num3 = System.Math.Tanh((double)((num2 - Mathf.Sqrt(local * local + local2 * local2) + -0.034f) / dmax * 1.3f));
					num = dmax * (float)num3;
				}
				return num;
			}

			public void Span(float y, out float x0, out float x1)
			{
				// Rebuilt from native code (token 0x060000D9, RVA 0x2F5B430)
				x0 = float.MaxValue;
				x1 = float.MinValue;
				for (int i = 0; i < Bins; i++)
				{
					float a0 = i * Mathf.PI * 2f / Bins;
					float a1 = (i + 1) * Mathf.PI * 2f / Bins;
					float r0 = r[i];
					float r1 = r[(i + 1) % Bins];
					float px0 = c.x + Mathf.Cos(a0) * r0;
					float py0 = c.y + Mathf.Sin(a0) * r0;
					float px1 = c.x + Mathf.Cos(a1) * r1;
					float py1 = c.y + Mathf.Sin(a1) * r1;
					if ((py0 - y) * (py1 - y) > 0f || Mathf.Approximately(py1, py0))
					{
						continue;
					}
					float x = Mathf.Lerp(px0, px1, (y - py0) / (py1 - py0));
					x0 = Mathf.Min(x0, x);
					x1 = Mathf.Max(x1, x);
				}
				if (x0 > x1)
				{
					x0 = c.x - 0.05f;
					x1 = c.x + 0.05f;
				}
			}

			public Vector3 P(float fx, float fy, float depth)
			{
				// Rebuilt from native code (token 0x060000DA, RVA 0x2F5BF4C)
				var num = 0f;
				var local = c.y + hy * fy;
				Span(local, out var num2, out num);
				var local2 = (num2 + num) * 0.5f + sx * ((num - num2) * fx * 0.5f);
				return new Vector3(local2, local, -(depth * Depth(local2, local)));
			}

			public Cavity()
			{
				// Rebuilt from native code (token 0x060000DB, RVA 0x2F5A198)
				r = new float[64];
			}
		}

		private static GrahamVRGoreInsidesKit kit;

		private static bool looked;

		private static Material capMat;

		public static readonly List<Transform> Roots;

		private const int Bins = 64;

		private const float Lip = 0.034f;

		private static readonly float[] RimE;

		private static readonly float[] RimZ;

		private static readonly float[] BowlT;

		private static readonly Dictionary<Mesh, Src> sources;

		private const int MaxKeptStumps = 96;

		private static readonly Dictionary<(int, int, bool, int), (Mesh mound, Mesh pieces)> stumpCache;

		public static GrahamVRGoreInsidesKit Kit
		{
			get
			{
				// Rebuilt from native code (token 0x060000BA, RVA 0x2F56B68)
				if (!GrahamVRGoreInsides.looked || !(!(GrahamVRGoreInsides.kit == null) || UnityEngine.Application.isPlaying)) {
					GrahamVRGoreInsides.looked = true;
					GrahamVRGoreInsides.kit = UnityEngine.Resources.Load<GrahamVRGoreInsidesKit>("Gore/GoreInsidesKit");
				}
				return GrahamVRGoreInsides.kit;
			}
		}

		public static bool Ready
		{
			get
			{
				// Rebuilt from native code (token 0x060000BB, RVA 0x2F56CD0)
				bool flag;
				if (GrahamVRGoreInsides.Kit != null) {
					if (GrahamVRGoreInsides.Kit.flesh != null) {
						if (GrahamVRGoreInsides.Kit.wall != null) {
							if (GrahamVRGoreInsides.Kit.meshes != null) {
								flag = GrahamVRGoreInsides.Kit.meshes.Length != 0;
								return flag;
							}
						}
					}
				}
				flag = false;
				return flag;
			}
		}

		public static Material CapMaterial
		{
			get
			{
				// Rebuilt from native code (token 0x060000BC, RVA 0x2F56E40)
				if (GrahamVRGoreInsides.capMat == null) {
					if (GrahamVRGoreInsides.Ready) {
						GrahamVRGoreInsides.capMat = new Material(GrahamVRGoreInsides.Kit.wall) { name = "Gore Cap (runtime)" };
						GrahamVRGoreInsides.capMat.SetFloat("_VertexPaint", 0);
						GrahamVRGoreInsides.capMat.SetTextureScale("_MainTex", new Vector2(2f, 2f));
					}
				}
				return GrahamVRGoreInsides.capMat;
			}
		}

		private static Src Source(Mesh m)
		{
			// Rebuilt from native code (token 0x060000BD, RVA 0x2F56FFC)
			Src src = default;
			Src src2 = default;
			if (m == null) {
				src = null;
			} else if (!m.isReadable) {
				src = null;
			} else {
				if (!GrahamVRGoreInsides.sources.TryGetValue(m, out src2)) {
					var src3 = new Src { v = m.vertices, n = m.normals, t = m.tangents, uv = m.uv, tri = m.triangles };
					src2 = src3;
					if (src3.n.Length != src3.v.Length || src3.uv.Length != src3.n.Length) {
						src2 = null;
					} else if (!(src3.t.Length == src3.n.Length)) {
						src3.t = new Vector4[src3.n.Length];
						for (int local = 0; local < (int)src3.t.Length; local++) {
							src3.t[local].x = 1f; src3.t[local].y = 0f; src3.t[local].z = 0f; src3.t[local].w = 1f;
						}
					}
					GrahamVRGoreInsides.sources[m] = src2;
				}
				src = src2;
			}
			return src;
		}

		private static Matrix4x4 Basis(Vector3 pos, Vector3 kx, Vector3 ky, Vector3 kz, Vector3 scale)
		{
			// Rebuilt from native code (token 0x060000BE, RVA 0x2F572E4)
			var m = new Matrix4x4();
			m.SetColumn(0, kx * scale.x);
			m.SetColumn(1, ky * scale.y);
			m.SetColumn(2, kz * scale.z);
			m.SetColumn(3, new Vector4(pos.x, pos.y, pos.z, 1f));
			return m;
		}

		private static Matrix4x4 Upright(Cavity cv, Vector3 pos, float scale, Quaternion turn)
		{
			// Rebuilt from native code (token 0x060000BF, RVA 0x2F57454)
			return Basis(pos, turn * Vector3.forward, turn * new Vector3(cv.sx, 0f, 0f), turn * Vector3.up, Vector3.one * scale);
		}

		private static Color32 Stained(float a)
		{
			// Rebuilt from native code (token 0x060000C0, RVA 0x2F57668)
			return new Color32(110, 5, 255, (byte)(Mathf.Clamp01(a) * 255f));
		}

		private static Color32 Shade(float a)
		{
			// Rebuilt from native code (token 0x060000C1, RVA 0x2F576A8)
			return new Color32(10, 0, 0, (byte)(Mathf.Clamp01(a) * 255f));
		}

		public static Transform Build(Rigidbody half, Transform cap, Vector3 centre, Vector3 normal, Vector3 up, Vector3 front, int seed, bool heart)
		{
			// Rebuilt from native code (token 0x060000C2, RVA 0x2F576E4)
			if (!Ready || half == null || cap == null)
			{
				return null;
			}
			var mf = cap.GetComponent<MeshFilter>();
			if (mf == null || mf.sharedMesh == null || !mf.sharedMesh.isReadable)
			{
				return null;
			}
			Transform root = new GameObject("Gore Insides").transform;
			root.SetParent(half.transform, false);
			root.SetPositionAndRotation(centre, Quaternion.LookRotation(normal, up));
			Vector3 ls = half.transform.lossyScale;
			root.localScale = new Vector3(1f / Mathf.Max(ls.x, 1e-4f), 1f / Mathf.Max(ls.y, 1e-4f), 1f / Mathf.Max(ls.z, 1e-4f));
			var cv = new Cavity { rng = new System.Random(seed * 7919 + 17) };
			cv.sx = Vector3.Dot(front, root.right) >= 0f ? 1f : -1f;
			Vector3[] verts = mf.sharedMesh.vertices;
			var flat = new Vector2[verts.Length];
			float minX = float.MaxValue;
			float maxX = float.MinValue;
			float minY = float.MaxValue;
			float maxY = float.MinValue;
			for (int i = 0; i < verts.Length; i++)
			{
				Vector3 p = root.InverseTransformPoint(cap.TransformPoint(verts[i]));
				flat[i] = new Vector2(p.x, p.y);
				minX = Mathf.Min(minX, p.x);
				maxX = Mathf.Max(maxX, p.x);
				minY = Mathf.Min(minY, p.y);
				maxY = Mathf.Max(maxY, p.y);
			}
			cv.c = new Vector2((minX + maxX) * 0.5f, (minY + maxY) * 0.5f);
			cv.hy = (maxY - minY) * 0.5f;
			foreach (Vector2 p in flat)
			{
				Vector2 d = p - cv.c;
				int bin = (int)(Mathf.Repeat(Mathf.Atan2(d.y, d.x) / (Mathf.PI * 2f), 1f) * Bins + 0.5f) % Bins;
				cv.r[bin] = Mathf.Max(cv.r[bin], d.magnitude);
			}
			for (int pass = 0; pass < Bins; pass++)
			{
				for (int i = 0; i < Bins; i++)
				{
					if (cv.r[i] <= 0f)
					{
						cv.r[i] = Mathf.Max(cv.r[(i + 1) % Bins], cv.r[(i + Bins - 1) % Bins]);
					}
				}
			}
			for (int pass = 0; pass < 2; pass++)
			{
				var smooth = new float[Bins];
				for (int i = 0; i < Bins; i++)
				{
					smooth[i] = (cv.r[(i + Bins - 1) % Bins] + cv.r[i] * 2f + cv.r[(i + 1) % Bins]) * 0.25f;
				}
				Array.Copy(smooth, cv.r, Bins);
			}
			float minR = float.MaxValue;
			for (int i = 0; i < Bins; i++)
			{
				minR = Mathf.Min(minR, cv.r[i]);
			}
			if (minR < 0.05f || cv.hy < 0.08f)
			{
				UnityEngine.Object.Destroy(root.gameObject);
				return null;
			}
			cv.dmax = Mathf.Clamp((minR - Lip) * 0.95f, 0.05f, 0.2f);
			GrahamGoreDebris owned = half.GetComponent<GrahamGoreDebris>();
			Show("Wall", Wall(cv), Kit.wall, Vector3.zero, out _);
			var buf = new Buf();
			Vector3 Z = Vector3.forward;
			string[] ribs = { "Ins_RibA", "Ins_RibB", "Ins_RibC" };
			for (int i = 0; i < 7; i++)
			{
				float y = cv.c.y + (0.66f - i * 0.135f + cv.Rand(-0.02f, 0.02f)) * cv.hy;
				cv.Span(y, out float x0, out float x1);
				float mid = (x0 + x1) * 0.5f;
				float halfWidth = (x1 - x0) * 0.5f - Lip * 0.8f;
				float depth = cv.Depth(mid, y);
				if (halfWidth < 0.05f || depth < 0.03f)
				{
					continue;
				}
				Quaternion q = Quaternion.Euler(cv.Rand(-5f, 5f), 0f, cv.Rand(-4f, 4f));
				buf.Add(ribs[cv.rng.Next(3)], Basis(new Vector3(mid, y, 0f), q * Z, q * new Vector3(cv.sx, 0f, 0f), q * Vector3.up, new Vector3(depth * 0.93f / 0.16f, halfWidth / 0.165f, 1f)), Stained(cv.Rand(0.05f, 0.22f)));
			}
			if (!heart)
			{
				buf.Add("Ins_LungA", Upright(cv, cv.P(-0.1f, 0.3f, 0.8f), 1.6f, Quaternion.Euler(0f, 0f, -6f)), Shade(0.2f));
				buf.Add("Ins_Liver", Upright(cv, cv.P(0.2f, -0.28f, 0.7f), 1.4f, Quaternion.Euler(0f, 0f, 20f)), Shade(0.15f));
				buf.Add("Ins_VesselsA", Upright(cv, cv.P(-0.55f, 0.1f, 0.5f), 1.7f, Quaternion.Euler(0f, 0f, 8f)), Shade(0.1f));
				buf.Add("Ins_VesselsB", Upright(cv, cv.P(0.4f, -0.5f, 0.45f), 1.5f, Quaternion.Euler(0f, -30f, -25f)), Shade(0.15f));
				buf.Add("Ins_Trachea", Upright(cv, cv.P(-0.25f, 0.56f, 0.3f) + Z * 0.012f, 1.35f, Quaternion.Euler(0f, 0f, cv.sx * 7f) * Quaternion.Euler(-6f, 0f, 0f)), Shade(0f));
			}
			else
			{
				buf.Add("Ins_LungB", Upright(cv, cv.P(-0.2f, 0.34f, 0.8f), 1.55f, Quaternion.Euler(0f, 0f, 8f)), Shade(0.2f));
				buf.Add("Ins_VesselsB", Upright(cv, cv.P(-0.5f, 0f, 0.55f), 1.7f, Quaternion.Euler(10f, 0f, -12f)), Shade(0.1f));
				buf.Add("Ins_VesselsA", Upright(cv, cv.P(0.35f, -0.45f, 0.5f), 1.5f, Quaternion.Euler(0f, 40f, 30f)), Shade(0.15f));
				buf.Add("Ins_Liver", Upright(cv, cv.P(0.1f, -0.3f, 0.75f), 1.25f, Quaternion.Euler(0f, 0f, 200f)), Shade(0.2f));
			}
			string[] sheets = { "Ins_SheetA", "Ins_SheetB", "Ins_SheetC", "Ins_SheetD" };
			bool mobile = Application.isMobilePlatform;
			int big = mobile ? 5 : 7;
			for (int i = 0; i < big; i++)
			{
				float side = i % 3 == 0 ? -1f : 1f;
				float py = cv.Rand(-0.1f, 0.68f);
				Vector3 p = cv.P(side * cv.Rand(0.55f, 0.88f), py, cv.Rand(0.1f, 0.5f));
				Quaternion q = Quaternion.Euler(cv.Rand(-25f, 25f), cv.Rand(-30f, 30f) + side * cv.sx * -25f, cv.Rand(0f, 360f));
				buf.Add(cv.rng.Next(2) == 0 ? "Ins_StubA" : "Ins_StubB", Upright(cv, p, cv.Rand(0.9f, 1.4f), q), Stained(cv.Rand(0f, 0.15f)));
			}
			for (int i = 0; i < big; i++)
			{
				Petal(sheets[cv.rng.Next(4)], (i + cv.Rand(0f, 1f)) / big * Mathf.PI * 2f, cv.Rand(0.05f, 0.11f) + Lip, 0.006f, cv.Rand(4f, 22f), cv.Rand(1f, 1.5f), cv.Rand(0.25f, 0.5f), 0.15f);
			}
			int small = mobile ? 8 : 11;
			for (int i = 0; i < small; i++)
			{
				Petal(sheets[cv.rng.Next(4)], (i + cv.Rand(0f, 1f)) / small * Mathf.PI * 2f, cv.Rand(-0.008f, 0.02f) + Lip, 0.004f, cv.Rand(18f, 62f), cv.Rand(0.8f, 1.35f), cv.Rand(0f, 0.2f), 0.35f);
			}
			for (int i = 0; i < 3; i++)
			{
				Vector3 p = cv.P(cv.Rand(-0.35f, 0.35f), 0.5f - i / 2f + cv.Rand(-0.08f, 0.08f), cv.Rand(0.25f, 0.55f));
				cv.Span(p.y, out float x0, out float x1);
				float s = Mathf.Clamp((x1 - x0) * 0.8f / 0.13f, 1.2f, 2.6f);
				Quaternion q = Quaternion.AngleAxis(cv.Rand(0f, 360f), Z) * Quaternion.Euler(cv.Rand(-20f, 20f), cv.Rand(-20f, 20f), 0f);
				Vector3 a = q * Vector3.right;
				Vector3 b = q * Z;
				buf.Add(i % 2 == 0 ? "Ins_WebA" : "Ins_WebB", Basis(p, a, b, Vector3.Cross(a, b), s * Vector3.one), Shade(0.05f));
			}
			for (int i = 0; i < 3; i++)
			{
				float a0 = cv.Rand(0f, Mathf.PI * 2f);
				float a1 = a0 + cv.Rand(1.8f, 3f);
				Vector3 e0 = End(a0);
				Vector3 e1 = End(a1);
				float len = (e1 - e0).magnitude;
				if (len < 0.08f)
				{
					continue;
				}
				Vector3 dir = (e1 - e0) / len;
				Vector3 n = (Vector3.down * 0.6f - Z).normalized;
				n = (n - dir * Vector3.Dot(dir, n)).normalized;
				buf.Add("Ins_Strap", Basis((e0 + e1) * 0.5f, Vector3.Cross(dir, n), -n, dir, new Vector3(1.5f, 1.2f, len / 0.26f)), Shade(0.05f));
			}
			for (int i = 0; i < 3; i++)
			{
				Vector3 p = cv.P(cv.Rand(0.7f, 0.9f), cv.Rand(0f, 0.55f), 0.05f);
				buf.Add("Ins_Shard", Upright(cv, p + Z * 0.01f, cv.Rand(0.8f, 1.2f), Quaternion.Euler(cv.Rand(-40f, 40f), cv.Rand(-60f, 60f), cv.Rand(-30f, 30f))), Stained(0.15f));
			}
			Show("Pieces", buf.ToMesh("Gore Insides"), Kit.flesh, Vector3.zero, out _);
			if (heart)
			{
				var heartBuf = new Buf();
				heartBuf.Add("Ins_Heart", Upright(cv, Vector3.zero, 1.5f, Quaternion.Euler(0f, 0f, cv.sx * -18f) * Quaternion.Euler(-10f, 20f, 0f)), Shade(0f));
				Show("Heart", heartBuf.ToMesh("Gore Heart"), Kit.flesh, cv.P(0.3f, 0.16f, 0.22f), out GameObject heartGo);
				heartGo.AddComponent<GrahamGoreOrgan>().beat = 14f;
			}
			Roots.RemoveAll(r => r == null);
			Roots.Add(root);
			cap.gameObject.SetActive(false);
			return root;

			void Show(string name, Mesh mesh, Material mat, Vector3 at, out GameObject go)
			{
				go = new GameObject(name);
				go.transform.SetParent(root, false);
				go.transform.localPosition = at;
				go.AddComponent<MeshFilter>().sharedMesh = mesh;
				var renderer = go.AddComponent<MeshRenderer>();
				renderer.sharedMaterial = mat;
				renderer.shadowCastingMode = ShadowCastingMode.Off;
				renderer.receiveShadows = false;
				if (owned != null)
				{
					owned.owned.Add(mesh);
				}
				else
				{
					go.AddComponent<GrahamGoreOwnedMesh>().mesh = mesh;
				}
			}

			void Petal(string name, float ang, float inFromEdge, float lift, float tiltDeg, float scale, float shade, float droop)
			{
				float rho = Mathf.Max(cv.R(ang) - inFromEdge, 0.01f);
				float x = cv.c.x + Mathf.Cos(ang) * rho;
				float y = cv.c.y + Mathf.Sin(ang) * rho;
				float depth = cv.Depth(x, y);
				float tilt = tiltDeg * Mathf.Deg2Rad;
				Vector3 radial = new Vector3(Mathf.Cos(ang), Mathf.Sin(ang), 0f);
				Vector3 tangent = new Vector3(-Mathf.Sin(ang), Mathf.Cos(ang), 0f);
				Vector3 face = (Z * Mathf.Sin(tilt) - radial * Mathf.Cos(tilt) + Vector3.down * droop).normalized;
				Vector3 along = (face - tangent * Vector3.Dot(face, tangent)).normalized;
				Vector3 side = Vector3.Cross(tangent, along);
				if (side.z < 0f)
				{
					side = -side;
					tangent = -tangent;
				}
				buf.Add(name, Basis(new Vector3(x, y, lift - depth), tangent, side, -along, Vector3.one * scale), Shade(shade));
			}

			Vector3 End(float a)
			{
				float d = cv.R(a) - Lip - 0.01f;
				return new Vector3(cv.c.x + Mathf.Cos(a) * d, cv.c.y + Mathf.Sin(a) * d, -0.012f);
			}
		}

		private static Mesh Wall(Cavity cv)
		{
			// Rebuilt from native code (token 0x060000C3, RVA 0x2F5A1FC)
			int rows = RimE.Length + BowlT.Length;
			var verts = new List<Vector3>(rows * Bins + 1);
			var cols = new List<Color32>();
			var uvs = new List<Vector2>();
			var tris = new List<int>();
			float ox = cv.Rand(0f, 50f);
			float oy = cv.Rand(0f, 50f);
			for (int ring = 0; ring < rows; ring++)
			{
				for (int i = 0; i < Bins; i++)
				{
					float r = cv.r[i];
					float ang = i * Mathf.PI * 2f / Bins;
					float cos = Mathf.Cos(ang);
					float sin = Mathf.Sin(ang);
					float n1 = Mathf.PerlinNoise(ox + cos * 4f + ring * 1.7f, oy + sin * 4f);
					float n2 = Mathf.PerlinNoise(oy + cos * 11f, ox + sin * 11f + ring * 3.1f);
					float rad;
					float z;
					Color32 col;
					if (ring < RimE.Length)
					{
						rad = r - (ring == 0 ? 1f : 0.7f + n2 * 0.6f) * RimE[ring];
						z = RimZ[ring] + (ring == 1 || ring == 2 ? (n1 - 0.5f) * 0.014f : 0f);
						switch (ring)
						{
						case 0:
							col = new Color32(70, 6, 0, 235);
							break;
						case 1:
							col = new Color32(150, 8, 0, (byte)(n1 > 0.62f ? 120 : 200));
							break;
						case 2:
							col = new Color32(100, 5, 0, (byte)(n1 > 0.62f ? 40 : 120));
							break;
						default:
							col = new Color32(10, 0, 0, 30);
							break;
						}
					}
					else
					{
						rad = (r - Lip) * BowlT[ring - RimE.Length];
						float d = cv.Depth(cv.c.x + cos * rad, cv.c.y + sin * rad);
						z = (n1 - 0.5f) * 0.022f - d + (n2 - 0.5f) * 0.008f;
						col = Shade(d * 0.5f / cv.dmax + 0.1f);
					}
					float x = cv.c.x + cos * rad;
					float y = cv.c.y + sin * rad;
					verts.Add(new Vector3(x, y, z));
					cols.Add(col);
					uvs.Add(new Vector2(x * 3.5f, (y + z * 0.8f) * 3.5f));
				}
			}
			verts.Add(new Vector3(cv.c.x, cv.c.y, -cv.dmax));
			cols.Add(Shade(0.6f));
			uvs.Add(new Vector2(cv.c.x * 3.5f, (cv.c.y + -cv.dmax * 0.8f) * 3.5f));
			for (int ring = 0; ring < rows - 1; ring++)
			{
				int a = ring * Bins;
				for (int i = 0; i < Bins; i++)
				{
					int j = (i + 1) % Bins;
					tris.Add(a + i);
					tris.Add(a + j);
					tris.Add(a + j + Bins);
					tris.Add(a + i);
					tris.Add(a + j + Bins);
					tris.Add(a + i + Bins);
				}
			}
			int centre = verts.Count - 1;
			int last = (rows - 1) * Bins;
			for (int i = 0; i < Bins; i++)
			{
				tris.Add(last + i);
				tris.Add(last + (i + 1) % Bins);
				tris.Add(centre);
			}
			var mesh = new Mesh { name = "Gore Wall" };
			mesh.SetVertices(verts);
			mesh.SetColors(cols);
			mesh.SetUVs(0, uvs);
			mesh.SetTriangles(tris, 0);
			mesh.RecalculateNormals();
			mesh.RecalculateTangents();
			mesh.RecalculateBounds();
			mesh.UploadMeshData(true);
			return mesh;
		}

		public static Transform Stump(Transform at, float radius, int seed, bool windpipe, float flare = 1f)
		{
			// Rebuilt from native code (token 0x060000C4, RVA 0x2F5C63C)
			if (!Ready || at == null || radius < 0.02f)
			{
				return null;
			}
			Transform root = new GameObject("Gore Stump Insides").transform;
			root.SetParent(at, false);
			Vector3 ls = at.lossyScale;
			root.localScale = new Vector3(1f / Mathf.Max(ls.x, 1e-4f), 1f / Mathf.Max(ls.y, 1e-4f), 1f / Mathf.Max(ls.z, 1e-4f));
			var rng = new System.Random(seed * 3571 + 5);
			float R = radius;
			root.position = at.position - at.forward * (radius * 0.04f);
			var key = (Mathf.RoundToInt(radius * 1000f), seed, windpipe, Mathf.RoundToInt(flare * 100f));
			if (stumpCache.TryGetValue(key, out var cached) && cached.mound != null && cached.pieces != null)
			{
				Show("Mound", cached.mound, Kit.wall, false);
				Show("Pieces", cached.pieces, Kit.flesh, false);
				Roots.RemoveAll(r => r == null);
				Roots.Add(root);
				return root;
			}
			int sides = windpipe ? 28 : 36;
			int rings = windpipe ? 8 : 12;
			var verts = new List<Vector3>();
			var cols = new List<Color32>();
			var uvs = new List<Vector2>();
			var tris = new List<int>();
			float sa = Rand(0f, 40f);
			float k = Mathf.Min(radius / 0.1f, 1.35f);
			float sb = Rand(0f, 40f);
			for (int ring = 0; ring < rings; ring++)
			{
				float t = 1f - (ring - 1) / (float)(rings - 1);
				for (int j = 0; j < sides; j++)
				{
					float ang = j * Mathf.PI * 2f / sides;
					float cos = Mathf.Cos(ang);
					float sin = Mathf.Sin(ang);
					if (ring == 0)
					{
						verts.Add(new Vector3(cos * R * 0.8f * flare, sin * R * 0.8f * flare, R * -0.4f));
						uvs.Add(new Vector2(verts[verts.Count - 1].x * 5f, (verts[verts.Count - 1].y - R) * 5f));
						cols.Add(Shade(0.8f));
					}
					else
					{
						float x = t * (cos * R);
						float y = t * (sin * R);
						float h = Height(x, y);
						verts.Add(new Vector3(x, y, h));
						uvs.Add(new Vector2(x * 5f, y * 5f));
						h -= ring == 1 ? R * 0.12f : 0f;
						verts[verts.Count - 1] = new Vector3(x, y, h);
						cols.Add(Shade(Mathf.Clamp01(h / (R * -0.5f) + 0.55f) * 0.7f));
					}
				}
			}
			verts.Add(new Vector3(0f, 0f, Height(0f, 0f)));
			uvs.Add(Vector2.zero);
			cols.Add(Shade(0.1f));
			for (int ring = 0; ring < rings - 1; ring++)
			{
				int a = ring * sides;
				for (int j = 0; j < sides; j++)
				{
					int jn = j == sides - 1 ? 0 : j + 1;
					tris.Add(a + j);
					tris.Add(a + jn);
					tris.Add(a + jn + sides);
					tris.Add(a + j);
					tris.Add(a + jn + sides);
					tris.Add(a + j + sides);
				}
			}
			int last = (rings - 1) * sides;
			for (int j = 0; j < sides; j++)
			{
				tris.Add(last + j);
				tris.Add(last + (j == sides - 1 ? 0 : j + 1));
				tris.Add(verts.Count - 1);
			}
			var mound = new Mesh { name = "Gore Stump" };
			mound.SetVertices(verts);
			mound.SetColors(cols);
			mound.SetUVs(0, uvs);
			mound.SetTriangles(tris, 0);
			mound.RecalculateNormals();
			mound.RecalculateTangents();
			mound.RecalculateBounds();
			mound.UploadMeshData(true);
			var buf = new Buf();
			float spin = Rand(0f, Mathf.PI * 2f);
			if (windpipe)
			{
				buf.Add("Ins_Pipe", Stand(On(0.3f, spin, k * 0.012f), k * 1.5f, Rand(4f, 14f), Rand(0f, 360f)), new Color32(10, 0, 70, 0));
			}
			else
			{
				Quaternion lean = Quaternion.AngleAxis(Rand(0f, 360f), Vector3.forward) * Quaternion.AngleAxis(Rand(6f, 16f), Vector3.right);
				buf.Bone(new Vector3(Rand(-0.08f, 0.08f) * R, Rand(-0.08f, 0.08f) * R, 0f), lean, R * 0.27f, R * Rand(1.25f, 1.5f), rng);
				for (int i = 0; i < 5; i++)
				{
					buf.Add("Ins_Shard", Stand(On(Rand(0.22f, 0.6f), spin + i * 1.35f, k * 0.012f), k * Rand(0.5f, 0.95f), Rand(15f, 60f), Rand(0f, 360f)), Stained(0.1f));
				}
				for (int i = 0; i < 6; i++)
				{
					float a = spin + i * 1.05f + Rand(-0.35f, 0.35f);
					Vector3 radial = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f);
					Vector3 tangent = new Vector3(-Mathf.Sin(a), Mathf.Cos(a), 0f);
					Vector3 dir = (Vector3.forward * Rand(0.2f, 0.7f) + radial * Rand(0.2f, 0.9f) + tangent * Rand(-1.1f, 1.1f)).normalized;
					Vector3 side = Vector3.Cross(dir, Vector3.forward).normalized;
					buf.Add(i % 2 == 0 ? "Ins_SheetC" : "Ins_SheetA", Basis(On(Rand(0.42f, 0.75f), a, -0.006f), side, Vector3.Cross(side, dir), -dir, new Vector3(k * 0.5f, k * 0.6f, k * Rand(0.3f, 0.5f))), Shade(Rand(0f, 0.25f)));
				}
			}
			for (int i = 0; i < 4; i++)
			{
				buf.Add(i % 2 == 0 ? "Ins_VesselsA" : "Ins_VesselsB", Stand(On(Rand(0.25f, 0.6f), spin + 2f + i * 1.6f, k * -0.045f), k * (windpipe ? 0.6f : 0.5f), Rand(10f, 35f), Rand(0f, 360f)), Shade(0.05f));
			}
			if (windpipe)
			{
				for (int i = 0; i < 12; i++)
				{
					Quaternion q = Quaternion.Euler(Rand(0f, 360f), Rand(0f, 360f), Rand(0f, 360f));
					string name = i % 4 == 0 ? "Ins_LungA" : "Ins_Liver";
					Vector3 p = On(Rand(0.15f, 0.85f), spin + 1f + i * 2.1f, 0.004f);
					buf.Add(name, Basis(p, q * Vector3.right, q * Vector3.up, q * Vector3.forward, Vector3.one * Rand(0.28f, 0.42f) * k), Shade(Rand(0f, 0.2f)));
				}
			}
			string[] sheets = { "Ins_SheetA", "Ins_SheetB", "Ins_SheetC", "Ins_SheetD" };
			int count = windpipe ? 12 : 15;
			for (int i = 0; i < count; i++)
			{
				float a = (i + Rand(0f, 1f)) / count * Mathf.PI * 2f;
				Vector3 radial = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f);
				Vector3 tangent = new Vector3(-Mathf.Sin(a), Mathf.Cos(a), 0f);
				float lean = windpipe ? Rand(-0.2f, 0.9f) : Rand(-0.1f, 0.8f);
				Vector3 twist = windpipe ? Vector3.zero : tangent * Rand(-0.9f, 0.9f);
				Vector3 dir = (Vector3.forward + radial * lean + twist).normalized;
				string name = sheets[rng.Next(4)];
				Vector3 p = On(Rand(0.86f, 1.1f), a, -0.004f);
				Vector3 size;
				if (windpipe)
				{
					size = Vector3.one * Rand(0.3f, 0.5f);
				}
				else
				{
					float w = Rand(0.4f, 0.75f);
					size = i % 5 == 0 ? new Vector3(w, 0.5f, Rand(0.5f, 0.75f)) : new Vector3(w, 0.5f, Rand(0.16f, 0.36f));
				}
				buf.Add(name, Basis(p, tangent, Vector3.Cross(tangent, dir), -dir, size * k), Shade(Rand(0f, 0.15f)));
			}
			Mesh pieces = buf.ToMesh("Gore Stump Pieces");
			bool full = stumpCache.Count >= MaxKeptStumps;
			if (!full)
			{
				stumpCache[key] = (mound, pieces);
			}
			Show("Mound", mound, Kit.wall, full);
			Show("Pieces", pieces, Kit.flesh, full);
			Roots.RemoveAll(r => r == null);
			Roots.Add(root);
			return root;

			float Rand(float a, float b) => (b - a) * (float)rng.NextDouble() + a;

			float Height(float x, float y)
			{
				float d = Mathf.Sqrt(x * x + y * y) / R;
				float n1 = Mathf.PerlinNoise(sa + x / R * 2.3f, sb + y / R * 2.3f);
				float n2 = Mathf.PerlinNoise(sb + x / R * 6f, sa + y / R * 6f);
				float n3 = Mathf.PerlinNoise(sa + x / R * 13f, y / R * 13f - sb);
				float b = n1 * 0.7f + n2 * 0.3f;
				if (windpipe)
				{
					return ((1f - d * d * d) * (0.3f * b * b + 0.03f + n3 * 0.09f) - 0.05f * d * d) * R;
				}
				float n4 = Mathf.PerlinNoise(sb + x / R * 3.1f, sa + y / R * 3.1f);
				float ridge = 1f - Mathf.Abs(n4 * 2f - 1f);
				float h = Mathf.Exp(d * d * -5f) * 0.3f + 0.02f + 0.5f * b * b + 0.3f * ridge * ridge * ridge + n3 * 0.12f;
				return ((1f - d * d * d * d) * h - 0.05f * d * d) * R;
			}

			static Matrix4x4 Stand(Vector3 pos, float scale, float leanDeg, float spin)
			{
				Quaternion q = Quaternion.AngleAxis(spin, Vector3.forward) * Quaternion.AngleAxis(leanDeg, Vector3.right);
				return Basis(pos, q * Vector3.right, q * Vector3.up, q * Vector3.forward, Vector3.one * scale);
			}

			Vector3 On(float rho, float ang, float lift)
			{
				float x = Mathf.Cos(ang) * R * rho;
				float y = Mathf.Sin(ang) * R * rho;
				return new Vector3(x, y, Height(x, y) + lift);
			}

			void Show(string name, Mesh mesh, Material mat, bool keep)
			{
				var go = new GameObject(name);
				go.transform.SetParent(root, false);
				go.AddComponent<MeshFilter>().sharedMesh = mesh;
				var renderer = go.AddComponent<MeshRenderer>();
				renderer.sharedMaterial = mat;
				renderer.shadowCastingMode = ShadowCastingMode.Off;
				renderer.receiveShadows = false;
				if (keep)
				{
					go.AddComponent<GrahamGoreOwnedMesh>().mesh = mesh;
				}
			}
		}

		public static void Bridge(Transform a, Transform b, float height)
		{
			// Rebuilt from native code (token 0x060000C5, RVA 0x2F5FFBC)
			if (a == null || b == null)
			{
				return;
			}
			bool mobile = Application.isMobilePlatform;
			var spots = new Vector2[]
			{
				new Vector2(0.03f, 0.36f),
				new Vector2(-0.05f, 0.12f),
				new Vector2(0.05f, -0.12f),
				new Vector2(-0.02f, -0.36f)
			};
			foreach (Vector2 s in spots)
			{
				Vector3 p = a.TransformPoint(new Vector3(s.x, s.y * height, 0f));
				Transform ta = new GameObject("Bridge").transform;
				ta.SetParent(a, false);
				ta.SetPositionAndRotation(p, a.rotation);
				Transform tb = new GameObject("Bridge").transform;
				tb.SetParent(b, false);
				tb.SetPositionAndRotation(p, b.rotation);
				GrahamVRGoreStrings.Make(ta, tb, mobile ? 4 : 8, 0.085f);
			}
		}

		static GrahamVRGoreInsides()
		{
			// Rebuilt from native code (token 0x060000C6, RVA 0x2F60310)
			GrahamVRGoreInsides.Roots = new List<Transform>();
			GrahamVRGoreInsides.RimE = new float[] { -0.008f, 0.007f, 0.019f, 0.034f };
			GrahamVRGoreInsides.RimZ = new float[] { -0.009f, 0.007f, 0.006f, -0.003f };
			GrahamVRGoreInsides.BowlT = new float[] { 0.92f, 0.8f, 0.66f, 0.5f, 0.34f, 0.18f };
			GrahamVRGoreInsides.sources = new Dictionary<UnityEngine.Mesh, Src>();
			GrahamVRGoreInsides.stumpCache = new Dictionary<System.ValueTuple<int, int, bool, int>, System.ValueTuple<UnityEngine.Mesh, UnityEngine.Mesh>>();
		}
	}
}
