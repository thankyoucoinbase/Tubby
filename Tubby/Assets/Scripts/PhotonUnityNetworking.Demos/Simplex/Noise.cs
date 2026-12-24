namespace Simplex
{
	public class Noise
	{
		private static int seed;

		private static byte[] perm;

		private static readonly byte[] permOriginal;

		public static int Seed
		{
			get
			{
				// Rebuilt from native code (token 0x06000019, RVA 0x5764EC8)
				return Noise.seed;
			}
			set
			{
				// Rebuilt from native code (token 0x0600001A, RVA 0x5764F20)
				if (value == 0) {
					Noise.perm = new byte[Noise.permOriginal.Length];
					Noise.permOriginal.CopyTo(Noise.perm, 0); return;
				}
				Noise.perm = new byte[0x200];
				new System.Random(value).NextBytes(Noise.perm);
			}
		}

		public static float[] Calc1D(int width, float scale)
		{
			// Rebuilt from native code (token 0x06000012, RVA 0x5763D08)
			var array = new float[width];
			for (int local = 0; local < width; local++) {
				array[local] = Noise.Generate((float)local * scale) * 128f + 128f;
			}
			return array;
		}

		public static float[,] Calc2D(int width, int height, float scale)
		{
			return null;
		}

		public static float[,,] Calc3D(int width, int height, int length, float scale)
		{
			return null;
		}

		public static float CalcPixel1D(int x, float scale)
		{
			// Rebuilt from native code (token 0x06000015, RVA 0x5764C3C)
			return Noise.Generate((float)x * scale) * 128f + 128f;
		}

		public static float CalcPixel2D(int x, int y, float scale)
		{
			// Rebuilt from native code (token 0x06000016, RVA 0x5764CB0)
			return Noise.Generate((float)x * scale, (float)y * scale) * 128f + 128f;
		}

		public static float CalcPixel3D(int x, int y, int z, float scale)
		{
			// Rebuilt from native code (token 0x06000017, RVA 0x5764D38)
			return Noise.Generate((float)x * scale, (float)y * scale, (float)z * scale) * 128f + 128f;
		}

		static Noise()
		{
			// Rebuilt from native code (token 0x06000018, RVA 0x5764DCC)
			Noise.seed = 0;
			var array = new byte[] { 0x97, 160, 0x89, 91, 90, 15, 0x83, 13, 0xC9, 95, 96, 53, 0xC2, 0xE9, 7, 0xE1, 140, 36, 103, 30, 69, 0x8E, 8, 99, 37, 240, 21, 10, 23, 190, 6, 0x94, 0xF7, 120, 0xEA, 75, 0, 26, 0xC5, 62, 94, 0xFC, 0xDB, 0xCB, 117, 35, 11, 32, 57, 0xB1, 33, 88, 0xED, 0x95, 56, 87, 0xAE, 20, 125, 0x88, 0xAB, 0xA8, 68, 0xAF, 74, 0xA5, 71, 0x86, 0x8B, 48, 27, 0xA6, 77, 0x92, 0x9E, 0xE7, 83, 111, 0xE5, 122, 60, 0xD3, 0x85, 230, 220, 105, 92, 41, 55, 46, 0xF5, 40, 0xF4, 102, 0x8F, 54, 65, 25, 63, 0xA1, 1, 0xD8, 80, 73, 0xD1, 76, 0x84, 0xBB, 0xD0, 89, 18, 0xA9, 200, 0xC4, 0x87, 130, 116, 0xBC, 0x9F, 86, 0xA4, 100, 109, 0xC6, 0xAD, 0xBA, 3, 64, 52, 0xD9, 0xE2, 250, 124, 123, 5, 0xCA, 38, 0x93, 118, 126, 0xFF, 82, 85, 0xD4, 0xCF, 0xCE, 59, 0xE3, 47, 16, 58, 17, 0xB6, 0xBD, 28, 42, 0xDF, 0xB7, 170, 0xD5, 119, 0xF8, 0x98, 2, 44, 0x9A, 0xA3, 70, 0xDD, 0x99, 101, 0x9B, 0xA7, 43, 0xAC, 9, 0x81, 22, 39, 0xFD, 19, 98, 108, 110, 79, 113, 0xE0, 0xE8, 0xB2, 0xB9, 112, 104, 0xDA, 0xF6, 97, 0xE4, 0xFB, 34, 0xF2, 0xC1, 0xEE, 210, 0x90, 12, 0xBF, 0xB3, 0xA2, 0xF1, 81, 51, 0x91, 0xEB, 0xF9, 14, 0xEF, 107, 49, 0xC0, 0xD6, 31, 0xB5, 0xC7, 106, 0x9D, 0xB8, 84, 0xCC, 0xB0, 115, 121, 50, 45, 127, 4, 150, 0xFE, 0x8A, 0xEC, 0xCD, 93, 0xDE, 114, 67, 29, 24, 72, 0xF3, 0x8D, 0x80, 0xC3, 78, 66, 0xD7, 61, 0x9C, 180, 0x97, 160, 0x89, 91, 90, 15, 0x83, 13, 0xC9, 95, 96, 53, 0xC2, 0xE9, 7, 0xE1, 140, 36, 103, 30, 69, 0x8E, 8, 99, 37, 240, 21, 10, 23, 190, 6, 0x94, 0xF7, 120, 0xEA, 75, 0, 26, 0xC5, 62, 94, 0xFC, 0xDB, 0xCB, 117, 35, 11, 32, 57, 0xB1, 33, 88, 0xED, 0x95, 56, 87, 0xAE, 20, 125, 0x88, 0xAB, 0xA8, 68, 0xAF, 74, 0xA5, 71, 0x86, 0x8B, 48, 27, 0xA6, 77, 0x92, 0x9E, 0xE7, 83, 111, 0xE5, 122, 60, 0xD3, 0x85, 230, 220, 105, 92, 41, 55, 46, 0xF5, 40, 0xF4, 102, 0x8F, 54, 65, 25, 63, 0xA1, 1, 0xD8, 80, 73, 0xD1, 76, 0x84, 0xBB, 0xD0, 89, 18, 0xA9, 200, 0xC4, 0x87, 130, 116, 0xBC, 0x9F, 86, 0xA4, 100, 109, 0xC6, 0xAD, 0xBA, 3, 64, 52, 0xD9, 0xE2, 250, 124, 123, 5, 0xCA, 38, 0x93, 118, 126, 0xFF, 82, 85, 0xD4, 0xCF, 0xCE, 59, 0xE3, 47, 16, 58, 17, 0xB6, 0xBD, 28, 42, 0xDF, 0xB7, 170, 0xD5, 119, 0xF8, 0x98, 2, 44, 0x9A, 0xA3, 70, 0xDD, 0x99, 101, 0x9B, 0xA7, 43, 0xAC, 9, 0x81, 22, 39, 0xFD, 19, 98, 108, 110, 79, 113, 0xE0, 0xE8, 0xB2, 0xB9, 112, 104, 0xDA, 0xF6, 97, 0xE4, 0xFB, 34, 0xF2, 0xC1, 0xEE, 210, 0x90, 12, 0xBF, 0xB3, 0xA2, 0xF1, 81, 51, 0x91, 0xEB, 0xF9, 14, 0xEF, 107, 49, 0xC0, 0xD6, 31, 0xB5, 0xC7, 106, 0x9D, 0xB8, 84, 0xCC, 0xB0, 115, 121, 50, 45, 127, 4, 150, 0xFE, 0x8A, 0xEC, 0xCD, 93, 0xDE, 114, 67, 29, 24, 72, 0xF3, 0x8D, 0x80, 0xC3, 78, 66, 0xD7, 61, 0x9C, 180 };
			Noise.permOriginal = array;
			Noise.perm = new byte[Noise.permOriginal.Length];
			Noise.permOriginal.CopyTo(Noise.perm, 0);
		}

		internal static float Generate(float x)
		{
			return 0f;
		}

		internal static float Generate(float x, float y)
		{
			return 0f;
		}

		internal static float Generate(float x, float y, float z)
		{
			return 0f;
		}

		private static int FastFloor(float x)
		{
			// Rebuilt from native code (token 0x0600001E, RVA 0x5765074)
			return (x > 0 ? (x == float.PositiveInfinity ? -0x80000000 : (int)x) : (x == float.PositiveInfinity ? 0x7FFFFFFF : (int)x - 1));
		}

		private static int Mod(int x, int m)
		{
			// Rebuilt from native code (token 0x0600001F, RVA 0x57650C8)
			return (m & (x - x / m * m >> 31)) + (x - x / m * m);
		}

		private static float grad(int hash, float x)
		{
			// Rebuilt from native code (token 0x06000020, RVA 0x57650A4)
			return ((hash & 8) == 0 ? (float)(hash & 7) + 1f : -((float)(hash & 7) + 1f)) * x;
		}

		private static float grad(int hash, float x, float y)
		{
			// Rebuilt from native code (token 0x06000021, RVA 0x57650DC)
			return ((hash & 1) == 0 ? ((hash & 4) == 0 ? x : y) : -((hash & 4) == 0 ? x : y)) + ((hash & 4) == 0 ? y : x) * ((hash & 2) == 0 ? 2f : -2f);
		}

		private static float grad(int hash, float x, float y, float z)
		{
			// Rebuilt from native code (token 0x06000022, RVA 0x5765110)
			return ((hash & 1) == 0 ? ((ulong)(hash & 0xF) < (ulong)8 ? x : y) : -((ulong)(hash & 0xF) < (ulong)8 ? x : y)) + ((hash & 2) == 0 ? ((ulong)(hash & 0xF) < (ulong)4 ? y : (((hash & 0xF) | 2) == 14 ? x : z)) : -((ulong)(hash & 0xF) < (ulong)4 ? y : (((hash & 0xF) | 2) == 14 ? x : z)));
		}

		private static float grad(int hash, float x, float y, float z, float t)
		{
			// Rebuilt from native code (token 0x06000023, RVA 0x5765150)
			return ((hash & 1) == 0 ? ((ulong)(hash & 0x1F) < (ulong)24 ? x : y) : -((ulong)(hash & 0x1F) < (ulong)24 ? x : y)) + ((hash & 2) == 0 ? ((hash & 0x10) == 0 ? y : z) : -((hash & 0x10) == 0 ? y : z)) + ((hash & 4) == 0 ? ((hash & 0x18) == 0 ? z : t) : -((hash & 0x18) == 0 ? z : t));
		}
	}
}
