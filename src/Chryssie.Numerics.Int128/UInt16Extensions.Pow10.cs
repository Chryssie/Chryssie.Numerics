using System.Diagnostics.Contracts;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System;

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

			Contract.Assert(unchecked((uint)exponent < (uint)table.Length));

			var result = Unsafe.Add(in MemoryMarshal.GetReference(table), unchecked((nint)(nuint)(uint)exponent));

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
