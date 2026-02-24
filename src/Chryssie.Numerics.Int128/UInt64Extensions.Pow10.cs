using System.Diagnostics.Contracts;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System;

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

			Contract.Assert(unchecked((uint)exponent < (uint)table.Length));

			var result = Unsafe.Add(in MemoryMarshal.GetReference(table), unchecked((nint)(nuint)(uint)exponent));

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
