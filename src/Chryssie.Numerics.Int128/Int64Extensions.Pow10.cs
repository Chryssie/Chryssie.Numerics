using System.Diagnostics.Contracts;
using System.Runtime.CompilerServices;

namespace System;

static partial class Int64Extensions
{
	extension(long)
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static long Pow10(int exponent)
		{
			var result = Pow10OrDefault(exponent);

			if (result == 0)
				OverflowException.Throw();

			return result;
		}

		public static long Pow10OrDefault(int exponent)
		{
			const int MaxExponent = 18;

			if (unchecked((uint)exponent) > MaxExponent)
				return 0;

			var result = ulong.Pow10OrDefault(exponent);

			Contract.Assert(result >= 0);

			return unchecked((long)result);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static long Pow10OrDefault(int exponent, long defaultValue)
		{
			var result = Pow10OrDefault(exponent);

			if (result == 0)
				result = defaultValue;

			return result;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static long? Pow10OrDefault(int exponent, long? defaultValue)
		{
			var result = Pow10OrDefault(exponent);

			return result == 0 ? defaultValue : result;
		}
	}
}
