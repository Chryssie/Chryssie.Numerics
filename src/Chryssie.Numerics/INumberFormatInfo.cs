namespace System.Numerics;

internal interface INumberFormatInfo<TChar>
{
	ReadOnlySpan<TChar> CurrencySymbol { get; }
	ReadOnlySpan<TChar> CurrencyDecimalSeparator { get; }
	ReadOnlySpan<TChar> CurrencyGroupSeparator { get; }
	ReadOnlySpan<TChar> NumberDecimalSeparator { get; }
	ReadOnlySpan<TChar> NumberGroupSeparator { get; }
	ReadOnlySpan<TChar> PositiveSign { get; }

	ReadOnlySpan<TChar> NegativeSign { get; }

	int NumberNegativePattern { get; }
	bool AllowHyphenDuringParsing { get; }
}


//internal readonly ref struct UBigInteger
//{
//	public static UBigInteger Zero => default;
//	public static UBigInteger One => new(1);
//	public static UBigInteger UInt32MaxValue => new(0xFFFF_FFFF);
//	public static UBigInteger UInt64MaxValue => new(0xFFFF_FFFF, 0xFFFF_FFFF);
//	public static UBigInteger DecimalMaxValue => new(0xFFFF_FFFF, 0xFFFF_FFFF, 0xFFFF_FFFF);

//	public static bool IsZero(UBigInteger value)
//	{
//		Contract.Assert(IsValid(value));

//		return value.buffer.Length == 0;
//	}

//	internal static bool IsUInt32(UBigInteger value) => unchecked((uint)value.buffer.Length) <= 1;
//	internal static bool IsUInt64(UBigInteger value) => unchecked((uint)value.buffer.Length) <= 2;

//	internal readonly bool TryGetUInt32(out uint value)
//	{
//		value = UBigIntegerUtil.GetUInt32Truncating(this.buffer);
//		return this.Length <= 1;
//	}
//	internal readonly bool TryGetUInt64(out ulong value)
//	{
//		value = UBigIntegerUtil.GetUInt64Truncating(this.buffer);
//		return this.Length <= 2;
//	}

//	internal static uint Pow10UInt32(uint exponent) => UBigIntegerUtil.Pow10UInt32(exponent);

//	internal static UBigInteger Pow10(uint exponent) => new(UBigIntegerUtil.Pow10Span(exponent));

//	internal static bool TryGetPow10(uint exponent, out UBigInteger value)
//	{
//		var result = UBigIntegerUtil.TryGetPow10Span(exponent, out var span);
//		value = new(span);
//		return result;
//	}

//	private readonly ReadOnlySpan<uint> buffer;

//	internal readonly ReadOnlySpan<uint> AsSpan() => this.buffer;

//	internal static bool IsValid(ReadOnlySpan<uint> buffer) => buffer.Length is 0 || buffer[^1] != 0;

//	internal static bool IsValid(UBigInteger value) => IsValid(value.buffer);

//	internal UBigInteger([UnscopedRef] params ReadOnlySpan<uint> buffer)
//	{
//		Contract.Assert(buffer.Length is 0 || buffer[^1] != 0);
//		this.buffer = buffer;
//	}

//	private readonly ref readonly uint Reference
//	{
//		[MethodImpl(MethodImplOptions.AggressiveInlining)]
//		get => ref MemoryMarshal.GetReference(this.buffer);
//	}

//	private readonly uint Length
//	{
//		[MethodImpl(MethodImplOptions.AggressiveInlining)]
//		get => unchecked((uint)this.buffer.Length);
//	}

//	//internal static void Add<TResult>(UBigInteger left, UBigInteger right, scoped ref TResult result)
//	//	where TResult : notnull, IAddResult
//	//{
//	//	Contract.Assert(IsValid(left));
//	//	Contract.Assert(IsValid(right));

//	//	var large = left.buffer;
//	//	var small = right.buffer;

//	//	if (unchecked((uint)left.buffer.Length < (uint)right.buffer.Length))
//	//	{
//	//		large = right.buffer;
//	//		small = left.buffer;
//	//	}

//	//	Add(
//	//		small: in MemoryMarshal.GetReference(small), smallLength: small.Length,
//	//		large: in MemoryMarshal.GetReference(large), largeLength: large.Length,
//	//		result: ref result
//	//	);

//	//	static void Add(scoped ref readonly uint small, int smallLength, scoped ref readonly uint large, int largeLength, scoped ref TResult result)
//	//	{
//	//		result.Length = largeLength;

//	//		// Add each block and add carry the overflow to the next block
//	//		ulong carry = 0uL;

//	//		var largeIndex = 0u;
//	//		var smallIndex = 0u;

//	//		var resultIndex = 0;

//	//		while (smallIndex < smallLength)
//	//		{
//	//			var sum = unchecked(carry + Unsafe.Add(in large, (largeIndex++)) + Unsafe.Add(in small, (smallIndex++)));
//	//			carry = sum >>> 32;
//	//			result.buffer[unchecked(resultIndex++)] = unchecked((uint)sum);
//	//		}

