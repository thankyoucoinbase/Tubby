using UnityEngine;

namespace GrahamVR.Admin
{
	public static class GrahamVRAdminIcons
	{
		private static readonly Vector2[] Star5;

		public static GrahamAdminIcon ForTab(string tab)
		{
			// Rebuilt from native code (token 0x06001032, RVA 0x3045BB8)
			switch (tab)
			{
				case GrahamAdminTabs.Player:
					return GrahamAdminIcon.Person;
				case GrahamAdminTabs.Players:
					return GrahamAdminIcon.People;
				case GrahamAdminTabs.Movement:
					return GrahamAdminIcon.Movement;
				case GrahamAdminTabs.Style:
					return GrahamAdminIcon.Sparkle;
				case GrahamAdminTabs.Fun:
					return GrahamAdminIcon.Dice;
				case GrahamAdminTabs.World:
					return GrahamAdminIcon.Globe;
				case GrahamAdminTabs.Visuals:
					return GrahamAdminIcon.Eye;
				case GrahamAdminTabs.Network:
					return GrahamAdminIcon.Signal;
				case GrahamAdminTabs.Debug:
					return GrahamAdminIcon.Terminal;
				case GrahamAdminTabs.Experimental:
					return GrahamAdminIcon.Atom;
				case GrahamAdminTabs.Settings:
					return GrahamAdminIcon.Sliders;
				case GrahamAdminTabs.Favorites:
					return GrahamAdminIcon.Star;
				default:
					return GrahamAdminIcon.Dot;
			}
		}

