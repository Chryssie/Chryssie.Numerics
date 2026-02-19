using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Diagnostics.Contracts;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System.Numerics;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
internal unsafe struct ValueBigInteger
{
	// The longest binary mantissa requires: explicit mantissa bits + abs(min exponent)
	// * Half:     10 +    14 =    24
	// * Single:   23 +   126 =   149
	// * Double:   52 +  1022 =  1074
	// * Quad:    112 + 16382 = 16494
	private const int BitsForLongestBinaryMantissa = 1074;

	// The longest digit sequence requires: ceil(log2(pow(10, max significant digits + 1 rounding digit)))
	// * Half:    ceil(log2(pow(10,    21 + 1))) =    74
	// * Single:  ceil(log2(pow(10,   112 + 1))) =   376
	// * Double:  ceil(log2(pow(10,   767 + 1))) =  2552
	// * Quad:    ceil(log2(pow(10, 11563 + 1))) = 38415
	private const int BitsForLongestDigitSequence = 2552;

	// We require BitsPerBlock additional bits for shift space used during the pre-division preparation
	private const int MaxBits = BitsForLongestBinaryMantissa + BitsForLongestDigitSequence + BitsPerBlock;

	private const int BitsPerBlock = sizeof(int) * 8;

	// We need one extra block to make our shift left algorithm significantly simpler
	internal const int MaxBlockCount = ((MaxBits + (BitsPerBlock - 1)) / BitsPerBlock) + 1;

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
        1000000000  // 10^9
	];

	private static ReadOnlySpan<int> Pow10BigNumTableIndices => [
		1 + 2 + 3 + 4 + 0,          // 10^8
        1 + 2 + 3 + 4 + 2,          // 10^16
        1 + 2 + 3 + 4 + 5,          // 10^32
        1 + 2 + 3 + 4 + 10,         // 10^64
        1 + 2 + 3 + 4 + 18,         // 10^128
        1 + 2 + 3 + 4 + 33,         // 10^256
        1 + 2 + 3 + 4 + 61,         // 10^512
        1 + 2 + 3 + 4 + 116,        // 10^1024
	];

	public static ref readonly ValueBigInteger Zero => ref GetConstant(0);
	public static ref readonly ValueBigInteger UInt32MaxValue => ref GetConstant(1);
	public static ref readonly ValueBigInteger UInt64MaxValue => ref GetConstant(3);
	public static ref readonly ValueBigInteger DecimalMaxValue => ref GetConstant(6);

	private static ReadOnlySpan<uint> ConstantsTable => [
		// Zero
		0,           // length
		// UInt32.MaxValue
		1,           // length
		0xFFFFFFFF,  // blocks
		// UInt64.MaxValue
		2,           // length
		0xFFFFFFFF,  // blocks
		0xFFFFFFFF,
		// Decimal.MaxValue
		3,           // length
		0xFFFFFFFF,  // blocks
		0xFFFFFFFF,
		0xFFFFFFFF,
		
        // 10^8
        1,          // length
        100000000,  // blocks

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

	private uint length;
	private Blocks blocks;

	[StructLayout(LayoutKind.Sequential, Size = Size)]
	internal struct Blocks
	{
		public const int Size = sizeof(uint) * Length;
		public const int Length = MaxBlockCount;

		public fixed uint Item[Length];
	}

	private static ReadOnlySpan<byte> Log2DeBruijn => [
		00, 09, 01, 10, 13, 21, 02, 29,
		11, 14, 16, 18, 22, 25, 03, 30,
		08, 12, 20, 28, 15, 17, 24, 07,
		19, 27, 23, 06, 26, 05, 04, 31,
	];

	/// <summary>
	/// Returns the integer (floor) log of the specified value, base 2.
	/// Note that by convention, input value 0 returns 0 since Log(0) is undefined.
	/// Does not directly use any hardware intrinsics, nor does it incur branching.
	/// </summary>
	/// <param name="value">The value.</param>
	private static byte Log2SoftwareFallback(uint value)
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
			unchecked((IntPtr)(int)((value * 0x07C4ACDDu) >> 27))
		);
	}

	private static uint LeadingZeroCount(uint value)
	{
		if (value == 0)
			return 32;

		return 31u ^ Log2SoftwareFallback(value);
	}
	private static uint LeadingZeroCount(ulong value)
	{
		var hi = unchecked((uint)(value >>> 32));

		if (hi == 0)
			return unchecked(32 + LeadingZeroCount((uint)value));

		return LeadingZeroCount(hi);
	}

	public static uint CountSignificantBits(uint value)
	{
		return unchecked(32 - LeadingZeroCount(value));

	}

	public static uint CountSignificantBits(ulong value)
	{
		return unchecked(64 - LeadingZeroCount(value));
	}

	public static void DivRem(scoped ref readonly ValueBigInteger left, scoped ref readonly ValueBigInteger right, out ValueBigInteger quotient, out ValueBigInteger remainder)
	{
		Contract.Assert(!IsZero(in right));

		if (IsZero(in left))
		{
			SetZero(out quotient);
			SetZero(out remainder);
		}
		else
		{
			var leftLength = left.length;
			var rightLength = right.length;

			if (leftLength == 1 && rightLength == 1)
			{
				var (quo, rem) = Math.DivRem(left.blocks.Item[0], right.blocks.Item[0]);
				SetUInt32(out quotient, quo);
				SetUInt32(out remainder, rem);
			}
			else if (rightLength == 1)
			{
				// We can make the computation much simpler if the rhs is only one block

				var quoLength = leftLength;

				var rightValue = right.blocks.Item[0];
				var carry = 0uL;

				for (var i = unchecked(quoLength - 1); i != uint.MaxValue; _ = unchecked(--i))
				{
					var value = (carry << 32) | left.blocks.Item[i];
					(var digit, carry) = Math.DivRem(value, rightValue);

					if ((digit == 0) && (i == unchecked(quoLength - 1)))
					{
						_ = unchecked(--quoLength);
					}
					else
					{
						quotient.blocks.Item[i] = unchecked((uint)digit);
					}
				}

				quotient.length = quoLength;
				SetUInt32(out remainder, unchecked((uint)carry));
			}
			else if (rightLength > leftLength)
			{
				// Handle the case where we have no quotient
				SetZero(out quotient);
				SetValue(out remainder, in left);
			}
			else
			{
				DivRemSlow(
					leftLength: leftLength,
					rightLength: rightLength,
					left: in left,
					right: in right,
					quotient: out quotient,
					remainder: out remainder
				);
			}
		}

		static void DivRemSlow(uint leftLength, uint rightLength, scoped ref readonly ValueBigInteger left, scoped ref readonly ValueBigInteger right, out ValueBigInteger quotient, out ValueBigInteger remainder)
		{
			var quoLength = leftLength - rightLength + 1;
			SetValue(out remainder, in left);
			var remLength = leftLength;

			// Executes the "grammar-school" algorithm for computing q = a / b.
			// Before calculating q_i, we get more bits into the highest bit
			// block of the divisor. Thus, guessing digits of the quotient
			// will be more precise. Additionally we'll get r = a % b.

			var divHi = right.blocks.Item[rightLength - 1];
			var divLo = right.blocks.Item[rightLength - 2];

			// We measure the leading zeros of the divisor
			var shiftLeft = unchecked((int)LeadingZeroCount(divHi));
			var shiftRight = unchecked(32 - shiftLeft);

			// And, we make sure the most significant bit is set
			if (shiftLeft > 0)
			{
				divHi = (divHi << shiftLeft) | (divLo >> shiftRight);
				divLo <<= shiftLeft;

				if (rightLength > 2)
				{
					divLo |= (right.blocks.Item[rightLength - 3] >> shiftRight);
				}
			}

			// Then, we divide all of the bits as we would do it using
			// pen and paper: guessing the next digit, subtracting, ...
			for (var i = leftLength; i >= rightLength; i--)
			{
				var n = i - rightLength;
				var t = i < leftLength ? remainder.blocks.Item[i] : 0;

				var valHi = ((ulong)(t) << 32) | remainder.blocks.Item[i - 1];
				var valLo = i > 1 ? remainder.blocks.Item[i - 2] : 0;

				// We shifted the divisor, we shift the dividend too
				if (shiftLeft > 0)
				{
					valHi = (valHi << shiftLeft) | (valLo >> shiftRight);
					valLo <<= shiftLeft;

					if (i > 2)
					{
						valLo |= (remainder.blocks.Item[i - 3] >> shiftRight);
					}
				}

				// First guess for the current digit of the quotient,
				// which naturally must have only 32 bits...
				ulong digit = valHi / divHi;

				if (digit > uint.MaxValue)
				{
					digit = uint.MaxValue;
				}

				// Our first guess may be a little bit to big
				while (DivideGuessTooBig(digit, valHi, valLo, divHi, divLo))
				{
					digit--;
				}

				if (digit > 0)
				{
					// rem and rhs have different lifetimes here and compiler is warning
					// about potential for one to copy into the other. This is a place
					// ref scoped parameters would alleviate.
					// https://github.com/dotnet/roslyn/issues/64393
#pragma warning disable CS9080
					// Now it's time to subtract our current quotient
					var carry = SubtractDivisor(ref remainder, n, in right, digit);

					if (carry != t)
					{
						Debug.Assert(carry == t + 1);

						// Our guess was still exactly one too high
						carry = AddDivisor(ref remainder, n, in right);
						digit--;

						Debug.Assert(carry == 1);
					}
#pragma warning restore CS9080
				}

				// We have the digit!
				if (quoLength != 0)
				{
					if ((digit == 0) && (n == (quoLength - 1)))
					{
						quoLength--;
					}
					else
					{
						quotient.blocks.Item[n] = (uint)(digit);
					}
				}

				if (i < remLength)
				{
					remLength--;
				}
			}

			quotient.length = quoLength;

			// We need to check for the case where remainder is zero

			for (var i = remLength - 1; i != uint.MaxValue; i--)
			{
				if (remainder.blocks.Item[i] == 0)
				{
					remLength--;
				}
				else
				{
					// As soon as we find a non-zero block, the rest of remainder is significant
					break;
				}
			}

			remainder.length = remLength;
			static uint AddDivisor(scoped ref ValueBigInteger left, uint leftStartIndex, scoped ref readonly ValueBigInteger right)
			{
				var lhsLength = left.length;
				var rhsLength = right.length;

				Debug.Assert(lhsLength >= 0);
				Debug.Assert(rhsLength >= 0);
				Debug.Assert(lhsLength >= rhsLength);

				// Repairs the dividend, if the last subtract was too much

				var carry = 0uL;

				for (var i = 0u; i < rhsLength; i++)
				{
					ref var leftValue = ref left.blocks.Item[leftStartIndex + i];

					var digit = unchecked(leftValue + carry + right.blocks.Item[i]);
					leftValue = unchecked((uint)digit);
					carry = digit >>> 32;
				}

				return unchecked((uint)carry);
			}

			static bool DivideGuessTooBig(ulong q, ulong valHi, uint valLo, uint divHi, uint divLo)
			{
				Debug.Assert(q <= 0xFFFFFFFF);

				// We multiply the two most significant limbs of the divisor
				// with the current guess for the quotient. If those are bigger
				// than the three most significant limbs of the current dividend
				// we return true, which means the current guess is still too big.

				ulong chkHi = divHi * q;
				ulong chkLo = divLo * q;

				chkHi += (chkLo >> 32);
				chkLo &= uint.MaxValue;

				if (chkHi < valHi)
					return false;

				if (chkHi > valHi)
					return true;

				if (chkLo < valLo)
					return false;

				if (chkLo > valLo)
					return true;

				return false;
			}

			static uint SubtractDivisor(scoped ref ValueBigInteger left, uint leftStartIndex, scoped ref readonly ValueBigInteger right, ulong quotient)
			{
				var leftLength = left.length - leftStartIndex;
				var rightLength = right.length;

				Debug.Assert(leftLength >= 0);
				Debug.Assert(rightLength >= 0);
				Debug.Assert(leftLength >= rightLength);
				Debug.Assert(quotient <= uint.MaxValue);

				// Combines a subtract and a multiply operation, which is naturally
				// more efficient than multiplying and then subtracting...

				ulong carry = 0;

				for (var i = 0u; i < rightLength; i++)
				{
					carry += right.blocks.Item[i] * quotient;
					uint digit = unchecked((uint)carry);
					carry >>= 32;

					ref uint lhsValue = ref left.blocks.Item[leftStartIndex + i];

					if (lhsValue < digit)
					{
						carry++;
					}

					lhsValue = unchecked(lhsValue - digit);
				}

				return (uint)(carry);
			}
		}
	}

	public static uint CountSignificantBits(scoped ref readonly ValueBigInteger value)
	{
		var length = value.length;

		if (length == 0)
			return 0;

		// We don't track any unused blocks, so we only need to do a BSR on the
		// last index and add that to the number of bits we skipped.

		var i = unchecked(length - 1);

		return unchecked((i * BitsPerBlock) + CountSignificantBits(value.blocks.Item[i]));
	}

	public static void SetZero(out ValueBigInteger dest) => dest.length = 0;

	public static int Compare(scoped ref readonly ValueBigInteger left, scoped ref readonly ValueBigInteger right)
	{
		Debug.Assert(left.length <= MaxBlockCount);
		Debug.Assert(right.length <= MaxBlockCount);

		var leftLength = left.length;
		var rightLength = right.length;

		var lengthDelta = unchecked((int)(leftLength - rightLength));

		if (lengthDelta != 0)
		{
			return lengthDelta;
		}

		if (leftLength == 0)
		{
			Debug.Assert(rightLength == 0);
			return 0;
		}

		for (var index = leftLength - 1; index != uint.MaxValue; index--)
		{
			var l = left.blocks.Item[index];
			var r = right.blocks.Item[index];

			if (l != r)
				return l > r ? 1 : -1;
		}

		return 0;
	}

	public static uint ToUInt32(scoped ref readonly ValueBigInteger value)
	{
		var result = 0u;

		if (value.length > 0)
			result = value.blocks.Item[0];

		return result;
	}

	public static ulong ToUInt64(scoped ref readonly ValueBigInteger value)
	{
		var length = value.length;

		var result = 0uL;

		if (length > 0)
		{
			result = value.blocks.Item[0];

			if (length > 1)
				result = unchecked(result + ((ulong)value.blocks.Item[1] << 32));
		}

		return result;
	}

	private static void SetUInt64(out ValueBigInteger dest, ulong value)
	{
		if (value <= uint.MaxValue)
		{
			SetUInt32(out dest, unchecked((uint)value));
		}
		else
		{
			dest.blocks.Item[0] = unchecked((uint)value);
			dest.blocks.Item[1] = unchecked((uint)(value >>> 32));
			dest.length = 2;
		}
	}
	private static void SetUInt32(out ValueBigInteger dest, uint value)
	{
		if (value == 0)
		{
			SetZero(out dest);
		}
		else
		{
			dest.blocks.Item[0] = value;
			dest.length = 1;
		}
	}

	private static void SetValue(out ValueBigInteger destination, scoped ref readonly ValueBigInteger source)
	{
		Unsafe.SkipInit(out destination);

		if (Unsafe.AreSame(in destination, in source))
			return;

		var rightLength = source.length;
		destination.length = rightLength;

		fixed (uint* src = source.blocks.Item)
		fixed (uint* dst = destination.blocks.Item)
		{
			Buffer.MemoryCopy(src, dst, MaxBlockCount, rightLength);
		}
	}

	public static void Add(scoped ref readonly ValueBigInteger left, scoped ref readonly ValueBigInteger right, out ValueBigInteger result)
	{
		Unsafe.SkipInit(out result);

		// determine which operand has the smaller length
		ref readonly var large = ref (left.length < right.length) ? ref right : ref left;
		ref readonly var small = ref (left.length < right.length) ? ref left : ref right;

		var largeLength = large.length;
		var smallLength = small.length;

		// The output will be at least as long as the largest input
		result.length = largeLength;

		// Add each block and add carry the overflow to the next block
		var carry = 0uL;

		var largeIndex = 0u;
		var smallIndex = 0u;
		var resultIndex = 0u;

		while (smallIndex < smallLength)
		{
			var sum = carry + large.blocks.Item[largeIndex] + small.blocks.Item[smallIndex];
			carry = sum >> 32;
			result.blocks.Item[resultIndex] = (uint)sum;

			largeIndex++;
			smallIndex++;
			resultIndex++;
		}

		// Add the carry to any blocks that only exist in the large operand
		while (largeIndex < largeLength)
		{
			var sum = carry + large.blocks.Item[largeIndex];
			carry = sum >> 32;
			result.blocks.Item[resultIndex] = (uint)sum;

			largeIndex++;
			resultIndex++;
		}

		var resultLength = largeLength;

		// If there's still a carry, append a new block
		if (carry != 0)
		{
			Debug.Assert(carry == 1);
			Debug.Assert(resultIndex == resultLength);
			Debug.Assert(unchecked((uint)resultLength) < MaxBlockCount);

			if (unchecked((uint)resultLength) >= MaxBlockCount)
			{
				// We shouldn't reach here, and the above assert will help flag this
				// during testing, but we'll ensure that we return a safe value of
				// zero in the case we end up overflowing in any way.

				SetZero(out result);
				return;
			}

			result.blocks.Item[resultIndex] = 1;
			result.length++;
		}
	}

	public static void Add(scoped ref ValueBigInteger location, uint value)
	{
		var length = location.length;

		if (length == 0)
		{
			SetUInt32(out location, value);
			return;
		}

		if (unchecked(location.blocks.Item[0] += value) >= value)
		{
			// No carry.
			return;
		}

		for (var i = 1u; i < length; _ = unchecked(++i))
		{
			if (unchecked(++location.blocks.Item[i]) > 0)
			{
				// No carry.
				return;
			}
		}

		Contract.Assert(length < MaxBlockCount);

		if (length >= MaxBlockCount)
		{
			// We shouldn't reach here, and the above assert will help flag this
			// during testing, but we'll ensure that we return a safe value of
			// zero in the case we end up overflowing in any way.

			SetZero(out location);
			return;
		}

		location.blocks.Item[length] = 1;
		location.length = unchecked(length + 1);
	}

	public static void MultiplyPow10(scoped ref ValueBigInteger value, uint exponent)
	{
		_ = TryMultiplyPow10(in value, exponent, ref value);
	}
	public static void MultiplyPow10(scoped ref readonly ValueBigInteger value, uint exponent, out ValueBigInteger result)
	{
		Unsafe.SkipInit(out result);

		if (!TryMultiplyPow10(in value, exponent, ref result))
			SetValue(out result, in value);
	}
	private static bool TryMultiplyPow10(scoped ref readonly ValueBigInteger value, uint exponent, ref ValueBigInteger result)
	{
		if (exponent <= 9)
		{
			Multiply(in value, Pow10UInt32Table[unchecked((int)exponent)], out result);
			return true;
		}
		else if (!IsZero(in value))
		{
			Pow10(exponent, out var poweredValue);
			Multiply(in value, in poweredValue, out result);
			return true;
		}

		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static void Multiply(scoped ref ValueBigInteger left, uint value) => Multiply(in left, value, out left);

	private static void Multiply(scoped ref readonly ValueBigInteger left, uint value, out ValueBigInteger result)
	{
		if (left.length <= 1)
		{
			SetUInt64(out result, unchecked((ulong)ToUInt32(in left) * value));
			return;
		}

		if (value <= 1)
		{
			if (value == 0)
				SetZero(out result);
			else
				SetValue(out result, in left);

			return;
		}

		Unsafe.SkipInit(out result);

		var leftLength = left.length;
		var i = 0u;
		var carry = 0u;

		for (i = 0u; i < leftLength; _ = unchecked(++i))
		{
			var product = unchecked(((ulong)left.blocks.Item[i] * value) + carry);
			result.blocks.Item[i] = unchecked((uint)product);
			carry = unchecked((uint)(product >>> 32));
		}

		var resultLength = leftLength;

		if (carry != 0)
		{
			Contract.Assert(resultLength < MaxBlockCount);

			if (resultLength >= MaxBits)
			{
				// We shouldn't reach here, and the above assert will help flag this
				// during testing, but we'll ensure that we return a safe value of
				// zero in the case we end up overflowing in any way.

				SetZero(out result);
				return;
			}

			result.blocks.Item[i] = carry;
			resultLength++;
		}

		result.length = resultLength;
	}

	private static void Pow10(uint exponent, out ValueBigInteger result)
	{
		// We leverage two arrays - Pow10UInt32Table and Pow10BigNumTable to speed up the Pow10 calculation.
		//
		// Pow10UInt32Table stores the results of 10^0 to 10^7.
		// Pow10BigNumTable stores the results of 10^8, 10^16, 10^32, 10^64, 10^128, 10^256, and 10^512
		//
		// For example, let's say exp = 0b111111. We can split the exp to two parts, one is small exp,
		// which 10^smallExp can be represented as uint, another part is 10^bigExp, which must be represented as BigNum.
		// So the result should be 10^smallExp * 10^bigExp.
		//
		// Calculating 10^smallExp is simple, we just lookup the 10^smallExp from Pow10UInt32Table.
		// But here's a bad news: although uint can represent 10^9, exp 9's binary representation is 1001.
		// That means 10^(1011), 10^(1101), 10^(1111) all cannot be stored as uint, we cannot easily say something like:
		// "Any bits <= 3 is small exp, any bits > 3 is big exp". So instead of involving 10^8, 10^9 to Pow10UInt32Table,
		// consider 10^8 and 10^9 as a bigNum, so they fall into Pow10BigNumTable. Now we can have a simple rule:
		// "Any bits <= 3 is small exp, any bits > 3 is big exp".
		//
		// For 0b111111, we first calculate 10^(smallExp), which is 10^(7), now we can shift right 3 bits, prepare to calculate the bigExp part,
		// the exp now becomes 0b000111.
		//
		// Apparently the lowest bit of bigExp should represent 10^8 because we have already shifted 3 bits for smallExp, so Pow10BigNumTable[0] = 10^8.
		// Now let's shift exp right 1 bit, the lowest bit should represent 10^(8 * 2) = 10^16, and so on...
		//
		// That's why we just need the values of Pow10BigNumTable be power of 2.
		//
		// More details of this implementation can be found at: https://github.com/dotnet/coreclr/pull/12894#discussion_r128890596

		// Validate that `Pow10BigNumTable` has exactly enough trailing elements to fill a BigInteger (which contains MaxBlockCount + 1 elements)
		// We validate here, since this is the only current consumer of the array
		Debug.Assert((Pow10BigNumTableIndices[^1] + MaxBlockCount + 2) == ConstantsTable.Length);

		SetUInt32(out var temp1, Pow10UInt32Table[(int)(exponent & 0x7)]);
		ref var left = ref temp1;

		SetZero(out var temp2);
		ref var product = ref temp2;

		exponent >>= 3;
		int index = 0;

		while (exponent != 0)
		{
			// If the current bit is set, multiply it with the corresponding power of 10
			if ((exponent & 1) != 0)
			{
				// Multiply into the next temporary
				Multiply(in left, in GetBigPow10(index), out product);

				// Swap to the next temporary
				ref ValueBigInteger temp = ref product;
				product = ref left;
				left = ref temp;
			}

			// Advance to the next bit
			++index;
			exponent >>= 1;
		}

		SetValue(out result, ref left);

		static ref readonly ValueBigInteger GetBigPow10(int index)
		{
			// It is safe to reinterpret the memory at the indexed position of Pow10BigNumTable as a BigInteger,
			// because Pow10BigNumTable is laid out such that each indexed position contains a valid BigInteger
			// representation with the correct structure and alignment.

			int pow10BigNumTableIndex = Pow10BigNumTableIndices[index];

			return ref GetConstant(pow10BigNumTableIndex);
		}
	}

	private static ref readonly ValueBigInteger GetConstant(int index)
	{
		// It is safe to reinterpret the memory at the indexed position of Pow10BigNumTable as a BigInteger,
		// because Pow10BigNumTable is laid out such that each indexed position contains a valid BigInteger
		// representation with the correct structure and alignment.
		Debug.Assert(unchecked(((uint)index + (((ulong)(uint)sizeof(ValueBigInteger) + sizeof(uint) - 1u) / sizeof(uint))) < (uint)ConstantsTable.Length));
		Contract.Assert(IsValidConstantTableIndex(index));

		return ref Unsafe.As<uint, ValueBigInteger>(in ConstantsTable[index]);

		static bool IsValidConstantTableIndex(int index)
		{
			var table = ConstantsTable;

			if (table.Length == 0)
				return false;

			var i = 0u;

			while (i < unchecked((uint)index))
			{
				var length = table[unchecked((int)i)];

				i = unchecked(i + length + 1);

				if (i >= unchecked((uint)table.Length))
				{
					Debug.Fail("This means we've actually gone past the end of the table.");
					return false;
				}
			}

			return i == index;
		}
	}

	private static void Clear(ref ValueBigInteger location, uint count)
	{
		// This should be equivalent to Span<uint>.Clear() as the net462 implementation uses this method.
		Unsafe.InitBlockUnaligned(ref Unsafe.As<uint, byte>(ref location.blocks.Item[0]), 0, checked(count * sizeof(uint)));
	}

	public static void Multiply(scoped ref readonly ValueBigInteger left, scoped ref readonly ValueBigInteger right, out ValueBigInteger result)
	{
		Unsafe.SkipInit(out result);

		if (left.length <= 1)
		{
			Multiply(in right, ToUInt32(in left), out result);
			return;
		}

		else if (right.length <= 1)
		{
			Multiply(in left, ToUInt32(in right), out result);
			return;
		}

		ref readonly var large = ref left;
		var largeLength = left.length;

		ref readonly var small = ref right;
		var smallLength = right.length;

		if (largeLength < smallLength)
		{
			large = ref right;
			largeLength = right.length;

			small = ref left;
			smallLength = left.length;
		}

		var maxResultLength = smallLength + largeLength;
		Debug.Assert(maxResultLength <= MaxBlockCount);

		if (maxResultLength > MaxBlockCount)
		{
			// We shouldn't reach here, and the above assert will help flag this
			// during testing, but we'll ensure that we return a safe value of
			// zero in the case we end up overflowing in any way.

			SetZero(out result);
			return;
		}

		// Zero out result internal blocks.
		result.length = maxResultLength;
		Clear(ref result, maxResultLength);

		var smallIndex = 0u;
		var resultStartIndex = 0u;

		while (smallIndex < smallLength)
		{
			// Multiply each block of large BigNum.
			if (small.blocks.Item[smallIndex] != 0)
			{
				var largeIndex = 0u;
				var resultIndex = resultStartIndex;

				var carry = 0uL;

				do
				{
					var product = result.blocks.Item[resultIndex] + ((ulong)small.blocks.Item[smallIndex] * large.blocks.Item[largeIndex]) + carry;
					carry = product >> 32;
					result.blocks.Item[resultIndex] = unchecked((uint)product);

					resultIndex++;
					largeIndex++;
				}
				while (largeIndex < largeLength);

				result.blocks.Item[resultIndex] = unchecked((uint)carry);
			}

			smallIndex++;
			resultStartIndex++;
		}

		if ((maxResultLength > 0) && (result.blocks.Item[maxResultLength - 1] == 0))
		{
			result.length--;
		}
	}

	public static bool IsZero(scoped ref readonly ValueBigInteger value) => value.length == 0;

	//public static BigInteger ToBigInteger(scoped ref readonly ValueBigInteger value)
	//{
	//	var length = value.length;

	//	if (length == 0)
	//		return BigInteger.Zero;

	//	if (length == 1)
	//		return 
	//}
}
