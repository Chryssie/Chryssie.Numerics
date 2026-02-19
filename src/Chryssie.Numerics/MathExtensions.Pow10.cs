global using static System.Extensions.ByteExtensions;
global using static System.Extensions.Int16Extensions;
global using static System.Extensions.Int32Extensions;
global using static System.Extensions.Int64Extensions;
global using static System.Extensions.SByteExtensions;
global using static System.Extensions.UInt16Extensions;
global using static System.Extensions.UInt32Extensions;
global using static System.Extensions.UInt64Extensions;
global using static System.Extensions.UIntPtrExtensions;

using System.Diagnostics.Contracts;
using System.Runtime.CompilerServices;

namespace System.Extensions;

static partial class ByteExtensions
{
	extension(byte)
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static byte Pow10(int exponent)
		{
			var result = Pow10OrDefault(exponent);

			if (result == 0)
				OverflowException.Throw();

			return result;
		}

		public static byte Pow10OrDefault(int exponent)
		{
			const int MaxExponent = 2;

			if (unchecked((uint)exponent) > MaxExponent)
				return 0;

			ReadOnlySpan<byte> table = [
#pragma warning disable format // To keep the numbers aligned.
				  1, // 10^0
				 10, // 10^1
				100, // 10^2
#pragma warning restore format
			];

			Contract.Assert(unchecked((uint)table.Length > (uint)exponent));

			var result = table[exponent]; //Unsafe.Add(in MemoryMarshal.GetReference(table), unchecked((nint)(nuint)(uint)exponent));

			Contract.Assert(result is not 0);

			return result;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static byte Pow10OrDefault(int exponent, byte defaultValue)
		{
			var result = Pow10OrDefault(exponent);

			if (result == 0)
				result = defaultValue;

			return result;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static byte? Pow10OrDefault(int exponent, byte? defaultValue)
		{
			var result = Pow10OrDefault(exponent);

			return result == 0 ? defaultValue : result;
		}
	}
}

static partial class SByteExtensions
{
	extension(sbyte)
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static sbyte Pow10(int exponent) => unchecked((sbyte)byte.Pow10OrDefault(exponent));

		public static sbyte Pow10OrDefault(int exponent) => unchecked((sbyte)byte.Pow10OrDefault(exponent));

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static sbyte Pow10OrDefault(int exponent, sbyte defaultValue) => unchecked((sbyte)byte.Pow10OrDefault(exponent, (byte)defaultValue));

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static sbyte? Pow10OrDefault(int exponent, sbyte? defaultValue) => unchecked((sbyte?)byte.Pow10OrDefault(exponent, (byte?)defaultValue));
	}
}

static partial class UInt16Extensions
{
	extension(ushort)
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ushort Pow10(int exponent)
		{
			var result = Pow10OrDefault(exponent);

			if (result == 0)
				OverflowException.Throw();

			return result;
		}

		public static ushort Pow10OrDefault(int exponent)
		{
			const int MaxExponent = 4;

			if (unchecked((uint)exponent) > MaxExponent)
				return 0;

			ReadOnlySpan<ushort> table = [
#pragma warning disable format // To keep the numbers aligned.
				     1, // 10^0
				    10, // 10^1
				   100, // 10^2
				 1_000, // 10^3
				10_000, // 10^4
#pragma warning restore format
			];

			Contract.Assert(unchecked((uint)table.Length > (uint)exponent));

			var result = table[exponent]; //Unsafe.Add(in MemoryMarshal.GetReference(table), unchecked((nint)(nuint)(uint)exponent));

			Contract.Assert(result is not 0);

			return result;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ushort Pow10OrDefault(int exponent, ushort defaultValue)
		{
			var result = Pow10OrDefault(exponent);

			if (result == 0)
				result = defaultValue;

			return result;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ushort? Pow10OrDefault(int exponent, ushort? defaultValue)
		{
			var result = Pow10OrDefault(exponent);

			return result == 0 ? defaultValue : result;
		}

	}
}

static partial class Int16Extensions
{
	extension(short)
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static short Pow10(int exponent) => unchecked((short)ushort.Pow10OrDefault(exponent));

