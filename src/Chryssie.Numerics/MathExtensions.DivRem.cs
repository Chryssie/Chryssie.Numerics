using System.Runtime.CompilerServices;

namespace System.Extensions;

static partial class MathExtensions
{
	extension(Math)
	{
		/// <summary>Produces the quotient and the remainder of two unsigned 32-bit numbers.</summary>
		/// <param name="left">The dividend.</param>
		/// <param name="right">The divisor.</param>
		/// <returns>The quotient and the remainder of the specified numbers.</returns>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static (uint Quotient, uint Remainder) DivRem(uint left, uint right)
		{
			var quotient = unchecked(left / right);
			return (quotient, unchecked(left - (quotient * right)));
		}

		/// <summary>Produces the quotient and the remainder of two unsigned 64-bit numbers.</summary>
		/// <param name="left">The dividend.</param>
		/// <param name="right">The divisor.</param>
		/// <returns>The quotient and the remainder of the specified numbers.</returns>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static (ulong Quotient, ulong Remainder) DivRem(ulong left, ulong right)
		{
			var quotient = unchecked(left / right);
			return (quotient, unchecked(left - (quotient * right)));
		}
	}
}
