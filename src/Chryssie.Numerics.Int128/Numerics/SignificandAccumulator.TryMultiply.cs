
using System.Buffers;
using System.Diagnostics.Contracts;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System;

partial class SignificandAccumulator
{
	public static bool TryMultiply<TBuffer>(scoped ref TBuffer left, uint right)
		where TBuffer : struct, ISignificandAccumulatorBuffer
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
		, allows ref struct
#endif
	{
		if (left.Count <= 1)
			return TrySetValue(ref left, unchecked((ulong)GetUInt32Truncating(in left) * right));

		if (right <= 1)
		{
			if (right == 0)
				SetZero(ref left);

			return true;
		}

		return TryMultiply(ref left, right);

		static bool TryMultiply(scoped ref TBuffer left, uint right)
		{
			Contract.Assert(left.Count > 1);
			Contract.Assert(right > 1);

			var count = left.Count;

			var span = left.AsSpan();

			Contract.Assert(unchecked((uint)count <= (uint)span.Length));

			ref var reference = ref MemoryMarshal.GetReference(span);
			var carry = 0u;

			for (var i = 0u; i < unchecked((uint)count); _ = unchecked(++i))
			{
				ref var block = ref Unsafe.Add(ref reference, unchecked((nint)(nuint)i));

				var product = unchecked(((ulong)block * right) + carry);
				block = unchecked((uint)product);
				carry = unchecked((uint)(product >>> 32));
			}

			if (carry == 0)
				return true;

			if (count == -1)
				return false;

			if (unchecked((uint)count <= (uint)span.Length))
			{
				span = left.TryEnsureCapacity(count);

				if (unchecked((uint)span.Length) <= count)
					return false;

				reference = ref MemoryMarshal.GetReference(span);
			}

			Unsafe.Add(ref reference, unchecked(count++)) = carry;
			left.Count = count;
			return true;
		}
	}

	public static bool TryMultiply<TBuffer>(scoped ref TBuffer left, ulong right)
		where TBuffer : struct, ISignificandAccumulatorBuffer
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
		, allows ref struct
#endif
	{
		if (right <= uint.MaxValue)
			return TryMultiply(ref left, unchecked((uint)right));

		return TryMultiply(ref left, unchecked([(uint)right, (uint)(right >>> 32)]));
	}

