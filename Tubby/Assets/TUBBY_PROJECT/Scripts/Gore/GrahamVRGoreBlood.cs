using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;

namespace GrahamVR
{
	public class GrahamVRGoreBlood : MonoBehaviour
	{
		private class Sheet
		{
			public Vector3 normal;

			public Vector3 right;

			public Vector3 up;

			public float offset;

			public readonly Dictionary<Vector2Int, GrahamVRGoreBlood> tiles;

			public Sheet()
			{
				// Rebuilt from native code (token 0x06000036, RVA 0x2F42404)
				tiles = new Dictionary<Vector2Int, GrahamVRGoreBlood>();
			}
		}

		private const float Size = 3f;

		private const float Life = 120f;

		private const float FadeTime = 6f;

		private const int Res = 512;

		private const int MaxTiles = 20;

		private static readonly List<Sheet> sheets;

		private static readonly List<GrahamVRGoreBlood> all;

		private static Mesh quad;

		private Sheet sheet;

		private Vector2Int cell;

		private Texture2D map;

		private Material material;

		private NativeArray<byte> data;

		private bool dirty;

		private float last;

		public static void Splat(Vector3 point, Vector3 normal, float size, Vector3 velocity = default(Vector3))
		{
			// Rebuilt from native code (token 0x0600002A, RVA 0x2F40B28)
			Sheet s = SheetAt(point, normal);
			if (s == null) return;
			float along = 0f;
			Vector2 dir;
			if (velocity.magnitude > 0.2f) {
				Vector2 planar = new Vector2(Vector3.Dot(velocity, s.right), Vector3.Dot(velocity, s.up));
				along = Mathf.Min(planar.magnitude / velocity.magnitude, 1f);
				dir = along > 0.05f ? planar.normalized : Random.insideUnitCircle.normalized;
			} else {
				dir = Random.insideUnitCircle.normalized;
			}
			Vector2 c = new Vector2(Vector3.Dot(point, s.right), Vector3.Dot(point, s.up));
			float r = size * 0.3f;
			Stamp(s, c, c, r, r, 0.9f);
			float reach;
			if (along > 0.15f) {
				reach = r * (along * Random.Range(1.5f, 4.5f) + 1f);
				Stamp(s, c, c + dir * reach, r * 0.8f, r * 0.18f, 0.85f);
			} else {
				reach = r * 1.6f;
				int spikes = Random.Range(3, 7);
				for (int i = 0; i < spikes; i++) {
					Vector2 d = Random.insideUnitCircle.normalized;
					float len = Random.Range(1.15f, 1.7f);
					Stamp(s, c + d * (r * 0.5f), c + d * (r * len), r * 0.35f, r * 0.12f, 0.8f);
				}
			}
			int drops = Random.Range(1, 4) + (int)(along * 3f);
			for (int i = 0; i < drops; i++) {
				Vector2 d = (dir * (along * 2.4f + 0.3f) + Random.insideUnitCircle * (1f - along * 0.6f)).normalized;
				float dist = Random.Range(0.3f, 2.2f);
				float drop = Random.Range(0.03f, 0.075f);
				Vector2 p = c + d * (reach + r * dist);
				Stamp(s, p, p, drop * size, drop * size, 0.75f);
			}
			if (Mathf.Abs(s.normal.y) > 0.6f || Random.value > 0.35f) return;
			Vector2 down = new Vector2(Vector3.Dot(Vector3.down, s.right), Vector3.Dot(Vector3.down, s.up)).normalized;
			Vector2 side = new Vector2(-down.y, down.x);
			float run = Random.Range(1.5f, 5f) * size;
			float wobble1 = Random.Range(-0.3f, 0.3f);
			float wobble2 = Random.Range(-0.3f, 0.3f);
			Vector2 mid = c + down * (run * 0.5f) + side * (r * wobble1);
			Vector2 end = c + down * run + side * (r * wobble2);
			Stamp(s, c, mid, r * 0.5f, r * 0.36f, 0.6f);
			Stamp(s, mid, end, r * 0.36f, r * 0.26f, 0.6f);
			Stamp(s, end, end, r * 0.4f, r * 0.4f, 0.8f);
		}

