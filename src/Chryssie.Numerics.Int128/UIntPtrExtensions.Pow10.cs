using System.Runtime.CompilerServices;

namespace System;

static partial class UIntPtrExtensions
{
	extension(nuint)
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static unsafe nuint Pow10(int exponent)
		{
			if (sizeof(nuint) == sizeof(uint))
				return uint.Pow10OrDefault(exponent);
			else
				return checked((nuint)ulong.Pow10OrDefault(exponent));
		}

		public static unsafe nuint Pow10OrDefault(int exponent)
		{
			if (sizeof(nuint) == sizeof(uint))
				return uint.Pow10OrDefault(exponent);
			else
				return checked((nuint)ulong.Pow10OrDefault(exponent));
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static unsafe nuint Pow10OrDefault(int exponent, nuint defaultValue)
		{
			if (sizeof(nuint) == sizeof(uint))
				return checked(uint.Pow10OrDefault(exponent, (uint)defaultValue));
			else
				return checked((nuint)ulong.Pow10OrDefault(exponent, defaultValue));
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static unsafe nuint? Pow10OrDefault(int exponent, nuint? defaultValue)
		{
			if (sizeof(nuint) == sizeof(uint))
				return checked(uint.Pow10OrDefault(exponent, (uint?)defaultValue));
			else
				return checked((nuint?)ulong.Pow10OrDefault(exponent, defaultValue));
		}
	}
}
