#if NETCOREAPP3_0_OR_GREATER
using System.Numerics;
using System.Runtime.CompilerServices;

[assembly: TypeForwardedTo(typeof(BitOperations))]
#else
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
namespace System.Numerics;

internal static class BitOperations
{
	// C# no-alloc optimization that directly wraps the data section of the dll (similar to string constants)
	// https://github.com/dotnet/roslyn/pull/24621

	private static ReadOnlySpan<byte> TrailingZeroCountDeBruijn => new byte[32]
	{
			00, 01, 28, 02, 29, 14, 24, 03,
			30, 22, 20, 15, 25, 17, 04, 08,
			31, 27, 13, 23, 21, 19, 16, 07,
			26, 12, 18, 06, 11, 05, 10, 09
	};

	private static ReadOnlySpan<byte> Log2DeBruijn => new byte[32]
	{
			00, 09, 01, 10, 13, 21, 02, 29,
			11, 14, 16, 18, 22, 25, 03, 30,
			08, 12, 20, 28, 15, 17, 24, 07,
			19, 27, 23, 06, 26, 05, 04, 31
	};

	/// <summary>
	/// Returns the integer (floor) log of the specified value, base 2.
	/// Note that by convention, input value 0 returns 0 since Log(0) is undefined.
	/// Does not directly use any hardware intrinsics, nor does it incur branching.
	/// </summary>
	/// <param name="value">The value.</param>
	private static int Log2SoftwareFallback(uint value)
	{
		// No AggressiveInlining due to large method size
		// Has conventional contract 0->0 (Log(0) is undefined)

		// Fill trailing zeros with ones, eg 00010010 becomes 00011111
		value |= value >> 01;
		value |= value >> 02;
		value |= value >> 04;
		value |= value >> 08;
		value |= value >> 16;

		// uint.MaxValue >> 27 is always in range [0 - 31] so we use Unsafe.AddByteOffset to avoid bounds check
		return Unsafe.AddByteOffset(
			// Using deBruijn sequence, k=2, n=5 (2^5=32) : 0b_0000_0111_1100_0100_1010_1100_1101_1101u
			ref MemoryMarshal.GetReference(Log2DeBruijn),
			// uint|long -> IntPtr cast on 32-bit platforms does expensive overflow checks not needed here
			(IntPtr)(int)((value * 0x07C4ACDDu) >> 27));
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static int LeadingZeroCount(uint value)
	{
		if (value == 0)
			return 32;

		return 31 ^ Log2SoftwareFallback(value);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static int LeadingZeroCount(ulong value)
	{
		var hi = unchecked((uint)(value >>> 32));

		if (hi == 0)
			return unchecked(32 + LeadingZeroCount(unchecked((uint)value)));

		return LeadingZeroCount(hi);
	}

	/// <summary>
	/// Returns the integer (floor) log of the specified value, base 2.
	/// Note that by convention, input value 0 returns 0 since log(0) is undefined.
	/// </summary>
	/// <param name="value">The value.</param>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[CLSCompliant(false)]
	internal static int Log2(uint value)
	{
		// The 0->0 contract is fulfilled by setting the LSB to 1.
		// Log(1) is 0, and setting the LSB for values > 1 does not change the log2 result.
		value |= 1;

		return Log2SoftwareFallback(value);
	}

	/// <summary>
	/// Returns the integer (floor) log of the specified value, base 2.
	/// Note that by convention, input value 0 returns 0 since log(0) is undefined.
	/// </summary>
	/// <param name="value">The value.</param>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[CLSCompliant(false)]
	internal static int Log2(ulong value)
	{
		uint hi = (uint)(value >> 32);

		if (hi == 0)
		{
			return Log2((uint)value);
		}

		return 32 + Log2(hi);
	}

	/// <summary>
	/// Returns the population count (number of bits set) of a mask.
	/// Similar in behavior to the x86 instruction POPCNT.
	/// </summary>
	/// <param name="value">The value.</param>
	[CLSCompliant(false)]
	public static int PopCount(uint value)
	{
		const uint c1 = 0x_55555555u;
		const uint c2 = 0x_33333333u;
		const uint c3 = 0x_0F0F0F0Fu;
		const uint c4 = 0x_01010101u;

		value -= (value >> 1) & c1;
		value = (value & c2) + ((value >> 2) & c2);
		value = (((value + (value >> 4)) & c3) * c4) >> 24;

		return (int)value;
	}

	/// <summary>
	/// Returns the population count (number of bits set) of a mask.
	/// Similar in behavior to the x86 instruction POPCNT.
	/// </summary>
	/// <param name="value">The value.</param>
	//[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[CLSCompliant(false)]
	public static int PopCount(ulong value)
	{
//#if TARGET_32BIT
//            return PopCount((uint)value) // lo
//                + PopCount((uint)(value >> 32)); // hi
//#else
//		return SoftwareFallback(value);

//		static int SoftwareFallback(ulong value)
//		{
			const ulong c1 = 0x_55555555_55555555ul;
			const ulong c2 = 0x_33333333_33333333ul;
			const ulong c3 = 0x_0F0F0F0F_0F0F0F0Ful;
			const ulong c4 = 0x_01010101_01010101ul;

			value -= (value >> 1) & c1;
			value = (value & c2) + ((value >> 2) & c2);
			value = (((value + (value >> 4)) & c3) * c4) >> 56;

			return (int)value;
//		}
//#endif
	}

	/// <summary>
	/// Count the number of trailing zero bits in an integer value.
	/// Similar in behavior to the x86 instruction TZCNT.
	/// </summary>
	/// <param name="value">The value.</param>
	[CLSCompliant(false)]
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int TrailingZeroCount(uint value)
	{
		// uint.MaxValue >> 27 is always in range [0 - 31] so we use Unsafe.AddByteOffset to avoid bounds check
		return Unsafe.AddByteOffset(
			// Using deBruijn sequence, k=2, n=5 (2^5=32) : 0b_0000_0111_0111_1100_1011_0101_0011_0001u
			ref MemoryMarshal.GetReference(TrailingZeroCountDeBruijn),
			// uint|long -> IntPtr cast on 32-bit platforms does expensive overflow checks not needed here
			(IntPtr)(int)(((value & (uint)-(int)value) * 0x077CB531u) >> 27)); // Multi-cast mitigates redundant conv.u8
	}

	/// <summary>
	/// Count the number of trailing zero bits in a mask.
	/// Similar in behavior to the x86 instruction TZCNT.
	/// </summary>
	/// <param name="value">The value.</param>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[CLSCompliant(false)]
	public static int TrailingZeroCount(ulong value)
	{
		var lo = unchecked((uint)value);

		if (lo == 0)
			return unchecked(32 + TrailingZeroCount((uint)(value >>> 32)));

		return TrailingZeroCount(lo);
	}
}
#endif
