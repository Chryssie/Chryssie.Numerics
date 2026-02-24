namespace System;

static partial class MathExtensions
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

	}
}
