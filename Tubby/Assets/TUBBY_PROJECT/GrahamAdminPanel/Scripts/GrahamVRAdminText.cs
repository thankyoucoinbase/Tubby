using System;
using UnityEngine;

namespace GrahamVR.Admin
{
	public sealed class GrahamVRAdminText
	{
		private static readonly long[] Pow10;

		private char[] chars;

		internal int length;

		public int Length
		{
			get
			{
				// Rebuilt from native code (token 0x06001106, RVA 0x306BF78)
				return length;
			}
		}

		internal char[] Chars
		{
			get
			{
				// Rebuilt from native code (token 0x06001107, RVA 0x306BF80)
				return chars;
			}
		}

		public GrahamVRAdminText(int capacity = 128)
		{
			// Rebuilt from native code (token 0x06001105, RVA 0x306BED0)
			chars = new char[System.Math.Max(16, capacity)];
		}

		public GrahamVRAdminText Clear()
		{
			// Rebuilt from native code (token 0x06001108, RVA 0x306BF88)
			length = 0;
			return this;
		}

		public GrahamVRAdminText Append(string value)
		{
			// Rebuilt from native code (token 0x06001109, RVA 0x306BF90)
			if (value != null) {
				Reserve(value.Length);
				value.CopyTo(0, chars, length, value.Length);
				length = value.Length + length;
			}
			return this;
		}

		public GrahamVRAdminText Append(string value, int start, int count)
		{
			// Rebuilt from native code (token 0x0600110A, RVA 0x306C070)
			if (!(value == null || count < 1 || value.Length <= start)) {
				var num = System.Math.Min(count, value.Length - start);
				Reserve(num);
				value.CopyTo(start, chars, length, num);
				length = length + num;
			}
			return this;
		}

		public GrahamVRAdminText Append(GrahamVRAdminText value)
		{
			// Rebuilt from native code (token 0x0600110B, RVA 0x306C138)
			if (value != null) {
				Reserve(value.length);
				System.Array.Copy(value.chars, 0, chars, length, value.length);
				length = value.length + length;
			}
			return this;
		}

		public GrahamVRAdminText Append(char value)
		{
			// Rebuilt from native code (token 0x0600110C, RVA 0x306C194)
			Reserve(1);
			var num = length;
			length = length + 1;
			chars[num] = value;
			return this;
		}

		public GrahamVRAdminText Append(char value, int repeat)
		{
			// Rebuilt from native code (token 0x0600110D, RVA 0x306C1EC)
			Reserve(repeat);
			if (!(repeat < 1)) {
				var num = repeat;
				var num2 = length;
				var array = chars;
				while (true) {
					array[(int)num2] = value;
					if (num != 1) {
						num--;
						num2++;
						continue;
					}
					break;
				}
				length = num2 + 1;
			}
			return this;
		}

		public GrahamVRAdminText Append(int value)
		{
			// Rebuilt from native code (token 0x0600110E, RVA 0x306C268)
			return Append((long)value);
		}

		public GrahamVRAdminText Append(long value)
		{
			// Rebuilt from native code (token 0x0600110F, RVA 0x306C270)
			long num;
			if (value >= 0) {
				num = value;
			} else {
				var grahamVRAdminText = Append('-');
				if (value != -0x8000000000000000) {
					num = -value;
				} else {
					var grahamVRAdminText2 = Append("9223372036854775808");
					return this;
				}
			}
			AppendDigits(num, 1);
			return this;
		}

		public GrahamVRAdminText Append(bool value)
		{
			// Rebuilt from native code (token 0x06001110, RVA 0x306C3D0)
			return Append((value ? "on" : "off"));
		}