		public static void Draw(GrahamVRAdminDrawList dl, GrahamAdminIcon icon, Vector2 c, float size, Color32 color)
		{
			// Rebuilt from native code (token 0x06001033, RVA 0x3044A9C)
			float num = default;
			float num2 = default;
			float num3 = default;
			float num4 = default;
			float num5 = default;
			Color32 color32 = default;
			float num6 = default;
			float num7 = default;
			float num8 = default;
			float num9 = default;
			float num10 = default;
			float num11 = default;
			float local = default;
			float local2 = default;
			float num12 = default;
			float num13 = default;
			float num14 = default;
			float num15 = default;
			float num16 = default;
			float num17 = default;
			float num18 = default;
			float num19 = default;
			float num20 = default;
			float num21 = default;
			float num22 = default;
			float num23 = default;
			float num24 = default;
			float num25 = default;
			Color32 color322 = default;
			float num26 = default;
			float x = default;
			float y = default;
			float num27 = default;
			float num28 = default;
			float num29 = default;
			var x_2 = c.x;
			if ((ulong)icon > (ulong)(24)) {
				num26 = size * 0.14f;
				x = c.x;
				y = c.y;
				num27 = num26;
				dl.Circle(new Vector2(x, y), num27, color); return;
			}
			var local3 = (size * 0.095f < 1.2f ? 1.2f : size * 0.095f);
			switch (icon) {
				case GrahamAdminIcon.Person:
					dl.Ring(new Vector2(c.x + 0, c.y - size * 0.2f), size * 0.18f, (size * 0.095f < 1.2f ? 1.2f : size * 0.095f), color);
					dl.RoundRectBorder(new Rect(c.x + size * -0.34f, c.y + size * 0.08f, size * 0.68f, size * 0.42f), size * 0.2f, (size * 0.095f < 1.2f ? 1.2f : size * 0.095f), color); return;
				case GrahamAdminIcon.People:
					dl.Ring(new Vector2(c.x + size * -0.14f, c.y - size * 0.18f), size * 0.15f, (size * 0.095f < 1.2f ? 1.2f : size * 0.095f), color);
					dl.RoundRectBorder(new Rect(c.x + size * -0.44f, c.y + size * 0.06f, size * 0.6f, size * 0.38f), size * 0.18f, (size * 0.095f < 1.2f ? 1.2f : size * 0.095f), color);
					var color323 = GrahamVRAdminDrawList.WithAlpha(color, 0.6f);
					dl.Ring(new Vector2(c.x + size * 0.24f, c.y - size * 0.24f), size * 0.12f, (size * 0.095f < 1.2f ? 1.2f : size * 0.095f), color323);
					num = c.x + size * 0.26f;
					num2 = c.y + size * 0.02f;
					num3 = c.x + size * 0.46f;
					num4 = size * 0.3f;
					num5 = (size * 0.095f < 1.2f ? 1.2f : size * 0.095f);
					color32 = color323;
					num21 = num;
					num22 = num2;
					num23 = num3;
					num24 = c.y + num4;
					num25 = num5;
					color322 = color32;
					dl.Capsule(new Vector2(num21, num22), new Vector2(num23, num24), num25, color322); return;
				case GrahamAdminIcon.Movement:
					GrahamVRAdminIcons.Chevron(dl, new Vector2(c.x + size * -0.14f, c.y + 0), size * 0.3f, (size * 0.095f < 1.2f ? 1.2f : size * 0.095f), color, 0);
					num12 = c.x + size * 0.16f;
					num13 = c.y + 0;
					num14 = size * 0.3f;
					num15 = 0;
					GrahamVRAdminIcons.Chevron(dl, new Vector2(num12, num13), num14, (size * 0.095f < 1.2f ? 1.2f : size * 0.095f), color, num15); return;
				case GrahamAdminIcon.Sparkle:
					GrahamVRAdminIcons.Sparkle(dl, new Vector2(c.x + size * -0.06f, c.y + size * 0.04f), size * 0.42f, color);
					GrahamVRAdminIcons.Sparkle(dl, new Vector2(c.x + size * 0.3f, c.y - size * 0.3f), size * 0.16f, color); return;
				case GrahamAdminIcon.Dice:
					dl.RoundRectBorder(new Rect(c.x - size * 0.4f, c.y - size * 0.4f, size * 0.8f, size * 0.8f), size * 0.18f, (size * 0.095f < 1.2f ? 1.2f : size * 0.095f), color);
					dl.Circle(new Vector2(c.x + size * -0.17f, c.y + size * -0.17f), size * 0.07f, color);
					dl.Circle(c, size * 0.07f, color);
					x = c.x + size * 0.17f;
					y = c.y + size * 0.17f;
					num27 = size * 0.07f;
					dl.Circle(new Vector2(x, y), num27, color); return;
				case GrahamAdminIcon.Globe:
					dl.Ring(c, size * 0.42f, (size * 0.095f < 1.2f ? 1.2f : size * 0.095f), color);
					dl.RoundRectBorder(new Rect(c.x - size * 0.17f, c.y - size * 0.42f, size * 0.34f, size * 0.84f), size * 0.17f, (size * 0.095f < 1.2f ? 1.2f : size * 0.095f), color);
					num6 = c.x - size * 0.4f;
					num7 = c.y + 0;
					num8 = size * 0.4f;
					break;
				case GrahamAdminIcon.Eye:
					dl.RoundRectBorder(new Rect(c.x + size * -0.46f, c.y - size * 0.26f, size * 0.92f, size * 0.52f), size * 0.26f, (size * 0.095f < 1.2f ? 1.2f : size * 0.095f), color);
					num26 = size * 0.12f;
					x = c.x;
					y = c.y;
					num27 = num26;
					dl.Circle(new Vector2(x, y), num27, color); return;
				case GrahamAdminIcon.Signal:
					for (int local4 = 0; local4 < 3; local4++) {
						dl.RoundRect(new Rect(c.x + size * -0.3f + (float)local4 * size * 0.3f - size * 0.08f, c.y + size * 0.4f - ((float)local4 * 0.26f + 0.3f) * size, size * 0.16f, ((float)local4 * 0.26f + 0.3f) * size), size * 0.06f, color);
					}
					return;
				case GrahamAdminIcon.Terminal:
					dl.RoundRectBorder(new Rect(c.x + size * -0.44f, c.y + size * -0.36f, size * 0.88f, size * 0.72f), size * 0.14f, (size * 0.095f < 1.2f ? 1.2f : size * 0.095f), color);
					GrahamVRAdminIcons.Chevron(dl, new Vector2(c.x + size * -0.16f, c.y + 0), size * 0.2f, (size * 0.095f < 1.2f ? 1.2f : size * 0.095f), color, 0);
					num6 = c.x + size * 0.04f;
					num7 = c.y + size * 0.14f;
					num8 = size * 0.24f;
					break;
				case GrahamAdminIcon.Atom:
					for (int local5 = 0; local5 < 3; local5++) {
						dl.RotatedBox(c, new Vector2(size * 0.46f, size * 0.17f), (float)local5 * 3.1415927f / 3f, size * 0.17f, (size * 0.095f < 1.2f ? 1.2f : size * 0.095f) * 0.9f, color);
					}
					x = c.x;
					y = c.y;
					num27 = size * 0.08f;
					dl.Circle(new Vector2(x, y), num27, color); return;
				case GrahamAdminIcon.Sliders:
					num28 = c.x + size * 0.42f;
					var num30 = (size * 0.095f < 1.2f ? 1.2f : size * 0.095f);
					var local6 = -1;
					while (true) {
						dl.Capsule(new Vector2(c.x - size * 0.42f, c.y + (float)local6 * size * 0.3f), new Vector2(num28, c.y + (float)local6 * size * 0.3f), num30, color);
						dl.Circle(new Vector2(c.x + ((ulong)(local6 + 1) >= (ulong)0 ? -0.16f : (local6 == 0 ? 0.2f : -0.04f)) * size, c.y + (float)local6 * size * 0.3f), size * 0.12f, color);
						if (local6 + 1 != 2) {
							num30 = local3; local6 = local6 + 1;
							continue;
						}
						break;
					}
					return;
				case GrahamAdminIcon.Star:
					GrahamVRAdminIcons.Star(dl, c, size * 0.48f, color); return;
				case GrahamAdminIcon.Search:
					dl.Ring(new Vector2(c.x + size * -0.08f, c.y + size * -0.08f), size * 0.3f, (size * 0.095f < 1.2f ? 1.2f : size * 0.095f), color);
					num = c.x + size * 0.16f;
					num2 = c.y + size * 0.16f;
					num3 = c.x + size * 0.4f;
					num4 = size * 0.4f;
					num5 = (size * 0.095f < 1.2f ? 1.2f : size * 0.095f) * 1.15f;
					color32 = color;
					num21 = num;
					num22 = num2;
					num23 = num3;
					num24 = c.y + num4;
					num25 = num5;
					color322 = color32;
					dl.Capsule(new Vector2(num21, num22), new Vector2(num23, num24), num25, color322); return;
				case GrahamAdminIcon.Bell:
					dl.RoundRectBorder(new Rect(c.x + size * -0.3f, c.y + size * -0.38f, size * 0.6f, size * 0.66f), size * 0.28f, (size * 0.095f < 1.2f ? 1.2f : size * 0.095f), color);
					dl.Capsule(new Vector2(c.x - size * 0.42f, c.y + size * 0.26f), new Vector2(c.x + size * 0.42f, c.y + size * 0.26f), (size * 0.095f < 1.2f ? 1.2f : size * 0.095f), color);
					x = c.x + 0;
					y = c.y + size * 0.42f;
					num27 = size * 0.09f;
					dl.Circle(new Vector2(x, y), num27, color); return;
				case GrahamAdminIcon.Gear:
					dl.Ring(c, size * 0.25f, (size * 0.095f < 1.2f ? 1.2f : size * 0.095f) * 1.1f, color);
					for (int local7 = 0; local7 < 8; local7++) {
						var num31 = (float)local7 * 3.1415927f * 0.25f;
						var sinResult = Mathf.Sin(num31); num29 = Mathf.Cos(num31);
						dl.RotatedBox(new Vector2(x_2 + num29 * size * 0.36f, c.y + sinResult * size * 0.36f), new Vector2(size * 0.08f, size * 0.07f), (float)local7 * 3.1415927f * 0.25f, size * 0.03f, 0, color);
					}
					return;
				case GrahamAdminIcon.Close:
					dl.Capsule(new Vector2(c.x + size * -0.3f, c.y + size * -0.3f), new Vector2(c.x + size * 0.3f, c.y + size * 0.3f), (size * 0.095f < 1.2f ? 1.2f : size * 0.095f) * 1.1f, color);
					num16 = c.x + size * -0.3f;
					num17 = c.y + size * 0.3f;
					num18 = (size * 0.095f < 1.2f ? 1.2f : size * 0.095f) * 1.1f;
					num19 = c.x + size * 0.3f;
					num20 = c.y + size * -0.3f;
					num21 = num16;
					num22 = num17;
					num23 = num19;
					num24 = num20;
					num25 = num18;
					color322 = color;
					dl.Capsule(new Vector2(num21, num22), new Vector2(num23, num24), num25, color322); return;
				case GrahamAdminIcon.Info:
					dl.Ring(c, size * 0.44f, (size * 0.095f < 1.2f ? 1.2f : size * 0.095f), color);
					dl.Circle(new Vector2(c.x + 0, c.y + size * -0.19f), size * 0.065f, color);
					num21 = c.x + 0;
					num22 = c.y + size * -0.02f;
					num23 = c.x + 0;
					num24 = c.y + size * 0.22f;
					num25 = (size * 0.095f < 1.2f ? 1.2f : size * 0.095f) * 1.05f;
					color322 = color;
					dl.Capsule(new Vector2(num21, num22), new Vector2(num23, num24), num25, color322); return;
				case GrahamAdminIcon.Dots:
					dl.Circle(new Vector2(c.x - size * 0.3f, c.y + 0), size * 0.075f, color);
					dl.Circle(c, size * 0.075f, color);
					x = c.x + size * 0.3f;
					y = c.y + 0;
					num27 = size * 0.075f;
					dl.Circle(new Vector2(x, y), num27, color); return;
				case GrahamAdminIcon.ChevronDown:
					local = 0.34f;
					local2 = 1.5707964f;
					num12 = c.x;
					num13 = c.y;
					num14 = size * local;
					num15 = local2;
					GrahamVRAdminIcons.Chevron(dl, new Vector2(num12, num13), num14, (size * 0.095f < 1.2f ? 1.2f : size * 0.095f), color, num15); return;
				case GrahamAdminIcon.ChevronRight:
					local = 0.3f;
					local2 = 0;
					num12 = c.x;
					num13 = c.y;
					num14 = size * local;
					num15 = local2;
					GrahamVRAdminIcons.Chevron(dl, new Vector2(num12, num13), num14, (size * 0.095f < 1.2f ? 1.2f : size * 0.095f), color, num15); return;
				case GrahamAdminIcon.Check:
					dl.Capsule(new Vector2(c.x + size * -0.32f, c.y + size * 0.02f), new Vector2(c.x + size * -0.1f, c.y + size * 0.24f), (size * 0.095f < 1.2f ? 1.2f : size * 0.095f) * 1.2f, color);
					num16 = c.x + size * -0.1f;
					num17 = c.y + size * 0.24f;
					num18 = (size * 0.095f < 1.2f ? 1.2f : size * 0.095f) * 1.2f;
					num19 = c.x + size * 0.34f;
					num20 = c.y - size * 0.24f;
					num21 = num16;
					num22 = num17;
					num23 = num19;
					num24 = num20;
					num25 = num18;
					color322 = color;
					dl.Capsule(new Vector2(num21, num22), new Vector2(num23, num24), num25, color322); return;
				case GrahamAdminIcon.Grid:
					var num32 = (size * 0.095f < 1.2f ? 1.2f : size * 0.095f);
					var local8 = 0;
					while (true) {
						dl.RoundRectBorder(new Rect(c.x + ((local8 & 1) == 0 ? -0.4f : 0.06f) * size, c.y + ((ulong)local8 < (ulong)2 ? -0.4f : 0.06f) * size, size * 0.34f, size * 0.34f), size * 0.08f, num32, color);
						if (local8 + 1 != 4) {
							num32 = local3; local8 = local8 + 1;
							continue;
						}
						break;
					}
					return;
				case GrahamAdminIcon.Code:
					num28 = c.y;
					GrahamVRAdminIcons.Chevron(dl, new Vector2(c.x - size * 0.3f, c.y + 0), size * 0.24f, (size * 0.095f < 1.2f ? 1.2f : size * 0.095f) * 1.2f, color, 3.1415927f);
					GrahamVRAdminIcons.Chevron(dl, new Vector2(c.x + size * 0.3f, c.y + 0), size * 0.24f, (size * 0.095f < 1.2f ? 1.2f : size * 0.095f) * 1.2f, color, 0);
					num16 = c.x + size * 0.08f;
					num17 = num28 - size * 0.34f;
					num18 = (size * 0.095f < 1.2f ? 1.2f : size * 0.095f) * 1.2f;
					num19 = c.x - size * 0.08f;
					num20 = num28 + size * 0.34f;
					num21 = num16;
					num22 = num17;
					num23 = num19;
					num24 = num20;
					num25 = num18;
					color322 = color;
					dl.Capsule(new Vector2(num21, num22), new Vector2(num23, num24), num25, color322); return;
				case GrahamAdminIcon.Trash:
					dl.RoundRectBorder(new Rect(c.x + size * -0.28f, c.y + size * -0.22f, size * 0.56f, size * 0.64f), size * 0.1f, (size * 0.095f < 1.2f ? 1.2f : size * 0.095f), color);
					dl.Capsule(new Vector2(c.x - size * 0.4f, c.y + size * -0.3f), new Vector2(c.x + size * 0.4f, c.y + size * -0.3f), (size * 0.095f < 1.2f ? 1.2f : size * 0.095f), color);
					num9 = c.x - size * 0.1f;
					num10 = c.y + size * -0.42f;
					num11 = c.x + size * 0.1f;
					num16 = num9;
					num17 = num10;
					num18 = (size * 0.095f < 1.2f ? 1.2f : size * 0.095f);
					num19 = num11;
					num20 = num10;
					num21 = num16;
					num22 = num17;
					num23 = num19;
					num24 = num20;
					num25 = num18;
					color322 = color;
					dl.Capsule(new Vector2(num21, num22), new Vector2(num23, num24), num25, color322); return;
				default:
					return;
			}
			num9 = num6;
			num10 = num7;
			num11 = c.x + num8;
			num16 = num9;
			num17 = num10;
			num18 = (size * 0.095f < 1.2f ? 1.2f : size * 0.095f);
			num19 = num11;
			num20 = num10;
			num21 = num16;
			num22 = num17;
			num23 = num19;
			num24 = num20;
			num25 = num18;
			color322 = color;
			dl.Capsule(new Vector2(num21, num22), new Vector2(num23, num24), num25, color322);
		}

