using System.ComponentModel;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace System;

internal static class UInt64Extensions
{
#if NET7_0_OR_GREATER
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static ulong Log2(ulong value)
		=> ulong.Log2(value);
#else
	extension(ulong)
	{
		/// <summary>Computes the log2 of a value.</summary>
		/// <returns>The log2 of <paramref name="value"/>.</returns>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ulong Log2(ulong value)
			=> unchecked((uint)BitOperations.Log2(value));
	}
#endif

#if NET7_0_OR_GREATER
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static ulong LeadingZeroCount(ulong value)
		=> ulong.LeadingZeroCount(value);
#else
	extension(ulong)
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ulong LeadingZeroCount(ulong value)
			=> unchecked((uint)BitOperations.LeadingZeroCount(value));
	}
#endif

#if NET7_0_OR_GREATER
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static ulong TrailingZeroCount(ulong value)
		=> ulong.TrailingZeroCount(value);
#else
	extension(ulong)
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ulong TrailingZeroCount(ulong value)
			=> unchecked((uint)BitOperations.TrailingZeroCount(value));
	}
#endif

#if NET7_0_OR_GREATER
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static ulong PopCount(ulong value)
		=> ulong.PopCount(value);
#else
	extension(ulong)
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ulong PopCount(ulong value)
			=> unchecked((uint)BitOperations.PopCount(value));
	}
#endif
}
