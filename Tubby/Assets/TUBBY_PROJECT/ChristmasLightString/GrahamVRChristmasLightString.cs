using System.Collections.Generic;
using UnityEngine;

namespace GrahamVR.Company
{
	[ExecuteAlways]
	[DisallowMultipleComponent]
	[AddComponentMenu("Graham Company/Christmas Light String")]
	public class GrahamVRChristmasLightString : MonoBehaviour
	{
		private class BulbTemplate
		{
			public Vector3[] verts;

			public Vector3[] normals;

			public Vector4[] tangents;

			public Vector2[] uvs;

			public bool[] glass;

			public int[] tris;

			public float glassTop;

			public float glassLength;

			private static readonly Dictionary<Mesh, BulbTemplate> cache;

			public static BulbTemplate Get(Mesh m)
			{
				// Rebuilt from native code (token 0x06001345, RVA 0x3095F54)
				if (m == null) return null;
				if (cache.TryGetValue(m, out var cached) && m.vertexCount == cached.verts.Length) return cached;
				if (!m.isReadable) {
					Debug.LogWarning("[Christmas Lights] " + m.name + " needs Read/Write on in its import settings; using the simple bulb.");
					return null;
				}
				var t = new BulbTemplate { verts = m.vertices, normals = m.normals, tangents = m.tangents, uvs = m.uv, tris = m.triangles };
				if (t.uvs.Length != t.verts.Length || t.normals.Length != t.uvs.Length) return null;
				if (t.tangents.Length != t.uvs.Length) {
					t.tangents = new Vector4[t.uvs.Length];
					for (var i = 0; i < t.tangents.Length; i++) {
						t.tangents[i] = new Vector4(1f, 0f, 0f, 1f);
					}
				}
				t.glass = new bool[t.verts.Length];
				var hi = float.MinValue;
				var lo = float.MaxValue;
				for (var i = 0; i < t.verts.Length; i++) {
					var isGlass = t.uvs[i].y < 0.87f && t.uvs[i].y > 0.39f;
					t.glass[i] = isGlass;
					if (isGlass) {
						hi = Mathf.Max(hi, t.verts[i].y);
						lo = Mathf.Min(lo, t.verts[i].y);
					}
				}
				if (hi <= lo) return null;
				t.glassTop = -hi;
				t.glassLength = hi - lo;
				cache[m] = t;
				return t;
			}

			public BulbTemplate()
			{
				// Rebuilt from native code (token 0x06001346, RVA 0x3099208): base constructor only
			}

			static BulbTemplate()
			{
				// Rebuilt from native code (token 0x06001347, RVA 0x3099210)
				GrahamVRChristmasLightString.BulbTemplate.cache = new Dictionary<UnityEngine.Mesh, GrahamVRChristmasLightString.BulbTemplate>();
			}
		}

		[Header("Bulbs")]
		public Color[] colours;

		[Min(1f)]
		public int bulbsPerColour;

		[Min(0.05f)]
		public float bulbSpacing;

		[Min(0.01f)]
		public float bulbSize;

		[Range(0f, 40f)]
		public float bulbWobble;

		[Header("Wire")]
		[Range(0f, 0.4f)]
		public float sagPerMetre;

		[Min(0f)]
		public float maxSag;

		[Min(0.001f)]
		public float wireThickness;

		public Color wireColour;

		[Header("Glow")]
		[Min(0f)]
		public float glowSize;

		[Header("Model")]
		public Mesh bulbMesh;

		[Min(0.02f)]
		public float wireTextureLength;

		[Header("Materials")]
		public Material stringMaterial;

		public Material glowMaterial;

		private Mesh mesh;

		private Mesh glowMesh;

		private MeshFilter filter;

		private MeshFilter glowFilter;

		private readonly List<Transform> points;

		private bool dirty;

		public readonly List<Vector3> BulbCentres;

		public readonly List<Color> BulbColours;

		private const int WireSides = 6;

		private const float FlatU = 0.16f;

		private const float FlatV = 0.025f;

		private List<Vector2> uvs;

		private List<Vector4> tans;

		private BulbTemplate template;

		private static readonly float[] ProfileT;

		private static readonly float[] ProfileR;

		private const int BulbSides = 7;

		public IReadOnlyList<Transform> Points
		{
			get
			{
				// Rebuilt from native code (token 0x06001332, RVA 0x309458C)
				CollectPoints();
				return points;
			}
		}

		private void OnEnable()
		{
			// Rebuilt from native code (token 0x06001333, RVA 0x3094950)
			dirty = true;
			Rebuild();
		}