		public static void Chevron(GrahamVRAdminDrawList dl, Vector2 c, float size, float width, Color32 color, float angle)
		{
			// Rebuilt from native code (token 0x06001034, RVA 0x3045F24)
			var sinResult = Mathf.Sin(angle);
			float num = Mathf.Cos(angle);
			var local = c.y + (size * 0.7f * num + size * -0.35f * sinResult);
			var local2 = c.x + (size * -0.35f * num - size * 0.7f * sinResult);
			var local3 = c.y + (num * 0 + size * 0.35f * sinResult);
			var local4 = c.x + (size * 0.35f * num - sinResult * 0);
			dl.Capsule(new Vector2(c.x + (size * -0.35f * num - size * -0.7f * sinResult), c.y + (size * -0.7f * num + size * -0.35f * sinResult)), new Vector2(local4, local3), width, color);
			dl.Capsule(new Vector2(local2, local), new Vector2(local4, local3), width, color);
		}

		private static Vector2 Rotate(Vector2 v, float cos, float sin)
		{
			// Rebuilt from native code (token 0x06001035, RVA 0x3046480)
			return new Vector2(v.x * cos - v.y * sin, v.y * cos + v.x * sin);
		}

		private static void Sparkle(GrahamVRAdminDrawList dl, Vector2 c, float r, Color32 color)
		{
			// Rebuilt from native code (token 0x06001036, RVA 0x3046090)
			dl.TriangleAA(c, new Vector2(c.x + 0, c.y - r), new Vector2(c.x + r * 0.26f, c.y - r * 0.26f), color, false, true, false);
			dl.TriangleAA(c, new Vector2(c.x + r * 0.26f, c.y - r * 0.26f), new Vector2(c.x + r, c.y + 0), color, false, true, false);
			dl.TriangleAA(c, new Vector2(c.x + r, c.y + 0), new Vector2(c.x + r * 0.26f, c.y + r * 0.26f), color, false, true, false);
			dl.TriangleAA(c, new Vector2(c.x + r * 0.26f, c.y + r * 0.26f), new Vector2(c.x + 0, c.y + r), color, false, true, false);
			dl.TriangleAA(c, new Vector2(c.x + 0, c.y + r), new Vector2(c.x - r * 0.26f, c.y + r * 0.26f), color, false, true, false);
			dl.TriangleAA(c, new Vector2(c.x - r * 0.26f, c.y + r * 0.26f), new Vector2(c.x - r, c.y + 0), color, false, true, false);
			dl.TriangleAA(c, new Vector2(c.x - r, c.y + 0), new Vector2(c.x - r * 0.26f, c.y - r * 0.26f), color, false, true, false);
			dl.TriangleAA(c, new Vector2(c.x - r * 0.26f, c.y - r * 0.26f), new Vector2(c.x + 0, c.y - r), color, false, true, false);
		}

