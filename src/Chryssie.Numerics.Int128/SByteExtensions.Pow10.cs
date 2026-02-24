using System.Runtime.CompilerServices;

namespace System;

static partial class SByteExtensions
{
	extension(sbyte)
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static sbyte Pow10(int exponent) => unchecked((sbyte)byte.Pow10OrDefault(exponent));

		public static sbyte Pow10OrDefault(int exponent) => unchecked((sbyte)byte.Pow10OrDefault(exponent));

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static sbyte Pow10OrDefault(int exponent, sbyte defaultValue) => unchecked((sbyte)byte.Pow10OrDefault(exponent, (byte)defaultValue));

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static sbyte? Pow10OrDefault(int exponent, sbyte? defaultValue) => unchecked((sbyte?)byte.Pow10OrDefault(exponent, (byte?)defaultValue));
	}
}