		public static short Pow10OrDefault(int exponent) => unchecked((short)ushort.Pow10OrDefault(exponent));

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static short Pow10OrDefault(int exponent, short defaultValue) => unchecked((short)ushort.Pow10OrDefault(exponent, (ushort)defaultValue));

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static short? Pow10OrDefault(int exponent, short? defaultValue) => unchecked((short?)ushort.Pow10OrDefault(exponent, (ushort?)defaultValue));
	}
}

static partial class UInt32Extensions
{
	extension(uint)
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static uint Pow10(int exponent)
		{
			var result = Pow10OrDefault(exponent);

			if (result == 0)
				OverflowException.Throw();

			return result;
		}

		public static uint Pow10OrDefault(int exponent)
		{
			const int MaxExponent = 9;

			if (unchecked((uint)exponent) > MaxExponent)
				return 0;

			ReadOnlySpan<uint> table = [
#pragma warning disable format // To keep the numbers aligned.
				            1u, // 10^0
				           10u, // 10^1
				          100u, // 10^2
				        1_000u, // 10^3
				       10_000u, // 10^4
				      100_000u, // 10^5
				    1_000_000u, // 10^6
				   10_000_000u, // 10^7
				  100_000_000u, // 10^8
				1_000_000_000u, // 10^9
#pragma warning restore format
			];

			Contract.Assert(unchecked((uint)table.Length > (uint)exponent));

			var result = table[exponent]; //Unsafe.Add(in MemoryMarshal.GetReference(table), unchecked((nint)(nuint)(uint)exponent));

			Contract.Assert(result is not 0);

			return result;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static uint Pow10OrDefault(int exponent, uint defaultValue)
		{
			var result = Pow10OrDefault(exponent);

			if (result == 0)
				result = defaultValue;

			return result;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static uint? Pow10OrDefault(int exponent, uint? defaultValue)
		{
			var result = Pow10OrDefault(exponent);

			return result == 0 ? defaultValue : result;
		}

	}
}

static partial class Int32Extensions
{
	extension(int)
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int Pow10(int exponent) => unchecked((int)uint.Pow10OrDefault(exponent));

		public static int Pow10OrDefault(int exponent) => unchecked((int)uint.Pow10OrDefault(exponent));

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int Pow10OrDefault(int exponent, int defaultValue) => unchecked((int)uint.Pow10OrDefault(exponent, (uint)defaultValue));

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int? Pow10OrDefault(int exponent, int? defaultValue) => unchecked((int?)uint.Pow10OrDefault(exponent, (uint?)defaultValue));
	}
}

static partial class Int64Extensions
{
	extension(long)
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static long Pow10(int exponent)
		{
			var result = Pow10OrDefault(exponent);

			if (result == 0)
				OverflowException.Throw();

			return result;
		}

		public static long Pow10OrDefault(int exponent)
		{
			const int MaxExponent = 18;

			if (unchecked((uint)exponent) > MaxExponent)
				return 0;

			var result = ulong.Pow10OrDefault(exponent);

			Contract.Assert(result >= 0);

			return unchecked((long)result);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static long Pow10OrDefault(int exponent, long defaultValue)
		{
			var result = Pow10OrDefault(exponent);

			if (result == 0)
				result = defaultValue;

			return result;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static long? Pow10OrDefault(int exponent, long? defaultValue)
		{
			var result = Pow10OrDefault(exponent);

			return result == 0 ? defaultValue : result;
		}
	}
}

static partial class UInt64Extensions
{
	extension(ulong)
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ulong Pow10(int exponent)
		{
			var result = Pow10OrDefault(exponent);

			if (result == 0)
				OverflowException.Throw();

			return result;
		}