		public static void Star(GrahamVRAdminDrawList dl, Vector2 c, float r, Color32 color)
		{
			// Rebuilt from native code (token 0x06001037, RVA 0x30462C4)
			float num;
			var local = 0;
			var local2 = 0;
			while (true) {
				var num2 = (float)local2 * 3.1415927f / 5f + -1.5707964f;
				var sinResult = Mathf.Sin(num2);
				num = Mathf.Cos(num2);
				GrahamVRAdminIcons.Star5[local / 8].x = c.x + ((local2 & 1) == 0 ? r : r * 0.45f) * num;
				GrahamVRAdminIcons.Star5[local / 8].y = c.y + ((local2 & 1) == 0 ? r : r * 0.45f) * sinResult;
				if (local2 + 1 != 10) {
					local += 8;
					local2++;
					continue;
				}
				break;
			}
			var local3 = 0;
			var local4 = 0;
			while (true) {
				dl.TriangleAA(c, new Vector2(GrahamVRAdminIcons.Star5[local3 / 8].x, GrahamVRAdminIcons.Star5[local3 / 8].y), GrahamVRAdminIcons.Star5[(int)(local4 == 9 ? 0 : local4 + 1)], color, false, true, false);
				if (local4 + 1 != 10) {
					local3 += 8;
					local4++;
					continue;
				}
				break;
			}
		}

		static GrahamVRAdminIcons()
		{
			// Rebuilt from native code (token 0x06001038, RVA 0x304649C)
			GrahamVRAdminIcons.Star5 = new Vector2[10];
		}
	}
}
