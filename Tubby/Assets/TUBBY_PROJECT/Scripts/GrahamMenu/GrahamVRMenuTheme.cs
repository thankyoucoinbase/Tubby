using System;
using UnityEngine;

namespace GrahamVR.Company
{
	public static class GrahamVRMenuTheme
	{
		public enum SpriteKind
		{
			Outline = 0,
			SoftGlow = 1,
			Radial = 2,
			Disc = 3,
			Ring = 4,
			Fade = 5,
			Tree = 6,
			CandyCane = 7,
			Firework = 8,
			Icicles = 9,
			Snowflake = 10
		}

		public static readonly Color Background;

		public static readonly Color Cyan;

		public static readonly Color CyanSoft;

		public static readonly Color CyanDim;

		public static readonly Color CyanFaint;

		public static readonly Color CyanBright;

		public static readonly Color Line;

		public static readonly Color Error;

		public const int OutlinePx = 2;

		public const int GlowPx = 24;

		private const int GlowInnerPx = 6;

		private static Sprite outline;

		private static Sprite softGlow;

		private static Sprite radial;

		private static Sprite disc;

		private static Sprite ring;

		private static Sprite fade;

		private static Sprite tree;

		private static Sprite candyCane;

		private static Sprite firework;

		private static Sprite icicles;

		private static Sprite snowflake;

		private static readonly Color Clear;

		public static Sprite Outline
		{
			get
			{
				// Rebuilt from native code (token 0x060014A0, RVA 0x30B4BB4)
				Sprite sprite;
				if (GrahamVRMenuTheme.outline == null) {
					var sprite2 = GrahamVRMenuTheme.MakeSprite(SpriteKind.Outline);
					GrahamVRMenuTheme.outline = sprite2;
					sprite = sprite2;
				} else {
					sprite = GrahamVRMenuTheme.outline;
				}
				return sprite;
			}
		}

		public static Sprite SoftGlow
		{
			get
			{
				// Rebuilt from native code (token 0x060014A1, RVA 0x30B4DC8)
				Sprite sprite;
				if (GrahamVRMenuTheme.softGlow == null) {
					var sprite2 = GrahamVRMenuTheme.MakeSprite(SpriteKind.SoftGlow);
					GrahamVRMenuTheme.softGlow = sprite2;
					sprite = sprite2;
				} else {
					sprite = GrahamVRMenuTheme.softGlow;
				}
				return sprite;
			}
		}

		public static Sprite Radial
		{
			get
			{
				// Rebuilt from native code (token 0x060014A2, RVA 0x30B4EB0)
				Sprite sprite;
				if (GrahamVRMenuTheme.radial == null) {
					var sprite2 = GrahamVRMenuTheme.MakeSprite(SpriteKind.Radial);
					GrahamVRMenuTheme.radial = sprite2;
					sprite = sprite2;
				} else {
					sprite = GrahamVRMenuTheme.radial;
				}
				return sprite;
			}
		}

		public static Sprite Disc
		{
			get
			{
				// Rebuilt from native code (token 0x060014A3, RVA 0x30B4F98)
				Sprite sprite;
				if (GrahamVRMenuTheme.disc == null) {
					var sprite2 = GrahamVRMenuTheme.MakeSprite(SpriteKind.Disc);
					GrahamVRMenuTheme.disc = sprite2;
					sprite = sprite2;
				} else {
					sprite = GrahamVRMenuTheme.disc;
				}
				return sprite;
			}
		}

		public static Sprite Ring
		{
			get
			{
				// Rebuilt from native code (token 0x060014A4, RVA 0x30B5080)
				Sprite sprite;
				if (GrahamVRMenuTheme.ring == null) {
					var sprite2 = GrahamVRMenuTheme.MakeSprite(SpriteKind.Ring);
					GrahamVRMenuTheme.ring = sprite2;
					sprite = sprite2;
				} else {
					sprite = GrahamVRMenuTheme.ring;
				}
				return sprite;
			}
		}

		public static Sprite Fade
		{
			get
			{
				// Rebuilt from native code (token 0x060014A5, RVA 0x30B5168)
				Sprite sprite;
				if (GrahamVRMenuTheme.fade == null) {
					var sprite2 = GrahamVRMenuTheme.MakeSprite(SpriteKind.Fade);
					GrahamVRMenuTheme.fade = sprite2;
					sprite = sprite2;
				} else {
					sprite = GrahamVRMenuTheme.fade;
				}
				return sprite;
			}
		}

