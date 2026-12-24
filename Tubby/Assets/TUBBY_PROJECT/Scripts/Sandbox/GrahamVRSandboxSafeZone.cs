using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace GrahamVR
{
	[ExecuteAlways]
	public class GrahamVRSandboxSafeZone : MonoBehaviour
	{
		public Vector2 size;

		public float height;

		public float tapeHeight;

		public float groundTapeWidth;

		public string label;

		public Material material;

		public TMP_FontAsset font;

		public Color labelColour;

		private static readonly List<GrahamVRSandboxSafeZone> zones;

		private GameObject visual;

		private Mesh mesh;

		private Material signMaterial;

		public static bool Inside(Vector3 worldPoint)
		{
			// Rebuilt from native code (token 0x06000491, RVA 0x3157960)
			int count;
			var local = 0;
			while (true) {
				count = GrahamVRSandboxSafeZone.zones.Count;
				if (local >= count) {
					break;
				}
				if (GrahamVRSandboxSafeZone.zones[local] != null) {
					if (GrahamVRSandboxSafeZone.zones[local].Contains(worldPoint)) {
						break;
					}
				}
				local++;
			}
			return local < count;
		}

		public static bool Blocks(Vector3 attacker, Vector3 victim)
		{
			// Rebuilt from native code (token 0x06000492, RVA 0x3157B80)
			if (!GrahamVRSandboxSafeZone.Inside(attacker)) {
				return GrahamVRSandboxSafeZone.Inside(victim);
			}
			return true;
		}

		public bool Contains(Vector3 worldPoint)
		{
			// Rebuilt from native code (token 0x06000493, RVA 0x3157ADC)
			bool flag;
			var vector3 = this.transform.InverseTransformPoint(worldPoint);
			if (!(Mathf.Abs(vector3.x) <= size.x * 0.5f) || !(Mathf.Abs(vector3.z) <= size.y * 0.5f && vector3.y >= -1f)) {
				flag = false;
			} else {
				flag = vector3.y <= height + 40f;
			}
			return flag;
		}

		private void OnEnable()
		{
			// Rebuilt from native code (token 0x06000494, RVA 0x3157C48)
			if (!GrahamVRSandboxSafeZone.zones.Contains(this)) {
				GrahamVRSandboxSafeZone.zones.Add(this);
			}
			Build();
		}

		private void OnDisable()
		{
			// Rebuilt from native code (token 0x06000495, RVA 0x315859C)
			GrahamVRSandboxSafeZone.zones.Remove(this);
			Clear();
		}

		private void OnValidate()
		{
			// Rebuilt from native code (token 0x06000496, RVA 0x3158788)
			if (!this.isActiveAndEnabled) return;
			if (visual == null) return;
			Build();
		}

		private void Clear()
		{
			// Rebuilt from native code (token 0x06000497, RVA 0x3158624)
			if (visual != null) {
				GrahamVRSandboxSafeZone.DestroyNow(visual);
			}
			if (mesh != null) {
				GrahamVRSandboxSafeZone.DestroyNow(mesh);
			}
			if (signMaterial != null) {
				GrahamVRSandboxSafeZone.DestroyNow(signMaterial);
			}
			signMaterial = null;
			visual = null;
			mesh = null;
		}

		private static void DestroyNow(Object o)
		{
			// Rebuilt from native code (token 0x06000498, RVA 0x3158810)
			if (!UnityEngine.Application.isPlaying) {
				Object.DestroyImmediate(o); return;
			}
			Destroy(o);
		}

		private void Build()
		{
			// Rebuilt from native code (token 0x06000499, RVA 0x3157D64)
			Clear();
			visual = new GameObject("Safe Zone Visual");
			visual.hideFlags = HideFlags.HideAndDontSave;
			visual.transform.SetParent(transform, false);
			var hx = size.x * 0.5f;
			var hz = size.y * 0.5f;
			var corners = new Vector3[]
			{
				new Vector3(-hx, 0f, -hz),
				new Vector3(hx, 0f, -hz),
				new Vector3(hx, 0f, hz),
				new Vector3(-hx, 0f, hz)
			};
			var v = new List<Vector3>();
			var uv = new List<Vector2>();
			var t = new List<int>();
			var u = 0f;
			for (int i = 0; i < 4; i++)
			{
				var a = corners[i];
				var b = corners[(i + 1) % 4];
				var length = Vector3.Distance(a, b);
				var inward = Vector3.Cross((b - a).normalized, Vector3.up);
				Quad(v, uv, t, a, b, b + Vector3.up * height, a + Vector3.up * height, new Vector2(u, 0f), new Vector2(u + length, 0f), new Vector2(u + length, height), new Vector2(u, height));
				var ga = a + Vector3.up * 0.02f;
				var gb = b + Vector3.up * 0.02f;
				Quad(v, uv, t, ga, gb, gb + inward * groundTapeWidth, ga + inward * groundTapeWidth, new Vector2(u, -0.001f), new Vector2(u + length, -0.001f), new Vector2(u + length, -groundTapeWidth), new Vector2(u, -groundTapeWidth));
				Sign(a, b, inward);
				u += length;
			}
			mesh = new Mesh { name = "Safe Zone", hideFlags = HideFlags.HideAndDontSave };
			mesh.SetVertices(v);
			mesh.SetUVs(0, uv);
			mesh.SetTriangles(t, 0);
			mesh.RecalculateBounds();
			visual.AddComponent<MeshFilter>().sharedMesh = mesh;
			var meshRenderer = visual.AddComponent<MeshRenderer>();
			meshRenderer.sharedMaterial = material;
			meshRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
			meshRenderer.receiveShadows = false;
			meshRenderer.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off;
			if (material == null) return;
			var block = new MaterialPropertyBlock();
			block.SetFloat("_Height", height);
			block.SetFloat("_Band", tapeHeight);
			meshRenderer.SetPropertyBlock(block);
		}

		private static void Quad(List<Vector3> v, List<Vector2> uv, List<int> t, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector2 ua, Vector2 ub, Vector2 uc, Vector2 ud)
		{
			// Rebuilt from native code (token 0x0600049A, RVA 0x31588B8)
			var i = v.Count;
			v.Add(a);
			v.Add(b);
			v.Add(c);
			v.Add(d);
			uv.Add(ua);
			uv.Add(ub);
			uv.Add(uc);
			uv.Add(ud);
			t.Add(i);
			t.Add(i + 1);
			t.Add(i + 2);
			t.Add(i);
			t.Add(i + 2);
			t.Add(i + 3);
		}

		private void Sign(Vector3 a, Vector3 b, Vector3 inward)
		{
			// Rebuilt from native code (token 0x0600049B, RVA 0x3158F1C)
			if (font == null) return;
			if (System.String.IsNullOrEmpty(label)) return;
			if (signMaterial == null) {
				signMaterial = new Material(font.material) { hideFlags = HideFlags.HideAndDontSave };
				signMaterial.SetFloat("_CullMode", 2f);
			}
			for (int local = 0; local < 2; local++) {
				var gameObject = new GameObject("Safe Zone Sign") { hideFlags = HideFlags.HideAndDontSave };
				gameObject.transform.SetParent(visual.transform, false);
				gameObject.transform.localPosition = new Vector3((local == 0 ? inward.x : -inward.x) * 0.03f + ((a.x + b.x) * 0.5f + height * 0.55f * Vector3.up.x), (local == 0 ? inward.y : -inward.y) * 0.03f + ((a.y + b.y) * 0.5f + Vector3.up.y * (height * 0.55f)), (local == 0 ? inward.z : -inward.z) * 0.03f + ((a.z + b.z) * 0.5f + Vector3.up.z * (height * 0.55f)));
				gameObject.transform.localRotation = Quaternion.LookRotation(new Vector3(-(local == 0 ? inward.x : -inward.x), -(local == 0 ? inward.y : -inward.y), -(local == 0 ? inward.z : -inward.z)), Vector3.up);
				var textMeshPro = gameObject.AddComponent<TextMeshPro>();
				textMeshPro.font = font;
				textMeshPro.fontSharedMaterial = signMaterial;
				textMeshPro.text = label;
				textMeshPro.fontSize = 14f;
				textMeshPro.fontStyle = FontStyles.Bold;
				textMeshPro.alignment = TextAlignmentOptions.Center;
				textMeshPro.color = labelColour;
				textMeshPro.enableWordWrapping = false;
				textMeshPro.rectTransform.sizeDelta = new Vector2(Mathf.Sqrt((b.z - a.z) * (b.z - a.z) + ((b.x - a.x) * (b.x - a.x) + (b.y - a.y) * (b.y - a.y))), 3f);
			}
		}

		private void OnDrawGizmosSelected()
		{
			// Rebuilt from native code (token 0x0600049C, RVA 0x31593DC)
			Gizmos.matrix = this.transform.localToWorldMatrix;
			Gizmos.color = new Color(1f, 0.85f, 0.1f, 0.6f);
			Gizmos.DrawWireCube(new Vector3(0, height * 0.5f, 0), new Vector3(size.x, height, size.y));
		}

		public GrahamVRSandboxSafeZone()
		{
			// Rebuilt from native code (token 0x0600049D, RVA 0x3159470)
			groundTapeWidth = 0.5f;
			label = "SAFE ZONE";
			size = new Vector2(24f, 24f); height = 5f; tapeHeight = 0.45f;
			labelColour = new Color(1f, 0.92f, 0.45f, 0.9f);
		}

		static GrahamVRSandboxSafeZone()
		{
			// Rebuilt from native code (token 0x0600049E, RVA 0x31594EC)
			GrahamVRSandboxSafeZone.zones = new List<GrahamVRSandboxSafeZone>();
		}
	}
}