//	//		while (unchecked((uint)largeIndex < (uint)largeLength))
//	//		{
//	//			var sum = unchecked(carry + Unsafe.Add(ref large, largeIndex++));
//	//			carry = sum >>> 32;
//	//			result[unchecked(resultIndex++)] = unchecked((uint)sum);
//	//		}

//	//		// If there's still a carry, append a new block
//	//		if (carry != 0)
//	//		{
//	//			Contract.Assert(carry == 1);
//	//			Contract.Assert(resultIndex == largeLength);

//	//			result.Length = unchecked(largeLength + 1);
//	//			result[resultIndex] = 1;
//	//		}
//	//	}
//	//}

//	//internal interface IAddResult
//	//{
//	//	int Length { set; }
//	//	uint this[int index] { set; }
//	//}

//	#region Comparisons

//	public static bool ReferenceEquals(UBigInteger left, UBigInteger right) => left.buffer == right.buffer;

//	#region uint

//	public readonly int CompareTo(uint other)
//	{
//		Contract.Assert(IsValid(this));

//		var length = this.Length;

//		if (length > 1)
//			return 1;

//		if (length < 1)
//			return other == 0 ? 0 : -1;

//		var value = this.Reference;

//		if (value > other)
//			return 1;
//		if (value < other)
//			return -1;

//		return 0;
//	}

//	public readonly bool Equals(uint other)
//	{
//		Contract.Assert(IsValid(this));

//		return other == 0 ? IsZero(this) : this.Length == 1 && this.Reference == other;
//	}

//	public static bool operator ==(UBigInteger left, uint right) => left.Equals(right);
//	public static bool operator !=(UBigInteger left, uint right) => !(left == right);

//	public static bool operator >(UBigInteger left, uint right)
//	{
//		Contract.Assert(IsValid(left));

//		return left.Length == 1 ? left.Reference > right : left.Length > 1;
//	}
//	public static bool operator <(UBigInteger left, uint right)
//	{
//		Contract.Assert(IsValid(left));

//		return left.Length == 1 ? left.Reference < right : (left.Length < 1 && right != 0);
//	}

//	public static bool operator >=(UBigInteger left, uint right) => !(left < right);
//	public static bool operator <=(UBigInteger left, uint right) => !(left > right);

//	public static bool operator ==(uint left, UBigInteger right) => right == left;
//	public static bool operator !=(uint left, UBigInteger right) => right != left;

//	public static bool operator >(uint left, UBigInteger right) => right < left;
//	public static bool operator <(uint left, UBigInteger right) => right > left;
//	public static bool operator >=(uint left, UBigInteger right) => right <= left;
//	public static bool operator <=(uint left, UBigInteger right) => right >= left;

//	#endregion

//	#region uint

//	public readonly int CompareTo(ulong other)
//	{
//		if (other <= uint.MaxValue)
//			return this.CompareTo(unchecked((uint)other));

//		Contract.Assert(IsValid(this));

//	}

//	public readonly bool Equals(ulong other)
//	{
//		if (other <= uint.MaxValue)
//			return this.Equals(unchecked((uint)other));

//		Contract.Assert(IsValid(this));

//		return other == 0 ? IsZero(this) : this.Length == 1 && this.Reference == other;
//	}

//	public static bool operator ==(UBigInteger left, ulong right) => left.Equals(right);
//	public static bool operator !=(UBigInteger left, ulong right) => !(left == right);

//	public static bool operator >(UBigInteger left, ulong right)
//	{
//		if (right <= uint.MaxValue)
//			return left > unchecked((uint)right);

//		Contract.Assert(IsValid(left));

//		if (left.Length != 2)
//			return left.Length > 2;

//		ref readonly var reference = ref left.Reference;

//		ulong l = reference;
//		l |= unchecked((ulong)Unsafe.Add(in reference, 1u) << 32);

//		return l > right;
//	}
//	public static bool operator <(UBigInteger left, ulong right)
//	{
//		if (right <= uint.MaxValue)
//			return left < unchecked((uint)right);

//		Contract.Assert(IsValid(left));

//		if (left.Length != 2)
//			return left.Length < 2;

//		ref readonly var reference = ref left.Reference;

//		ulong l = reference;
//		l |= unchecked((ulong)Unsafe.Add(in reference, 1u) << 32);

//		return l < right;
//	}

//	public static bool operator >=(UBigInteger left, ulong right) => !(left < right);
//	public static bool operator <=(UBigInteger left, ulong right) => !(left > right);

//	public static bool operator ==(ulong left, UBigInteger right) => right == left;
//	public static bool operator !=(ulong left, UBigInteger right) => right != left;

