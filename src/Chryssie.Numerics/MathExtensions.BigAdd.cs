using System.Runtime.CompilerServices;

namespace System.Extensions;

static partial class MathExtensions
{
	extension(Math)
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static long BigAdd(ulong left, long right, out long low)
			=> BigAdd(right, left, out low);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static long BigAdd(long left, ulong right, out long low)
		{
			var result = unchecked(left + (long)right);
			low = result;

			return unchecked((ulong)(result ^ long.MinValue)) < right ? 1 : 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static nint BigAdd(nuint left, nint right, out nint low)
			=> BigAdd(right, left, out low);

		public static nint BigAdd(nint left, nuint right, out nint low)
		{
			var result = unchecked(left + (nint)right);
			low = result;

			return unchecked((nuint)(result ^ nint.MinValue)) < right ? 1 : 0;
		}

		//[MethodImpl(MethodImplOptions.AggressiveInlining)]
		//public static long CheckedAdd(ulong left, long right) => CheckedAdd(right, left);
		//public static long CheckedAdd(long left, ulong right)
		//{
		//	if (BigAdd(left, right, out var result) != 0)
		//		OverflowException.Throw();

		//	return result;
		//}
		//[MethodImpl(MethodImplOptions.AggressiveInlining)]
		//public static nint CheckedAdd(nuint left, nint right) => CheckedAdd(right, left);
		//public static nint CheckedAdd(nint left, nuint right)
		//{
		//	if (BigAdd(left, right, out var result) != 0)
		//		OverflowException.Throw();

		//	return result;
		//}

		//[MethodImpl(MethodImplOptions.AggressiveInlining)]
		//public static bool IsAddOverflow(nint result, nint left, nint right) => ((result ^ left) & ~(left ^ right)) < 0;
		//[MethodImpl(MethodImplOptions.AggressiveInlining)]
		//public static bool IsSubtractOverflow(nint result, nint left, nint right) => ((result ^ left) & ~(left ^ right)) < 0;
	}
}