		public static ulong Pow10OrDefault(int exponent)
		{
			const int MaxExponent = 19;

			if (unchecked((uint)exponent) > MaxExponent)
				return 0;

			ReadOnlySpan<ulong> table = [
#pragma warning disable format // To keep the numbers aligned.
				                         1uL, // 10^0
				                        10uL, // 10^1
				                       100uL, // 10^2
				                     1_000uL, // 10^3
				                    10_000uL, // 10^4
				                   100_000uL, // 10^5
				                 1_000_000uL, // 10^6
				                10_000_000uL, // 10^7
				               100_000_000uL, // 10^8
				             1_000_000_000uL, // 10^9
				            10_000_000_000uL, // 10^10
				           100_000_000_000uL, // 10^11
				         1_000_000_000_000uL, // 10^12
				        10_000_000_000_000uL, // 10^13
				       100_000_000_000_000uL, // 10^14
				      1000_000_000_000_000uL, // 10^15
				    10_000_000_000_000_000uL, // 10^16
				   100_000_000_000_000_000uL, // 10^17
				 1_000_000_000_000_000_000uL, // 10^18
				10_000_000_000_000_000_000uL, // 10^19
#pragma warning restore format
			];

			Contract.Assert(unchecked((uint)table.Length > (uint)exponent));

			var result = table[exponent]; //Unsafe.Add(in MemoryMarshal.GetReference(table), unchecked((nint)(nuint)(uint)exponent));

			Contract.Assert(result is not 0);

			return result;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ulong Pow10OrDefault(int exponent, ulong defaultValue)
		{
			var result = Pow10OrDefault(exponent);

			if (result == 0)
				result = defaultValue;

			return result;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ulong? Pow10OrDefault(int exponent, ulong? defaultValue)
		{
			var result = Pow10OrDefault(exponent);

			return result == 0 ? defaultValue : result;
		}
	}
}

static partial class UIntPtrExtensions
{
	extension(UIntPtr)
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static unsafe nuint Pow10(int exponent)
		{
			if (sizeof(nuint) == sizeof(uint))
				return uint.Pow10OrDefault(exponent);
			else
				return checked((nuint)ulong.Pow10OrDefault(exponent));
		}

		public static unsafe nuint Pow10OrDefault(int exponent)
		{
			if (sizeof(nuint) == sizeof(uint))
				return uint.Pow10OrDefault(exponent);
			else
				return checked((nuint)ulong.Pow10OrDefault(exponent));
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static unsafe nuint Pow10OrDefault(int exponent, nuint defaultValue)
		{
			if (sizeof(nuint) == sizeof(uint))
				return checked(uint.Pow10OrDefault(exponent, (uint)defaultValue));
			else
				return checked((nuint)ulong.Pow10OrDefault(exponent, defaultValue));
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static unsafe nuint? Pow10OrDefault(int exponent, nuint? defaultValue)
		{
			if (sizeof(nuint) == sizeof(uint))
				return checked(uint.Pow10OrDefault(exponent, (uint?)defaultValue));
			else
				return checked((nuint?)ulong.Pow10OrDefault(exponent, defaultValue));
		}
	}
}

static partial class IntPtrPow10Extensions
{
	extension(UIntPtr)
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static unsafe nint Pow10(int exponent)
		{
			if (sizeof(nint) == sizeof(int))
				return int.Pow10OrDefault(exponent);
			else
				return checked((nint)ulong.Pow10OrDefault(exponent));
		}

		public static unsafe nint Pow10OrDefault(int exponent)
		{
			if (sizeof(nint) == sizeof(int))
				return int.Pow10OrDefault(exponent);
			else
				return checked((nint)ulong.Pow10OrDefault(exponent));
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static unsafe nint Pow10OrDefault(int exponent, nint defaultValue)
		{
			if (sizeof(nint) == sizeof(uint))
				return checked(int.Pow10OrDefault(exponent, (int)defaultValue));
			else
				return checked((nint)long.Pow10OrDefault(exponent, defaultValue));
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static unsafe nint? Pow10OrDefault(int exponent, nint? defaultValue)
		{
			if (sizeof(nint) == sizeof(uint))
				return checked(int.Pow10OrDefault(exponent, (int?)defaultValue));
			else
				return checked((nint?)long.Pow10OrDefault(exponent, defaultValue));
		}
	}
}