		public static Sprite Tree
		{
			get
			{
				// Rebuilt from native code (token 0x060014A6, RVA 0x30B5250)
				Sprite sprite;
				if (GrahamVRMenuTheme.tree == null) {
					var sprite2 = GrahamVRMenuTheme.MakeSprite(SpriteKind.Tree);
					GrahamVRMenuTheme.tree = sprite2;
					sprite = sprite2;
				} else {
					sprite = GrahamVRMenuTheme.tree;
				}
				return sprite;
			}
		}

		public static Sprite CandyCane
		{
			get
			{
				// Rebuilt from native code (token 0x060014A7, RVA 0x30B5338)
				Sprite sprite;
				if (GrahamVRMenuTheme.candyCane == null) {
					var sprite2 = GrahamVRMenuTheme.MakeSprite(SpriteKind.CandyCane);
					GrahamVRMenuTheme.candyCane = sprite2;
					sprite = sprite2;
				} else {
					sprite = GrahamVRMenuTheme.candyCane;
				}
				return sprite;
			}
		}

		public static Sprite Firework
		{
			get
			{
				// Rebuilt from native code (token 0x060014A8, RVA 0x30B5420)
				Sprite sprite;
				if (GrahamVRMenuTheme.firework == null) {
					var sprite2 = GrahamVRMenuTheme.MakeSprite(SpriteKind.Firework);
					GrahamVRMenuTheme.firework = sprite2;
					sprite = sprite2;
				} else {
					sprite = GrahamVRMenuTheme.firework;
				}
				return sprite;
			}
		}

		public static Sprite Icicles
		{
			get
			{
				// Rebuilt from native code (token 0x060014A9, RVA 0x30B5508)
				Sprite sprite;
				if (GrahamVRMenuTheme.icicles == null) {
					var sprite2 = GrahamVRMenuTheme.MakeSprite(SpriteKind.Icicles);
					GrahamVRMenuTheme.icicles = sprite2;
					sprite = sprite2;
				} else {
					sprite = GrahamVRMenuTheme.icicles;
				}
				return sprite;
			}
		}

		public static Sprite Snowflake
		{
			get
			{
				// Rebuilt from native code (token 0x060014AA, RVA 0x30B55F0)
				Sprite sprite;
				if (GrahamVRMenuTheme.snowflake == null) {
					var sprite2 = GrahamVRMenuTheme.MakeSprite(SpriteKind.Snowflake);
					GrahamVRMenuTheme.snowflake = sprite2;
					sprite = sprite2;
				} else {
					sprite = GrahamVRMenuTheme.snowflake;
				}
				return sprite;
			}
		}

		public static Color WithAlpha(Color c, float a)
		{
			// Rebuilt from native code (token 0x0600149E, RVA 0x30AA418)
			return new Color(c.r, c.g, c.b, a);
		}

		private static Color Rgb(int r, int g, int b)
		{
			// Rebuilt from native code (token 0x0600149F, RVA 0x30B4B8C)
			return new Color((float)r / 255f, (float)g / 255f, (float)b / 255f, 1f);
		}

		private static Sprite MakeSprite(SpriteKind kind)
		{
			// Rebuilt from native code (token 0x060014AB, RVA 0x30B4C9C)
			Vector4 vector4 = default;
			var texture = GrahamVRMenuTheme.MakeTexture(kind, false, out vector4);
			texture.hideFlags = HideFlags.DontSave;
			var sprite = Sprite.Create(texture, new Rect(0, 0, (float)texture.width, (float)texture.height), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, vector4);
			sprite.name = texture.name;
			sprite.hideFlags = HideFlags.DontSave;
			return sprite;
		}