//	public static bool operator >(ulong left, UBigInteger right) => right < left;
//	public static bool operator <(ulong left, UBigInteger right) => right > left;
//	public static bool operator >=(ulong left, UBigInteger right) => right <= left;
//	public static bool operator <=(ulong left, UBigInteger right) => right >= left;

//	#endregion

//	#region UBigInteger

//	[MethodImpl(MethodImplOptions.AggressiveInlining)]
//	public readonly int CompareTo(UBigInteger other)
//	{
//		Contract.Assert(IsValid(this));
//		Contract.Assert(IsValid(other));

//		var length = this.Length;

//		if (length != other.Length)
//			return length < other.Length ? -1 : 1;

//		return Compare(in this.Reference, in other.Reference, length);

//		static int Compare(scoped ref readonly uint left, scoped ref readonly uint right, uint length)
//		{
//			var result = 0;

//			var i = length;

//			while (unchecked(--i) != uint.MaxValue)
//			{
//				var l = Unsafe.Add(in left, i);
//				var r = Unsafe.Add(in right, i);

//				result = l.CompareTo(r);

//				if (result != 0)
//					break;
//			}

//			return result;
//		}
//	}

//	public readonly bool Equals(UBigInteger other)
//	{
//		Contract.Assert(IsValid(this));
//		Contract.Assert(IsValid(other));

//		return this.buffer == other.buffer || this.buffer.SequenceEqual(other.buffer);
//	}

//	public static bool operator ==(UBigInteger left, UBigInteger right) => left.Equals(right);
//	public static bool operator !=(UBigInteger left, UBigInteger right) => !(left == right);

//	public static bool operator >(UBigInteger left, UBigInteger right)
//	{
//		Contract.Assert(IsValid(left));
//		Contract.Assert(IsValid(right));

//		if (ReferenceEquals(left, right))
//			return false;

//		if (left.Length > right.Length)
//			return true;

//		return left.Length == right.Length && GreaterThan(in left.Reference, in right.Reference, left.Length);

//		static bool GreaterThan(scoped ref readonly uint left, scoped ref readonly uint right, uint length)
//		{
//			var i = length;

//			while (unchecked(--i) != uint.MaxValue)
//			{
//				var l = Unsafe.Add(in left, i);
//				var r = Unsafe.Add(in right, i);

//				if (l != r)
//				{
//					if (l > r)
//						return true;

//					break;
//				}
//			}

//			return false;
//		}
//	}
//	public static bool operator <(UBigInteger left, UBigInteger right)
//	{
//		Contract.Assert(IsValid(left));
//		Contract.Assert(IsValid(right));

//		if (ReferenceEquals(left, right))
//			return false;

//		if (left.Length < right.Length)
//			return true;

//		return left.Length == right.Length && LessThan(in left.Reference, in right.Reference, left.Length);

//		static bool LessThan(scoped ref readonly uint left, scoped ref readonly uint right, uint length)
//		{
//			var i = length;

//			while (unchecked(--i) != uint.MaxValue)
//			{
//				var l = Unsafe.Add(in left, i);
//				var r = Unsafe.Add(in right, i);

//				if (l != r)
//				{
//					if (l < r)
//						return true;

//					break;
//				}
//			}

//			return false;
//		}
//	}

//	public static bool operator >=(UBigInteger left, UBigInteger right) => !(left < right);
//	public static bool operator <=(UBigInteger left, UBigInteger right) => !(left > right);

//	#endregion

//	#endregion

//	#region Conversions

//	public static explicit operator uint(UBigInteger value)
//	{
//		var result = 0u;

//		if (value.Length > 0)
//			result = value.Reference;

//		return result;
//	}
//	public static explicit operator ulong(UBigInteger value)
//	{
//		var result = 0uL;

//		if (value.Length > 0)
//		{
//			ref readonly var reference = ref value.Reference;

//			result = reference;

//			if (value.Length > 1)
//				result |= unchecked((ulong)Unsafe.Add(in reference, 1u)) << 32;
//		}

//		return result;
//	}
//	public static explicit operator checked uint(UBigInteger value)
//	{
//		Contract.Assert(IsValid(value));

//		if (value.Length > 1)
//			OverflowException.Throw();

//		return unchecked((uint)value);
//	}
//	public static explicit operator checked ulong(UBigInteger value)
//	{
//		Contract.Assert(IsValid(value));

//		if (value.Length > 2)
//			OverflowException.Throw();

//		return unchecked((ulong)value);
//	}

//	#endregion

//	[Obsolete("", error: true)]
//#pragma warning disable CS0809 // Obsolete member overrides non-obsolete member
//	public override bool Equals([NotNullWhen(true)] object? obj) => throw new NotSupportedException();
//#pragma warning restore CS0809 // Obsolete member overrides non-obsolete member
//	[Obsolete("", error: true)]
//#pragma warning disable CS0809 // Obsolete member overrides non-obsolete member
//	public override int GetHashCode() => throw new NotSupportedException();
//#pragma warning restore CS0809 // Obsolete member overrides non-obsolete member
//}
