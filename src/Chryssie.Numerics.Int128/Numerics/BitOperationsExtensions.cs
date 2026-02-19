using System.Buffers.Binary;
using System.Runtime.CompilerServices;

namespace System.Numerics;

internal static class BitOperationsExtensions
{
	extension(BitOperations)
	{
#if !NET7_0_OR_GREATER
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static int LeadingZeroCount(Int128 value)
		{
			var upper = value.Upper;

			if (upper == 0)
				return unchecked(64 + BitOperations.LeadingZeroCount(value.Lower));

			return BitOperations.LeadingZeroCount(value.Upper);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static int LeadingZeroCount(UInt128 value)
		{
			var upper = value.Upper;

			if (upper == 0)
				return unchecked(64 + BitOperations.LeadingZeroCount(value.Lower));

			return BitOperations.LeadingZeroCount(value.Upper);
		}
#endif
	}
}