		public static Texture2D MakeTexture(SpriteKind kind, bool readable, out Vector4 border)
		{
			// Rebuilt from native code (token 0x060014AC, RVA 0x30B56D8)
			int size;
			Color32[] pixels;
			switch (kind)
			{
			case SpriteKind.Outline:
				size = 16;
				pixels = new Color32[size * size];
				for (int y = 0; y < size; y++)
				{
					for (int x = 0; x < size; x++)
					{
						bool inner = x >= OutlinePx && x < size - OutlinePx && y >= OutlinePx && y < size - OutlinePx;
						pixels[y * size + x] = White(inner ? 0f : 1f);
					}
				}
				border = new Vector4(4f, 4f, 4f, 4f);
				break;
			case SpriteKind.SoftGlow:
				size = 62;
				pixels = new Color32[size * size];
				for (int y = 0; y < size; y++)
				{
					float py = y + 0.5f;
					for (int x = 0; x < size; x++)
					{
						float px = x + 0.5f;
						float dx = Mathf.Max(24f - px, 0f, px - 38f);
						float dy = Mathf.Max(24f - py, 0f, py - 38f);
						float alpha;
						if (dx > 0f || dy > 0f)
						{
							float k = Mathf.Sqrt(dx * dx + dy * dy) / (GlowPx * 0.45f);
							alpha = Mathf.Exp(-(k * k));
						}
						else
						{
							float k = Mathf.Min(px - 24f, 38f - px, py - 24f, 38f - py) / 3f;
							alpha = Mathf.Exp(-(k * k)) * 0.35f;
						}
						pixels[y * size + x] = White(alpha);
					}
				}
				border = new Vector4(30f, 30f, 30f, 30f);
				break;
			case SpriteKind.Disc:
			case SpriteKind.Ring:
				size = 128;
				pixels = new Color32[size * size];
				for (int y = 0; y < size; y++)
				{
					float dy = y + 0.5f - 64f;
					for (int x = 0; x < size; x++)
					{
						float dx = x + 0.5f - 64f;
						float d = Mathf.Sqrt(dy * dy + dx * dx);
						float edge = kind == SpriteKind.Disc ? 62f - d : 1.5f - Mathf.Abs(d - 60.5f);
						pixels[y * size + x] = White(edge + 0.5f);
					}
				}
				border = Vector4.zero;
				break;
			case SpriteKind.Fade:
				size = 64;
				pixels = new Color32[size * size];
				for (int y = 0; y < size; y++)
				{
					float t = 1f - (y + 0.5f) / 64f;
					Color32 c = White(t * t * (3f - 2f * t));
					for (int x = 0; x < size; x++)
					{
						pixels[y * size + x] = c;
					}
				}
				border = Vector4.zero;
				break;
			case SpriteKind.Tree:
				size = 80;
				pixels = Supersample(size, TreeColour);
				border = Vector4.zero;
				break;
			case SpriteKind.CandyCane:
				size = 80;
				pixels = Supersample(size, CandyCaneColour);
				border = Vector4.zero;
				break;
			case SpriteKind.Firework:
				size = 96;
				pixels = Supersample(size, FireworkColour);
				border = Vector4.zero;
				break;
			case SpriteKind.Icicles:
				size = 64;
				pixels = Supersample(size, IciclesColour);
				border = Vector4.zero;
				break;
			case SpriteKind.Snowflake:
				size = 64;
				pixels = Supersample(size, SnowflakeColour);
				border = Vector4.zero;
				break;
			default:
				size = 128;
				pixels = new Color32[size * size];
				for (int y = 0; y < size; y++)
				{
					float v = (y + 0.5f - 64f) / 64f;
					for (int x = 0; x < size; x++)
					{
						float u = (x + 0.5f - 64f) / 64f;
						float a = Mathf.Clamp01(1f - Mathf.Sqrt(v * v + u * u));
						pixels[y * size + x] = White(a * a);
					}
				}
				border = Vector4.zero;
				break;
			}
			Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
			{
				name = "GrahamMenu " + kind,
				wrapMode = TextureWrapMode.Clamp,
				filterMode = FilterMode.Bilinear
			};
			texture.SetPixels32(pixels);
			texture.Apply(false, !readable);
			return texture;
		}

		private static Color32 White(float alpha)
		{
			// Rebuilt from native code (token 0x060014AD, RVA 0x30B6014)
			return new Color32(255, 255, 255, (byte)Mathf.RoundToInt(Mathf.Clamp01(alpha) * 255f));
		}

