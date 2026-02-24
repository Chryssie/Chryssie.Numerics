using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System;

using static SignificandAccumulatorTryAdd;

partial class SignificandAccumulator
{
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool TryAdd<TBuffer>(scoped ref TBuffer left, uint right)
		where TBuffer : struct, ISignificandAccumulatorBuffer
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
		, allows ref struct
#endif
	{
		return right == 0 || TryAddUInt32(ref left, right);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static unsafe bool TryAdd<TBuffer>(scoped ref TBuffer left, ulong right)
		where TBuffer : struct, ISignificandAccumulatorBuffer
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
		, allows ref struct
#endif
	{
		if (right <= uint.MaxValue)
			return TryAdd(ref left, unchecked((uint)right));

		const int RightLength = 2;
		uint* rightPointer = stackalloc uint[RightLength];

		rightPointer[0] = unchecked((uint)right);
		rightPointer[1] = unchecked((uint)(right >>> 32));

		return TryAdd(ref left, rightPointer, RightLength);

	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static unsafe bool TryAdd<TBuffer>(scoped ref TBuffer left, scoped ReadOnlySpan<uint> right)
		where TBuffer : struct, ISignificandAccumulatorBuffer
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
		, allows ref struct
#endif
	{
		fixed (uint* rightPointer = right)
		{
			return TryAdd(ref left, rightPointer, right.Length);
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static unsafe bool TryAdd<TBuffer>(scoped ref TBuffer left, uint* rightPointer, int rightLength)
		where TBuffer : struct, ISignificandAccumulatorBuffer
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
		, allows ref struct
#endif
	{
		if (unchecked((uint)rightLength <= 1))
			return rightLength == 0 || SignificandAccumulator.TryAdd(ref left, *rightPointer);

		return TryAddBigInteger(ref left, rightPointer, rightLength);
	}

}

file static class SignificandAccumulatorTryAdd
{
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static bool TryAddUInt32<TBuffer>(ref TBuffer buffer, uint value)
		where TBuffer : struct, ISignificandAccumulatorBuffer
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
		, allows ref struct
#endif
	{
		var count = buffer.Count;

		if (count == 0)
			return SignificandAccumulator.TrySetValue(ref buffer, value);

		return TryAddUInt32Core(ref buffer, value, count);

		static unsafe bool TryAddUInt32Core(ref TBuffer buffer, uint value, int count)
		{
			var capacity = buffer.Capacity;
			if (unchecked((uint)count > (uint)capacity))
				return false;

			fixed (uint* pointer = buffer)
			{
				var ptr = pointer;

				if (unchecked(pointer[0] += value) >= value)
				{
					// No carry.
					return true;
				}

				for (var i = 1u; i < unchecked((uint)count); _ = unchecked(++i))
				{
					if (unchecked(++pointer[i]) > 0)
					{
						// No carry.
						return true;
					}
				}

				if (count == -1)
				{
					// Can't increase the count any further.
					return false;
				}

				if (unchecked((uint)count < (uint)capacity))
				{
					// Don't need to resize, yay.
					pointer[unchecked((uint)count)] = 1;
					goto AddedCarry;
				}
			}

			// We need to resize before adding the carry.

			capacity = buffer.TryEnsureCapacity(unchecked(count + 1));

			if (unchecked((uint)count >= (uint)capacity))
				return false; // Failed to increase the capacity.

			fixed (uint* pointer = buffer)
			{
				pointer[unchecked((uint)count)] = 1;
			}


		AddedCarry:
			buffer.Count = unchecked(count + 1);
			return true;
		}
	}

	internal static unsafe bool TryAddBigInteger<TBuffer>(ref TBuffer buffer, uint* rightPointer, int rightLength)
		where TBuffer : struct, ISignificandAccumulatorBuffer
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
		, allows ref struct
#endif
	{
		Contract.Assert(unchecked((uint)rightLength >= 2));

		var count = buffer.Count;


		scoped Span<uint> result;

		int count;
		uint carry;


		{
			count = left.Count;
			result = left.Span;

			if (unchecked((uint)count > (uint)result.Length))
				return false;

			ReadOnlySpan<uint> leftSource = result.Slice(0, count);

			scoped var small = right;
			scoped var large = leftSource;

			if (unchecked((uint)count < (uint)right.Length))
			{
				if (unchecked((uint)leftSource.Length < (uint)right.Length))
				{
					result = left.TryEnsureCapacity(right.Length);

					if (unchecked((uint)result.Length < (uint)right.Length))
						return false;

					leftSource = result.Slice(0, count);
				}

				small = leftSource;
				large = right;
			}

			// The output will be at least as long as the largest input
			left.Count = count = large.Length;

			carry = TryAdd(small, large, result);
		}

		if (carry != 0)
		{
			if (count == -1)
				return false;

			if (unchecked((uint)count >= (uint)result.Length))
			{
				result = left.TryEnsureCapacity(count);

				if (unchecked((uint)count >= (uint)result.Length))
					return false;
			}

			result[count] = carry;
			left.Count = unchecked(count + 1);
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static uint TryAdd(uint* smallPointer, int smallLength, uint* largePointer, int largeLength, uint* resultPointer, int resultLength)
	{
		return TryAdd(in MemoryMarshal.GetReference(small), unchecked((uint)small.Length), in MemoryMarshal.GetReference(large), unchecked((uint)large.Length), ref MemoryMarshal.GetReference(result), unchecked((uint)result.Length));

		static uint TryAdd(scoped ref readonly uint smallReference, uint smallLength, scoped ref readonly uint largeReference, uint largeLength, scoped ref uint resultReference, uint resultLength)
		{
			Contract.Assert(smallLength <= largeLength);
			Contract.Assert(resultLength >= largeLength);

			// Add each block and add carry the overflow to the next block
			var carry = 0u;

			var index = 0u;

			// Add the carry to any blocks that exist in both the small and large operands.
			for (; index < smallLength; _ = unchecked(++index))
			{
				Contract.Assert(index < largeLength);
				Contract.Assert(index < resultLength);

				var sum = unchecked((ulong)carry + Unsafe.Add(in largeReference, index) + Unsafe.Add(in smallReference, index));
				carry = unchecked((uint)sum >>> 32);
				Unsafe.Add(in resultReference, index);
			}

			// Add the carry to any blocks that only exist in the large operand
			for (; index < largeLength; _ = unchecked(++index))
			{
				var sum = unchecked((ulong)carry + Unsafe.Add(in largeReference, index));
				carry = unchecked((uint)sum >>> 32);
				Unsafe.Add(in resultReference, index);
			}

			// If there's still a carry, append a new block
			Contract.Assert(carry is 0 or 1);
			Contract.Assert(index <= resultLength);

			return carry;
		}
	}
}
