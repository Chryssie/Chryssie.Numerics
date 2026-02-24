using System.Runtime.CompilerServices;

namespace System;

internal static partial class IntPtrExtensions
{
	extension(nint)
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static unsafe nint Pow10(int exponent)
		{
			if (sizeof(nint) == sizeof(int))
				return int.Pow10OrDefault(exponent);
			else
				return checked((nint)ulong.Pow10OrDefault(exponent));
		}

		public static unsafe nint Pow10OrDefault(int exponent)
		{
			if (sizeof(nint) == sizeof(int))
				return int.Pow10OrDefault(exponent);
			else
				return checked((nint)ulong.Pow10OrDefault(exponent));
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static unsafe nint Pow10OrDefault(int exponent, nint defaultValue)
		{
			if (sizeof(nint) == sizeof(uint))
				return checked(int.Pow10OrDefault(exponent, (int)defaultValue));
			else
				return checked((nint)long.Pow10OrDefault(exponent, defaultValue));
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static unsafe nint? Pow10OrDefault(int exponent, nint? defaultValue)
		{
			if (sizeof(nint) == sizeof(uint))
				return checked(int.Pow10OrDefault(exponent, (int?)defaultValue));
			else
				return checked((nint?)long.Pow10OrDefault(exponent, defaultValue));
		}
	}
}