		private void OnValidate()
		{
			// Rebuilt from native code (token 0x06001334, RVA 0x30956A8)
			dirty = true;
		}

		private void Start()
		{
			// Rebuilt from native code (token 0x06001335, RVA 0x30956B4)
			ClearLightmap();
		}

		public void ClearLightmap()
		{
			// Rebuilt from native code (token 0x06001336, RVA 0x30944BC)
			foreach (var meshRenderer in GetComponentsInChildren<MeshRenderer>(true)) {
				meshRenderer.lightmapIndex = -1;
				meshRenderer.lightmapScaleOffset = new Vector4(1f, 1f, 0, 0);
			}
		}

		private void OnDestroy()
		{
			// Rebuilt from native code (token 0x06001337, RVA 0x30956B8)
			GrahamVRChristmasLightString.Kill(mesh);
			GrahamVRChristmasLightString.Kill(glowMesh);
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x06001338, RVA 0x30957F0)
			if (UnityEngine.Application.isPlaying) return;
			if (!dirty) {
				CollectPoints();
				foreach (var current in points) {
					if (!current.hasChanged) {
						continue;
					}
					dirty = true;
					break;
				}
				if (!this.transform.hasChanged) {
					if (!dirty) return;
				} else {
					dirty = true;
				}
			}
			Rebuild();
		}

		private void CollectPoints()
		{
			// Rebuilt from native code (token 0x06001339, RVA 0x30945A4)
			var count = points.Count;
			points.Clear();
			if (!(count < 1)) {
			}
			foreach (var current in this.transform) {
				var transform = (Transform)current;
				if (transform.name.StartsWith("Point")) {
					points.Add(transform);
				}
			}
		}

		public void MarkDirty()
		{
			// Rebuilt from native code (token 0x0600133A, RVA 0x30959A8)
			dirty = true;
		}

		public void Rebuild()
		{
			// Rebuilt from native code (token 0x0600133B, RVA 0x309495C)
			dirty = false;
			CollectPoints();
			foreach (var p in points) {
				p.hasChanged = false;
			}
			this.transform.hasChanged = false;
			EnsureRenderers();
			mesh.Clear();
			glowMesh.Clear();
			BulbCentres.Clear();
			BulbColours.Clear();
			if (points.Count <= 1) return;
			var path = new List<Vector3>();
			for (var i = 0; i + 1 < points.Count; i++) {
				var a = this.transform.InverseTransformPoint(points[i].position);
				var b = this.transform.InverseTransformPoint(points[i + 1].position);
				var length = Vector3.Distance(a, b);
				var sag = Mathf.Min(maxSag, length * sagPerMetre) / Mathf.Max(this.transform.lossyScale.y, 0.01f) * 4f;
				var steps = Mathf.Max(2, Mathf.CeilToInt(length / 0.12f));
				for (var s = i == 0 ? 0 : 1; s <= steps; s++) {
					var t = (float)s / steps;
					path.Add(Vector3.Lerp(a, b, t) + Vector3.down * (sag * t * (1f - t)));
				}
			}
			var v = new List<Vector3>(4096);
			var n = new List<Vector3>(4096);
			var c = new List<Color>(4096);
			uvs = new List<Vector2>(4096);
			tans = new List<Vector4>(4096);
			template = BulbTemplate.Get(bulbMesh);
			var tri = new List<int>(8192);
			var gv = new List<Vector3>();
			var guv = new List<Vector2>();
			var guv2 = new List<Vector2>();
			var gc = new List<Color>();
			var gtri = new List<int>();
			Tube(path, wireThickness, new Color(wireColour.r, wireColour.g, wireColour.b, 0f), v, n, c, tri);
			var random = new System.Random(GetInstanceID() ^ 0x5EED);
			if (path.Count >= 2) {
				var walked = 0f;
				var next = bulbSpacing * 0.5f;
				var index = 0;
				for (var i = 1; i < path.Count; i++) {
					var a = path[i - 1];
					var b = path[i];
					var seg = Vector3.Distance(a, b);
					var end = walked + seg;
					if (seg > 1e-05f) {
						while (next <= end) {
							var col = colours == null || colours.Length == 0 ? Color.white : colours[index / Mathf.Max(1, bulbsPerColour) % colours.Length];
							Bulb(Vector3.Lerp(a, b, (next - walked) / seg), (b - a) / seg, col, (float)random.NextDouble(), (float)random.NextDouble(), v, n, c, tri, gv, guv, guv2, gc, gtri);
							next += bulbSpacing;
							index++;
						}
					}
					walked = end;
				}
			}
			mesh.indexFormat = v.Count > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16;
			mesh.SetVertices(v);
			mesh.SetNormals(n);
			mesh.SetColors(c);
			Pad(v.Count);
			mesh.SetUVs(0, uvs);
			mesh.SetTangents(tans);
			mesh.SetTriangles(tri, 0);
			mesh.RecalculateBounds();
			glowMesh.indexFormat = gv.Count > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16;
			glowMesh.SetVertices(gv);
			glowMesh.SetUVs(0, guv);
			glowMesh.SetUVs(1, guv2);
			glowMesh.SetColors(gc);
			glowMesh.SetTriangles(gtri, 0);
			var bounds = mesh.bounds;
			bounds.Expand(glowSize * 2f / Mathf.Max(this.transform.lossyScale.x, 0.01f) + 0.1f);
			glowMesh.bounds = bounds;
			glowFilter.GetComponent<MeshRenderer>().enabled = glowSize > 0;
		}

