using System.Runtime.InteropServices;

namespace Smooth
{
	public static class HalfHelper
	{
		[StructLayout((LayoutKind)2)]
		private struct UIntFloat
		{
			[FieldOffset(0)]
			public uint UIntValue;

			[FieldOffset(0)]
			public float FloatValue;
		}

		private static uint[] mantissaTable;

		private static uint[] exponentTable;

		private static ushort[] offsetTable;

		private static ushort[] baseTable;

		private static sbyte[] shiftTable;

		private static UIntFloat floatToIntConverter;

		private static uint FloatToUInt(float v)
		{
			return 0u;
		}

		private static float UIntToFloat(uint v)
		{
			return 0f;
		}

		private static uint ConvertMantissa(int i)
		{
			return 0u;
		}

		private static uint[] GenerateMantissaTable()
		{
			return null;
		}

		private static uint[] GenerateExponentTable()
		{
			return null;
		}

		private static ushort[] GenerateOffsetTable()
		{
			return null;
		}

		private static ushort[] GenerateBaseTable()
		{
			return null;
		}

		private static sbyte[] GenerateShiftTable()
		{
			return null;
		}

		public static float HalfToSingle(Half half)
		{
			return 0f;
		}

		public static Half SingleToHalf(float single)
		{
			return default;
		}

		public static float Decompress(ushort compressedFloat)
		{
			return 0f;
		}

		public static ushort Compress(float uncompressedFloat)
		{
			return 0;
		}

		public static Half Negate(Half half)
		{
			return default;
		}

		public static Half Abs(Half half)
		{
			return default;
		}

		public static bool IsNaN(Half half)
		{
			return false;
		}

		public static bool IsInfinity(Half half)
		{
			return false;
		}

		public static bool IsPositiveInfinity(Half half)
		{
			return false;
		}

		public static bool IsNegativeInfinity(Half half)
		{
			return false;
		}
	}
}
