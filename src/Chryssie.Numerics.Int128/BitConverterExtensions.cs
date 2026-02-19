
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace System;

public static class BitConverterExtensions
{
#if !NET7_0_OR_GREATER
	extension(BitConverter)
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static ulong DoubleToUInt64Bits(double value) => unchecked((ulong)BitConverter.DoubleToInt64Bits(value));

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static double UInt64BitsToDouble(ulong value) => BitConverter.Int64BitsToDouble(unchecked((long)value));
	}
#endif

#if NETCOREAPP2_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
	/// <inheritdoc cref="BitConverter.Int32BitsToSingle(uint)"/>
	[MethodImpl(MethodImplOptions.AggressiveInlining), EditorBrowsable(EditorBrowsableState.Never)]
	public static float Int32BitsToSingle(int value)
		=> BitConverter.Int32BitsToSingle(value);

	/// <inheritdoc cref="BitConverter.SingleToInt32Bits(float)"/>
	[MethodImpl(MethodImplOptions.AggressiveInlining), EditorBrowsable(EditorBrowsableState.Never)]
	public static int SingleToInt32Bits(float value)
		=> BitConverter.SingleToInt32Bits(value);
#else
	extension(BitConverter)
	{
		/// <summary>
		/// Converts the specified 32-bit signed integer to a single-precision floating point number.
		/// </summary>
		/// <param name="value">The number to convert.</param>
		/// <returns>A single-precision floating point number whose bits are identical to <paramref name="value"/>.</returns>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static float Int32BitsToSingle(int value)
			=> Unsafe.BitCast<int, float>(value);

		/// <summary>
		/// Converts the specified single-precision floating point number to a 32-bit signed integer.
		/// </summary>
		/// <param name="value">The number to convert.</param>
		/// <returns>A 32-bit signed integer whose bits are identical to <paramref name="value"/>.</returns>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int SingleToInt32Bits(float value)
			=> Unsafe.BitCast<float, int>(value);

	}
#endif

#if NET6_0_OR_GREATER
	/// <inheritdoc cref="BitConverter.UInt16BitsToHalf(ushort)"/>
	[EditorBrowsable(EditorBrowsableState.Never), MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Half UInt16BitsToHalf(ushort value) => BitConverter.UInt16BitsToHalf(value);
	/// <inheritdoc cref="BitConverter.Int16BitsToHalf(short)"/>
	[EditorBrowsable(EditorBrowsableState.Never), MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Half Int16BitsToHalf(short value) => BitConverter.Int16BitsToHalf(value);
	/// <inheritdoc cref="BitConverter.HalfToUInt16Bits(Half)"/>
	[EditorBrowsable(EditorBrowsableState.Never), MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ushort HalfToUInt16Bits(Half value) => BitConverter.HalfToUInt16Bits(value);
	/// <inheritdoc cref="BitConverter.HalfToInt16Bits(Half)"/>
	[EditorBrowsable(EditorBrowsableState.Never), MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static short HalfToInt16Bits(Half value) => BitConverter.HalfToInt16Bits(value);

	/// <inheritdoc cref="BitConverter.UInt32BitsToSingle(uint)"/>
	[EditorBrowsable(EditorBrowsableState.Never), MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static float UInt32BitsToSingle(uint value) => BitConverter.UInt32BitsToSingle(value);
	/// <inheritdoc cref="BitConverter.SingleToUInt32Bits(float)"/>
	[EditorBrowsable(EditorBrowsableState.Never), MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static uint SingleToUInt32Bits(float value) => BitConverter.SingleToUInt32Bits(value);
#else
	extension(BitConverter)
	{
		/// <summary>
		/// Converts the specified 32-bit unsigned integer to a single-precision floating point number.
		/// </summary>
		/// <param name="value">The number to convert.</param>
		/// <returns>A single-precision floating point number whose bits are identical to <paramref name="value"/>.</returns>
		public static float UInt32BitsToSingle(uint value)
			=> BitConverter.Int32BitsToSingle(unchecked((int)value));

		/// <summary>
		/// Converts the specified single-precision floating point number to a 32-bit unsigned integer.
		/// </summary>
		/// <param name="value">The number to convert.</param>
		/// <returns>A 32-bit unsigned integer whose bits are identical to <paramref name="value"/>.</returns>
		public static uint SingleToUInt32Bits(float value)
			=> unchecked((uint)BitConverter.SingleToInt32Bits(value));

		/// <summary>
		/// Converts the specified 16-bit unsigned integer to a half-precision floating point number.
		/// </summary>
		/// <param name="value">The number to convert.</param>
		/// <returns>A half-precision floating point number whose bits are identical to <paramref name="value"/>.</returns>
		public static Half UInt16BitsToHalf(ushort value)
#if NET5_0_OR_GREATER
			=> Unsafe.BitCast<ushort, Half>(value);
#else
			=> new(value);
#endif
		/// <summary>
		/// Converts the specified 16-bit signed integer to a half-precision floating point number.
		/// </summary>
		/// <param name="value">The number to convert.</param>
		/// <returns>A half-precision floating point number whose bits are identical to <paramref name="value"/>.</returns>
		public static Half Int16BitsToHalf(short value)
			=> UInt16BitsToHalf(unchecked((ushort)value));
		/// <summary>
		/// Converts the specified half-precision floating point number to a 16-bit unsigned integer.
		/// </summary>
		/// <param name="value">The number to convert.</param>
		/// <returns>A 16-bit unsigned integer whose bits are identical to <paramref name="value"/>.</returns>
		public static ushort HalfToUInt16Bits(Half value)
#if NET5_0_OR_GREATER
			=> Unsafe.BitCast<Half,ushort>(value);
#else
			=> value._value;
#endif
		/// <summary>
		/// Converts the specified half-precision floating point number to a 16-bit signed integer.
		/// </summary>
		/// <param name="value">The number to convert.</param>
		/// <returns>A 16-bit signed integer whose bits are identical to <paramref name="value"/>.</returns>
		public static short HalfToInt16Bits(Half value)
			=> unchecked((short)HalfToUInt16Bits(value));
	}

#endif
}