		private void EnsureRenderers()
		{
			// Rebuilt from native code (token 0x0600133C, RVA 0x30959B4)
			filter = GetComponent<MeshFilter>();
			if (filter == null) {
				filter = this.gameObject.AddComponent<MeshFilter>();
			}
			var meshRenderer3 = GetComponent<MeshRenderer>();
			MeshRenderer meshRenderer;
			if (meshRenderer3 != null) {
				meshRenderer = meshRenderer3;
			} else {
				meshRenderer = this.gameObject.AddComponent<MeshRenderer>();
			}
			meshRenderer.sharedMaterial = stringMaterial;
			meshRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
			meshRenderer.receiveShadows = false;
			var transform2 = this.transform.Find("Glow");
			Transform transform;
			if (transform2 != null) {
				transform = transform2;
			} else {
				var gameObject = new GameObject("Glow").transform;
				gameObject.SetParent(this.transform, false);
				transform = gameObject;
			}
			transform.localPosition = Vector3.zero;
			transform.localRotation = Quaternion.identity;
			transform.localScale = Vector3.one;
			glowFilter = transform.GetComponent<MeshFilter>();
			if (glowFilter == null) {
				glowFilter = transform.gameObject.AddComponent<MeshFilter>();
			}
			var meshRenderer4 = transform.GetComponent<MeshRenderer>();
			MeshRenderer meshRenderer2;
			if (meshRenderer4 != null) {
				meshRenderer2 = meshRenderer4;
			} else {
				meshRenderer2 = transform.gameObject.AddComponent<MeshRenderer>();
			}
			meshRenderer2.sharedMaterial = glowMaterial;
			meshRenderer2.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
			meshRenderer2.receiveShadows = false;
			meshRenderer2.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off;
			meshRenderer2.reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Off;
			if (mesh == null) {
				mesh = new UnityEngine.Mesh { name = "Christmas String", hideFlags = HideFlags.DontSave };
			}
			if (glowMesh == null) {
				glowMesh = new UnityEngine.Mesh { name = "Christmas String Glow", hideFlags = HideFlags.DontSave };
			}
			filter.sharedMesh = mesh;
			glowFilter.sharedMesh = glowMesh;
		}

		private void Pad(int count)
		{
			// Rebuilt from native code (token 0x0600133D, RVA 0x3097E54)
			while (uvs.Count < count) {
				uvs.Add(new Vector2(FlatU, FlatV));
				tans.Add(new Vector4(1f, 0f, 0f, 1f));
			}
		}

		private void Tube(List<Vector3> path, float radius, Color col, List<Vector3> v, List<Vector3> n, List<Color> c, List<int> tri)
		{
			// Rebuilt from native code (token 0x0600133E, RVA 0x30963EC)
			var r = radius / Mathf.Max(this.transform.lossyScale.x, 0.01f);
			var scale = Mathf.Max(this.transform.lossyScale.x, 0.01f);
			if (path.Count < 1) return;
			var start = v.Count;
			var u = 0f;
			for (var i = 0; i < path.Count; i++) {
				if (i != 0) {
					u += scale * Vector3.Distance(path[i - 1], path[i]);
				}
				var fwd = (path[Mathf.Min(i + 1, path.Count - 1)] - path[Mathf.Max(i, 1) - 1]).normalized;
				if (fwd == Vector3.zero) {
					fwd = Vector3.forward;
				}
				var up = Mathf.Abs(Vector3.Dot(fwd, Vector3.up)) > 0.95f ? Vector3.right : Vector3.up;
				var side = Vector3.Cross(up, fwd).normalized;
				for (var k = 0; k <= WireSides; k++) {
					var a = k * Mathf.PI * 2f / WireSides;
					var normal = side * Mathf.Cos(a) + Vector3.Cross(fwd, side) * Mathf.Sin(a);
					v.Add(r * normal + path[i]);
					n.Add(normal);
					c.Add(col);
					uvs.Add(new Vector2(u / wireTextureLength, k * 0.1f / WireSides + 0.89f));
					tans.Add(new Vector4(fwd.x, fwd.y, fwd.z, -1f));
				}
			}
			if (path.Count < 2) return;
			for (var i = 1; i < path.Count; i++) {
				var b = start + (i - 1) * (WireSides + 1);
				for (var k = 0; k < WireSides; k++) {
					tri.Add(b + k);
					tri.Add(b + k + 7);
					tri.Add(b + k + 1);
					tri.Add(b + k + 1);
					tri.Add(b + k + 7);
					tri.Add(b + k + 8);
				}
			}
		}