	public static bool TryMultiply<TBuffer>(scoped ref TBuffer left, scoped ReadOnlySpan<uint> right)
		where TBuffer : struct, ISignificandAccumulatorBuffer
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
		, allows ref struct
#endif
	{
		var count = left.Count;

		if (unchecked((uint)right.Length) <= 1)
			return TryMultiply(ref left, GetUInt32Truncating(right));

		if (count <= 1)
		{
			var left32 = GetUInt32Truncating(in left);

			return TrySetValue(ref left, right) && TryMultiply(ref left, left32);
		}

		return TryMultiplyBigInteger(ref left, right, count);

		static bool TryMultiplyBigInteger(scoped ref TBuffer left, scoped ReadOnlySpan<uint> right, int count)
		{
			// We need to 
			const int StackAllocThreshold = 32;

			var leftSpan = left.AsSpan();

			if (unchecked((uint)count > (uint)leftSpan.Length))
				return false;

			leftSpan = leftSpan.Slice(0, count);

#if SUPPORTS_ARRAY_POOL
			var writtenCount = 0;
			uint[]? rentedArray = null;
			try
#endif
			{
				scoped Span<uint> leftBuffer;

				if (unchecked((uint)count) <= StackAllocThreshold)
				{
					leftBuffer = stackalloc uint[StackAllocThreshold];
				}
				else
				{
#if SUPPORTS_ARRAY_POOL
					rentedArray = ArrayPool<uint>.Shared.Rent(count);
					leftBuffer = rentedArray;
#else
					leftBuffer = new uint[count];
#endif
				}

				if (unchecked((uint)count > (uint)leftBuffer.Length))
					return false;

				leftBuffer = leftBuffer.Slice(0, count);

				leftSpan.CopyTo(leftBuffer);

#if SUPPORTS_ARRAY_POOL
				writtenCount = count;
#endif

				return TryMultiply(leftBuffer, right, ref left);

			}
#if SUPPORTS_ARRAY_POOL
			finally
			{
				if (rentedArray is not null)
				{
					var clearArray = false;

					try
					{
						if (unchecked((uint)writtenCount <= (uint)rentedArray.Length))
						{
							if (writtenCount != 0)
								Array.Clear(rentedArray, 0, writtenCount);

							clearArray = true;
						}
					}
					finally
					{
						ArrayPool<uint>.Shared.Return(rentedArray, clearArray: clearArray);
					}
				}
			}
#endif
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static bool TryMultiply<TBuffer>(scoped ReadOnlySpan<uint> left, scoped ReadOnlySpan<uint> right, scoped ref TBuffer result)
		where TBuffer : struct, ISignificandAccumulatorBuffer
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
		, allows ref struct
#endif
	{
		return TryMultiply(in MemoryMarshal.GetReference(left), left.Length, in MemoryMarshal.GetReference(right), right.Length, ref result);

		static bool TryMultiply(scoped ref readonly uint left, int leftLength, scoped ref readonly uint right, int rightLength, scoped ref TBuffer result)
		{
			ref readonly var large = ref left;
			var largeLength = leftLength;

			ref readonly var small = ref right;
			var smallLength = rightLength;

			if (unchecked((uint)leftLength < (uint)rightLength))
			{
				large = ref right;
				largeLength = rightLength;
				small = ref left;
				smallLength = leftLength;
			}

			var maxResultLength = unchecked(smallLength + largeLength);

			if (unchecked((uint)maxResultLength < (uint)smallLength))
				return false;

			var resultCapacity = result.TryEnsureCapacity(maxResultLength);

			if (unchecked((uint)resultCapacity < (uint)maxResultLength))
				return false;

			ref var resultReference = ref result.GetReference();

			var count = maxResultLength;
			result.Count = count;

			if (!TryMultiply(in small, smallLength, in large, largeLength, ref resultReference, resultCapacity, maxResultLength, out var reduceCount))
				return false;

			if (reduceCount)
				result.Count = unchecked(count - 1);

			return true;
		}
	}

	private static unsafe bool TryMultiply(uint* small, int smallLength, uint* large, int largeLength, uint* result, int resultLength, int maxResultLength, out int count)
	{
		if (maxResultLength > resultLength)
		{
			count = 0;
			return false;
		}

		Clear(ref result, maxResultLength);

		var smallIndex = 0u;
		var resultStartIndex = 0u;

		while (smallIndex < smallLength)
		{
			// Multiply each block of large BigNum.
			var smallBlock = Unsafe.Add(in small, smallIndex);

			if (smallIndex != 0)
			{
				var largeIndex = 0u;
				var resultIndex = resultStartIndex;

				var carry = 0uL;

				do
				{
					Contract.Assert(resultIndex < resultLength);

					ref var resultBlock = ref Unsafe.Add(ref result, unchecked((nint)(nuint)resultIndex));
					var product = unchecked(resultBlock + ((ulong)smallBlock * Unsafe.Add(in large, largeIndex)) + carry);

					carry = product >>> 32;
					resultBlock = unchecked((uint)product);

					_ = unchecked(++resultIndex);
					_ = unchecked(++largeIndex);
				} while (largeIndex < largeLength);

				Contract.Assert(resultIndex < resultLength);

				Unsafe.Add(ref result, unchecked((nint)(nuint)resultIndex)) = unchecked((uint)carry);
			}

			_ = unchecked(++smallIndex);
			_ = unchecked(++resultStartIndex);
		}

		Contract.Assert(maxResultLength != 0);

		reduceCount = (maxResultLength > 0) && (Unsafe.Add(in result, unchecked(maxResultLength - 1)) == 0);
		return true;
	}

}
