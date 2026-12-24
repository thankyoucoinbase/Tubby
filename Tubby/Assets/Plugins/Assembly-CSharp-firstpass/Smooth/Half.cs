using System;
using System.Diagnostics;
using System.Globalization;

namespace Smooth
{
	[Serializable]
	public struct Half : IComparable, IFormattable, IConvertible, IComparable<Half>, IEquatable<Half>
	{
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public ushort internalValue;

		public static readonly Half Epsilon;

		public static readonly Half MaxValue;

		public static readonly Half MinValue;

		public static readonly Half NaN;

		public static readonly Half NegativeInfinity;

		public static readonly Half PositiveInfinity;

		public Half(float value)
		{
			internalValue = 0;
		}

		public Half(int value)
		{
			internalValue = 0;
		}

		public Half(long value)
		{
			internalValue = 0;
		}

		public Half(double value)
		{
			internalValue = 0;
		}

		public Half(decimal value)
		{
			internalValue = 0;
		}

		public Half(uint value)
		{
			internalValue = 0;
		}

		public Half(ulong value)
		{
			internalValue = 0;
		}

		public static Half Negate(Half half)
		{
			return default;
		}

		public static Half Add(Half half1, Half half2)
		{
			return default;
		}

		public static Half Subtract(Half half1, Half half2)
		{
			return default;
		}

		public static Half Multiply(Half half1, Half half2)
		{
			return default;
		}

		public static Half Divide(Half half1, Half half2)
		{
			return default;
		}

		public static Half operator +(Half half)
		{
			return default;
		}

		public static Half operator -(Half half)
		{
			return default;
		}

		public static Half operator ++(Half half)
		{
			return default;
		}

		public static Half operator --(Half half)
		{
			return default;
		}

		public static Half operator +(Half half1, Half half2)
		{
			return default;
		}

		public static Half operator -(Half half1, Half half2)
		{
			return default;
		}

		public static Half operator *(Half half1, Half half2)
		{
			return default;
		}

		public static Half operator /(Half half1, Half half2)
		{
			return default;
		}

		public static bool operator ==(Half half1, Half half2)
		{
			return false;
		}

		public static bool operator !=(Half half1, Half half2)
		{
			return false;
		}

		public static bool operator <(Half half1, Half half2)
		{
			return false;
		}

		public static bool operator >(Half half1, Half half2)
		{
			return false;
		}

		public static bool operator <=(Half half1, Half half2)
		{
			return false;
		}

		public static bool operator >=(Half half1, Half half2)
		{
			return false;
		}

		public static implicit operator Half(byte value)
		{
			return default;
		}

		public static implicit operator Half(short value)
		{
			return default;
		}

		public static implicit operator Half(char value)
		{
			return default;
		}

		public static implicit operator Half(int value)
		{
			return default;
		}

		public static implicit operator Half(long value)
		{
			return default;
		}

		public static explicit operator Half(float value)
		{
			return default;
		}

		public static explicit operator Half(double value)
		{
			return default;
		}

		public static explicit operator Half(decimal value)
		{
			return default;
		}

		public static explicit operator byte(Half value)
		{
			return 0;
		}

		public static explicit operator char(Half value)
		{
			return '\0';
		}

		public static explicit operator short(Half value)
		{
			return 0;
		}

		public static explicit operator int(Half value)
		{
			return 0;
		}

		public static explicit operator long(Half value)
		{
			return 0L;
		}

		public static implicit operator float(Half value)
		{
			return 0f;
		}

		public static implicit operator double(Half value)
		{
			return 0.0;
		}

		public static explicit operator decimal(Half value)
		{
			return 0m;
		}

		public static implicit operator Half(sbyte value)
		{
			return default;
		}

		public static implicit operator Half(ushort value)
		{
			return default;
		}

		public static implicit operator Half(uint value)
		{
			return default;
		}