		private void Bulb(Vector3 at, Vector3 along, Color col, float rand1, float rand2, List<Vector3> v, List<Vector3> n, List<Color> c, List<int> tri, List<Vector3> gv, List<Vector2> guv, List<Vector2> guv2, List<Color> gc, List<int> gtri)
		{
			// Rebuilt from native code (token 0x0600133F, RVA 0x3096F14)
			var s = this.transform.lossyScale;
			var size = bulbSize;
			var side = Vector3.Cross(Vector3.up, along).normalized;
			if (side == Vector3.zero) {
				side = Vector3.right;
			}
			var down = Quaternion.AngleAxis((rand1 - 0.5f) * 2f * bulbWobble, side) * Quaternion.AngleAxis((rand2 - 0.5f) * bulbWobble, along) * Vector3.down;
			var right = Vector3.Cross(down, along).normalized;
			if (right == Vector3.zero) {
				right = side;
			}
			Vector3 centre;
			if (template == null) {
				var r = size / Mathf.Max(s.y, 0.01f);
				var top = at + down * (wireThickness / Mathf.Max(s.y, 0.01f) * 0.5f);
				var fwd = Vector3.Cross(right, down);
				var neck = r * 0.2f;
				Lathe(top, down, right, fwd, new float[] { 0f, 0.15f, 1f }, new float[] { neck * 0.7f, neck, neck * 1.05f }, r * 0.42f, new Color(wireColour.r * 1.15f, wireColour.g * 1.15f, wireColour.b * 1.15f, 0f), v, n, c, tri, true);
				var radii = new float[ProfileR.Length];
				for (var i = 0; i < radii.Length; i++) {
					radii[i] = r * ProfileR[i];
				}
				var glassTop = r * 0.42f * down + top;
				Lathe(glassTop, down, right, fwd, ProfileT, radii, r, new Color(col.r, col.g, col.b, 1f), v, n, c, tri, false);
				Pad(v.Count);
				centre = r * 0.42f * down + glassTop;
			} else {
				var start = v.Count;
				var k = bulbSize / Mathf.Max(s.y, 0.01f) / template.glassLength;
				var back = Vector3.Cross(down, right);
				for (var i = 0; i < template.verts.Length; i++) {
					var p = template.verts[i];
					var pn = template.normals[i];
					var pt = template.tangents[i];
					v.Add(at + k * (right * p.x - down * p.y + back * p.z));
					n.Add(right * pn.x - down * pn.y + back * pn.z);
					var t = right * pt.x - down * pt.y + back * pt.z;
					tans.Add(new Vector4(t.x, t.y, t.z, pt.w));
					uvs.Add(template.uvs[i]);
					c.Add(template.glass[i] ? new Color(col.r, col.g, col.b, 1f) : new Color(wireColour.r, wireColour.g, wireColour.b, 0f));
				}
				foreach (var index in template.tris) {
					tri.Add(index + start);
				}
				centre = at + down * (k * (template.glassTop + template.glassLength * 0.42f));
			}
			BulbCentres.Add(centre);
			BulbColours.Add(col);
			Halo(centre, col, Mathf.Max(s.y, 0.01f), gv, guv, guv2, gc, gtri);
		}

		private void Halo(Vector3 mid, Color col, float scale, List<Vector3> gv, List<Vector2> guv, List<Vector2> guv2, List<Color> gc, List<int> gtri)
		{
			// Rebuilt from native code (token 0x06001340, RVA 0x3097FD4)
			if (!(glowSize > 0)) return;
			var start = gv.Count;
			for (var i = 0; i < 4; i++) {
				gv.Add(mid);
				guv.Add(new Vector2(i == 0 || i == 3 ? -1f : 1f, i < 2 ? -1f : 1f));
				guv2.Add(new Vector2(glowSize / scale, 0f));
				gc.Add(new Color(col.r, col.g, col.b, 1f));
			}
			gtri.Add(start);
			gtri.Add(start + 1);
			gtri.Add(start + 2);
			gtri.Add(start);
			gtri.Add(start + 2);
			gtri.Add(start + 3);
		}

