using System.Runtime.CompilerServices;

namespace System;

partial class SignificandAccumulator
{
	#region GetUInt32Truncating

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static unsafe uint GetUInt32Truncating<TBuffer>(scoped ref readonly TBuffer value)
		where TBuffer : struct, ISignificandAccumulatorBuffer
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
		, allows ref struct
#endif
	{
		fixed (uint* pointer = value)
		{
			return GetUInt32Truncating(pointer, unchecked((int)Math.Min((uint)value.Count, (uint)value.Capacity)));
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static unsafe uint GetUInt32Truncating(ReadOnlySpan<uint> value)
	{
		fixed (uint* pointer = value)
		{
			return GetUInt32Truncating(pointer, value.Length);
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static unsafe uint GetUInt32Truncating(ref readonly uint reference, int length)
	{
		fixed (uint* pointer = &reference)
		{
			return GetUInt32Truncating(pointer, length);
		}
	}

	public static unsafe uint GetUInt32Truncating(uint* pointer, int length)
	{
		var result = 0u;

		if (unchecked((uint)length) > 0)
			result = *pointer;

		return result;
	}

	#endregion

	#region GetUInt64Truncating

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static unsafe ulong GetUInt64Truncating<TBuffer>(scoped ref readonly TBuffer value)
		where TBuffer : struct, ISignificandAccumulatorBuffer
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
		, allows ref struct
#endif
	{
		fixed (uint* pointer = value)
		{
			return GetUInt64Truncating(pointer, unchecked((int)Math.Min((uint)value.Count, (uint)value.Capacity)));
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static unsafe ulong GetUInt64Truncating(ReadOnlySpan<uint> value)
	{
		fixed (uint* pointer = value)
		{
			return GetUInt64Truncating(pointer, value.Length);
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static unsafe ulong GetUInt64Truncating(ref readonly uint reference, int length)
	{
		fixed (uint* pointer = &reference)
		{
			return GetUInt64Truncating(pointer, length);
		}
	}

	public static unsafe ulong GetUInt64Truncating(uint* pointer, int length)
	{
		var result = 0uL;

		if (unchecked((uint)length) > 0)
		{
			result = *pointer;
			if (unchecked((uint)length) > 1)
				result |= (ulong)*(pointer + 1u) << 32;
		}

		return result;
	}

	#endregion

	#region GetUInt128Truncating

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static unsafe UInt128 GetUInt128Truncating<TBuffer>(scoped ref readonly TBuffer value)
		where TBuffer : struct, ISignificandAccumulatorBuffer
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
		, allows ref struct
#endif
	{
		fixed (uint* pointer = value)
		{
			return GetUInt128Truncating(pointer, unchecked((int)Math.Min((uint)value.Count, (uint)value.Capacity)));
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static unsafe UInt128 GetUInt128Truncating(ReadOnlySpan<uint> value)
	{
		fixed (uint* pointer = value)
		{
			return GetUInt128Truncating(pointer, value.Length);
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static unsafe UInt128 GetUInt128Truncating(ref readonly uint reference, int length)
	{
		fixed (uint* pointer = &reference)
		{
			return GetUInt128Truncating(pointer, length);
		}
	}

	public static unsafe UInt128 GetUInt128Truncating(uint* pointer, int length)
	{
		var high = 0uL;
		var low = 0uL;

		if (unchecked((uint)length) > 0)
		{
			low = *pointer;
			if (unchecked((uint)length) > 1)
			{
				low |= (ulong)*(pointer + 1u) << 32;
				if (unchecked((uint)length) > 2)
				{
					high = *(pointer + 2u);
					if (unchecked((uint)length) > 3)
						high |= (ulong)*(pointer + 3u) << 32;
				}
			}
		}

		return new(high, low);
	}

	#endregion
}
