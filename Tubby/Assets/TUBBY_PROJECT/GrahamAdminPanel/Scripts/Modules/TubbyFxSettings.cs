using System;

namespace GrahamVR.Admin.Modules
{
	public struct TubbyFxSettings : IEquatable<TubbyFxSettings>
	{
		public const int Version = 1;

		public const int ModeOff = 0;

		public const int ModeWireframe = 1;

		public const int ModeHologram = 2;

		public const int ModeNeon = 3;

		public const int PaletteSingle = 7;

		public int mode;

		public int palette;

		public int hue;

		public int speed;

		public int spread;

		public int width;

		public int brightness;

		public int glow;

		public int rim;

		public int trails;

		public int trailLength;

		public int trailWidth;

		public static TubbyFxSettings Default
		{
			get
			{
				// Rebuilt from native code (token 0x0600128C, RVA 0x3086FD0)
				TubbyFxSettings result = new TubbyFxSettings { mode = 0, palette = 0, hue = 280, speed = 100, spread = 100, width = 15, brightness = 100, glow = 100, rim = 100, trails = 0, trailLength = 60, trailWidth = 4 };
				return result;
			}
		}

		public bool Active
		{
			get
			{
				// Rebuilt from native code (token 0x0600128D, RVA 0x3086FF4)
				if (mode == 0) {
					return trails != 0;
				}
				return true;
			}
		}

		public int[] Pack()
		{
			// Rebuilt from native code (token 0x0600128E, RVA 0x3087014)
			return new int[] { 1, mode, palette, hue, speed, spread, width, brightness, glow, rim, trails, trailLength, trailWidth };
		}

		public static bool TryUnpack(object value, out TubbyFxSettings s)
		{
			// Rebuilt from native code (token 0x0600128F, RVA 0x308713C)
			s = new TubbyFxSettings { mode = 0, palette = 0, hue = 280, speed = 100, spread = 100, width = 15, brightness = 100, glow = 100, rim = 100, trails = 0, trailLength = 60, trailWidth = 4 };
			var array = value as int[];
			bool flag;
			if (array == null) {
				flag = false;
			} else if (array.Length < 13 || array[0] != 1) {
				flag = false;
			} else {
				s = new TubbyFxSettings { mode = System.Math.Max((int)System.Math.Min(array[1], 3), 0), palette = System.Math.Max((int)System.Math.Min(array[2], 7), 0), hue = System.Math.Max((int)System.Math.Min(array[3], 360), 0), speed = System.Math.Max((int)System.Math.Min(array[4], 300), 0), spread = (System.Math.Min(array[5], 400) > 10 ? System.Math.Min(array[5], 400) : 10), width = (System.Math.Min(array[6], 50) > 5 ? System.Math.Min(array[6], 50) : 5), brightness = (System.Math.Min(array[7], 300) > 20 ? System.Math.Min(array[7], 300) : 20), glow = System.Math.Max((int)System.Math.Min(array[8], 300), 0), rim = System.Math.Max((int)System.Math.Min(array[9], 300), 0), trails = (array[10] != 0 ? 1 : 0), trailLength = (System.Math.Min(array[11], 200) > 10 ? System.Math.Min(array[11], 200) : 10), trailWidth = (System.Math.Min(array[12], 12) > 1 ? System.Math.Min(array[12], 12) : 1) };
				flag = true;
			}
			return flag;
		}

		public string ToPrefs()
		{
			// Rebuilt from native code (token 0x06001290, RVA 0x3087308)
			var array = Pack();
			return String.Join(",", System.Array.ConvertAll<int, string>(array, v => v.ToString()));
		}

		public static TubbyFxSettings FromPrefs(string text)
		{
			// Rebuilt from native code (token 0x06001291, RVA 0x3087444)
			TubbyFxSettings s = Default;
			if (!string.IsNullOrEmpty(text))
			{
				string[] parts = text.Split(',');
				int[] values = new int[parts.Length];
				for (int i = 0; i < parts.Length; i++)
				{
					int.TryParse(parts[i], out values[i]);
				}
				TryUnpack(values, out s);
			}
			return s;
		}

		public bool Equals(TubbyFxSettings o)
		{
			// Rebuilt from native code (token 0x06001292, RVA 0x308758C)
			if (mode != o.mode || palette != o.palette || hue != o.hue || speed != o.speed || spread != o.spread || width != o.width || brightness != o.brightness || glow != o.glow || rim != o.rim || trails != o.trails || trailLength != o.trailLength) {
				return false;
			}
			return trailWidth == o.trailWidth;
		}

		public override bool Equals(object obj)
		{
			// Rebuilt from native code (token 0x06001293, RVA 0x3087658)
			if (obj is TubbyFxSettings o)
			{
				return Equals(o);
			}
			return false;
		}

		public override int GetHashCode()
		{
			// Rebuilt from native code (token 0x06001294, RVA 0x30876E8)
			return palette + (palette << 4) - mode + (mode << 5) + speed - glow + (glow << 3) + trails;
		}
	}
}
