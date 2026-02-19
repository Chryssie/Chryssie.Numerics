#if !NET7_0_OR_GREATER
using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Runtime.CompilerServices;
using System.Text;

namespace System;

internal static class MathExtensions
{
	extension(Math)
	{
		internal static void ThrowNegateTwosCompOverflow()
		{
			throw new OverflowException(
				// SR.Overflow_NegateTwosCompNum
				);
		}
		internal static void ThrowMinMaxException<T>(T min, T max)
		{
			throw new ArgumentException(
				//SR.Format(SR.Argument_MinMaxValue, min, max)
				);
		}

		/// <summary>Produces the full product of two unsigned 32-bit numbers.</summary>
		/// <param name="a">The first number to multiply.</param>
		/// <param name="b">The second number to multiply.</param>
		/// <param name="low">The low 32-bit of the product of the specified numbers.</param>
		/// <returns>The high 32-bit of the product of the specified numbers.</returns>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static unsafe uint BigMul(uint a, uint b, out ulong low)
		{
			var result = unchecked((ulong)a * b);

			low = unchecked((uint)result);
			return unchecked((uint)(result >>> 32));
		}

		/// <summary>Produces the full product of two unsigned 64-bit numbers.</summary>
		/// <param name="a">The first number to multiply.</param>
		/// <param name="b">The second number to multiply.</param>
		/// <param name="low">The low 64-bit of the product of the specified numbers.</param>
		/// <returns>The high 64-bit of the product of the specified numbers.</returns>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ulong BigMul(ulong a, ulong b, out ulong low)
		{
#if NETCOREAPP3_0_OR_GREATER
			return Math.BigMul(a, b, out low);
#else
			// Adaptation of algorithm for multiplication
			// of 32-bit unsigned integers described
			// in Hacker's Delight by Henry S. Warren, Jr. (ISBN 0-201-91465-4), Chapter 8
			// Basically, it's an optimized version of FOIL method applied to
			// low and high dwords of each operand

			// Use 32-bit uints to optimize the fallback for 32-bit platforms.
			var al = unchecked((uint)a);
			var ah = unchecked((uint)(a >>> 32));
			var bl = unchecked((uint)b);
			var bh = unchecked((uint)(b >>> 32));

			var mull = unchecked(((ulong)al) * bl);
			var t = unchecked((((ulong)ah) * bl) + (mull >> 32));
			var tl = unchecked((((ulong)al) * bh) + (uint)t);

			low = unchecked((tl << 32) | (uint)mull);

			return unchecked((((ulong)ah) * bh) + (t >>> 32) + (tl >>> 32));
#endif
		}

		public static unsafe nuint BigMul(nuint a, nuint b, out nuint low)
		{
			if (sizeof(nuint) == sizeof(uint))
			{
				var result64 = unchecked((ulong)a * b);

				low = checked((uint)result64);
				return checked((uint)(result64 >>> 32));
			}
			else
			{
				Contract.Assert(sizeof(nuint) == sizeof(ulong));

				var high64 = Math.BigMul(a, b, out ulong low64);

				low = checked((nuint)low64);
				return checked((nuint)high64);
			}
		}
	}
}

#endif