		private static Color32[] Supersample(int size, Func<float, float, Color> shade)
		{
			// Rebuilt from native code (token 0x060014AE, RVA 0x30B6114)
			Color32[] pixels = new Color32[size * size];
			for (int y = 0; y < size; y++)
			{
				for (int x = 0; x < size; x++)
				{
					float r = 0f;
					float g = 0f;
					float b = 0f;
					float a = 0f;
					for (int sy = 0; sy < 4; sy++)
					{
						for (int sx = 0; sx < 4; sx++)
						{
							Color c = shade(x + (sx + 0.5f) * 0.25f, y + (sy + 0.5f) * 0.25f);
							r += c.r * c.a;
							a += c.a;
							g += c.g * c.a;
							b += c.b * c.a;
						}
					}
					pixels[y * size + x] = a > 0f ? (Color32)new Color(r / a, g / a, b / a, a / 16f) : default(Color32);
				}
			}
			return pixels;
		}

		private static Color TreeColour(float x, float y)
		{
			// Rebuilt from native code (token 0x060014AF, RVA 0x30B62C8)
			if (InStar(x, y, 40f, 69f, 8.5f, 3.6f)) return new Color(1f, 0.85f, 0.25f, 1f);
			if (InCircle(x, y, 34f, 51f, 2.6f) || InCircle(x, y, 47f, 30f, 2.8f)) return new Color(0.95f, 0.18f, 0.2f, 1f);
			if (InCircle(x, y, 45f, 43f, 2.6f) || InCircle(x, y, 33f, 24f, 2.8f)) return new Color(1f, 0.82f, 0.25f, 1f);
			if (InCircle(x, y, 31f, 36f, 2.6f) || InCircle(x, y, 52f, 22f, 2.6f)) return new Color(0.35f, 0.65f, 1f, 1f);
			if (InCircle(x, y, 41f, 33f, 2.2f) || InCircle(x, y, 26f, 22f, 2.2f)) return new Color(1f, 0.5f, 0.8f, 1f);
			float[,] layers = new float[,]
			{
				{ 64f, 47f, 13f },
				{ 55f, 34f, 19f },
				{ 44f, 18f, 26f }
			};
			for (int i = 0; i < 3; i++)
			{
				float top = layers[i, 0];
				float bottom = layers[i, 1];
				if (y > top || y < bottom) continue;
				float half = (top - y) / (top - bottom) * layers[i, 2];
				if (Mathf.Abs(x - 40f) <= half)
				{
					return y < bottom + 3f ? new Color(0.08f, 0.42f, 0.18f, 1f) : new Color(0.13f, 0.62f, 0.27f, 1f);
				}
			}
			if (x >= 35f && x <= 45f && y >= 8f && y <= 18f) return new Color(0.45f, 0.27f, 0.12f, 1f);
			return Clear;
		}

		private static Color CandyCaneColour(float x, float y)
		{
			// Rebuilt from native code (token 0x060014B0, RVA 0x30B6980)
			float r;
			float g;
			float b;
			float a;
			if (!GrahamVRMenuTheme.InCandyCane(x, y, 6f)) {
				if (!GrahamVRMenuTheme.InCandyCane(x, y, 7.3f)) {
					r = GrahamVRMenuTheme.Clear.r;
					g = GrahamVRMenuTheme.Clear.g;
					b = GrahamVRMenuTheme.Clear.b;
					a = GrahamVRMenuTheme.Clear.a;
				} else {
					r = 0.35f;
					g = 0.04f;
					b = 0.06f;
					a = 1f;
				}
			} else if (!((((x + y) / 10f - Mathf.Floor((x + y) / 10f)) < 0 ? 0 : ((x + y) / 10f - Mathf.Floor((x + y) / 10f) > 1f ? 1f : (x + y) / 10f - Mathf.Floor((x + y) / 10f))) < 0.5f)) {
				r = 1f;
				g = 0.97f;
				b = 0.95f;
				a = 1f;
			} else {
				r = 0.92f;
				g = 0.12f;
				b = 0.16f;
				a = 1f;
			}
			return new Color(r, g, b, a);
		}

