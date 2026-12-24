namespace GrahamVR.Admin
{
	internal static class GrahamAdminHalf
	{
		public static ushort FromFloat(float value)
		{
			// Rebuilt from native code (token 0x06000FB2, RVA 0x303C918)
			int num;
			int num2;
			if (value != 0) {
				if ((ulong)((System.BitConverter.SingleToInt32Bits(value) >> 23) & 0xFF) <= (ulong)112) {
					if ((ulong)((System.BitConverter.SingleToInt32Bits(value) >> 23) & 0xFF) <= (ulong)101) {
						num2 = (int)((uint)System.BitConverter.SingleToInt32Bits(value) >> 16) & 0x8000;
						return (ushort)num2;
					}
					num = (int)((uint)((System.BitConverter.SingleToInt32Bits(value) & 0x7FFFFF) | 0x800000) >> (126 - ((System.BitConverter.SingleToInt32Bits(value) >> 23) & 0xFF)));
				} else {
					if ((ulong)(((System.BitConverter.SingleToInt32Bits(value) >> 23) & 0xFF) - 112) >= (ulong)31) {
						return (ushort)(((int)((uint)System.BitConverter.SingleToInt32Bits(value) >> 16) & 0x8000) | 0x7BFF);
					}
					num = (int)((uint)(System.BitConverter.SingleToInt32Bits(value) & 0x7FFFFF) >> 13) | (((System.BitConverter.SingleToInt32Bits(value) >> 23) & 0xFF) - 112 << 10);
				}
				num2 = num | ((int)((uint)System.BitConverter.SingleToInt32Bits(value) >> 16) & 0x8000);
				return (ushort)num2;
			}
			return 0;
		}

		public static float ToFloat(ushort half)
		{
			// Rebuilt from native code (token 0x06000FB3, RVA 0x303CAD8)
			if (((half >> 10) & 0x1F) == 0) {
				if ((half & 0x3FF) == 0) {
					return 0;
				}
				return (((half << 16) & 0x80000000) == 0 ? (float)(uint)(half & 0x3FF) / 1024f * 6.1035156e-05f : -((float)(uint)(half & 0x3FF) / 1024f * 6.1035156e-05f));
			}
			return System.BitConverter.Int32BitsToSingle((int)((((half & 0x3FF) << 13) | (((half >> 10) & 0x1F) << 23)) + 0x38000000 | ((half << 16) & 0x80000000)));
		}
	}
}
