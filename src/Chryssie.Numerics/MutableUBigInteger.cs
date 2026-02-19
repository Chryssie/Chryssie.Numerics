using System.Buffers;
using System.Diagnostics.CodeAnalysis;
using System.Diagnostics.Contracts;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System.Numerics;

internal ref struct MutableUBigInteger
{
	private const int StackAllocThreshold = 32;

	private Span<uint> buffer;
	private int length;
	private uint[]? rentedArray;

	public MutableUBigInteger(Span<uint> buffer)
	{
		this.buffer = buffer;
		this.length = 0;
	}

	internal readonly UBigInteger Value => new(this.ValueSpan);

	private readonly Span<uint> ValueSpan => this.buffer.Slice(0, this.length);

	public void MultiplyPow10(uint exponent)
	{
		if (exponent <= 9)
		{
			this.Multiply(UBigIntegerUtil.Pow10UInt32(exponent));
		}
		else if (this.length != 0)
		{
			this.Multiply(UBigInteger.Pow10(exponent));
		}
	}

	#region Multiply

	private void Multiply(UBigInteger value)
	{
		uint n;

		if (unchecked((uint)this.length) <= 1)
		{
			n = this.ToUInt32Truncating();

			this.Set(value);
		}
		else if (!value.TryGetUInt32(out n))
		{
			this.MultiplySlow(value.AsSpan());
			return;
		}

		this.Multiply(n);
	}

	private void MultiplySlow(ReadOnlySpan<uint> other)
	{
		var span = this.ValueSpan;
		uint?[] rentedArray = null;

		Span<uint> buffer = unchecked((uint)span.Length) <= StackAllocThreshold ? stackalloc uint[StackAllocThreshold] : (rentedArray = ArrayPool<uint>.Shared.Rent(span.Length));
		try
		{
			var left = buffer.Slice(0, span.Length);
			span.CopyTo(left);

			this.MultiplySlow(left, other);
		}
		finally
		{
			if (rentedArray is not null)
			{
				var clearArray = true;

				try
				{
					if (unchecked((uint)span.Length <= (uint)rentedArray.Length))
					{
						if (span.Length != 0)
							Array.Clear(rentedArray, 0, span.Length);

						clearArray = false;
					}
				}
				finally
				{
					ArrayPool<uint>.Shared.Return(rentedArray, clearArray: clearArray);
				}
			}
		}
	}

	private void MultiplySlow(ReadOnlySpan<uint> left, ReadOnlySpan<uint> right)
	{
		this.MultiplySlow(in MemoryMarshal.GetReference(left), unchecked((uint)left.Length), in MemoryMarshal.GetReference(right), unchecked((uint)right.Length));
	}

	private void MultiplySlow(scoped ref readonly uint left, uint leftLength, scoped ref readonly uint right, uint rightLength)
	{
		var value = this.Value.AsSpan();

		// TODO: Need to figure out how to do this?

		ref readonly var large = ref left;
		var largeLength = leftLength;
		ref readonly var small = ref right;
		var smallLength = rightLength;

		if (leftLength < rightLength)
		{
			large = ref right;
			largeLength = rightLength;
			small = ref left;
			smallLength = leftLength;
		}

		var maxResultLength = unchecked(smallLength + largeLength);
		Contract.Assert(maxResultLength >= smallLength);

		// TODO: Can't resize until we've read the entirety of `value`.
		var maxResultLength = unchecked(smallLength + largeLength);
		var resultLength = maxResultLength;

		if (maxResultLength < smallLength)
			OverflowException.Throw();

		var buffer = this.EnsureCapacity(maxResultLength, copy: false);
		buffer.Slice(0, maxResultLength).Clear();

		var smallIndex = 0u;
		var resultStartIndex = 0u;

		ref var result = ref MemoryMarshal.GetReference(buffer);

		while(smallIndex < smallLength)
		{
			// Multiply each block of large BigNum.
			var s = Unsafe.Add(in small, smallIndex++);

			if (s != 0)
			{
				var largeIndex = 0u;
				var resultIndex = resultStartIndex++;

				var carry = 0u;
				do
				{
					ref var r = ref Unsafe.Add(ref result, resultIndex++);
					var l = Unsafe.Add(in large, largeIndex++);

					var product = unchecked(r + ((ulong)s * l) + carry);
					carry = unchecked((uint)(product >>> 32));
					r = unchecked((uint)product);

				} while (largeIndex < largeLength);

				Unsafe.Add(ref result, resultIndex, unchecked((uint)carry));
			}
		}

		if ((maxResultLength > 0) && (Unsafe.Add(ref result, unchecked(maxResultLength - 1)) == 0))
		{
			resultLength--;
		}

		this.length = resultLength;
	}

	private void Multiply(uint value)
	{
		if (!this.TryMultiply(value))
			OverflowException.Throw();
	}
	private bool TryMultiply(uint value)
	{
		if (value <= 1)
		{
			if (value == 0)
				this.SetZero();

			return true;
		}

		if (this.length <= 1)
		{
			this.Set(unchecked((ulong)this.ToUInt32Truncating() * value));
			return true;
		}

		var i = 0u;
		var carry = 0u;

		do
		{
			var product = unchecked(((ulong)this.buffer[i] * value) + carry);
			this.buffer[i] = unchecked((uint)product);
			carry = unchecked((uint)product >>> 32);
		} while (unchecked(++i) < this.length);

		if (carry != 0)
		{
			var length = unchecked(this.length + 1);
			if (unchecked((uint)length) is 0 or > int.MaxValue)
				return false;

			var buffer = this.EnsureCapacity(length);
			buffer[i] = carry;
			this.length = length;
		}

		return true;
	}

	#endregion

	#region Add

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Add(uint value)
	{
		if (this.length == 0)
		{
			this.Set(value);
			return;
		}

		if (unchecked(this.buffer[0] += value) < value)
			this.CarryAdd();
	}

	private void CarryAdd()
	{
		var i = 0u;

		var length = this.length;

		if (!CarryAdd(this.buffer.Slice(0, length)))
		{
			// Still have an extra carry.

			var newLength = unchecked(length + 1);
			this.EnsureCapacity(newLength)[length] = 1;
			this.length = newLength;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		static bool CarryAdd(Span<uint> span)
		{
			return CarryAdd(in MemoryMarshal.GetReference(span), span.Length);

			static bool CarryAdd(ref uint reference, int length)
			{
				var i = 0;

				while (unchecked((uint)++i < (uint)length))
				{
					ref var location = ref Unsafe.Add(ref reference, unchecked((nint)(nuint)(uint)i));

					if (unchecked(++location) > 0)
						return true; // No carry.
				}

				return false;
			}
		}
	}

	#endregion

	#region Set

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private void SetZero()
	{
		this.length = 0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Set(uint value)
	{
		if (value == 0)
		{
			this.SetZero();
		}
		else
		{
			this.SetNonZero(value);
		}
	}

	private void SetNonZero(uint value)
	{
		Contract.Assert(value != 0);

		var buffer = this.EnsureCapacity(1);

		buffer[0] = value;
		this.length = 1;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Set(ulong value)
	{
		if (value <= uint.MaxValue)
		{
			this.Set(unchecked((uint)value));
		}
		else
		{
			this.SetNonUInt32(value);
		}
	}

	private void SetNonUInt32(ulong value)
	{
		Contract.Assert(value > uint.MaxValue);

		var buffer = this.EnsureCapacity(2);

		buffer[0] = unchecked((uint)value);
		buffer[1] = unchecked((uint)(value >>> 32));

		this.length = 2;
	}

	public void Set(UBigInteger value)
	{
		if (value.TryGetUInt64(out var n))
		{
			this.Set(n);
			return;
		}
		else
		{
			this.Set(value.AsSpan());
		}
	}

	private void Set(ReadOnlySpan<uint> buffer)
	{
		if (unchecked((uint)buffer.Length > (uint)this.buffer.Length))
		{
			this.SetWithResize(buffer);
		}
		else
		{
			buffer.CopyTo(this.buffer);
			this.length = buffer.Length;
		}
	}

	private void SetWithResize(ReadOnlySpan<uint> buffer)
	{
		Contract.Assert(unchecked((uint)buffer.Length > (uint)this.buffer.Length));

		var length = this.length;

		var oldRentedArray = this.rentedArray;
		Span<uint> newBuffer;

		var newRentedArray = ArrayPool<uint>.Shared.Rent(buffer.Length);
		try
		{
			newBuffer = newRentedArray;
			buffer.CopyTo(newBuffer);
		}
		catch (Exception)
		{
			ArrayPool<uint>.Shared.Return(newRentedArray);
			throw;
		}

		this.rentedArray = newRentedArray;
		this.buffer = newBuffer;
		this.length = buffer.Length;

		ReturnArray(oldRentedArray, length);
	}

	#endregion

	private readonly uint ToUInt32Truncating()
	{
		var result = 0u;

		if (this.length > 0)
			result = this.buffer[0];

		return result;
	}

	private readonly ulong ToUInt64Truncating()
	{
		var result = 0uL;

		if (unchecked((uint)this.length) > 0)
		{
			result = this.buffer[0];

			if (unchecked((uint)this.length) > 1)
				result |= unchecked((ulong)this.buffer[1] << 32);
		}

		return result;
	}

	private Span<uint> EnsureCapacity(int capacity, bool copy = true)
	{
		Contract.Assert(capacity >= 0);

		var buffer = this.buffer;

		if (unchecked((uint)buffer.Length >= (uint)capacity))
			return buffer;

		var length = this.length;
		Contract.Assert(unchecked((uint)length) <= unchecked((uint)buffer.Length));

		var oldRentedArray = this.rentedArray;
		Span<uint> newBuffer;
		var newRentedArray = ArrayPool<uint>.Shared.Rent(capacity);

		try
		{
			newBuffer = newRentedArray;
			if (copy && length != 0)
				buffer.Slice(0, length).CopyTo(this.buffer);

		}
		catch (Exception)
		{
			ArrayPool<uint>.Shared.Return(newRentedArray);
			throw;
		}

		this.rentedArray = rentedArray;
		this.buffer = newBuffer;

		ReturnArray(oldRentedArray, length);

		return buffer;
	}

	private static bool ReturnArray([NotNullWhen(true)] uint[]? array, int length)
	{
		if (array is null)
			return false;

		var clearArray = true;
		try
		{
			if (unchecked((uint)length <= (uint)array.Length))
			{
				if (length != 0)
					Array.Clear(array, 0, length);

				clearArray = false;
			}
		}
		finally
		{
			ArrayPool<uint>.Shared.Return(array, clearArray: clearArray);
		}

		return true;
	}

	public void AppendDigit(uint value)
	{
		ArgumentOutOfRangeException.ThrowIfGreaterThan(value, 9);

		this.Multiply(10);
		this.Add(value);
	}

	public void Dispose()
	{
		var rentedArray = this.rentedArray;

		if (rentedArray is not null)
		{
			var length = this.length;

			this.buffer = default;
			this.rentedArray = null;

			var clearArray = true;
			try
			{
				if (unchecked((uint)length <= (uint)rentedArray.Length))
				{
					if (length != 0)
						Array.Clear(rentedArray, 0, length);

					clearArray = false;
				}
			}
			finally
			{
				ArrayPool<uint>.Shared.Return(rentedArray, clearArray: clearArray);
			}
		}
	}
}
