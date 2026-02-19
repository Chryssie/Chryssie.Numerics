namespace System.Numerics;

internal interface INumberBufferWriter
{
	void SetIsNegative(bool value);

	//void ResetScale();
	//void AddScale(int value);
	//void SubtractScale(int value);

	//int DigitsCount { set; }
	// Should set number[number.DigitsCount] = (byte)'\0';

	//byte this[int index] { set; }
	//int Length { get; }
	//NumberBufferKind Kind { get; }


	void AddDecimal();
	// state |= StateDecimal;

	void AddDigit(byte value);


	/// <summary>Sets the exponent that was parsed from the text.</summary>
	bool TrySetExponent(int value);

	//if (negExp)
	//{
	//	scale -= exp;
	//	number.SubtractScale(exp);
	//}
	//else
	//{
	//	scale += exp;
	//	number.AddScale(exp);
	//}

	void SetIsCurrency();

	void EndOfDigits();

	void EndOfNumber();
	void EndOfText();
}