		public static void Pool(Vector3 point, Vector3 normal, float radius)
		{
			// Rebuilt from native code (token 0x0600002B, RVA 0x2F41F30)
			var sheet2 = GrahamVRGoreBlood.SheetAt(point, normal);
			if (sheet2 == null) return;
			var z = sheet2.up.z;
			var local = point.x * sheet2.up.x;
			var local2 = point.y * sheet2.up.y;
			var insideUnitCircle = UnityEngine.Random.insideUnitCircle;
			var insideUnitCircle2 = UnityEngine.Random.insideUnitCircle;
			var local3 = point.z * sheet2.right.z + (point.x * sheet2.right.x + point.y * sheet2.right.y);
			float x;
			float y;
			if (!(Mathf.Sqrt(insideUnitCircle2.x * insideUnitCircle2.x + insideUnitCircle2.y * insideUnitCircle2.y) > 1e-05f)) {
				x = Vector2.zero.x;
				y = Vector2.zero.y;
			} else {
				x = insideUnitCircle2.x / Mathf.Sqrt(insideUnitCircle2.x * insideUnitCircle2.x + insideUnitCircle2.y * insideUnitCircle2.y);
				y = insideUnitCircle2.y / Mathf.Sqrt(insideUnitCircle2.x * insideUnitCircle2.x + insideUnitCircle2.y * insideUnitCircle2.y);
			}
			var num = UnityEngine.Random.Range(0.6f, 0.85f);
			var num2 = UnityEngine.Random.Range(0.45f, 0.7f);
			var num3 = UnityEngine.Random.Range(0.12f, 0.25f);
			GrahamVRGoreBlood.Stamp(sheet2, new Vector2(local3, point.z * z + (local + local2)), new Vector2(local3, point.z * z + (local + local2)), radius, radius, 0.1f);
			GrahamVRGoreBlood.Stamp(sheet2, new Vector2(local3 + insideUnitCircle.x * radius * 0.45f, point.z * z + (local + local2) + insideUnitCircle.y * radius * 0.45f), new Vector2(local3 + insideUnitCircle.x * radius * 0.45f, point.z * z + (local + local2) + insideUnitCircle.y * radius * 0.45f), num2 * radius, num2 * radius, 0.12f);
			GrahamVRGoreBlood.Stamp(sheet2, new Vector2(local3 + x * radius * num, point.z * z + (local + local2) + y * radius * num), new Vector2(local3 + x * radius * num, point.z * z + (local + local2) + y * radius * num), num3 * radius, num3 * radius, 0.3f);
		}

		public static void Clear()
		{
			// Rebuilt from native code (token 0x0600002C, RVA 0x2F4222C)
			var grahamVRGoreBloodArray = GrahamVRGoreBlood.all.ToArray();
			if (!(grahamVRGoreBloodArray.Length < 1)) {
				var local = 0;
				var num = grahamVRGoreBloodArray.Length & 0xFFFFFFFF;
				while (true) {
					var grahamVRGoreBlood = grahamVRGoreBloodArray[local];
					if (grahamVRGoreBlood != null) {
						Object.Destroy(grahamVRGoreBlood.gameObject);
					}
					if (local + 1 < (int)grahamVRGoreBloodArray.Length) {
						local++;
						num = grahamVRGoreBloodArray.Length;
						continue;
					}
					break;
				}
			}
			var count = GrahamVRGoreBlood.all.Count;
			GrahamVRGoreBlood.all.Clear();
			if (!(count < 1)) {
			}
			var count2 = GrahamVRGoreBlood.sheets.Count;
			GrahamVRGoreBlood.sheets.Clear();
			if (count2 < 1) return;
		}

		private static Sheet SheetAt(Vector3 point, Vector3 normal)
		{
			// Rebuilt from native code (token 0x0600002D, RVA 0x2F41570)
			if (GrahamVRGoreFX.A == null || GrahamVRGoreFX.A.bloodField == null) return null;
			foreach (Sheet sheet in sheets) {
				if (Vector3.Dot(normal, sheet.normal) > 0.995f && Mathf.Abs(Vector3.Dot(point, sheet.normal) - sheet.offset) < 0.02f) {
					return sheet;
				}
			}
			Sheet s = new Sheet();
			s.normal = normal.normalized;
			Vector3 axis = Mathf.Abs(s.normal.y) < 0.9f ? Vector3.up : Vector3.forward;
			s.right = Vector3.Cross(axis, s.normal).normalized;
			s.up = Vector3.Cross(s.normal, s.right);
			s.offset = Vector3.Dot(point, s.normal);
			sheets.Add(s);
			return s;
		}