		public static implicit operator Half(ulong value)
		{
			return default;
		}

		public static explicit operator sbyte(Half value)
		{
			return 0;
		}

		public static explicit operator ushort(Half value)
		{
			return 0;
		}

		public static explicit operator uint(Half value)
		{
			return 0u;
		}

		public static explicit operator ulong(Half value)
		{
			return 0uL;
		}

		public int CompareTo(Half other)
		{
			return 0;
		}

		public int CompareTo(object obj)
		{
			return 0;
		}

		public bool Equals(Half other)
		{
			return false;
		}

		public override bool Equals(object obj)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public TypeCode GetTypeCode()
		{
			return TypeCode.Empty;
		}

		public static byte[] GetBytes(Half value)
		{
			return null;
		}

		public static ushort GetBits(Half value)
		{
			return 0;
		}

		public static Half ToHalf(byte[] value, int startIndex)
		{
			return default;
		}

		public static Half ToHalf(ushort bits)
		{
			return default;
		}

		public static int Sign(Half value)
		{
			return 0;
		}

		public static Half Abs(Half value)
		{
			return default;
		}

		public static Half Max(Half value1, Half value2)
		{
			return default;
		}

		public static Half Min(Half value1, Half value2)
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

		public static bool IsNegativeInfinity(Half half)
		{
			return false;
		}

		public static bool IsPositiveInfinity(Half half)
		{
			return false;
		}

		public static Half Parse(string value)
		{
			return default;
		}

		public static Half Parse(string value, IFormatProvider provider)
		{
			return default;
		}

		public static Half Parse(string value, NumberStyles style)
		{
			return default;
		}

		public static Half Parse(string value, NumberStyles style, IFormatProvider provider)
		{
			return default;
		}

		public static bool TryParse(string value, out Half result)
		{
			result = default;
			return false;
		}

		public static bool TryParse(string value, NumberStyles style, IFormatProvider provider, out Half result)
		{
			result = default;
			return false;
		}

		public override string ToString()
		{
			return null;
		}

		public string ToString(IFormatProvider formatProvider)
		{
			return null;
		}

		public string ToString(string format)
		{
			return null;
		}

		public string ToString(string format, IFormatProvider formatProvider)
		{
			return null;
		}

		float IConvertible.ToSingle(IFormatProvider provider)
		{
			return 0f;
		}

		TypeCode IConvertible.GetTypeCode()
		{
			return TypeCode.Empty;
		}

		bool IConvertible.ToBoolean(IFormatProvider provider)
		{
			return false;
		}

		byte IConvertible.ToByte(IFormatProvider provider)
		{
			return 0;
		}

		char IConvertible.ToChar(IFormatProvider provider)
		{
			return '\0';
		}

		DateTime IConvertible.ToDateTime(IFormatProvider provider)
		{
			return default;
		}

		decimal IConvertible.ToDecimal(IFormatProvider provider)
		{
			return 0m;
		}

		double IConvertible.ToDouble(IFormatProvider provider)
		{
			return 0.0;
		}

		short IConvertible.ToInt16(IFormatProvider provider)
		{
			return 0;
		}

		int IConvertible.ToInt32(IFormatProvider provider)
		{
			return 0;
		}

		long IConvertible.ToInt64(IFormatProvider provider)
		{
			return 0L;
		}

		sbyte IConvertible.ToSByte(IFormatProvider provider)
		{
			return 0;
		}

		string IConvertible.ToString(IFormatProvider provider)
		{
			return null;
		}

		object IConvertible.ToType(Type conversionType, IFormatProvider provider)
		{
			return null;
		}

		ushort IConvertible.ToUInt16(IFormatProvider provider)
		{
			return 0;
		}

		uint IConvertible.ToUInt32(IFormatProvider provider)
		{
			return 0u;
		}

		ulong IConvertible.ToUInt64(IFormatProvider provider)
		{
			return 0uL;
		}
	}
}