		private static bool InCandyCane(float x, float y, float t)
		{
			// Rebuilt from native code (token 0x060014B1, RVA 0x30B6AC4)
			float num;
			bool flag;
			if (!(y <= 54f)) {
			} else if (!(y >= 10f)) {
			} else {
				if (Mathf.Abs(x + -48f) <= t) {
					flag = true;
					return flag;
				}
				num = Mathf.Abs(x + -48f);
			}
			if ((x + -48f) * (x + -48f) + (y + -10f) * (y + -10f) <= t * t || (x + -24f) * (x + -24f) + (y + -46f) * (y + -46f) <= t * t || !(!(y <= 54f) || !(y >= 46f) || !(Mathf.Abs(x + -24f) <= t)) || !(!(y >= 54f) || !(Mathf.Abs(Mathf.Sqrt((x + -36f) * (x + -36f) + (y + -54f) * (y + -54f)) + -12f) <= t))) {
				flag = true;
				return flag;
			}
			flag = false;
			return flag;
		}

		private static Color FireworkColour(float x, float y)
		{
			// Rebuilt from native code (token 0x060014B2, RVA 0x30B6C34)
			float num;
			int num2;
			float num3;
			float num4;
			float num5;
			float num6;
			float num7;
			float num8;
			float num9;
			if ((x + -48f) * (x + -48f) + (y + -48f) * (y + -48f) <= 9f) {
				num3 = (x + -48f) * (x + -48f) + (y + -48f) * (y + -48f);
				num5 = 1f;
				num6 = x + -48f;
			} else {
				float num10 = 0f;
				var local = 0;
				while (true) {
					var num11 = (float)local * 3.1415927f / 6f;
					var sinResult = Mathf.Sin(num11);
					num9 = Mathf.Cos(num11);
					num = num10;
					var num12 = ((local & 1) == 0 ? 42f : 34f);
					var local2 = local;
					num2 = 0;
					while (true) {
						num7 = (x - (num9 * (num12 + (float)num2 * -6f) + 48f)) * (x - (num9 * (num12 + (float)num2 * -6f) + 48f));
						num8 = (y - (sinResult * (num12 + (float)num2 * -6f) + 48f)) * (y - (sinResult * (num12 + (float)num2 * -6f) + 48f));
						if (num2 + 1 != 5) {
							num = (num7 + num8 <= ((float)num2 * -0.4f + 2.6f) * ((float)num2 * -0.4f + 2.6f) ? (num > ((float)num2 * -0.17f + 1f) ? num : (float)num2 * -0.17f + 1f) : num);
							num2++;
							continue;
						}
						break;
					}
					if (local2 + 1 != 12) {
						num10 = (num7 + num8 <= ((float)num2 * -0.4f + 2.6f) * ((float)num2 * -0.4f + 2.6f) ? (num > ((float)num2 * -0.17f + 1f) ? num : (float)num2 * -0.17f + 1f) : num);
						local = local2 + 1;
						continue;
					}
					break;
				}
				num3 = (num > ((float)num2 * -0.17f + 1f) ? num : (float)num2 * -0.17f + 1f);
				num4 = num7 + num8;
				num5 = (num7 + num8 <= ((float)num2 * -0.4f + 2.6f) * ((float)num2 * -0.4f + 2.6f) ? (num > ((float)num2 * -0.17f + 1f) ? num : (float)num2 * -0.17f + 1f) : num);
				num6 = ((float)num2 * -0.4f + 2.6f) * ((float)num2 * -0.4f + 2.6f);
			}
			return new Color(1f, 1f, 1f, num5);
		}

		private static Color IciclesColour(float x, float y)
		{
			// Rebuilt from native code (token 0x060014B3, RVA 0x30B6E08)
			if (y >= 56f) return new Color(0.9f, 0.96f, 1f, 0.95f);
			float[,] icicles = new float[,]
			{
				{ 12f, 7f, 14f },
				{ 32f, 6f, 26f },
				{ 52f, 7f, 20f }
			};
			for (int i = 0; i < 3; i++)
			{
				float tip = icicles[i, 2];
				if (tip > y) continue;
				float t = (y - tip) / (56f - tip);
				float half = icicles[i, 1] * t;
				float dx = x - icicles[i, 0];
				if (Mathf.Abs(dx) <= half)
				{
					Color ice = Color.Lerp(new Color(0.55f, 0.85f, 1f), new Color(0.95f, 0.98f, 1f), t);
					if (dx < -half * 0.4f && dx > -half * 0.7f) return WithAlpha(Color.Lerp(ice, Color.white, 0.6f), 0.98f);
					return WithAlpha(ice, 0.95f);
				}
			}
			return Clear;
		}

