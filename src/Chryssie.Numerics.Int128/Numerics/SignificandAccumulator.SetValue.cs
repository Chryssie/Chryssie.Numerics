using System.Diagnostics.Contracts;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System;

using static SignificandAccumulatorSetValue;

partial class SignificandAccumulator
{
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void SetZero<TBuffer>(scoped ref TBuffer location)
		where TBuffer : struct, ISignificandAccumulatorBuffer
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
		, allows ref struct
#endif
		=> location.Count = 0;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool TrySetValue<TBuffer>(scoped ref TBuffer location, uint value)
		where TBuffer : struct, ISignificandAccumulatorBuffer
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
		, allows ref struct
#endif
	{
		if (value != 0)
			return TrySetUInt32(ref location, value);

		SetZero(ref location);
		return true;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool TrySetValue<TBuffer>(scoped ref TBuffer location, ulong right)
		where TBuffer : struct, ISignificandAccumulatorBuffer
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
		, allows ref struct
#endif
	{
		if (right <= uint.MaxValue)
			return TrySetValue(ref location, unchecked((uint)right));

		return TrySetUInt64(ref location, right);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static unsafe bool TrySetValue<TBuffer>(scoped ref TBuffer location, scoped ReadOnlySpan<uint> value)
		where TBuffer : struct, ISignificandAccumulatorBuffer
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
		, allows ref struct
#endif
	{
		fixed (uint* valuePointer = &MemoryMarshal.GetReference(value))
		{
			return TrySetValue(ref location, valuePointer, value.Length);
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static unsafe bool TrySetValue<TBuffer>(scoped ref TBuffer location, uint* valuePointer, int valueLength)
		where TBuffer : struct, ISignificandAccumulatorBuffer
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
		, allows ref struct
#endif
	{
		if (unchecked((uint)valueLength > 2))
			return TrySetBigInteger(ref location, valuePointer, valueLength);

		if (valueLength == 0)
		{
			SetZero(ref location);
			return true;
		}

		if (valueLength == 1)
			return TrySetValue(ref location, *valuePointer);
		else
			return TrySetValue(ref location, valuePointer[0u] | ((ulong)valuePointer[1u] << 32));
	}
}

file static class SignificandAccumulatorSetValue
{
	internal static unsafe bool TrySetUInt32<TBuffer>(ref TBuffer location, uint value)
		where TBuffer : struct, ISignificandAccumulatorBuffer
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
		, allows ref struct
#endif
	{
		const int Count = 1;

		Contract.Assert(value > 0);

		var capacity = location.TryEnsureCapacity(Count);

		fixed (uint* destinationPointer = location)
		{
			if (!TrySetUInt32(destinationPointer, capacity, value))
				return false;
		}

		location.Count = Count;
		return true;

		static bool TrySetUInt32(uint* destinationPointer, int destinationLength, uint value)
		{
			if (unchecked((uint)destinationLength) < Count)
				return false;

			*destinationPointer = value;

			return true;
		}
	}

	internal static unsafe bool TrySetUInt64<TBuffer>(scoped ref TBuffer location, ulong value)
		where TBuffer : struct, ISignificandAccumulatorBuffer
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
		, allows ref struct
#endif
	{
		const int Count = 2;

		Contract.Assert(value > uint.MaxValue);

		var capacity = location.TryEnsureCapacity(Count);

		fixed (uint* destinationPointer = location)
		{
			if (!TrySetUInt64(destinationPointer, capacity, value))
				return false;
		}

		location.Count = Count;
		return true;

		static bool TrySetUInt64(uint* destination, int destinationLength, ulong value)
		{
			if (unchecked((uint)destinationLength) < Count)
				return false;

			destination[0] = unchecked((uint)value);
			destination[1] = unchecked((uint)(value >>> 32));

			return true;
		}
	}

	internal static unsafe bool TrySetBigInteger<TBuffer>(ref TBuffer location, uint* source, int sourceLength)
		where TBuffer : struct, ISignificandAccumulatorBuffer
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
		, allows ref struct
#endif
	{
		Contract.Assert(unchecked((uint)sourceLength) > 2);

		var capacity = location.TryEnsureCapacity(sourceLength);

		fixed (uint* destinationPointer = location)
		{
			if (!TrySetBigInteger(destinationPointer, capacity, source, sourceLength))
				return false;
		}

		location.Count = sourceLength;

		return true;

		static bool TrySetBigInteger(uint* destination, int destinationLength, uint* source, int sourceLength)
		{
			if (unchecked((uint)destinationLength < (uint)sourceLength))
				return false;

			Buffer.Copy(
				source: source,
				sourceLength: unchecked((uint)sourceLength),
				destination: destination,
				destinationLength: unchecked((uint)destinationLength)
			);

			return true;
		}
	}
}