		private static void Stamp(Sheet s, Vector2 a, Vector2 b, float ra, float rb, float strength)
		{
			// Rebuilt from native code (token 0x0600002E, RVA 0x2F41B70)
			ra = Mathf.Min(ra, Size * 0.45f);
			rb = Mathf.Min(rb, Size * 0.45f);
			float pad = Mathf.Max(ra, rb);
			int x0 = Mathf.FloorToInt((Mathf.Min(a.x, b.x) - pad) / Size);
			int x1 = Mathf.FloorToInt((Mathf.Max(a.x, b.x) + pad) / Size);
			int y0 = Mathf.FloorToInt((Mathf.Min(a.y, b.y) - pad) / Size);
			int y1 = Mathf.FloorToInt((Mathf.Max(a.y, b.y) + pad) / Size);
			for (int y = y0; y <= y1; y++) {
				for (int x = x0; x <= x1; x++) {
					Vector2Int c = new Vector2Int(x, y);
					if (!s.tiles.TryGetValue(c, out GrahamVRGoreBlood tile) || tile == null) {
						s.tiles[c] = tile = Make(s, c);
					}
					tile.Write(new Vector2(a.x - x * Size, a.y - y * Size), new Vector2(b.x - x * Size, b.y - y * Size), ra, rb, strength);
				}
			}
		}

		private static GrahamVRGoreBlood Make(Sheet s, Vector2Int cell)
		{
			// Rebuilt from native code (token 0x0600002F, RVA 0x2F4248C)
			if (quad == null) {
				quad = new Mesh { name = "Blood Sheet" };
				quad.vertices = new Vector3[] { new Vector3(0f, 0f, 0f), new Vector3(1f, 0f, 0f), new Vector3(0f, 1f, 0f), new Vector3(1f, 1f, 0f) };
				quad.uv = new Vector2[] { new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0f, 1f), new Vector2(1f, 1f) };
				quad.triangles = new int[] { 0, 1, 2, 2, 1, 3 };
				quad.RecalculateBounds();
			}
			while (all.Count >= MaxTiles) {
				GrahamVRGoreBlood oldest = null;
				foreach (GrahamVRGoreBlood tile in all) {
					if (oldest == null || tile.last < oldest.last) {
						oldest = tile;
					}
				}
				all.Remove(oldest);
				if (oldest != null) {
					Destroy(oldest.gameObject);
				}
			}
			GameObject go = new GameObject("Blood Sheet");
			go.transform.SetPositionAndRotation(s.right * (cell.x * Size) + s.up * (cell.y * Size) + s.normal * (s.offset + 0.003f), Quaternion.LookRotation(s.normal, s.up));
			go.transform.localScale = new Vector3(Size, Size, 1f);
			GrahamVRGoreBlood blood = go.AddComponent<GrahamVRGoreBlood>();
			blood.sheet = s;
			blood.cell = cell;
			blood.map = new Texture2D(Res, Res, TextureFormat.R8, false, true) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
			blood.data = blood.map.GetRawTextureData<byte>();
			for (int i = 0; i < blood.data.Length; i++) {
				blood.data[i] = 0;
			}
			blood.map.Apply(false);
			blood.material = new Material(GrahamVRGoreFX.A.bloodField) { mainTexture = blood.map };
			if (GrahamVRGoreFX.A.strand != null) {
				blood.material.SetTexture("_GoreNoiseTex", GrahamVRGoreFX.A.strand.GetTexture("_GoreNoiseTex"));
			}
			go.AddComponent<MeshFilter>().sharedMesh = quad;
			MeshRenderer renderer = go.AddComponent<MeshRenderer>();
			renderer.sharedMaterial = blood.material;
			renderer.shadowCastingMode = ShadowCastingMode.Off;
			renderer.receiveShadows = false;
			blood.last = Time.time;
			all.Add(blood);
			return blood;
		}

