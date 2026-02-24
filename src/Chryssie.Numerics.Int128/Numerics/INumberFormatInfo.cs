namespace System.Numerics;

internal interface INumberFormatInfo<TChar>
{
	ReadOnlySpan<TChar> CurrencySymbol { get; }
	ReadOnlySpan<TChar> CurrencyDecimalSeparator { get; }
	ReadOnlySpan<TChar> CurrencyGroupSeparator { get; }
	ReadOnlySpan<TChar> NumberDecimalSeparator { get; }
	ReadOnlySpan<TChar> NumberGroupSeparator { get; }
	ReadOnlySpan<TChar> PositiveSign { get; }

	ReadOnlySpan<TChar> NegativeSign { get; }

	int NumberNegativePattern { get; }
	bool AllowHyphenDuringParsing { get; }
}
