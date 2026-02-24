using System.Runtime.CompilerServices;

namespace System;

static partial class Int16Extensions
{
	extension(short)
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static short Pow10(int exponent) => unchecked((short)ushort.Pow10OrDefault(exponent));

		public static short Pow10OrDefault(int exponent) => unchecked((short)ushort.Pow10OrDefault(exponent));

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static short Pow10OrDefault(int exponent, short defaultValue) => unchecked((short)ushort.Pow10OrDefault(exponent, (ushort)defaultValue));

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static short? Pow10OrDefault(int exponent, short? defaultValue) => unchecked((short?)ushort.Pow10OrDefault(exponent, (ushort?)defaultValue));
	}
}