		private static Color SnowflakeColour(float x, float y)
		{
			// Rebuilt from native code (token 0x060014B4, RVA 0x30B7020)
			float num5;
			float num6;
			float num7;
			float num8;
			if ((x + -32f) * (x + -32f) + (y + -32f) * (y + -32f) <= 16f) {
				num5 = 1f;
				num6 = 1f;
				num7 = 1f;
				num8 = 1f;
				return new Color(num5, num6, num7, num8);
			}
			var local = 0;
			float num;
			int num2;
			int num3;
			int num4;
			float num9;
			while (true) {
				var num11 = (float)local * 3.1415927f / 3f + 1.5707964f;
				var sinResult = Mathf.Sin(num11);
				var local2 = Mathf.Cos(num11);
				var local3 = sinResult;
				if (GrahamVRMenuTheme.SegmentDistance(new Vector2(x, y), new Vector2(32f, 32f), new Vector2(local2 * 28f + 32f, local3 * 28f + 32f)) <= 1.8f) {
					num5 = 1f;
					num6 = 1f;
					num7 = 1f;
					num8 = 1f;
					return new Color(num5, num6, num7, num8);
				}
				var array = new float[2];
				var length = array.Length;
				array[0] = 0.4f;
				array[1] = 0.7f;
				if (length < 1) {
					num4 = local;
				} else {
					var num12 = (float)local * 3.1415927f / 3f + 1.5707964f;
					var local4 = local;
					var local5 = 0;
					var num13 = length & 0xFFFFFFFF;
					while (true) {
						var local6 = (array[local5] < 0.5f ? 9f : 7f);
						var array2 = new float[2];
						var num14 = array[local5];
						var length2 = array2.Length;
						array2[0] = -1f;
						array2[1] = 1f;
						if (length2 < 1) {
							num = num12;
							num2 = local4;
							num3 = local5;
						} else {
							var num15 = num12;
							var local7 = local4;
							var local8 = local5;
							var local9 = 0;
							var num16 = length2 & 0xFFFFFFFF;
							var num17 = num15 + array2[local9] * 3.1415927f * 0.25f;
							var sinResult2 = Mathf.Sin(num17);
							num9 = Mathf.Cos(num17);
							while (true) {
								if (GrahamVRMenuTheme.SegmentDistance(new Vector2(x, y), new Vector2(local2 * (num14 * 28f) + 32f, local3 * (num14 * 28f) + 32f), new Vector2(local2 * (num14 * 28f) + 32f + local6 * num9, local3 * (num14 * 28f) + 32f + local6 * sinResult2)) <= 1.53f) {
									num5 = 1f;
									num6 = 1f;
									num7 = 1f;
									num8 = 1f;
									return new Color(num5, num6, num7, num8);
								}
								if (local9 + 1 < (int)array2.Length) {
									local9++;
									num16 = array2.Length;
									var num18 = num15 + array2[local9] * 3.1415927f * 0.25f;
									sinResult2 = Mathf.Sin(num18);
									num9 = Mathf.Cos(num18);
									continue;
								}
								break;
							}
							num = num15;
							num2 = local7;
							num3 = local8;
						}
						if (num3 + 1 < (int)array.Length) {
							num12 = num;
							local4 = num2;
							local5 = num3 + 1;
							num13 = array.Length;
							continue;
						}
						break;
					}
					num4 = num2;
				}
				if (num4 + 1 != 6) {
					local = num4 + 1;
					continue;
				}
				break;
			}
			num5 = GrahamVRMenuTheme.Clear.r;
			num6 = GrahamVRMenuTheme.Clear.g;
			num7 = GrahamVRMenuTheme.Clear.b;
			num8 = GrahamVRMenuTheme.Clear.a;
			return new Color(num5, num6, num7, num8);
		}

