using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace GrahamVR.Admin
{
	public sealed class GrahamVRAdminDrawList
	{
		internal const float KindSolid = 0f;

		internal const float KindText = 1f;

		internal const float KindParticle = 2f;

		internal const float KindBox = 3f;

		internal const float KindPoly = 4f;

		internal const float KindImage = 5f;

		internal const float NoEdge = 4096f;

		private const int MaxQuads = 16000;

		private const float BoldAdvance = 0.035f;

		public static bool LinearColorSpace;

		private const MeshUpdateFlags UploadFlags = MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontResetBoneBounds | MeshUpdateFlags.DontNotifyMeshUsers | MeshUpdateFlags.DontRecalculateBounds;

		internal static readonly VertexAttributeDescriptor[] Layout;

		private readonly Mesh mesh;

		private int meshQuadCapacity;

		internal Bounds bounds;

		private GrahamAdminVertex[] verts;

		private int vertCount;

		private char[] scratch;

		private readonly char[] ellipsisChar;

		private float halfWidth;

		private float halfHeight;

		internal Rect clip;

		internal bool clipOn;

		private readonly Vector2[] polyA;

		private readonly Vector4[] uvA;

		private readonly Color32[] colA;

		private readonly Vector2[] polyB;

		private readonly Vector4[] uvB;

		private readonly Color32[] colB;

		private int polyCount;

		private float boxKind;

		private ushort h1x;

		private ushort h1y;

		private ushort h1z;

		private ushort h1w;

		public float Alpha;

		public Mesh Mesh
		{
			get
			{
				// Rebuilt from native code (token 0x06000F6E, RVA 0x303A03C)
				return mesh;
			}
		}

		public GrahamAdminFont Font { get; set; }

		public int QuadCount
		{
			get
			{
				// Rebuilt from native code (token 0x06000F71, RVA 0x303A054)
				return vertCount / 4;
			}
		}

		public Rect ClipRect
		{
			get
			{
				// Rebuilt from native code (token 0x06000F72, RVA 0x303A06C)
				return new Rect(clip.x, clip.y, clip.width, clip.height);
			}
		}

		public bool Clipping
		{
			get
			{
				// Rebuilt from native code (token 0x06000F73, RVA 0x303A078)
				return clipOn;
			}
		}

		internal GrahamAdminVertex[] Vertices
		{
			get
			{
				// Rebuilt from native code (token 0x06000F74, RVA 0x303A080)
				return verts;
			}
		}

		internal int VertexCount
		{
			get
			{
				// Rebuilt from native code (token 0x06000F75, RVA 0x303A088)
				return vertCount;
			}
		}

		internal float HalfWidth
		{
			get
			{
				// Rebuilt from native code (token 0x06000F76, RVA 0x303A090)
				return halfWidth;
			}
		}

		internal float HalfHeight
		{
			get
			{
				// Rebuilt from native code (token 0x06000F77, RVA 0x303A098)
				return halfHeight;
			}
		}

		public GrahamVRAdminDrawList(string name)
		{
			// Rebuilt from native code (token 0x06000F6D, RVA 0x3039E0C)
			verts = new GrahamAdminVertex[0x2000];
			scratch = new char[0x100];
			ellipsisChar = new char[] { '\u2026' };
			polyA = new Vector2[16];
			uvA = new Vector4[16];
			colA = new Color32[16];
			polyB = new Vector2[16];
			uvB = new Vector4[16];
			colB = new Color32[16];
			boxKind = 3f;
			Alpha = 1f;
			mesh = new UnityEngine.Mesh();
			mesh.name = name;
			mesh.MarkDynamic();
		}

		public void SetCanvas(float width, float height, float depth)
		{
			// Rebuilt from native code (token 0x06000F78, RVA 0x303A0A0)
			halfWidth = width * 0.5f; halfHeight = height * 0.5f;
			var z = Vector3.zero.z;
			{ var __copy2_3 = bounds.center; __copy2_3.x = Vector3.zero.x; bounds.center = __copy2_3; } { var __copy2_49 = bounds.center; __copy2_49.y = Vector3.zero.y; bounds.center = __copy2_49; }
			{ var __copy3_3 = bounds.center; __copy3_3.z = z; bounds.center = __copy3_3; }
			{ var __copy4_3 = bounds.extents; __copy4_3.z = depth * 0.5f; bounds.extents = __copy4_3; }
			{ var __copy5_3 = bounds.extents; __copy5_3.x = width * 1.6f * 0.5f; bounds.extents = __copy5_3; } { var __copy5_47 = bounds.extents; __copy5_47.y = height * 1.6f * 0.5f; bounds.extents = __copy5_47; }
		}

		public void SetBounds(Bounds value)
		{
			// Rebuilt from native code (token 0x06000F79, RVA 0x303A148)
			bounds = value;
		}

		public void Clear()
		{
			// Rebuilt from native code (token 0x06000F7A, RVA 0x303A15C)
			vertCount = 0;
			clipOn = false;
			Alpha = 1f;
		}

		public void SetClip(Rect rect)
		{
			// Rebuilt from native code (token 0x06000F7B, RVA 0x303A170)
			clip = new UnityEngine.Rect(rect.x, rect.y, rect.width, rect.height);
			clipOn = true;
		}

		public void SetClip(Rect rect, bool enabled)
		{
			// Rebuilt from native code (token 0x06000F7C, RVA 0x303A184)
			clip = new UnityEngine.Rect(rect.x, rect.y, rect.width, rect.height);
			clipOn = enabled;
		}

		public void DisableClip()
		{
			// Rebuilt from native code (token 0x06000F7D, RVA 0x303A194)
			clipOn = false;
		}

		public Vector3 CanvasToLocal(float x, float y, float z)
		{
			// Rebuilt from native code (token 0x06000F7E, RVA 0x303A19C)
			return new Vector3(x - halfWidth, halfHeight - y, z);
		}

		public static Color32 ToVertex(Color c)
		{
			// Rebuilt from native code (token 0x06000F7F, RVA 0x303A1AC)
			float num;
			float num2;
			float g;
			float r;
			float b;
			if (!GrahamVRAdminDrawList.LinearColorSpace) {
				g = c.g;
				r = c.r;
				b = c.b;
			} else {
				if (c.r <= 0.04045f) {
					num = c.r / 12.92f;
				} else {
					num = Mathf.Pow((c.r + 0.055f) / 1.055f, 2.4f);
				}
				if (c.g <= 0.04045f) {
					num2 = c.g / 12.92f;
				} else {
					num2 = Mathf.Pow((c.g + 0.055f) / 1.055f, 2.4f);
				}
				if (c.b <= 0.04045f) {
					g = num2;
					r = num;
					b = c.b / 12.92f;
				} else {
					var num3 = Mathf.Pow((c.b + 0.055f) / 1.055f, 2.4f);
					g = num2;
					r = num;
					b = num3;
				}
			}
			return (Color32)new Color(r, g, b, c.a);
		}

		public static Color32 WithAlpha(Color32 c, float alpha)
		{
			// Rebuilt from native code (token 0x06000F80, RVA 0x303A2F4)
			c.a = (byte)Mathf.Clamp(c.a * alpha, 0f, 255f);
			return c;
		}

		public void Rect(Rect r, Color32 color)
		{
			// Rebuilt from native code (token 0x06000F81, RVA 0x303A330)
			Quad(r.x, r.y, r.width + r.x, r.height + r.y, color, color, color, color);
		}

		public void Rect(float x0, float y0, float x1, float y1, Color32 color)
		{
			// Rebuilt from native code (token 0x06000F82, RVA 0x303A44C)
			Quad(x0, y0, x1, y1, color, color, color, color);
		}

		public void RectGradient(Rect r, Color32 topLeft, Color32 topRight, Color32 bottomRight, Color32 bottomLeft)
		{
			// Rebuilt from native code (token 0x06000F83, RVA 0x303A464)
			Quad(r.x, r.y, r.width + r.x, r.height + r.y, topLeft, topRight, bottomRight, bottomLeft);
		}

		public void RectOutline(Rect r, Color32 color, float thickness)
		{
			// Rebuilt from native code (token 0x06000F84, RVA 0x303A480)
			Quad(r.x, r.y, r.width + r.x, r.y + thickness, color, color, color, color);
			Quad(r.x, r.height + r.y - thickness, r.width + r.x, r.height + r.y, color, color, color, color);
			Quad(r.x, r.y + thickness, r.x + thickness, r.height + r.y - thickness, color, color, color, color);
			Quad(r.width + r.x - thickness, r.y + thickness, r.width + r.x, r.height + r.y - thickness, color, color, color, color);
		}

		public void Line(Vector2 a, Vector2 b, Color32 color, float thickness)
		{
			// Rebuilt from native code (token 0x06000F85, RVA 0x303A560)
			Capsule(a, b, thickness, color);
		}

		public void Triangle(Vector2 a, Vector2 b, Vector2 c, Color32 color)
		{
			// Rebuilt from native code (token 0x06000F86, RVA 0x303A69C)
			TriangleAA(a, b, c, color, true, true, true);
		}

		public void RoundRect(Rect r, float radius, Color32 color)
		{
			// Rebuilt from native code (token 0x06000F87, RVA 0x303A8C8)
			Box(new Vector2(r.x + r.width * 0.5f, r.y + r.height * 0.5f), new Vector2(r.width * 0.5f, r.height * 0.5f), 1f, 0, radius, 0, 0f, color, color, color, color);
		}

		public void RoundRect(Rect r, float radius, Color32 left, Color32 right)
		{
			// Rebuilt from native code (token 0x06000F88, RVA 0x303AB78)
			Box(new Vector2(r.x + r.width * 0.5f, r.y + r.height * 0.5f), new Vector2(r.width * 0.5f, r.height * 0.5f), 1f, 0, radius, 0, 0f, left, right, right, left);
		}

		public void RoundRectVertical(Rect r, float radius, Color32 top, Color32 bottom)
		{
			// Rebuilt from native code (token 0x06000F89, RVA 0x303ABD0)
			Box(new Vector2(r.x + r.width * 0.5f, r.y + r.height * 0.5f), new Vector2(r.width * 0.5f, r.height * 0.5f), 1f, 0, radius, 0, 0f, top, top, bottom, bottom);
		}

		public void RoundRectBorder(Rect r, float radius, float thickness, Color32 color)
		{
			// Rebuilt from native code (token 0x06000F8A, RVA 0x303AC28)
			Box(new Vector2(r.x + r.width * 0.5f, r.y + r.height * 0.5f), new Vector2(r.width * 0.5f, r.height * 0.5f), 1f, 0, radius, thickness, 0f, color, color, color, color);
		}

		public void Image(Rect r, float radius, Color32 tint)
		{
			// Rebuilt from native code (token 0x06000F8B, RVA 0x303AC7C)
			boxKind = 5f;
			Box(new Vector2(r.x + r.width * 0.5f, r.y + r.height * 0.5f), new Vector2(r.width * 0.5f, r.height * 0.5f), 1f, 0, radius, 0, 0f, tint, tint, tint, tint);
			boxKind = 3f;
		}

		public void Shadow(Rect r, float radius, float softness, Color32 color)
		{
			// Rebuilt from native code (token 0x06000F8C, RVA 0x303ACE4)
			Box(new Vector2(r.x + r.width * 0.5f, r.y + r.height * 0.5f), new Vector2(r.width * 0.5f, r.height * 0.5f), 1f, 0, radius, 0, (softness < 0.5f ? 0.5f : softness), color, color, color, color);
		}

		public void Circle(Vector2 center, float radius, Color32 color)
		{
			// Rebuilt from native code (token 0x06000F8D, RVA 0x303AD40)
			Box(center, new Vector2(radius, radius), 1f, 0, radius, 0, 0f, color, color, color, color);
		}

		public void Ring(Vector2 center, float radius, float thickness, Color32 color)
		{
			// Rebuilt from native code (token 0x06000F8E, RVA 0x303AD84)
			Box(center, new Vector2(radius, radius), 1f, 0, radius, thickness, 0f, color, color, color, color);
		}

		public void RotatedBox(Vector2 center, Vector2 half, float angle, float radius, float border, Color32 color)
		{
			// Rebuilt from native code (token 0x06000F8F, RVA 0x303ADC8)
			var sinResult = Mathf.Sin(angle);
			float num = Mathf.Cos(angle);
			Box(center, half, num, sinResult, radius, border, 0f, color, color, color, color);
		}

		public void Capsule(Vector2 a, Vector2 b, float thickness, Color32 color)
		{
			// Rebuilt from native code (token 0x06000F90, RVA 0x303A568)
			float num;
			float num2;
			float num3;
			float num4;
			float num5;
			if (!(Mathf.Sqrt((b.x - a.x) * (b.x - a.x) + (b.y - a.y) * (b.y - a.y)) < 1e-04f)) {
				num = (a.x + b.x) * 0.5f;
				num2 = (a.y + b.y) * 0.5f;
				num3 = thickness * 0.5f + Mathf.Sqrt((b.x - a.x) * (b.x - a.x) + (b.y - a.y) * (b.y - a.y)) * 0.5f;
				num4 = (b.x - a.x) / Mathf.Sqrt((b.x - a.x) * (b.x - a.x) + (b.y - a.y) * (b.y - a.y));
				num5 = (b.y - a.y) / Mathf.Sqrt((b.x - a.x) * (b.x - a.x) + (b.y - a.y) * (b.y - a.y));
			} else {
				num = a.x;
				num2 = a.y;
				num3 = thickness * 0.5f;
				num4 = 1f;
				num5 = 0;
			}
			Box(new Vector2(num, num2), new Vector2(num3, thickness * 0.5f), num4, num5, thickness * 0.5f, 0, 0f, color, color, color, color);
		}

		public void TriangleAA(Vector2 a, Vector2 b, Vector2 c, Color32 color, bool edgeAB, bool edgeBC, bool edgeCA)
		{
			// Rebuilt from native code (token 0x06000F91, RVA 0x303A6B0)
			var num = GrahamVRAdminDrawList.LineDistance(c, a, b);
			var num2 = GrahamVRAdminDrawList.LineDistance(a, b, c);
			var num3 = GrahamVRAdminDrawList.LineDistance(b, c, a);
			if (num < 1e-04f) return;
			if (num2 < 1e-04f) return;
			if (num3 < 1e-04f) return;
			SetUv1(0, 0, 0, 0);
			polyCount = 0;
			AddPoly(a, new Vector4((edgeAB ? 0 : 4096f), (edgeBC ? num2 : 4096f), 4f, (edgeCA ? 0 : 4096f)), color);
			AddPoly(b, new Vector4((edgeAB ? 0 : 4096f), (edgeBC ? 0 : 4096f), 4f, (edgeCA ? num3 : 4096f)), color);
			AddPoly(c, new Vector4((edgeAB ? num : 4096f), (edgeBC ? 0 : 4096f), 4f, (edgeCA ? 0 : 4096f)), color);
			EmitPoly();
		}

		public float Measure(string text, float size)
		{
			// Rebuilt from native code (token 0x06000F92, RVA 0x303B37C)
			if (text == null) {
				return 0;
			}
			return Measure(Copy(text, 0, text.Length), 0, text.Length, size, 0);
		}

		public float Measure(string text, int start, int count, float size)
		{
			// Rebuilt from native code (token 0x06000F93, RVA 0x303B574)
			if (text == null) {
				return 0;
			}
			return Measure(Copy(text, start, count), 0, count, size, 0);
		}

		public float Measure(string text, float size, float weight)
		{
			// Rebuilt from native code (token 0x06000F94, RVA 0x303B5C4)
			if (text == null) {
				return 0;
			}
			return Measure(Copy(text, 0, text.Length), 0, text.Length, size, weight);
		}

		public float Measure(char[] text, int start, int count, float size)
		{
			// Rebuilt from native code (token 0x06000F95, RVA 0x303B620)
			return Measure(text, start, count, size, 0);
		}

		public float Measure(char[] text, int start, int count, float size, float weight)
		{
			// Rebuilt from native code (token 0x06000F96, RVA 0x303B48C)
			var font = Font;
			if (font == null || !font.Valid)
			{
				return count * size * 0.55f;
			}
			float width = 0f;
			for (int i = start; i < start + count; i++)
			{
				width += (weight > 0f ? weight * BoldAdvance * 10f : 0f) + font.Get(text[i]).advance;
			}
			return width * size;
		}

		public void Text(float x, float baseline, string text, int start, int count, Color32 color, float size)
		{
			// Rebuilt from native code (token 0x06000F97, RVA 0x303B628)
			if (text == null) return;
			if (count < 1) return;
			Text(x, baseline, Copy(text, start, count), 0, count, color, size, 0);
		}

		public void Text(float x, float baseline, string text, Color32 color, float size, float weight)
		{
			// Rebuilt from native code (token 0x06000F98, RVA 0x303B928)
			if (!System.String.IsNullOrEmpty(text)) {
				var array = Copy(text, 0, text.Length);
				Text(x, baseline, array, 0, text.Length, color, size, weight);
			}
		}

		public void Text(float x, float baseline, char[] text, int start, int count, Color32 color, float size)
		{
			// Rebuilt from native code (token 0x06000F99, RVA 0x303B9CC)
			Text(x, baseline, text, start, count, color, size, 0);
		}

		public void Text(float x, float baseline, char[] text, int start, int count, Color32 color, float size, float weight)
		{
			// Rebuilt from native code (token 0x06000F9A, RVA 0x303B6B0)
			var font = Font;
			if (font == null || count < 1 || !font.Valid)
			{
				return;
			}
			if (clipOn && (baseline - font.Ascent * size >= clip.yMax || baseline - font.Descent * size <= clip.yMin))
			{
				return;
			}
			SetUv1(0f, 0f, 0f, 0f);
			for (int i = start; i < start + count; i++)
			{
				var glyph = font.Get(text[i]);
				if (glyph.visible)
				{
					float left = x + glyph.x0 * size;
					float right = x + glyph.x1 * size;
					float top = baseline - glyph.yTop * size;
					float bottom = baseline - glyph.yBottom * size;
					polyCount = 0;
					AddPoly(new Vector2(left, top), new Vector4(glyph.u0, glyph.vTop, KindText, weight), color);
					AddPoly(new Vector2(right, top), new Vector4(glyph.u1, glyph.vTop, KindText, weight), color);
					AddPoly(new Vector2(right, bottom), new Vector4(glyph.u1, glyph.vBottom, KindText, weight), color);
					AddPoly(new Vector2(left, bottom), new Vector4(glyph.u0, glyph.vBottom, KindText, weight), color);
					EmitPoly();
				}
				x += (weight > 0f ? weight * BoldAdvance * 10f * size : 0f) + glyph.advance * size;
				if (clipOn && x > clip.xMax)
				{
					break;
				}
			}
		}

		public float CenteredBaseline(float top, float height, float size)
		{
			// Rebuilt from native code (token 0x06000F9B, RVA 0x303B9D8)
			float local;
			if (Font == null) {
				local = 0.7f;
			} else if (!Font.Valid) {
				local = 0.7f;
			} else {
				local = Font.CapHeight;
			}
			return height * 0.5f + top + local * size * 0.5f;
		}

		public void TextInRect(Rect r, char[] text, int start, int count, Color32 color, float size, float align)
		{
			// Rebuilt from native code (token 0x06000F9C, RVA 0x303BA10)
			TextInRect(r, text, start, count, color, size, align, 0);
		}

		public void TextInRect(Rect r, char[] text, int start, int count, Color32 color, float size, float align, float weight)
		{
			// Rebuilt from native code (token 0x06000F9D, RVA 0x303BA1C)
			if (count < 1) return;
			var num6 = Measure(text, start, count, size, weight);
			float local;
			if (Font == null) {
				local = 0.7f;
			} else if (!Font.Valid) {
				local = 0.7f;
			} else {
				local = Font.CapHeight;
			}
			float num;
			int num2;
			float num3;
			char[] array;
			int num4;
			int num5;
			if (!(num6 > (r.width + 0.01f))) {
				num3 = r.x + (r.width - num6) * align;
				array = text;
				num4 = start;
				num5 = count;
			} else {
				var num7 = Measure(ellipsisChar, 0, 1, size, weight);
				float num8 = 0f;
				var local2 = 0;
				while (true) {
					var num9 = Measure(text, start + local2, 1, size, weight);
					if (num8 + num9 > (r.width - num7)) {
						num = num8;
						num2 = local2;
						break;
					}
					if (count != local2 + 1) {
						num8 += num9;
						local2++;
						continue;
					}
					num = num8 + num9;
					num2 = count;
					break;
				}
				Text(r.x, r.y + r.height * 0.5f + local * size * 0.5f, text, start, num2, color, size, weight);
				num3 = r.x + num;
				array = ellipsisChar;
				num4 = 0;
				num5 = 1;
			}
			Text(num3, r.y + r.height * 0.5f + local * size * 0.5f, array, num4, num5, color, size, weight);
		}

		public void TextInRect(Rect r, string text, Color32 color, float size, float align)
		{
			// Rebuilt from native code (token 0x06000F9E, RVA 0x303BBEC)
			if (!System.String.IsNullOrEmpty(text)) {
				var array = Copy(text, 0, text.Length);
				TextInRect(r, array, 0, text.Length, color, size, align, 0);
			}
		}

		public void TextInRect(Rect r, string text, Color32 color, float size, float align, float weight)
		{
			// Rebuilt from native code (token 0x06000F9F, RVA 0x303BCB0)
			if (!System.String.IsNullOrEmpty(text)) {
				var array = Copy(text, 0, text.Length);
				TextInRect(r, array, 0, text.Length, color, size, align, weight);
			}
		}

		public void TextInRect(Rect r, string text, int count, Color32 color, float size, float align)
		{
			// Rebuilt from native code (token 0x06000FA0, RVA 0x303BD84)
			var isNullOrEmpty = System.String.IsNullOrEmpty(text);
			if (count < 1) return;
			if (isNullOrEmpty) return;
			TextInRect(r, Copy(text, 0, count), 0, count, color, size, align, 0);
		}

		public void Particle(float size, Vector2 seed, float speedSeed, Color32 color)
		{
			// Rebuilt from native code (token 0x06000FA1, RVA 0x303BE58)
			if (!Reserve(4)) return;
			SetUv1(0, 0, 0, 0);
			var color32 = Fade(color);
			Put(new Vector3(-(size * 0.5f), size * 0.5f, 0), color32, new Vector4(seed.x, seed.y, 2f, speedSeed));
			Put(new Vector3(size * 0.5f, size * 0.5f, 0), color32, new Vector4(seed.x, seed.y, 2f, speedSeed));
			Put(new Vector3(size * 0.5f, -(size * 0.5f), 0), color32, new Vector4(seed.x, seed.y, 2f, speedSeed));
			Put(new Vector3(-(size * 0.5f), -(size * 0.5f), 0), color32, new Vector4(seed.x, seed.y, 2f, speedSeed));
		}

		public void LocalStrip(Vector3 aLeft, Vector3 aRight, Vector3 bRight, Vector3 bLeft, float width, float soft, Color32 colorA, Color32 colorB)
		{
			// Rebuilt from native code (token 0x06000FA2, RVA 0x303C0D4)
			if (!Reserve(4)) return;
			SetUv1(0, 0, 0, soft);
			Put(aLeft, Fade(colorA), new Vector4(0, width, 4f, 4096f));
			Put(aRight, Fade(colorA), new Vector4(width, 0, 4f, 4096f));
			Put(bRight, Fade(colorB), new Vector4(width, 0, 4f, 4096f));
			Put(bLeft, Fade(colorB), new Vector4(0, width, 4f, 4096f));
		}

		public void Upload()
		{
			// Rebuilt from native code (token 0x06000FA3, RVA 0x303C26C)
			int quads = vertCount / 4;
			if (quads > meshQuadCapacity)
			{
				int capacity = Math.Max(meshQuadCapacity, 512);
				while (capacity < quads)
				{
					capacity <<= 1;
				}
				capacity = Mathf.Min(capacity, MaxQuads);
				var indices = new ushort[capacity * 6];
				for (int i = 0; i < capacity; i++)
				{
					int v = i * 4;
					indices[i * 6] = (ushort)v;
					indices[i * 6 + 1] = (ushort)(v + 1);
					indices[i * 6 + 2] = (ushort)(v + 2);
					indices[i * 6 + 3] = (ushort)v;
					indices[i * 6 + 4] = (ushort)(v + 2);
					indices[i * 6 + 5] = (ushort)(v + 3);
				}
				mesh.SetVertexBufferParams(capacity * 4, Layout);
				mesh.SetIndexBufferParams(capacity * 6, IndexFormat.UInt16);
				mesh.SetIndexBufferData(indices, 0, 0, indices.Length, UploadFlags);
				mesh.subMeshCount = 1;
				meshQuadCapacity = capacity;
			}
			if (vertCount > 0)
			{
				mesh.SetVertexBufferData(verts, 0, 0, vertCount, 0, UploadFlags);
			}
			mesh.SetSubMesh(0, new SubMeshDescriptor(0, quads * 6, MeshTopology.Triangles), UploadFlags);
			mesh.bounds = bounds;
		}

		internal void Box(Vector2 center, Vector2 half, float cos, float sin, float radius, float border, float soft, Color32 cTL, Color32 cTR, Color32 cBR, Color32 cBL)
		{
			// Rebuilt from native code (token 0x06000FA4, RVA 0x303A91C)
			if (half.x <= 0) return;
			if (half.y <= 0) return;
			SetUv1(half.x, half.y, border, soft);
			polyCount = 0;
			AddPoly(new Vector2(center.x + (-((half.x + (soft > 0 ? soft * 1.6f + 1f : 1.5f)) * cos) - -((half.y + (soft > 0 ? soft * 1.6f + 1f : 1.5f)) * sin)), center.y + (-((half.y + (soft > 0 ? soft * 1.6f + 1f : 1.5f)) * cos) + -((half.x + (soft > 0 ? soft * 1.6f + 1f : 1.5f)) * sin))), new Vector4(-(half.x + (soft > 0 ? soft * 1.6f + 1f : 1.5f)), -(half.y + (soft > 0 ? soft * 1.6f + 1f : 1.5f)), boxKind, (radius < 0 ? 0 : ((half.x < half.y ? half.x : half.y) < radius ? (half.x < half.y ? half.x : half.y) : radius))), cTL);
			AddPoly(new Vector2(center.x + ((half.x + (soft > 0 ? soft * 1.6f + 1f : 1.5f)) * cos - -((half.y + (soft > 0 ? soft * 1.6f + 1f : 1.5f)) * sin)), center.y + (-((half.y + (soft > 0 ? soft * 1.6f + 1f : 1.5f)) * cos) + (half.x + (soft > 0 ? soft * 1.6f + 1f : 1.5f)) * sin)), new Vector4(half.x + (soft > 0 ? soft * 1.6f + 1f : 1.5f), -(half.y + (soft > 0 ? soft * 1.6f + 1f : 1.5f)), boxKind, (radius < 0 ? 0 : ((half.x < half.y ? half.x : half.y) < radius ? (half.x < half.y ? half.x : half.y) : radius))), cTR);
			AddPoly(new Vector2(center.x + ((half.x + (soft > 0 ? soft * 1.6f + 1f : 1.5f)) * cos - (half.y + (soft > 0 ? soft * 1.6f + 1f : 1.5f)) * sin), center.y + ((half.y + (soft > 0 ? soft * 1.6f + 1f : 1.5f)) * cos + (half.x + (soft > 0 ? soft * 1.6f + 1f : 1.5f)) * sin)), new Vector4(half.x + (soft > 0 ? soft * 1.6f + 1f : 1.5f), half.y + (soft > 0 ? soft * 1.6f + 1f : 1.5f), boxKind, (radius < 0 ? 0 : ((half.x < half.y ? half.x : half.y) < radius ? (half.x < half.y ? half.x : half.y) : radius))), cBR);
			AddPoly(new Vector2(center.x + (-((half.x + (soft > 0 ? soft * 1.6f + 1f : 1.5f)) * cos) - (half.y + (soft > 0 ? soft * 1.6f + 1f : 1.5f)) * sin), center.y + ((half.y + (soft > 0 ? soft * 1.6f + 1f : 1.5f)) * cos + -((half.x + (soft > 0 ? soft * 1.6f + 1f : 1.5f)) * sin))), new Vector4(-(half.x + (soft > 0 ? soft * 1.6f + 1f : 1.5f)), half.y + (soft > 0 ? soft * 1.6f + 1f : 1.5f), boxKind, (radius < 0 ? 0 : ((half.x < half.y ? half.x : half.y) < radius ? (half.x < half.y ? half.x : half.y) : radius))), cBL);
			EmitPoly();
		}

		private static Vector2 Rotate(float x, float y, float cos, float sin)
		{
			// Rebuilt from native code (token 0x06000FA5, RVA 0x303C54C)
			return new Vector2(x * cos - y * sin, y * cos + x * sin);
		}

		private void Quad(float x0, float y0, float x1, float y1, Color32 cTL, Color32 cTR, Color32 cBR, Color32 cBL)
		{
			// Rebuilt from native code (token 0x06000FA6, RVA 0x303A350)
			SetUv1(0f, 0f, 0f, 0f);
			polyCount = 0;
			AddPoly(new Vector2(x0, y0), new Vector4(0f, 0f, KindSolid, 0f), cTL);
			AddPoly(new Vector2(x1, y0), new Vector4(0f, 0f, KindSolid, 0f), cTR);
			AddPoly(new Vector2(x1, y1), new Vector4(0f, 0f, KindSolid, 0f), cBR);
			AddPoly(new Vector2(x0, y1), new Vector4(0f, 0f, KindSolid, 0f), cBL);
			EmitPoly();
		}

		private static float LineDistance(Vector2 p, Vector2 a, Vector2 b)
		{
			// Rebuilt from native code (token 0x06000FA7, RVA 0x303AE64)
			float num;
			if (Mathf.Sqrt((b.x - a.x) * (b.x - a.x) + (b.y - a.y) * (b.y - a.y)) < 1e-06f) {
				num = 0;
			} else {
				num = Mathf.Abs((p.y - a.y) * (b.x - a.x) - (p.x - a.x) * (b.y - a.y)) / Mathf.Sqrt((b.x - a.x) * (b.x - a.x) + (b.y - a.y) * (b.y - a.y));
			}
			return num;
		}

		private void AddPoly(Vector2 p, Vector4 uv, Color32 color)
		{
			// Rebuilt from native code (token 0x06000FA8, RVA 0x303AF74)
			polyA[polyCount].x = p.x; polyA[polyCount].y = p.y;
			var num = polyCount;
			uvA[num].x = uv.x; uvA[num].y = uv.y;
			uvA[num].z = uv.z; uvA[num].w = uv.w;
			colA[polyCount] = color;
			polyCount = polyCount + 1;
		}

		private void EmitPoly()
		{
			// Rebuilt from native code (token 0x06000FA9, RVA 0x303AFF8)
			int n = polyCount;
			if (n < 3)
			{
				return;
			}
			var p = polyA;
			var uv = uvA;
			var c = colA;
			if (clipOn)
			{
				float minX = p[0].x;
				float maxX = p[0].x;
				float minY = p[0].y;
				float maxY = p[0].y;
				for (int i = 1; i < n; i++)
				{
					minX = Mathf.Min(minX, p[i].x);
					maxX = Mathf.Max(maxX, p[i].x);
					minY = Mathf.Min(minY, p[i].y);
					maxY = Mathf.Max(maxY, p[i].y);
				}
				if (maxX <= clip.xMin || minX >= clip.xMax || maxY <= clip.yMin || minY >= clip.yMax)
				{
					return;
				}
				if (minX < clip.xMin || maxX > clip.xMax || minY < clip.yMin || maxY > clip.yMax)
				{
					n = ClipEdge(polyA, uvA, colA, n, polyB, uvB, colB, 0, clip.xMin, true);
					n = ClipEdge(polyB, uvB, colB, n, polyA, uvA, colA, 0, clip.xMax, false);
					n = ClipEdge(polyA, uvA, colA, n, polyB, uvB, colB, 1, clip.yMin, true);
					n = ClipEdge(polyB, uvB, colB, n, polyA, uvA, colA, 1, clip.yMax, false);
					if (n < 3)
					{
						return;
					}
				}
			}
			if (!Reserve((n - 1) / 2 * 4))
			{
				return;
			}
			for (int i = 2; i < n; i += 2)
			{
				int last = i + 1 < n ? i + 1 : i;
				PutCanvas(p[0], uv[0], c[0]);
				PutCanvas(p[i - 1], uv[i - 1], c[i - 1]);
				PutCanvas(p[i], uv[i], c[i]);
				PutCanvas(p[last], uv[last], c[last]);
			}
		}

		private static int ClipEdge(Vector2[] inP, Vector4[] inUv, Color32[] inC, int n, Vector2[] outP, Vector4[] outUv, Color32[] outC, int axis, float value, bool keepGreater)
		{
			// Rebuilt from native code (token 0x06000FAA, RVA 0x303C568)
			int count = 0;
			for (int i = 0; i < n; i++)
			{
				int j = i == n - 1 ? 0 : i + 1;
				float a = axis == 0 ? inP[i].x : inP[i].y;
				float b = axis == 0 ? inP[j].x : inP[j].y;
				bool aInside = keepGreater ? a >= value : a <= value;
				bool bInside = keepGreater ? b >= value : b <= value;
				if (aInside && count < outP.Length)
				{
					outP[count] = inP[i];
					outUv[count] = inUv[i];
					outC[count] = inC[i];
					count++;
				}
				if (aInside != bInside && count < outP.Length)
				{
					float t = (value - a) / (b - a);
					outP[count] = Vector2.LerpUnclamped(inP[i], inP[j], t);
					outUv[count] = Vector4.LerpUnclamped(inUv[i], inUv[j], t);
					outC[count] = Color32.LerpUnclamped(inC[i], inC[j], t);
					count++;
				}
			}
			return count;
		}

		private void SetUv1(float x, float y, float z, float w)
		{
			// Rebuilt from native code (token 0x06000FAB, RVA 0x303AF1C)
			h1x = GrahamAdminHalf.FromFloat(x);
			h1y = GrahamAdminHalf.FromFloat(y);
			h1z = GrahamAdminHalf.FromFloat(z);
			h1w = GrahamAdminHalf.FromFloat(w);
		}

		private Color32 Fade(Color32 color)
		{
			// Rebuilt from native code (token 0x06000FAC, RVA 0x303C034)
			if (Alpha < 1f)
			{
				color.a = (byte)(Mathf.Clamp01(Alpha) * color.a);
			}
			return color;
		}

		private bool Reserve(int count)
		{
			// Rebuilt from native code (token 0x06000FAD, RVA 0x303BF90)
			bool flag;
			if (!(vertCount + count <= verts.Length)) {
				if (vertCount + count > 64000) {
					flag = false;
					return flag;
				}
				var length = verts.Length;
				while (true) {
					if (length < vertCount + count) {
						length = length << 1;
						continue;
					}
					break;
				}
				System.Array.Resize<GrahamAdminVertex>(ref verts, System.Math.Min(length, 64000));
			}
			flag = true;
			return flag;
		}

		private void PutCanvas(Vector2 p, Vector4 uv, Color32 color)
		{
			// Rebuilt from native code (token 0x06000FAE, RVA 0x303C8A8)
			var local = p.x - halfWidth;
			var local2 = halfHeight - p.y;
			var color32 = Fade(color);
			Put(new Vector3(local, local2, 0), color32, uv);
		}

		private void Put(Vector3 position, Color32 color, Vector4 uv)
		{
			// Rebuilt from native code (token 0x06000FAF, RVA 0x303C07C)
			verts[vertCount++] = new GrahamAdminVertex
			{
				position = position,
				color = color,
				uv = uv,
				u1x = h1x,
				u1y = h1y,
				u1z = h1z,
				u1w = h1w
			};
		}

		private char[] Copy(string text, int start, int count)
		{
			// Rebuilt from native code (token 0x06000FB0, RVA 0x303B3D4)
			if (!(scratch.Length >= count)) {
				var length = scratch.Length;
				while (true) {
					if (length < count) {
						length = length << 1;
						continue;
					}
					break;
				}
				scratch = new char[length];
			}
			text.CopyTo(start, scratch, 0, count);
			return scratch;
		}

		static GrahamVRAdminDrawList()
		{
			// Rebuilt from native code (token 0x06000FB1, RVA 0x303C984)
			var vertexAttributeDescriptorArray = new VertexAttributeDescriptor[4];
			VertexAttributeDescriptor vertexAttributeDescriptor4 = new VertexAttributeDescriptor(VertexAttribute.Position, VertexAttributeFormat.Float32, 3, 0);
			vertexAttributeDescriptorArray[0] = vertexAttributeDescriptor4;
			VertexAttributeDescriptor vertexAttributeDescriptor3 = new VertexAttributeDescriptor(VertexAttribute.Color, VertexAttributeFormat.UNorm8, 4, 0);
			vertexAttributeDescriptorArray[1] = vertexAttributeDescriptor3;
			VertexAttributeDescriptor vertexAttributeDescriptor2 = new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.Float32, 4, 0);
			vertexAttributeDescriptorArray[2] = vertexAttributeDescriptor2;
			VertexAttributeDescriptor vertexAttributeDescriptor = new VertexAttributeDescriptor(VertexAttribute.TexCoord1, VertexAttributeFormat.Float16, 4, 0);
			vertexAttributeDescriptorArray[3] = vertexAttributeDescriptor;
			GrahamVRAdminDrawList.Layout = vertexAttributeDescriptorArray;
		}
	}
}
