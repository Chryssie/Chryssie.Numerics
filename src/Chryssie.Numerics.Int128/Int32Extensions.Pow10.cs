using System.Runtime.CompilerServices;

namespace System;

static partial class Int32Extensions
{
	extension(int)
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int Pow10(int exponent) => unchecked((int)uint.Pow10OrDefault(exponent));

		public static int Pow10OrDefault(int exponent) => unchecked((int)uint.Pow10OrDefault(exponent));

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int Pow10OrDefault(int exponent, int defaultValue) => unchecked((int)uint.Pow10OrDefault(exponent, (uint)defaultValue));

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int? Pow10OrDefault(int exponent, int? defaultValue) => unchecked((int?)uint.Pow10OrDefault(exponent, (uint?)defaultValue));
	}
}