		private void Write(Vector2 a, Vector2 b, float ra, float rb, float strength)
		{
			// Rebuilt from native code (token 0x06000030, RVA 0x2F42E70)
			const float scale = Res / Size;
			Vector2 pa = new Vector2(a.x * scale - 0.5f, a.y * scale - 0.5f);
			Vector2 d = (b - a) * scale;
			Vector2 pb = pa + d;
			ra = Mathf.Max(ra * scale, 1.2f);
			rb = Mathf.Max(rb * scale, 1.2f);
			float pad = Mathf.Max(ra, rb);
			int x0 = Mathf.Max(Mathf.FloorToInt(Mathf.Min(pa.x, pb.x) - pad), 0);
			int x1 = Mathf.Min(Mathf.CeilToInt(Mathf.Max(pa.x, pb.x) + pad), Res - 1);
			int y0 = Mathf.Max(Mathf.FloorToInt(Mathf.Min(pa.y, pb.y) - pad), 0);
			int y1 = Mathf.Min(Mathf.CeilToInt(Mathf.Max(pa.y, pb.y) + pad), Res - 1);
			float lengthSq = d.x * d.x + d.y * d.y;
			float inv = lengthSq > 1e-06f ? 1f / lengthSq : 0f;
			for (int y = y0; y <= y1; y++) {
				for (int x = x0; x <= x1; x++) {
					float t = Mathf.Clamp01(inv * (d.y * (y - pa.y) + d.x * (x - pa.x)));
					float r = Mathf.Lerp(ra, rb, t);
					float dx = x - pa.x - d.x * t;
					float dy = y - pa.y - d.y * t;
					float f = 1f - (dx * dx + dy * dy) / (r * r);
					if (f <= 0f) continue;
					int i = y * Res + x;
					data[i] = (byte)Mathf.Min((int)(strength * 255f * (f * f)) + data[i], 255);
				}
			}
			dirty = true;
			last = Time.time;
			material.SetFloat("_Fade", 1f);
		}

		private void LateUpdate()
		{
			// Rebuilt from native code (token 0x06000031, RVA 0x2F43248)
			if (dirty) {
				map.Apply(false);
				dirty = false;
			}
			var local = Time.time - last;
			if (local < 114f) return;
			material.SetFloat("_Fade", (((120f - local) / 6f) < 0 ? 0 : ((120f - local) / 6f > 1f ? 1f : (120f - local) / 6f)));
			if (local >= 120f) {
				Destroy(this.gameObject);
			}
		}

		private void OnDestroy()
		{
			// Rebuilt from native code (token 0x06000032, RVA 0x2F4336C)
			GrahamVRGoreBlood.all.Remove(this);
			GrahamVRGoreBlood grahamVRGoreBlood = default;
			if (sheet != null) {
				if (sheet.tiles.TryGetValue(cell, out grahamVRGoreBlood)) {
					if (grahamVRGoreBlood == this) {
						sheet.tiles.Remove(cell);
					}
				}
				if (!(sheet == null || sheet.tiles.Count != 0)) {
					GrahamVRGoreBlood.sheets.Remove(sheet);
				}
			}
			if (map != null) {
				Object.Destroy(map);
			}
			if (material == null) return;
			Object.Destroy(material);
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void Reset()
		{
			// Rebuilt from native code (token 0x06000033, RVA 0x2F435A0)
			var count = GrahamVRGoreBlood.all.Count;
			GrahamVRGoreBlood.all.Clear();
			if (!(count < 1)) {
			}
			var count2 = GrahamVRGoreBlood.sheets.Count;
			GrahamVRGoreBlood.sheets.Clear();
			if (!(count2 < 1)) {
			}
			GrahamVRGoreBlood.quad = null;
		}

		static GrahamVRGoreBlood()
		{
			// Rebuilt from native code (token 0x06000035, RVA 0x2F43688)
			GrahamVRGoreBlood.sheets = new List<Sheet>();
			GrahamVRGoreBlood.all = new List<GrahamVRGoreBlood>();
		}
	}
}
