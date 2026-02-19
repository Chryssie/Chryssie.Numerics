#if !NET7_0_OR_GREATER
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace System;

internal static class DoubleExtensions
{
	extension(double)
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsFinite(double d)
		{
			var bits = BitConverter.DoubleToInt64Bits(d);
			return (bits & 0x7FFF_FFFF_FFFF_FFFF) < 0x7FF0_0000_0000_0000;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsNegative(double d) => BitConverter.DoubleToInt64Bits(d) < 0;
	}
}

#endif
