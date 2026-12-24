using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace GrahamVR
{
	[DefaultExecutionOrder(32100)]
	public class GrahamVRGoreStrings : MonoBehaviour
	{
		private class Strand
		{
			public Vector3[] p;

			public Vector3[] q;

			public Vector3[] still;

			public int n;

			public Transform a;

			public Transform b;

			public Vector3 la;

			public Vector3 lb;

			public Vector3 lastA;

			public Vector3 lastB;

			public Vector3 rootDir;

			public Vector3 curlAxis;

			public Vector3 boxMin;

			public Vector3 boxMax;

			public bool joined;

			public bool bloody;

			public bool asleep;

			public bool dirty;

			public float rest;

			public float rest0;

			public float radius;

			public float breakDist;

			public float thick01;

			public float blood;

			public float lumpy;

			public float phase;

			public float peak;

			public float give;

			public float tireAt;

			public float slackK;

			public float restTo;

			public float restFrom;

			public float thinFrom;

			public float restBreak;

			public float retractAt;

			public float dripAt;

			public float dripEvery;

			public float stiff;

			public float droop;

			public float fall;

			public float curl;

			public float stillFor;

			public float lodEye;

			public byte kind;

			public Color32 colour;

			public int vStart;

			public int iStart;

			public int lodN;

			public int lodSides;

			public int lodSub;

			public Strand()
			{
				// Rebuilt from native code (token 0x060001E8, RVA 0x3105794)
				give = 0.5f; tireAt = -1f;
				slackK = 0.95f;
				thinFrom = 1f;
				lodEye = -1f;
				retractAt = -1f; dripAt = -1f;
				droop = 0.55f; fall = 3.5f;
				dirty = true;
				lodSub = 1;
				vStart = -1; iStart = -1;
			}
		}

		private struct Vert
		{
			public Vector3 pos;

			public Vector3 normal;

			public Color32 colour;

			public Vector3 uv;
		}

		private const byte Tendon = 0;

		private const byte Muscle = 1;

		private const byte Meat = 2;

		private const byte Vessel = 3;

		private const byte Goo = 4;

		private const byte Auto = 255;

		private const int JoinedPoints = 9;

		private const int MaxSides = 8;

		private const float StillWithin = 0.003f;

		private const float SleepAfter = 0.6f;

		private static readonly VertexAttributeDescriptor[] Layout;

		private const MeshUpdateFlags Quiet = MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontResetBoneBounds | MeshUpdateFlags.DontNotifyMeshUsers | MeshUpdateFlags.DontRecalculateBounds;

		private static readonly float[][] RingCos;

		private static readonly float[][] RingSin;

		private static readonly float[] lumpNoise;

		private static Vector3[] curve;

		private static Material spare;

		private readonly List<Strand> strands;

		private float scale;

		private float now;

		private float nextDrip;

		private float groundY;

		private float nextGround;

		private bool lean;

		private bool layoutDirty;

		private bool haveEye;

		private Mesh mesh;

		private Camera eyeCam;

		private Vector3 eye;

		private ParticleSystem drips;

		private Vert[] vbuf;

		private ushort[] idx;

		private int meshVerts;

		private int meshIndices;

		static GrahamVRGoreStrings()
		{
			// Rebuilt from native code (token 0x060001D0, RVA 0x30FF9E0)
			Layout = new VertexAttributeDescriptor[4]
			{
				new VertexAttributeDescriptor(VertexAttribute.Position, VertexAttributeFormat.Float32, 3, 0),
				new VertexAttributeDescriptor(VertexAttribute.Normal, VertexAttributeFormat.Float32, 3, 0),
				new VertexAttributeDescriptor(VertexAttribute.Color, VertexAttributeFormat.UNorm8, 4, 0),
				new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.Float32, 3, 0)
			};
			RingCos = new float[MaxSides + 1][];
			RingSin = new float[MaxSides + 1][];
			lumpNoise = new float[4096];
			curve = new Vector3[64];
			for (int n = 1; n <= MaxSides; n++)
			{
				RingCos[n] = new float[n];
				RingSin[n] = new float[n];
				for (int k = 0; k < n; k++)
				{
					var a = k / (float)n * Mathf.PI * 2f;
					RingCos[n][k] = Mathf.Cos(a);
					RingSin[n][k] = Mathf.Sin(a);
				}
			}
			var random = new System.Random(90210);
			for (int i = 0; i < lumpNoise.Length; i++)
			{
				lumpNoise[i] = (float)random.NextDouble();
			}
		}

		private static float R()
		{
			// Rebuilt from native code (token 0x060001D1, RVA 0x30FFDEC)
			return UnityEngine.Random.value;
		}

		private static float R(float lo, float hi)
		{
			// Rebuilt from native code (token 0x060001D2, RVA 0x30FFDF4)
			return UnityEngine.Random.Range(lo, hi);
		}

		private static bool Alive(Transform t)
		{
			// Rebuilt from native code (token 0x060001D3, RVA 0x30FFDFC)
			if (t == null) {
				return false;
			}
			return t.gameObject.activeInHierarchy;
		}

		public static void Make(Transform a, Transform b, int count, float radius)
		{
			// Rebuilt from native code (token 0x060001D4, RVA 0x30FC034)
			var fx = GrahamVRGoreFX.A;
			if (a == null || b == null || count < 1 || fx == null) return;
			if (fx.strand == null && spare == null)
			{
				var shader = Shader.Find("GrahamVR/Gore Strand");
				if (shader == null) return;
				spare = new Material(shader);
			}
			var go = new GameObject("Gore Strings") { layer = 2 };
			var strings = go.AddComponent<GrahamVRGoreStrings>();
			strings.scale = Mathf.Clamp(radius / 0.06f, 0.7f, 1.5f);
			strings.lean = Application.isMobilePlatform;
			strings.mesh = new Mesh { name = "Gore Strings" };
			strings.mesh.MarkDynamic();
			go.AddComponent<MeshFilter>().sharedMesh = strings.mesh;
			var mr = go.AddComponent<MeshRenderer>();
			mr.sharedMaterial = fx.strand != null ? fx.strand : spare;
			mr.shadowCastingMode = ShadowCastingMode.Off;
			mr.receiveShadows = false;
			strings.drips = GrahamVRGoreFX.DripSystem(go.transform);
			var ra = radius / Mathf.Max(a.lossyScale.x, 0.0001f);
			var rb = radius / Mathf.Max(b.lossyScale.x, 0.0001f);
			var length = Vector3.Distance(a.position, b.position) / strings.scale;
			for (int i = 0; i < count; i++)
			{
				var pa = Spot(out var pb, 0.2f);
				var t = (i + 0.25f + R() * 0.5f) / count;
				var width = Mathf.Lerp(0.0045f, 0.011f, Mathf.Clamp01(R() * 0.3f + t * 0.8f));
				strings.Add(a, b, pa, pb, width, length + Mathf.Lerp(0.1f, 0.42f, t), Auto);
			}
			if (count == 1) return;
			var goo = strings.lean ? 3 : 7;
			for (int i = 0; i < goo; i++)
			{
				var pa = Spot(out _, 0f);
				Spot(out var pb, 0f);
				strings.Add(a, b, pa, pb, R(0.0022f, 0.0042f), length + R(0.2f, 0.5f), Goo);
			}

			Vector3 Spot(out Vector3 other, float jitter)
			{
				var c = UnityEngine.Random.insideUnitCircle;
				var j = UnityEngine.Random.insideUnitCircle;
				var local = new Vector3(c.x * 0.85f * ra, c.y * 0.85f * ra, 0f);
				var onB = b.InverseTransformVector(a.TransformVector(local));
				other = b.TransformPoint(new Vector3(onB.x + j.x * jitter * rb, onB.y + j.y * jitter * rb, 0f));
				return a.TransformPoint(local);
			}
		}

		private static Color32 KindColour(byte kind)
		{
			// Rebuilt from native code (token 0x060001D5, RVA 0x3100784)
			switch (kind)
			{
				case Tendon:
					return new Color32(76, 9, 7, 0);
				case Muscle:
					return new Color32(64, 3, 3, 0);
				case Meat:
					return new Color32(52, 2, 2, 0);
				case Vessel:
					return new Color32(36, 1, 2, 0);
				default:
					return new Color32(48, 2, 2, 0);
			}
		}

		private void Add(Transform a, Transform b, Vector3 pa, Vector3 pb, float width, float breakDist, byte kind)
		{
			// Rebuilt from native code (token 0x060001D6, RVA 0x30FFF84)
			var thick = 0f;
			if (kind == Auto)
			{
				thick = Mathf.Clamp01((width - 0.0025f) / 0.0085f);
				kind = thick > 0.74f ? Meat : thick > 0.42f ? Muscle : thick > 0.2f ? (R() < 0.55f ? Vessel : Tendon) : Goo;
			}
			var tint = KindColour(kind);
			var shade = R(0.85f, 1.12f);
			var s = new Strand
			{
				kind = kind,
				n = JoinedPoints,
				thick01 = thick,
				a = a,
				b = b,
				joined = true,
				radius = (kind == Meat ? 1.2f : 1f) * (width * 0.36f * scale) * R(0.6f, 1.3f)
			};
			s.la = a.InverseTransformPoint(pa);
			s.lb = b.InverseTransformPoint(pb);
			s.colour = new Color32((byte)Mathf.Clamp(tint.r * shade, 0f, 255f), (byte)Mathf.Clamp(tint.g * shade, 0f, 255f), (byte)Mathf.Clamp(tint.b * shade, 0f, 255f), tint.a);
			s.blood = kind == Tendon ? R(0.15f, 0.5f) : kind == Goo ? 0.7f : R(0.35f, 0.85f);
			switch (kind)
			{
				case Muscle:
					s.lumpy = R(0.3f, 0.5f);
					break;
				case Vessel:
					s.lumpy = R(0.28f, 0.45f);
					break;
				case Meat:
					s.lumpy = R(0.5f, 0.8f);
					break;
				case Goo:
					s.lumpy = 0.15f;
					break;
				default:
					s.lumpy = R(0.05f, 0.2f);
					break;
			}
			s.phase = R(0f, 100f);
			s.give = R(0.32f, 0.6f);
			s.slackK = kind == Goo ? R(1f, 1.1f) : R(0.93f, 1.03f);
			s.lastA = pa;
			s.lastB = pb;
			var d = Vector3.Distance(pa, pb);
			s.rest = s.rest0 = d + scale * 0.012f;
			s.breakDist = Mathf.Max(scale * breakDist, d + scale * 0.02f);
			s.p = new Vector3[s.n];
			s.q = new Vector3[s.n];
			var wobble = new Vector3(R(-1f, 1f), R(-1f, 1f), R(-1f, 1f)) * (scale * 0.006f);
			for (int i = 0; i < s.n; i++)
			{
				var t = i / (float)(s.n - 1);
				s.p[i] = s.q[i] = Vector3.Lerp(pa, pb, t) + wobble * Mathf.Sin(t * Mathf.PI);
			}
			strands.Add(s);
			layoutDirty = true;
		}

		private void Break(int index)
		{
			// Rebuilt from native code (token 0x060001D7, RVA 0x31007D0)
			var s = strands[index];
			strands.RemoveAt(index);
			layoutDirty = true;
			var cut = Mathf.Clamp(UnityEngine.Random.Range(s.n / 4, s.n - s.n / 4), 1, s.n - 2);
			var at = s.p[cut];
			var left = 0;
			for (int i = 0; i < strands.Count; i++)
			{
				if (strands[i].joined) left++;
			}
			var fx = GrahamVRGoreFX.A;
			GrahamVRGoreFX.Drip(drips, at, s.kind == Goo ? 2 : 5, 1.1f);
			if (left == 0)
			{
				GrahamVRGoreFX.Drip(drips, at, 14, 2f);
				if (fx != null) GrahamVRGoreFX.Sound(fx.squelch, at, 0.5f, 0.1f);
			}
			else if (fx != null && s.thick01 > 0.45f)
			{
				GrahamVRGoreFX.Sound(fx.splat, at, Mathf.Lerp(0.12f, 0.3f, s.thick01), 0.2f);
			}
			var last = s.n - 1;
			var rest = s.rest;
			var stretch = 1f / Mathf.Sqrt(Mathf.Max(1f, Vector3.Distance(s.p[0], s.p[last]) / Mathf.Max(s.rest0, scale * 0.09f)));
			var first = Part(s, 0, cut + 1, false);
			first.a = s.a;
			first.la = s.la;
			first.lastA = s.p[0];
			first.rest = rest / last * cut;
			var second = Part(s, cut, s.n, true);
			second.a = s.b;
			second.la = s.lb;
			second.lastA = s.p[s.n - 1];
			second.rest = rest / last * (s.n - 1 - cut);
			var thin = Mathf.Lerp(Mathf.Clamp(stretch, 0.45f, 1f), 1f, 0.6f);
			Shred(first, thin);
			Shred(second, thin);
			var along = s.p[s.n - 1] - s.p[0];
			Root(first, along);
			Root(second, -along);
			Recoil(first);
			Recoil(second);
		}

		private void Shred(Strand s, float thin)
		{
			// Rebuilt from native code (token 0x060001D8, RVA 0x31011CC)
			s.b = null;
			s.joined = false;
			s.restFrom = s.rest;
			s.thinFrom = thin;
			var stub = R() < 0.12f ? R(0.14f, 0.2f) : R(0.05f, 0.12f);
			s.bloody = true;
			var to = Mathf.Max(scale * 0.02f, Mathf.Min(s.rest * 0.85f, stub * scale));
			s.restTo = to;
			s.restBreak = to;
			s.blood = 1f;
			s.lumpy = 0.12f;
			s.radius = Mathf.Min(s.radius, R(0.0014f, 0.003f) * scale);
			s.colour = new Color32((byte)(R(0.8f, 1.1f) * 52f), 2, 2, 0);
			s.retractAt = Time.time + (R() < 0.5f ? R(1.2f, 4f) : R(14f, 26f));
			if (R() < (lean ? 0.18f : 0.4f))
			{
				s.dripEvery = R(1.2f, 4.5f);
				s.dripAt = Time.time + R(0.4f, 1f) * s.dripEvery;
			}
			s.still = null;
			s.asleep = false;
			s.stillFor = 0f;
			s.lodN = 0;
			s.dirty = true;
			layoutDirty = true;
		}

		private static void Root(Strand s, Vector3 outWorld)
		{
			// Rebuilt from native code (token 0x060001D9, RVA 0x3101498)
			if (s.a == null) return;
			float x;
			float y;
			float z;
			float z_2;
			float x_2;
			float y_2;
			if (!(outWorld.z * outWorld.z + (outWorld.x * outWorld.x + outWorld.y * outWorld.y) > 1e-08f)) {
				z_2 = Vector3.zero.z;
				x_2 = Vector3.zero.x;
				y_2 = Vector3.zero.y;
			} else {
				if (!(Mathf.Sqrt(outWorld.z * outWorld.z + (outWorld.x * outWorld.x + outWorld.y * outWorld.y)) > 1e-05f)) {
					x = Vector3.zero.x;
					y = Vector3.zero.y;
					z = Vector3.zero.z;
				} else {
					x = outWorld.x / Mathf.Sqrt(outWorld.z * outWorld.z + (outWorld.x * outWorld.x + outWorld.y * outWorld.y));
					y = outWorld.y / Mathf.Sqrt(outWorld.z * outWorld.z + (outWorld.x * outWorld.x + outWorld.y * outWorld.y));
					z = outWorld.z / Mathf.Sqrt(outWorld.z * outWorld.z + (outWorld.x * outWorld.x + outWorld.y * outWorld.y));
				}
				var vector3 = s.a.InverseTransformDirection(new Vector3(x, y, z));
				z_2 = vector3.z;
				x_2 = vector3.x;
				y_2 = vector3.y;
			}
			float x_3;
			float y_3;
			float z_3;
			if (!(z_2 * z_2 + (x_2 * x_2 + y_2 * y_2) > 1e-06f)) {
				var vector32 = s.a.InverseTransformDirection(Vector3.down);
				x_3 = vector32.x;
				y_3 = vector32.y;
				z_3 = vector32.z;
			} else if (!(Mathf.Sqrt(z_2 * z_2 + (x_2 * x_2 + y_2 * y_2)) > 1e-05f)) {
				x_3 = Vector3.zero.x;
				y_3 = Vector3.zero.y;
				z_3 = Vector3.zero.z;
			} else {
				x_3 = x_2 / Mathf.Sqrt(z_2 * z_2 + (x_2 * x_2 + y_2 * y_2));
				y_3 = y_2 / Mathf.Sqrt(z_2 * z_2 + (x_2 * x_2 + y_2 * y_2));
				z_3 = z_2 / Mathf.Sqrt(z_2 * z_2 + (x_2 * x_2 + y_2 * y_2));
			}
			s.rootDir = new Vector3(x_3, y_3, z_3);
			s.stiff = UnityEngine.Random.Range(0.16f, 0.26f);
			s.droop = UnityEngine.Random.Range(0.45f, 0.65f);
			s.fall = UnityEngine.Random.Range(2.6f, 4.2f);
			var num = UnityEngine.Random.Range(3f, 9f);
			var x_5 = s.rootDir.x;
			var y_5 = s.rootDir.y;
			var z_5 = s.rootDir.z;
			s.curl = (UnityEngine.Random.value < 0.5f ? -num : num);
			var onUnitSphere = UnityEngine.Random.onUnitSphere;
			var local = (y_5 * onUnitSphere.z - z_5 * onUnitSphere.y) * (y_5 * onUnitSphere.z - z_5 * onUnitSphere.y) - (z_5 * onUnitSphere.x - x_5 * onUnitSphere.z) * (z_5 * onUnitSphere.x - x_5 * onUnitSphere.z);
			var local2 = (y_5 * onUnitSphere.z - z_5 * onUnitSphere.y) * (y_5 * onUnitSphere.z - z_5 * onUnitSphere.y) + (z_5 * onUnitSphere.x - x_5 * onUnitSphere.z) * (z_5 * onUnitSphere.x - x_5 * onUnitSphere.z);
			float x_4;
			float y_4;
			float z_4;
			if (!((x_5 * onUnitSphere.y - y_5 * onUnitSphere.x) * (x_5 * onUnitSphere.y - y_5 * onUnitSphere.x) + local2 > 1e-04f)) {
				x_4 = Vector3.up.x;
				y_4 = Vector3.up.y;
				z_4 = Vector3.up.z;
			} else if (!(Mathf.Sqrt((x_5 * onUnitSphere.y - y_5 * onUnitSphere.x) * (x_5 * onUnitSphere.y - y_5 * onUnitSphere.x) + local2) > 1e-05f)) {
				x_4 = Vector3.zero.x;
				y_4 = Vector3.zero.y;
				z_4 = Vector3.zero.z;
			} else {
				var sqrtResult = Mathf.Sqrt((x_5 * onUnitSphere.y - y_5 * onUnitSphere.x) * (x_5 * onUnitSphere.y - y_5 * onUnitSphere.x) + local2);
				var sqrtResult2 = Mathf.Sqrt((x_5 * onUnitSphere.y - y_5 * onUnitSphere.x) * (x_5 * onUnitSphere.y - y_5 * onUnitSphere.x) + local2);
				var local3 = (x_5 * onUnitSphere.y - y_5 * onUnitSphere.x) / Mathf.Sqrt((x_5 * onUnitSphere.y - y_5 * onUnitSphere.x) * (x_5 * onUnitSphere.y - y_5 * onUnitSphere.x) + local2);
				x_4 = (y_5 * onUnitSphere.z - z_5 * onUnitSphere.y) / sqrtResult;
				y_4 = (z_5 * onUnitSphere.x - x_5 * onUnitSphere.z) / sqrtResult2;
				z_4 = local3;
			}
			s.curlAxis = new Vector3(x_4, y_4, z_4);
		}

		private Strand Part(Strand s, int from, int to, bool reverse)
		{
			// Rebuilt from native code (token 0x060001DA, RVA 0x3100DDC)
			var span = to - from;
			var n = Mathf.Clamp(span * 2, 6, lean ? 7 : 9);
			var part = new Strand
			{
				kind = s.kind,
				radius = s.radius * R(0.3f, 0.46f),
				n = n,
				breakDist = 1e9f,
				colour = s.colour,
				rest0 = s.rest0,
				lumpy = s.lumpy,
				phase = s.phase + from * 3.1f,
				thick01 = s.thick01,
				blood = Mathf.Min(1f, s.blood + 0.15f),
				p = new Vector3[n],
				q = new Vector3[n]
			};
			for (int i = 0; i < n; i++)
			{
				var f = span < 2 ? 0f : (float)i / (n - 1) * (span - 1);
				var k = Mathf.Clamp((int)f, 0, Mathf.Max(span - 2, 0));
				var k2 = Mathf.Min(k + 1, span - 1);
				var ia = reverse ? to - 1 - k : from + k;
				var ib = reverse ? to - 1 - k2 : from + k2;
				var t = f - k;
				part.p[i] = Vector3.Lerp(s.p[ia], s.p[ib], t);
				part.q[i] = Vector3.Lerp(s.q[ia], s.q[ib], t);
			}
			strands.Add(part);
			return part;
		}

		private void Recoil(Strand s)
		{
			// Rebuilt from native code (token 0x060001DB, RVA 0x3101978)
			var dir = s.p[0] - s.p[s.n - 1];
			if (dir.magnitude < 1e-5f || s.n < 2) return;
			dir = dir.normalized;
			for (int i = 1; i < s.n; i++)
			{
				s.q[i] = s.p[i] - dir * (scale * 0.035f * i / (s.n - 1)) - UnityEngine.Random.insideUnitSphere * (scale * 0.004f);
			}
		}

		private void LoseEnd(Strand s, bool lostA)
		{
			// Rebuilt from native code (token 0x060001DC, RVA 0x3101B44)
			if (lostA)
			{
				System.Array.Reverse(s.p);
				System.Array.Reverse(s.q);
				s.a = s.b;
				s.la = s.lb;
				s.lastA = s.lastB;
			}
			s.radius *= 0.4f;
			Shred(s, 1f);
			Root(s, s.p[s.n - 1] - s.p[0]);
			s.retractAt = Time.time + R(6f, 11f);
		}


		private void OnDestroy()
		{
			// Rebuilt from native code (token 0x060001DD, RVA 0x3101CC0)
			if (mesh == null) return;
			Destroy(mesh);
		}

		private void LateUpdate()
		{
			// Rebuilt from native code (token 0x060001DE, RVA 0x3101D50)
			var deltaTime = Time.deltaTime;
			if (System.Math.Min(deltaTime, 0.033333335f) <= 0) return;
			now = Time.time;
			var flag = Simulate(System.Math.Min(deltaTime, 0.033333335f));
			if (strands.Count == 0) {
				Object.Destroy(this.gameObject, 2f);
				this.enabled = false;
				mesh.Clear();
				return;
			}
			if (eyeCam == null || !eyeCam.isActiveAndEnabled) {
				eyeCam = Camera.main;
			}
			var flag2 = eyeCam != null;
			haveEye = flag2;
			if (flag2) {
				eye = eyeCam.transform.position;
			}
			BuildMesh(flag);
		}

		private bool Simulate(float dt)
		{
			// Rebuilt from native code (token 0x060001DF, RVA 0x3101F2C)
			var gravity = Physics.gravity;
			var frame = Time.frameCount;
			if (now >= nextGround && strands.Count > 0)
			{
				nextGround = now + 0.6f;
				var first = strands[0];
				groundY = GrahamVRGoreFX.Floor(first.p[first.n / 2] + Vector3.up * 0.6f, out var hit) ? hit.point.y : -1000f;
			}
			var moved = false;
			var joinedCount = 0;
			var settle = Mathf.Exp(dt * -3f);
			for (int i = strands.Count - 1; i >= 0; i--)
			{
				var s = strands[i];
				var aliveA = Alive(s.a);
				var aliveB = s.joined && Alive(s.b);
				if (s.joined)
				{
					if (!aliveA && !aliveB)
					{
						strands.RemoveAt(i);
						layoutDirty = true;
						continue;
					}
					if (!aliveA || !aliveB) LoseEnd(s, !aliveA);
				}
				else if (!aliveA)
				{
					strands.RemoveAt(i);
					layoutDirty = true;
					continue;
				}
				var pa = s.a.TransformPoint(s.la);
				var joined = s.joined;
				var pb = joined ? s.b.TransformPoint(s.lb) : s.p[s.n - 1];
				var wake = (pa - s.lastA).sqrMagnitude > 1e-8f || joined && (pb - s.lastB).sqrMagnitude > 1e-8f;
				s.lastA = pa;
				if (joined) s.lastB = pb;
				if (s.retractAt > 0f && now >= s.retractAt)
				{
					s.rest -= Mathf.Max(scale * 0.02f, s.rest * 0.5f) * dt;
					if (s.rest < scale * 0.012f)
					{
						strands.RemoveAt(i);
						layoutDirty = true;
						continue;
					}
					wake = true;
				}
				else if (s.restTo > 0f && s.rest > s.restTo)
				{
					s.rest = Mathf.Max(s.restTo, s.rest - Mathf.Max(scale * 0.3f, s.rest * 7f) * dt);
					wake = true;
				}
				if (s.dripAt > 0f)
				{
					if (now >= s.dripAt)
					{
						GrahamVRGoreFX.Drip(drips, s.p[s.n - 1], 1, 0.1f);
						s.dripEvery *= R(1.25f, 1.6f);
						s.dripAt = s.dripEvery > 14f ? -1f : now + s.dripEvery;
						s.dirty = true;
						moved = true;
					}
					else if (((i + frame) & 3) == 0)
					{
						s.dirty = true;
						moved = true;
					}
				}
				if (joined)
				{
					joinedCount++;
					var d = Vector3.Distance(pa, pb);
					if (d > s.breakDist)
					{
						Break(i);
						moved = true;
						continue;
					}
					if (d > s.peak) s.peak = d;
					var target = Mathf.Max(s.rest0, Mathf.Max(d * s.slackK, s.peak * s.give));
					if (Mathf.Abs(target - s.rest) > 0.0002f) wake = true;
					s.rest = target > s.rest ? target : Mathf.Lerp(s.rest, target, 1f - settle);
					if (d > Mathf.Max(s.rest0 * 1.5f, scale * 0.1f))
					{
						if (s.tireAt < 0f)
						{
							s.tireAt = now + (R() < 0.15f ? R(14f, 30f) : R(1.5f, 9f));
						}
						else if (now >= s.tireAt)
						{
							Break(i);
							moved = true;
							continue;
						}
					}
					else
					{
						s.tireAt = -1f;
					}
				}
				if (wake)
				{
					s.asleep = false;
					s.stillFor = 0f;
				}
				if (s.asleep) continue;
				s.dirty = true;
				var fall = s.kind == Goo || s.bloody ? 1f : s.kind == Tendon ? 0.8f : 0.95f;
				var pinned = s.joined;
				var rest = s.rest;
				var n = s.n;
				for (int k = 1; k < s.n; k++)
				{
					if (pinned && k == s.n - 1) continue;
					var cur = s.p[k];
					var vel = cur - s.q[k];
					s.q[k] = cur;
					s.p[k] += vel * 0.978f + gravity * (dt * dt) * fall;
				}
				var stiff = 0f;
				if (!s.joined && s.stiff > 0f) stiff = 1f - Mathf.Pow(1f - s.stiff, dt * 60f);
				var iterations = lean ? 4 : 6;
				var seg = rest / (n - 1);
				for (int it = 0; it < iterations; it++)
				{
					s.p[0] = pa;
					if (pinned) s.p[s.n - 1] = pb;
					for (int k = 0; k < s.n - 1; k++)
					{
						var delta = s.p[k + 1] - s.p[k];
						var len = delta.magnitude;
						var pinB = pinned && k == s.n - 2;
						if (len < 1e-7f || k == 0 && pinB) continue;
						var f = (len - seg) / len;
						if (k == 0)
						{
							s.p[k + 1] -= delta * f;
						}
						else if (pinB)
						{
							s.p[k] += delta * f;
						}
						else
						{
							s.p[k] += delta * (f * 0.5f);
							s.p[k + 1] -= delta * (f * 0.5f);
						}
					}
					if (stiff > 0f && it == iterations - 1)
					{
						var dir = s.a.TransformDirection(s.rootDir);
						dir = dir.sqrMagnitude > 1e-8f ? dir.normalized : Vector3.down;
						var axis = s.a.TransformDirection(s.curlAxis);
						axis = axis.sqrMagnitude > 1e-8f ? axis.normalized : Vector3.up;
						var turn = Quaternion.AngleAxis(s.curl, axis);
						for (int k = 1; k < s.n; k++)
						{
							var w = Mathf.Pow(1f - (float)(k - 1) / (s.n - 1), s.fall);
							var want = s.p[k - 1] + dir * seg;
							s.p[k] += (want - s.p[k]) * Mathf.Clamp01(stiff * w);
							dir = turn * Vector3.Lerp(dir, Vector3.down, s.droop);
							dir = dir.sqrMagnitude > 1e-6f ? dir.normalized : Vector3.down;
						}
					}
				}
				for (int k = 1; k < s.n; k++)
				{
					if (s.p[k].y < groundY + s.radius)
					{
						s.p[k].y = groundY + s.radius;
						s.q[k] = Vector3.Lerp(s.q[k], s.p[k], 0.55f);
					}
				}
				s.p[0] = pa;
				if (pinned) s.p[s.n - 1] = pb;
				moved = true;
				if (wake) continue;
				if (s.still == null || s.n != s.still.Length)
				{
					s.still = (Vector3[])s.p.Clone();
					s.stillFor = 0f;
					continue;
				}
				var most = 0f;
				for (int k = 1; k < s.n - (pinned ? 1 : 0); k++)
				{
					most = Mathf.Max(most, (s.p[k] - s.still[k]).sqrMagnitude);
				}
				var within = Mathf.Max(scale * StillWithin, s.radius * 0.35f);
				if (most > within * within)
				{
					System.Array.Copy(s.p, s.still, s.n);
					s.stillFor = 0f;
				}
				else if ((s.stillFor += dt) > SleepAfter)
				{
					s.asleep = true;
					for (int k = 0; k < s.n; k++)
					{
						s.q[k] = s.p[k];
					}
				}
			}
			if (joinedCount > 0 && now >= nextDrip)
			{
				nextDrip = now + R(0.12f, 0.3f) * (lean ? 1.8f : 1f);
				var pick = UnityEngine.Random.Range(0, joinedCount);
				for (int i = 0; i < strands.Count; i++)
				{
					var s = strands[i];
					if (!s.joined) continue;
					if (pick > 0)
					{
						pick--;
						continue;
					}
					var low = 1;
					for (int k = 2; k < s.n - 1; k++)
					{
						if (s.p[k].y < s.p[low].y) low = k;
					}
					GrahamVRGoreFX.Drip(drips, s.p[low], 1, 0.1f);
					break;
				}
			}
			var over = strands.Count - (lean ? 44 : 120);
			for (int i = 0; i < strands.Count && over > 0; i++)
			{
				var s = strands[i];
				if (s.joined) continue;
				if (s.retractAt < 0f || s.retractAt > now) s.retractAt = now;
				over--;
			}
			return moved;
		}

		private static float Lumps(float x, float y)
		{
			// Rebuilt from native code (token 0x060001E0, RVA 0x3103920)
			var local = ((Mathf.Floor(y) == float.PositiveInfinity ? 0 : (Mathf.FloorToInt(y) << 6)) & 0xFC0) | ((Mathf.Floor(x) == float.PositiveInfinity ? -0x80000000 : Mathf.FloorToInt(x)) + 1 & 0x3F);
			var local2 = ((Mathf.Floor(y) == float.PositiveInfinity ? 0 : (Mathf.FloorToInt(y) << 6)) + 0x40 & 0xFC0) | ((Mathf.Floor(x) == float.PositiveInfinity ? -0x80000000 : Mathf.FloorToInt(x)) & 0x3F);
			var local3 = ((Mathf.Floor(y) == float.PositiveInfinity ? 0 : (Mathf.FloorToInt(y) << 6)) + 0x40 & 0xFC0) | ((Mathf.Floor(x) == float.PositiveInfinity ? -0x80000000 : Mathf.FloorToInt(x)) + 1 & 0x3F);
			var num = GrahamVRGoreStrings.lumpNoise[(((Mathf.Floor(y) == float.PositiveInfinity ? 0 : (Mathf.FloorToInt(y) << 6)) & 0xFC0) | ((Mathf.Floor(x) == float.PositiveInfinity ? -0x80000000 : Mathf.FloorToInt(x)) & 0x3F))];
			var local4 = (x - Mathf.Floor(x)) * (x - Mathf.Floor(x)) * (3f - (x - Mathf.Floor(x) + (x - Mathf.Floor(x)))) * (GrahamVRGoreStrings.lumpNoise[local3] - GrahamVRGoreStrings.lumpNoise[local2]);
			var local5 = num + (x - Mathf.Floor(x)) * (x - Mathf.Floor(x)) * (3f - (x - Mathf.Floor(x) + (x - Mathf.Floor(x)))) * (GrahamVRGoreStrings.lumpNoise[local] - num);
			return (local5 + (y - Mathf.Floor(y)) * (y - Mathf.Floor(y)) * (3f - (y - Mathf.Floor(y) + (y - Mathf.Floor(y)))) * (GrahamVRGoreStrings.lumpNoise[local2] + local4 - local5) + -0.5f) * 0.72f + 0.5f;
		}

		private void Lod(Strand s)
		{
			// Rebuilt from native code (token 0x060001E1, RVA 0x3103A9C)
			float num;
			if (!haveEye) {
				num = 0;
			} else {
				num = (s.p[((s.n < 0 ? s.n + 1 : s.n) >> 1)].x - eye.x) * (s.p[((s.n < 0 ? s.n + 1 : s.n) >> 1)].x - eye.x) + (s.p[((s.n < 0 ? s.n + 1 : s.n) >> 1)].y - eye.y) * (s.p[((s.n < 0 ? s.n + 1 : s.n) >> 1)].y - eye.y) + (s.p[((s.n < 0 ? s.n + 1 : s.n) >> 1)].z - eye.z) * (s.p[((s.n < 0 ? s.n + 1 : s.n) >> 1)].z - eye.z);
			}
			if (!(s.lodN < 1)) {
				if (num >= s.lodEye * 0.88f && num <= s.lodEye * 1.13f) return;
			}
			s.lodEye = num;
			int num2;
			if (!(num < (!lean ? 9f : 2.25f))) {
				num2 = 1;
			} else if (!(num < (!lean ? 2.25f : 0.48999998f))) {
				num2 = 2;
			} else {
				num2 = 3;
			}
			int num3;
			int num4;
			if (s.bloody) {
				num3 = 4;
				num4 = 6;
			} else {
				num3 = ((s.kind & 0xFB) != 0 ? 5 : 4);
				num4 = ((s.kind & 0xFF) == 2 ? 8 : ((s.kind & 0xFB) != 0 ? 7 : 6));
			}
			int num5;
			if (!(num > (!lean ? 12.25f : 4.84f))) {
				if (num > (!lean ? 2.5600002f : 1f)) {
					num5 = num3;
				} else {
					num5 = (!lean ? num4 : (!s.bloody ? 6 : 5));
				}
			} else {
				num5 = 3;
			}
			if (1 + (s.n - 1) * num2 != s.lodN || !(num5 == s.lodSides)) {
				layoutDirty = true;
			}
			s.lodSub = num2;
			s.lodSides = num5;
			s.lodN = 1 + (s.n - 1) * num2;
		}

		private void BuildMesh(bool moved)
		{
			// Rebuilt from native code (token 0x060001E2, RVA 0x3103568)
			var verts = 0;
			var indices = 0;
			var used = 0;
			for (; used < strands.Count; used++)
			{
				var s = strands[used];
				Lod(s);
				var ring = s.lodSides * s.lodN;
				if (verts + ring + 2 > 65000) break;
				if (s.vStart != verts || s.iStart != indices) layoutDirty = true;
				s.iStart = indices;
				s.vStart = verts;
				verts += ring + 2;
				indices += ring * 6;
			}
			if (!layoutDirty && !moved) return;
			var tubesOnly = !Reserve(verts, indices) && !layoutDirty;
			layoutDirty = false;
			var min = Vector3.zero;
			var max = Vector3.zero;
			for (int i = 0; i < used; i++)
			{
				var s = strands[i];
				if (!tubesOnly)
				{
					s.dirty = false;
					WriteTube(s);
					WriteTriangles(s);
				}
				else if (s.dirty)
				{
					s.dirty = false;
					WriteTube(s);
				}
				if (i == 0)
				{
					min = s.boxMin;
					max = s.boxMax;
				}
				else
				{
					min = Vector3.Min(min, s.boxMin);
					max = Vector3.Max(max, s.boxMax);
				}
			}
			mesh.SetVertexBufferData(vbuf, 0, 0, verts, 0, Quiet);
			if (!tubesOnly)
			{
				mesh.SetIndexBufferData(idx, 0, 0, indices, Quiet);
				mesh.SetSubMesh(0, new SubMeshDescriptor(0, indices, MeshTopology.Triangles), MeshUpdateFlags.DontRecalculateBounds);
			}
			var bounds = default(Bounds);
			bounds.SetMinMax(min, max);
			mesh.bounds = bounds;
		}

		private bool Reserve(int v, int ix)
		{
			// Rebuilt from native code (token 0x060001E3, RVA 0x3103C64)
			if (!(vbuf.Length >= v)) {
				var local = (((v - 1 | (v - 1 >> 16)) | ((v - 1 | (v - 1 >> 16)) >> 8)) | (((v - 1 | (v - 1 >> 16)) | ((v - 1 | (v - 1 >> 16)) >> 8)) >> 4)) | ((((v - 1 | (v - 1 >> 16)) | ((v - 1 | (v - 1 >> 16)) >> 8)) | (((v - 1 | (v - 1 >> 16)) | ((v - 1 | (v - 1 >> 16)) >> 8)) >> 4)) >> 2);
				System.Array.Resize<Vert>(ref vbuf, ((local | (local >> 1)) + 1 >= 0xFFFF ? 0xFFFF : (local | (local >> 1)) + 1));
			}
			var local2 = meshVerts != vbuf.Length;
			if (!(meshVerts == vbuf.Length)) {
				mesh.SetVertexBufferParams(vbuf.Length, GrahamVRGoreStrings.Layout);
				meshVerts = vbuf.Length;
			}
			if (!(idx.Length >= ix)) {
				var local3 = (((ix - 1 | (ix - 1 >> 16)) | ((ix - 1 | (ix - 1 >> 16)) >> 8)) | (((ix - 1 | (ix - 1 >> 16)) | ((ix - 1 | (ix - 1 >> 16)) >> 8)) >> 4)) | ((((ix - 1 | (ix - 1 >> 16)) | ((ix - 1 | (ix - 1 >> 16)) >> 8)) | (((ix - 1 | (ix - 1 >> 16)) | ((ix - 1 | (ix - 1 >> 16)) >> 8)) >> 4)) >> 2);
				System.Array.Resize<ushort>(ref idx, (local3 | (local3 >> 1)) + 1);
			}
			bool num;
			if (meshIndices == idx.Length) {
				num = local2;
			} else {
				mesh.SetIndexBufferParams(idx.Length, IndexFormat.UInt16);
				mesh.subMeshCount = 1;
				meshIndices = idx.Length;
				num = true;
			}
			return num;
		}

		private void WriteTube(Strand s)
		{
			// Rebuilt from native code (token 0x060001E4, RVA 0x3103E2C)
			Vector3[] pts;
			int count;
			var sides = s.lodSides;
			if (s.lodSub >= 2)
			{
				if (curve.Length < s.lodN) curve = new Vector3[s.lodN + 16];
				var c = curve;
				var sub = s.lodSub;
				var last = s.n - 1;
				for (int i = 0; i < last; i++)
				{
					var p0 = s.p[i == 0 ? 0 : i - 1];
					var p1 = s.p[i];
					var p2 = s.p[i + 1];
					var p3 = s.p[Mathf.Min(i + 2, last)];
					c[sub * i] = p1;
					for (int k = 1; k < sub; k++)
					{
						var t = k / (float)sub;
						var t2 = t * t;
						var t3 = t * t2;
						c[sub * i + k] = (2f * p1 + (p2 - p0) * t + (2f * p0 - 5f * p1 + 4f * p2 - p3) * t2 + (3f * p1 - p0 - 3f * p2 + p3) * t3) * 0.5f;
					}
				}
				c[s.lodN - 1] = s.p[last];
				pts = c;
				count = s.lodN;
			}
			else
			{
				pts = s.p;
				count = s.lodN;
			}
			var cos = RingCos[sides];
			var sin = RingSin[sides];
			var total = 0f;
			for (int i = 1; i < count; i++)
			{
				total += Vector3.Distance(pts[i - 1], pts[i]);
			}
			var stretch = 1f;
			var thin = 1f;
			if (s.joined)
			{
				stretch = total / Mathf.Max(s.rest0, scale * 0.09f);
				thin = Mathf.Clamp(1f / Mathf.Sqrt(Mathf.Max(1f, stretch)), 0.45f, 1f);
			}
			else if (s.restTo > 0f && s.restFrom > s.restTo)
			{
				thin = Mathf.Lerp(1f, s.thinFrom, Mathf.InverseLerp(s.restTo, s.restFrom, s.rest));
			}
			var flat = 1f;
			var wobble = 0f;
			if (!s.bloody)
			{
				flat = s.kind == Muscle ? 0.72f : s.kind == Meat ? 0.8f : 1f;
				wobble = s.kind == Meat ? 0.22f : 0f;
			}
			var shrinking = s.retractAt > 0f && s.restBreak > 0f && now >= s.retractAt;
			var pinch = Mathf.Clamp01((stretch - 1f) * 1.5f + 0.35f);
			var invScale = 1f / scale;
			var step = 1f / sides;
			var lo = pts[0];
			var hi = pts[0];
			var rStart = s.radius;
			var rEnd = s.radius;
			var along = 0f;
			var normal = Vector3.zero;
			var v = s.vStart;
			for (int i = 0; i < count; i++)
			{
				var tangent = i == 0 ? pts[1] - pts[0] : i == count - 1 ? pts[count - 1] - pts[count - 2] : pts[i + 1] - pts[i - 1];
				if (tangent.sqrMagnitude < 1e-12f) tangent = Vector3.up;
				var fwd = tangent.normalized;
				normal = i == 0 ? Vector3.Cross(fwd, Mathf.Abs(fwd.y) < 0.9f ? Vector3.up : Vector3.right) : normal - fwd * Vector3.Dot(normal, fwd);
				if (normal.sqrMagnitude < 1e-8f) normal = Vector3.Cross(fwd, Vector3.right);
				if (normal.sqrMagnitude < 1e-8f) normal = Vector3.Cross(fwd, Vector3.up);
				normal = normal.normalized;
				if (i > 0) along += Vector3.Distance(pts[i], pts[i - 1]);
				var t = i / (float)(count - 1);
				var r = thin * s.radius;
				if (s.joined)
				{
					var sag = Mathf.Sin(t * Mathf.PI);
					r = (1f + pinch * (-0.55f * sag * sag)) * r;
				}
				else
				{
					r = 0.42f * (1f + 1.4f * Mathf.Exp(t * -20f)) * r;
					if (i >= count - 3)
					{
						var bead = s.dripAt > 0f ? Mathf.Clamp01(1f - (s.dripAt - now) / Mathf.Max(s.dripEvery, 0.1f)) : 0.1f;
						r = Mathf.Max(r, s.radius * Mathf.Lerp(0.72f, 1.35f, bead * bead) * (i == count - 1 ? 0.86f : i == count - 2 ? 1f : 0.5f));
					}
				}
				var amp = s.joined ? s.lumpy : s.lumpy * 0.8f;
				var u = invScale * along;
				r *= 1f + amp * (Lumps((s.joined ? 18f : 40f) * u + s.phase, s.phase * 0.37f) - 0.45f);
				if (shrinking) r *= Mathf.Lerp(0.45f, 1f, s.rest / s.restBreak);
				if (i == 0) rStart = r;
				if (i == count - 1) rEnd = r;
				var edge = t < 0.15f || t > 0.85f ? 0.3f : 0f;
				var col = new Color32(s.colour.r, s.colour.g, s.colour.b, (byte)Mathf.Clamp(Mathf.Clamp01(s.blood + edge) * 255f, 0f, 255f));
				var centre = pts[i];
				lo = Vector3.Min(lo, centre);
				hi = Vector3.Max(hi, centre);
				var binormal = Vector3.Cross(fwd, normal);
				for (int k = 0; k < sides; k++)
				{
					var rr = r;
					if (wobble > 0f) rr = r * (1f + 2f * (wobble * (Lumps(u * 30f + s.phase, k * 1.31f + s.phase * 0.71f) - 0.5f)));
					var off = normal * cos[k] + binormal * (flat * sin[k]);
					var nrm = normal * (flat * cos[k]) + binormal * sin[k];
					vbuf[v] = new Vert
					{
						pos = centre + off * rr,
						normal = flat == 1f ? nrm : nrm.normalized,
						colour = col,
						uv = new Vector3(u, 0.5f - Mathf.Abs(step * k - 0.5f), rr)
					};
					v++;
				}
			}
			var cap = s.vStart + sides * count;
			for (int e = 0; e < 2; e++)
			{
				var start = e == 0;
				var tip = start ? pts[0] : pts[count - 1];
				var d = start ? pts[0] - pts[1] : pts[count - 1] - pts[count - 2];
				d = d.sqrMagnitude > 1e-12f ? d.normalized : Vector3.down;
				var r = start ? rStart : rEnd;
				vbuf[cap + e] = new Vert
				{
					pos = tip + d * (r * 0.55f),
					normal = d,
					colour = vbuf[s.vStart + (start ? 0 : sides * (count - 1))].colour,
					uv = new Vector3(start ? 0f : invScale * along, 0.25f, r * 0.5f)
				};
			}
			s.boxMin = lo - Vector3.one * (s.radius * 2f + 0.003f);
			s.boxMax = hi + Vector3.one * (s.radius * 2f + 0.003f);
		}


		private void WriteTriangles(Strand s)
		{
			// Rebuilt from native code (token 0x060001E5, RVA 0x31053E4)
			int num;
			int num2;
			int num3;
			int num4;
			int num5;
			int num6;
			int iStart;
			int lodN;
			int num7;
			int lodSides;
			int vStart;
			if (s.lodN - 1 < 1) {
				iStart = s.iStart;
				lodN = s.lodN;
				num7 = s.lodN - 1;
				lodSides = s.lodSides;
				vStart = s.vStart;
			} else {
				var iStart2 = s.iStart;
				var lodN2 = s.lodN;
				var local = s.lodN - 1;
				var local2 = 0;
				var lodSides2 = s.lodSides;
				var vStart2 = s.vStart;
				while (true) {
					if (lodSides2 < 1) {
						num = iStart2;
						num2 = lodN2;
						num3 = local;
						num4 = local2;
						num5 = lodSides2;
						num6 = vStart2;
					} else {
						var num8 = iStart2;
						var num9 = lodN2;
						var local3 = local;
						var local4 = local2;
						var array = idx;
						var local5 = vStart2 + local2 * lodSides2;
						var length = idx.Length;
						var local6 = vStart2 + local2 * lodSides2 + lodSides2;
						var local7 = 0;
						var num10 = lodSides2;
						var num11 = vStart2;
						while (true) {
							array[(int)num8] = (ushort)(local7 + local5);
							array[(int)(num8 + 1)] = (ushort)((local7 + 1 == num10 ? 0 : local7 + 1) + local6);
							array[(int)(num8 + 2)] = (ushort)(local7 + local6);
							array[(int)(num8 + 3)] = (ushort)(local7 + local5);
							array[(int)(num8 + 4)] = (ushort)((local7 + 1 == num10 ? 0 : local7 + 1) + local5);
							array[(int)(num8 + 5)] = (ushort)((local7 + 1 == num10 ? 0 : local7 + 1) + local6);
							if (local7 + 1 != num10) {
								num8 += 6;
								local7++;
								continue;
							}
							break;
						}
						num = num8 + 6;
						num2 = num9;
						num3 = local3;
						num4 = local4;
						num5 = num10;
						num6 = num11;
					}
					if (num4 + 1 != num3) {
						iStart2 = num;
						lodN2 = num2;
						local = num3;
						local2 = num4 + 1;
						lodSides2 = num5;
						vStart2 = num6;
						continue;
					}
					break;
				}
				iStart = num;
				lodN = num2;
				num7 = num3;
				lodSides = num5;
				vStart = num6;
			}
			if (lodSides < 1) return;
			var num12 = iStart;
			var array2 = idx;
			var length2 = idx.Length;
			var local8 = 0;
			while (true) {
				array2[(int)num12] = (ushort)(vStart + lodSides * lodN);
				array2[(int)(num12 + 1)] = (ushort)((local8 + 1 == lodSides ? 0 : local8 + 1) + vStart);
				array2[(int)(num12 + 2)] = (ushort)(local8 + vStart);
				array2[(int)(num12 + 3)] = (ushort)(vStart + lodSides * lodN + 1);
				array2[(int)(num12 + 4)] = (ushort)(local8 + (vStart + lodSides * num7));
				array2[(int)(num12 + 5)] = (ushort)((local8 + 1 == lodSides ? 0 : local8 + 1) + (vStart + lodSides * num7));
				if (local8 + 1 != lodSides) {
					num12 += 6;
					local8++;
					continue;
				}
				break;
			}
		}

		public GrahamVRGoreStrings()
		{
			// Rebuilt from native code (token 0x060001E6, RVA 0x31055AC)
			strands = new List<Strand>();
			scale = 1f;
			groundY = -1000f;
			layoutDirty = true;
			vbuf = new Vert[0x400];
			idx = new ushort[0x1000];
		}
	}
}
