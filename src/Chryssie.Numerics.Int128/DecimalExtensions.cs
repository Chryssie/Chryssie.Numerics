namespace System;

internal static class DecimalExtensions
{
	extension(decimal)
	{
		public static bool IsNegative(decimal value) => DecimalBits.FromDecimal(value).IsNegative;
	}
}