		private static void Lathe(Vector3 top, Vector3 axis, Vector3 right, Vector3 fwd, float[] ts, float[] rs, float length, Color col, List<Vector3> v, List<Vector3> n, List<Color> c, List<int> tri, bool capTop)
		{
			// Rebuilt from native code (token 0x06001341, RVA 0x3098514)
			var start = v.Count;
			for (var i = 0; i < ts.Length; i++) {
				var next = Mathf.Min(ts.Length - 1, i + 1);
				var prev = Mathf.Max(i, 1) - 1;
				var dt = (ts[next] - ts[prev]) * length;
				var dr = rs[next] - rs[prev];
				for (var k = 0; k < BulbSides; k++) {
					var a = k * Mathf.PI * 2f / BulbSides;
					var radial = right * Mathf.Cos(a) + fwd * Mathf.Sin(a);
					v.Add(radial * rs[i] + (top + axis * (ts[i] * length)));
					n.Add((dt * radial - axis * dr).normalized);
					c.Add(col);
				}
			}
			for (var i = 1; i < ts.Length; i++) {
				var b = start + (i - 1) * BulbSides;
				for (var k = 0; k < BulbSides; k++) {
					var k2 = k == BulbSides - 1 ? 0 : k + 1;
					tri.Add(b + k);
					tri.Add(b + k2);
					tri.Add(b + k + 7);
					tri.Add(b + k2);
					tri.Add(b + k2 + 7);
					tri.Add(b + k + 7);
				}
			}
			if (!capTop) return;
			var centre = v.Count;
			v.Add(top);
			n.Add(-axis);
			c.Add(col);
			for (var k = 0; k < BulbSides; k++) {
				tri.Add(centre);
				tri.Add(start + (k == BulbSides - 1 ? 0 : k + 1));
				tri.Add(start + k);
			}
		}

		private static void Kill(Object o)
		{
			// Rebuilt from native code (token 0x06001342, RVA 0x3095718)
			if (o != null) {
				if (!UnityEngine.Application.isPlaying) {
					Object.DestroyImmediate(o);
					return;
				}
				Destroy(o);
			}
		}

		public GrahamVRChristmasLightString()
		{
			// Rebuilt from native code (token 0x06001343, RVA 0x3098F0C)
			var colorArray = new Color[5];
			colorArray[0].r = 1f; colorArray[0].g = 0.18f; colorArray[0].b = 0.12f; colorArray[0].a = 1f;
			colorArray[1].r = 0.12f; colorArray[1].g = 1f; colorArray[1].b = 0.22f; colorArray[1].a = 1f;
			colorArray[2].r = 0.3f; colorArray[2].g = 0.38f; colorArray[2].b = 1f; colorArray[2].a = 1f;
			colorArray[3].r = 1f; colorArray[3].g = 0.72f; colorArray[3].b = 0.15f; colorArray[3].a = 1f;
			colorArray[4].r = 1f; colorArray[4].g = 0.25f; colorArray[4].b = 0.72f; colorArray[4].a = 1f;
			colours = colorArray;
			bulbSpacing = 0.32f; bulbSize = 0.085f; bulbWobble = 14f; sagPerMetre = 0.07f;
			maxSag = 0.45f; wireThickness = 0.007f; wireColour.r = 0.05f; wireColour.g = 0.13f;
			glowSize = 0.09f;
			bulbsPerColour = 1;
			wireColour.b = 0.07f; wireColour.a = 1f;
			wireTextureLength = 0.1f;
			points = new List<Transform>();
			dirty = true;
			BulbCentres = new List<Vector3>();
			BulbColours = new List<Color>();
		}

		static GrahamVRChristmasLightString()
		{
			// Rebuilt from native code (token 0x06001344, RVA 0x3099124)
			GrahamVRChristmasLightString.ProfileT = new float[] { 0f, 0.1f, 0.25f, 0.42f, 0.6f, 0.76f, 0.9f, 1f };
			GrahamVRChristmasLightString.ProfileR = new float[] { 0.17f, 0.25f, 0.3f, 0.3f, 0.26f, 0.19f, 0.1f, 0f };
		}
	}
}