		public GrahamVRAdminText Append(float value, int decimals)
		{
			// Rebuilt from native code (token 0x06001111, RVA 0x306C440)
			if (float.IsNaN(value))
			{
				return Append("NaN");
			}
			if (float.IsInfinity(value))
			{
				return Append(value > 0f ? "inf" : "-inf");
			}
			decimals = Mathf.Clamp(decimals, 0, 6);
			double scaled = Math.Round(Mathf.Abs(value) * (double)Pow10[decimals]);
			if (scaled > 9E+17)
			{
				return Append(value > 0f ? "huge" : "-huge");
			}
			long digits = (long)scaled;
			if (value < 0f && digits != 0)
			{
				Append('-');
			}
			long scale = Pow10[decimals];
			AppendDigits(digits / scale, 1);
			if (decimals == 0)
			{
				return this;
			}
			Append('.').AppendDigits(digits % scale, decimals);
			return this;
		}

		public GrahamVRAdminText AppendBytes(long bytes)
		{
			// Rebuilt from native code (token 0x06001112, RVA 0x306C6EC)
			string text;
			if (bytes <= 0x3FF) {
				Append(bytes);
				text = " B";
			} else if ((long)((ulong)bytes >> 20) == 0) {
				Append((float)bytes / 1024f, 1);
				text = " KB";
			} else if ((long)((ulong)bytes >> 30) == 0) {
				Append((float)bytes * 9.536743e-07f, 1);
				text = " MB";
			} else {
				Append((float)bytes * 9.313226e-10f, 2);
				text = " GB";
			}
			return Append(text);
		}

		public GrahamVRAdminText PadLeftFrom(int start, int width)
		{
			// Rebuilt from native code (token 0x06001113, RVA 0x306C7FC)
			var local = length - start;
			if (!(width - local < 1)) {
				Reserve(width - local);
				System.Array.Copy(chars, start, chars, width - local + start, local);
				var local2 = width - local;
				var num = start;
				var array = chars;
				var local3 = ((ulong)chars.Length < (ulong)start ? 0 : chars.Length - start);
				while (true) {
					array[(int)num] = ' ';
					if (local2 != 1) {
						local2 = local2 - 1;
						num++;
						local3 = local3 - 1;
						continue;
					}
					break;
				}
				length = length + (width - local);
			}
			return this;
		}

		public override string ToString()
		{
			// Rebuilt from native code (token 0x06001114, RVA 0x306C8AC)
			return new string(chars, 0, length);
		}

		private GrahamVRAdminText AppendDigits(long value, int minDigits)
		{
			// Rebuilt from native code (token 0x06001115, RVA 0x306C2F8)
			int num;
			if (value < 10) {
				num = 1;
			} else {
				var num3 = value;
				var local = 1;
				while (true) {
					if ((ulong)num3 > (ulong)(99)) {
						num3 = (long)((ulong)num3 / 10UL);
						local++;
						continue;
					}
					break;
				}
				num = local + 1;
			}
			Reserve((num > minDigits ? num : minDigits));
			int num2;
			if ((num > minDigits ? num : minDigits) < 1) {
				num2 = length;
			} else {
				var array = chars;
				var length2 = chars.Length;
				var num4 = value;
				var num5 = length;
				var local2 = (num > minDigits ? num : minDigits) - 1;
				while (true) {
					array[(int)(num5 + local2)] = (char)((int)(num4 % 10) + 48);
					if (local2 > 0) {
						num4 = num4 / 10;
						local2 = local2 - 1;
						continue;
					}
					break;
				}
				num2 = num5;
			}
			length = num2 + (num > minDigits ? num : minDigits);
			return this;
		}

		private void Reserve(int extra)
		{
			// Rebuilt from native code (token 0x06001116, RVA 0x306BFEC)
			if (length + extra <= chars.Length) return;
			var length2 = chars.Length;
			while (true) {
				if ((length2 << 1) < length + extra) {
					length2 = length2 << 1;
					continue;
				}
				break;
			}
			System.Array.Resize<char>(ref chars, (length2 << 1));
		}

		static GrahamVRAdminText()
		{
			// Rebuilt from native code (token 0x06001117, RVA 0x306C8C8)
			GrahamVRAdminText.Pow10 = new long[] { 1, 10, 100, 1000, 10000, 100000, 1000000 };
		}
	}
}
