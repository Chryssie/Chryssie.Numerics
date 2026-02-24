namespace System.Numerics;

internal interface INumberBufferWriter
{
	bool TrySetIsNegative(bool value);
	bool TryAddDecimal();
	bool TryAddDigit(byte value);
	/// <summary>Sets the exponent that was parsed from the text.</summary>
	bool TrySetExponent(int value);
	bool TrySetIsCurrency();

	bool TryEndDigits();
	bool TryEndNumber();
	bool TryEndText();
}
