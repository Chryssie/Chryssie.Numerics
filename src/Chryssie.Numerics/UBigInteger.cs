using System.Buffers;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Diagnostics.Contracts;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace System.Numerics;

internal static class UBigIntegerUtil
{
	#region get UInt32

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static bool IsUInt32(ReadOnlySpan<uint> span) => IsUInt32(in MemoryMarshal.GetReference(span), span.Length);
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static bool IsUInt32(scoped ref readonly uint reference, int length)
	{
		Contract.Assert(IsValid(in reference, length));
		return unchecked((uint)length) <= 1;
	}

	internal static bool TryGetUInt32Checked(ReadOnlySpan<uint> span, out uint value) => TryGetUInt32Checked(in MemoryMarshal.GetReference(span), span.Length, out value);
	internal static bool TryGetUInt32Checked(ref readonly uint reference, int length, out uint value)
	{
		value = GetUInt32Truncating(in reference, length);
		return IsUInt32(in reference, length);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static uint GetUInt32Truncating(ReadOnlySpan<uint> span) => GetUInt32Truncating(in MemoryMarshal.GetReference(span), span.Length);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static uint GetUInt32Truncating(ref readonly uint reference, int length)
	{
		Contract.Assert(IsValid(in reference, length));
		var result = 0u;

		if (unchecked((uint)length) > 0)
			result = reference;

		return result;
	}

	#endregion

	#region get UInt64

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static bool IsUInt64(ReadOnlySpan<uint> span) => IsUInt64(in MemoryMarshal.GetReference(span), span.Length);
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static bool IsUInt64(scoped ref readonly uint reference, int length)
	{
		Contract.Assert(IsValid(in reference, length));
		return unchecked((uint)length) <= 2;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static bool TryGetUInt64Checked(ReadOnlySpan<uint> span, out ulong value) => TryGetUInt64Checked(in MemoryMarshal.GetReference(span), span.Length, out value);
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static bool TryGetUInt64Checked(scoped ref readonly uint reference, int length, out ulong value)
	{
		value = GetUInt64Truncating(in reference, length);
		return IsUInt64(in reference, length);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static ulong GetUInt64Truncating(ReadOnlySpan<uint> span) => GetUInt64Truncating(in MemoryMarshal.GetReference(span), span.Length);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static ulong GetUInt64Truncating(ref readonly uint reference, int length)
	{
		Contract.Assert(IsValid(in reference, length));
		var result = 0uL;

		if (unchecked((uint)length) > 0)
		{
			result = reference;

			if (unchecked((uint)length) > 1)
				result |= unchecked((ulong)Unsafe.Add(in reference, 1u) << 32);

		}

		return result;
	}

	#endregion

	#region IsValid

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static bool IsValid(ReadOnlySpan<uint> buffer) => IsValid(in MemoryMarshal.GetReference(buffer), buffer.Length);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static bool IsValid(scoped ref readonly uint reference, int length)
		=> length == 0 || Unsafe.Add(in reference, unchecked((nint)(nuint)(uint)(length - 1))) != 0;

	#endregion

	#region FindValidLength

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static int FindValidLength(ReadOnlySpan<uint> buffer) => FindValidLength(in MemoryMarshal.GetReference(buffer), buffer.Length);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static int FindValidLength(scoped ref readonly uint reference, int length)
	{
		var i = SpanExtensions.LastIndexOfAnyExcept(in reference, length, 0u);

		Contract.Assert(i is -1 || unchecked((uint)i < (uint)length));

		return unchecked(i + 1);
	}

	#endregion

	#region Pow10

	private const int Pow10UInt32TableLength = 10;
	private static ReadOnlySpan<uint> Pow10UInt32Table => [
		1,          // 10^0
        10,         // 10^1
        100,        // 10^2
        1000,       // 10^3
        10000,      // 10^4
        100000,     // 10^5
        1000000,    // 10^6
        10000000,   // 10^7
        // These last two are accessed only by MultiplyPow10.
        100000000,  // 10^8
        1000000000, // 10^9
	];

	private const int Pow10BigNumTableIndicesLength = 7;
	private static ReadOnlySpan<int> Pow10BigNumTableIndices => [
		0,          // 10^16
        3,          // 10^32
        8,         // 10^64
        16,         // 10^128
        31,         // 10^256
        59,         // 10^512
        114,        // 10^1024
	];

	private const int MaxExponent = Pow10UInt32TableLength + Pow10BigNumTableIndicesLength;

	private static ReadOnlySpan<uint> Pow10BigNumTable => [
        //// 10^8
        //1,          // length
        //100000000,  // blocks

        // 10^16
        2,          // length
        0x6FC10000, // blocks
        0x002386F2,

        // 10^32
        4,          // length
        0x00000000, // blocks
        0x85ACEF81,
		0x2D6D415B,
		0x000004EE,

        // 10^64
        7,          // length
        0x00000000, // blocks
        0x00000000,
		0xBF6A1F01,
		0x6E38ED64,
		0xDAA797ED,
		0xE93FF9F4,
		0x00184F03,

        // 10^128
        14,         // length
        0x00000000, // blocks
        0x00000000,
		0x00000000,
		0x00000000,
		0x2E953E01,
		0x03DF9909,
		0x0F1538FD,
		0x2374E42F,
		0xD3CFF5EC,
		0xC404DC08,
		0xBCCDB0DA,
		0xA6337F19,
		0xE91F2603,
		0x0000024E,

        // 10^256
        27,         // length
        0x00000000, // blocks
        0x00000000,
		0x00000000,
		0x00000000,
		0x00000000,
		0x00000000,
		0x00000000,
		0x00000000,
		0x982E7C01,
		0xBED3875B,
		0xD8D99F72,
		0x12152F87,
		0x6BDE50C6,
		0xCF4A6E70,
		0xD595D80F,
		0x26B2716E,
		0xADC666B0,
		0x1D153624,
		0x3C42D35A,
		0x63FF540E,
		0xCC5573C0,
		0x65F9EF17,
		0x55BC28F2,
		0x80DCC7F7,
		0xF46EEDDC,
		0x5FDCEFCE,
		0x000553F7,

        // 10^512
        54,         // length
        0x00000000, // blocks
        0x00000000,
		0x00000000,
		0x00000000,
		0x00000000,
		0x00000000,
		0x00000000,
		0x00000000,
		0x00000000,
		0x00000000,
		0x00000000,
		0x00000000,
		0x00000000,
		0x00000000,
		0x00000000,
		0x00000000,
		0xFC6CF801,
		0x77F27267,
		0x8F9546DC,
		0x5D96976F,
		0xB83A8A97,
		0xC31E1AD9,
		0x46C40513,
		0x94E65747,
		0xC88976C1,
		0x4475B579,
		0x28F8733B,
		0xAA1DA1BF,
		0x703ED321,
		0x1E25CFEA,
		0xB21A2F22,
		0xBC51FB2E,
		0x96E14F5D,
		0xBFA3EDAC,
		0x329C57AE,
		0xE7FC7153,
		0xC3FC0695,
		0x85A91924,
		0xF95F635E,
		0xB2908EE0,
		0x93ABADE4,
		0x1366732A,
		0x9449775C,
		0x69BE5B0E,
		0x7343AFAC,
		0xB099BC81,
		0x45A71D46,
		0xA2699748,
		0x8CB07303,
		0x8A0B1F13,
		0x8CAB8A97,
		0xC1D238D9,
		0x633415D4,
		0x0000001C,

        // 10^1024
        107,        // length
        0x00000000, // blocks
        0x00000000,
		0x00000000,
		0x00000000,
		0x00000000,
		0x00000000,
		0x00000000,
		0x00000000,
		0x00000000,
		0x00000000,
		0x00000000,
		0x00000000,
		0x00000000,
		0x00000000,
		0x00000000,
		0x00000000,
		0x00000000,
		0x00000000,
		0x00000000,
		0x00000000,
		0x00000000,
		0x00000000,
		0x00000000,
		0x00000000,
		0x00000000,
		0x00000000,
		0x00000000,
		0x00000000,
		0x00000000,
		0x00000000,
		0x00000000,
		0x00000000,
		0x2919F001,
		0xF55B2B72,
		0x6E7C215B,
		0x1EC29F86,
		0x991C4E87,
		0x15C51A88,
		0x140AC535,
		0x4C7D1E1A,
		0xCC2CD819,
		0x0ED1440E,
		0x896634EE,
		0x7DE16CFB,
		0x1E43F61F,
		0x9FCE837D,
		0x231D2B9C,
		0x233E55C7,
		0x65DC60D7,
		0xF451218B,
		0x1C5CD134,
		0xC9635986,
		0x922BBB9F,
		0xA7E89431,
		0x9F9F2A07,
		0x62BE695A,
		0x8E1042C4,
		0x045B7A74,
		0x1ABE1DE3,
		0x8AD822A5,
		0xBA34C411,
		0xD814B505,
		0xBF3FDEB3,
		0x8FC51A16,
		0xB1B896BC,
		0xF56DEEEC,
		0x31FB6BFD,
		0xB6F4654B,
		0x101A3616,
		0x6B7595FB,
		0xDC1A47FE,
		0x80D98089,
		0x80BDA5A5,
		0x9A202882,
		0x31EB0F66,
		0xFC8F1F90,
		0x976A3310,
		0xE26A7B7E,
		0xDF68368A,
		0x3CE3A0B8,
		0x8E4262CE,
		0x75A351A2,
		0x6CB0B6C9,
		0x44597583,
		0x31B5653F,
		0xC356E38A,
		0x35FAABA6,
		0x0190FBA0,
		0x9FC4ED52,
		0x88BC491B,
		0x1640114A,
		0x005B8041,
		0xF4F3235E,
		0x1E8D4649,
		0x36A8DE06,
		0x73C55349,
		0xA7E6BD2A,
		0xC1A6970C,
		0x47187094,
		0xD2DB49EF,
		0x926C3F5B,
		0xAE6209D4,
		0x2D433949,
		0x34F4A3C6,
		0xD4305D94,
		0xD9D61A05,
		0x00000325,

        // 10 Trailing blocks to ensure MaxBlockCount
        0x00000000,
		0x00000000,
		0x00000000,
		0x00000000,
		0x00000000,
		0x00000000,
		0x00000000,
		0x00000000,
		0x00000000,
		0x00000000,
	];

	internal static uint Pow10UInt32(uint exponent)
	{

		Contract.Assert(Pow10UInt32Table.Length is 10);

		if (exponent > Pow10UInt32TableLength)
			OverflowException.Throw();

		return Unsafe.Add(in MemoryMarshal.GetReference(Pow10UInt32Table), unchecked((nint)(nuint)exponent));
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static ReadOnlySpan<uint> Pow10Span(uint exponent)
	{
		if (!TryGetPow10Span(exponent, out var span))
			OverflowException.Throw();

		return span;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static bool TryGetPow10Span(uint exponent, out ReadOnlySpan<uint> span)
	{
		Contract.Assert(Pow10UInt32Table.Length == Pow10UInt32TableLength);

		if (exponent <= Pow10UInt32TableLength)
		{
			span = Pow10UInt32Table.Slice(unchecked((int)exponent), 1);
			return true;
		}

		return Pow10BigNumSpan(unchecked((int)exponent - 9), out span);

		static bool Pow10BigNumSpan(int index, out ReadOnlySpan<uint> span)
		{
			var bigTableIndicies = Pow10BigNumTableIndices;

			if (unchecked((uint)index >= (uint)bigTableIndicies.Length))
			{
				span = default;
				return false;
			}

			var tableIndex = Unsafe.Add(in MemoryMarshal.GetReference(bigTableIndicies), unchecked((nint)(nuint)(uint)index));

			var bigTable = Pow10BigNumTable;

			span = bigTable.Slice(unchecked(tableIndex + 1), unchecked((int)bigTable[tableIndex]));
			return true;
		}
	}

	#endregion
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