		private static float SegmentDistance(Vector2 p, Vector2 a, Vector2 b)
		{
			// Rebuilt from native code (token 0x060014B5, RVA 0x30B7340)
			var local = (b.y - a.y) * ((((p.x - a.x) * (b.x - a.x) + (p.y - a.y) * (b.y - a.y)) / ((b.x - a.x) * (b.x - a.x) + (b.y - a.y) * (b.y - a.y))) < 0 ? 0 : (((p.x - a.x) * (b.x - a.x) + (p.y - a.y) * (b.y - a.y)) / ((b.x - a.x) * (b.x - a.x) + (b.y - a.y) * (b.y - a.y)) > 1f ? 1f : ((p.x - a.x) * (b.x - a.x) + (p.y - a.y) * (b.y - a.y)) / ((b.x - a.x) * (b.x - a.x) + (b.y - a.y) * (b.y - a.y))));
			var local2 = (b.x - a.x) * ((((p.x - a.x) * (b.x - a.x) + (p.y - a.y) * (b.y - a.y)) / ((b.x - a.x) * (b.x - a.x) + (b.y - a.y) * (b.y - a.y))) < 0 ? 0 : (((p.x - a.x) * (b.x - a.x) + (p.y - a.y) * (b.y - a.y)) / ((b.x - a.x) * (b.x - a.x) + (b.y - a.y) * (b.y - a.y)) > 1f ? 1f : ((p.x - a.x) * (b.x - a.x) + (p.y - a.y) * (b.y - a.y)) / ((b.x - a.x) * (b.x - a.x) + (b.y - a.y) * (b.y - a.y))));
			return Mathf.Sqrt((p.x - (a.x + local2)) * (p.x - (a.x + local2)) + (p.y - (a.y + local)) * (p.y - (a.y + local)));
		}

		private static bool InCircle(float x, float y, float cx, float cy, float r)
		{
			// Rebuilt from native code (token 0x060014B6, RVA 0x30B695C)
			return (x - cx) * (x - cx) + (y - cy) * (y - cy) <= r * r;
		}

		private static bool InStar(float x, float y, float cx, float cy, float outer, float inner)
		{
			// Rebuilt from native code (token 0x060014B7, RVA 0x30B67A8)
			Vector2[] points = new Vector2[10];
			for (int i = 0; i < 10; i++)
			{
				float angle = i * Mathf.PI / 5f + Mathf.PI / 2f;
				float r = i % 2 == 0 ? outer : inner;
				points[i] = new Vector2(cx + Mathf.Cos(angle) * r, cy + Mathf.Sin(angle) * r);
			}
			bool inside = false;
			for (int i = 0, j = points.Length - 1; i < points.Length; j = i++)
			{
				if ((points[i].y > y) != (points[j].y > y) && x < points[i].x + (y - points[i].y) * (points[j].x - points[i].x) / (points[j].y - points[i].y))
				{
					inside = !inside;
				}
			}
			return inside;
		}

		static GrahamVRMenuTheme()
		{
			// Rebuilt from native code (token 0x060014B8, RVA 0x30B7420)
			GrahamVRMenuTheme.Background = new Color(0f, 0f, 0f, 0.92f);
			GrahamVRMenuTheme.Cyan = new Color(1f, 1f, 1f, 1f);
			GrahamVRMenuTheme.CyanSoft = new Color(0.9019608f, 0.9019608f, 0.9019608f, 1f);
			GrahamVRMenuTheme.CyanDim = new Color(0.6039216f, 0.6039216f, 0.6039216f, 1f);
			GrahamVRMenuTheme.CyanFaint = new Color(0.41568628f, 0.41568628f, 0.41568628f, 1f);
			GrahamVRMenuTheme.CyanBright = new Color(1f, 1f, 1f, 1f);
			GrahamVRMenuTheme.Line.a = 0.16f;
			var b = GrahamVRMenuTheme.Cyan.b;
			GrahamVRMenuTheme.Line.r = GrahamVRMenuTheme.Cyan.r; GrahamVRMenuTheme.Line.g = GrahamVRMenuTheme.Cyan.g;
			GrahamVRMenuTheme.Line.b = b;
			GrahamVRMenuTheme.Error = new Color(0.91764706f, 0.41568628f, 0.47843137f, 1f);
			GrahamVRMenuTheme.Clear = new Color(0f, 0f, 0f, 0f);
		}
	}
}
