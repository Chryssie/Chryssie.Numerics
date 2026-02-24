using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace System;

static partial class MathExtensions
{
	extension(Math)
	{
#if SUPPORTS_GENERIC_MATH
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsAddOverflow<T>([DisallowNull] T left, [DisallowNull] T right, [DisallowNull] T result)
			where T : IBinaryInteger<T>, ISignedNumber<T>, IMinMaxValue<T>
		{
			// Should optimise out.
			if (default(T) is null)
			{
				if (left is null)
					ArgumentNullException.Throw(nameof(left));
				if (right is null)
					ArgumentNullException.Throw(nameof(right));
				if (result is null)
					ArgumentNullException.Throw(nameof(result));
			}

			// Essentially, if the signs of the left and right are the same, but the result has a different sign then it overflowed.
			// ((left < 0) == (right < 0)) && ((result < 0) != (left < 0))
			return ((result ^ left) & ~(left ^ right)) < T.Zero;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsSubtractOverflow<T>([DisallowNull] T left, [DisallowNull] T right, [DisallowNull] T result)
			where T : IBinaryInteger<T>, ISignedNumber<T>, IMinMaxValue<T>
		{
			// Should optimise out.
			if (default(T) is null)
			{
				if (left is null)
					ArgumentNullException.Throw(nameof(left));
				if (right is null)
					ArgumentNullException.Throw(nameof(right));
				if (result is null)
					ArgumentNullException.Throw(nameof(result));
			}

			// ((left < 0) != (right < 0)) && ((result < 0) != (left < 0))
			return ((result ^ left) & (left ^ right)) < T.Zero;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsBigMulOverflow<T>(T upper, T lower)
			where T : IBinaryInteger<T>, ISignedNumber<T>, IMinMaxValue<T>
		{
			// ((upper != T.Zero) || (lower < T.Zero)) && ((~upper != T.Zero)|| (lower >= T.Zero))
			// ((upper != T.Zero) || (lower < T.Zero)) && ((upper != T.AllBitsSet)|| (lower >= T.Zero))
			return (!T.IsZero(upper) || (lower < T.Zero)) && ((upper != T.AllBitsSet) || (lower >= T.Zero));
		}
#endif

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsAddOverflow(sbyte left, sbyte right, sbyte result) => IsAddOverflow((int)left, right, result);
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsAddOverflow(short left, short right, short result) => IsAddOverflow((int)left, right, result);
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsAddOverflow(int left, int right, int result)
		{
			// Essentially, if the signs of the left and right are the same, but the result has a different sign then it overflowed.
			// ((left < 0) == (right < 0)) && ((result < 0) != (left < 0))
			return ((result ^ left) & ~(left ^ right)) < 0;
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsAddOverflow(long left, long right, long result)
		{
			// Essentially, if the signs of the left and right are the same, but the result has a different sign then it overflowed.
			// ((left < 0) == (right < 0)) && ((result < 0) != (left < 0))
			return ((result ^ left) & ~(left ^ right)) < 0L;
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsAddOverflow(nint left, nint right, nint result)
		{
			// Essentially, if the signs of the left and right are the same, but the result has a different sign then it overflowed.
			// ((left < 0) == (right < 0)) && ((result < 0) != (left < 0))
			return ((result ^ left) & ~(left ^ right)) < 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsSubtractOverflow(sbyte left, sbyte right, sbyte result) => IsSubtractOverflow((int)left, right, result);
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsSubtractOverflow(short left, short right, short result) => IsSubtractOverflow((int)left, right, result);
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsSubtractOverflow(int left, int right, int result)
		{
			// ((left < 0) != (right < 0)) && ((result < 0) != (left < 0))
			return ((result ^ left) & (left ^ right)) < 0;
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsSubtractOverflow(long left, long right, long result)
		{
			// ((left < 0) != (right < 0)) && ((result < 0) != (left < 0))
			return ((result ^ left) & (left ^ right)) < 0L;
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsSubtractOverflow(nint left, nint right, nint result)
		{
			// ((left < 0) != (right < 0)) && ((result < 0) != (left < 0))
			return ((result ^ left) & (left ^ right)) < 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsBigMulOverflow(int upper, int lower) => ((upper != 0) || (lower < 0)) && ((~upper != 0) || (lower >= 0));

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsBigMulOverflow(long upper, long lower) => ((upper != 0) || (lower < 0)) && ((~upper != 0) || (lower >= 0));

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsBigMulOverflow(nint upper, nint lower) => ((upper != 0) || (lower < 0)) && ((~upper != 0) || (lower >= 0));
	}
}
