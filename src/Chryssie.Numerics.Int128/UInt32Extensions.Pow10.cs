using System.Diagnostics.Contracts;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System;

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

			Contract.Assert(unchecked((uint)exponent < (uint)table.Length));

			var result = Unsafe.Add(in MemoryMarshal.GetReference(table), unchecked((nint)(nuint)(uint)exponent));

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
