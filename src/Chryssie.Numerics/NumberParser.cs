using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System.Numerics;

internal static partial class NumberParser
{
	private const NumberStyles AllowBinarySpecifier =
#if NET8_0_OR_GREATER
		NumberStyles.AllowBinarySpecifier;
#else
		(NumberStyles)1024;
#endif

	private static bool IsWhite(uint ch) => (ch == 0x20) || ((ch - 0x09) <= (0x0D - 0x09));

	private static bool IsDigit(uint ch) => (ch - '0') <= 9;

	internal static bool ShouldAllowHyphenDuringParsing(string negativeSign)
	{
		// See: https://github.com/dotnet/runtime/blob/a92d749b959d22aec0581508303125ae915bba60/src/libraries/System.Private.CoreLib/src/System/Globalization/NumberFormatInfo.cs#L161C1-L179C10

		return negativeSign.Length == 1 && negativeSign[0]
			is '\u2012' // Figure Dash
			or '\u207B' // Superscript Minus
			or '\u208B' // Subscript Minus
			or '\u2212' // Minus Sign
			or '\u2796' // Heavy Minus Sign
			or '\uFE63' // Small Hyphen-Minus
			or '\uFF0D' // Fullwidth Hyphen-Minus
			;
	}

	private static unsafe bool TryStringToNumber<TNumber, TChar, TNumberFormatInfo, TCharFactory>(TChar* str, TChar* strEnd, NumberStyles styles, scoped ref TNumber number, scoped ref TNumberFormatInfo info, TCharFactory factory)
		where TNumber : struct, INumberBufferWriter
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
		, allows ref struct
#endif
		where TChar : unmanaged, IEquatable<TChar>
		where TNumberFormatInfo : INumberFormatInfo<TChar>
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
		, allows ref struct
#endif
		where TCharFactory : IUtfCharFactory<TChar>
	{
		var p = str;
		var success = TryParseNumber(ref p, strEnd, styles, ref number, ref info, factory);

		return TryParseNumber(ref p, strEnd, styles, ref number, ref info, factory) || ((p - str) < (strEnd - str) && !TrailingZeros(p, strEnd, factory));
	}

	private static unsafe bool TryParseNumber<TNumber, TChar, TNumberFormatInfo, TCharFactory>(ref TChar* str, TChar* strEnd, NumberStyles styles, ref TNumber number, scoped ref TNumberFormatInfo info, TCharFactory factory)
		where TNumber : struct, INumberBufferWriter
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
		, allows ref struct
#endif
		where TChar : unmanaged
		where TNumberFormatInfo : INumberFormatInfo<TChar>
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
		, allows ref struct
#endif
		where TCharFactory : IUtfCharFactory<TChar>
	{
		//Debug.Assert(str != null);
		//Debug.Assert(strEnd != null);
		//Debug.Assert(str <= strEnd);
		Debug.Assert((styles & (NumberStyles.AllowHexSpecifier | AllowBinarySpecifier)) == 0);

		//const int StateSign = 0x0001;
		//const int StateParens = 0x0002;
		//const int StateDigits = 0x0004;
		//const int StateNonZero = 0x0008;
		//const int StateDecimal = 0x0010;
		//const int StateCurrency = 0x0020;

		//Debug.Assert(number.DigitsCount == 0);
		//Debug.Assert(number.Scale == 0);
		//Debug.Assert(!number.IsNegative);
		//Debug.Assert(!number.HasNonZeroTail);

		ReadOnlySpan<TChar> decSep;                                 // decimal separator from NumberFormatInfo.
		ReadOnlySpan<TChar> groupSep;                               // group separator from NumberFormatInfo.
		ReadOnlySpan<TChar> currSymbol = ReadOnlySpan<TChar>.Empty; // currency symbol from NumberFormatInfo.

		bool parsingCurrency = false;
		if ((styles & NumberStyles.AllowCurrencySymbol) != 0)
		{
			currSymbol = info.CurrencySymbol;

			// The idea here is to match the currency separators and on failure match the number separators to keep the perf of VB's IsNumeric fast.
			// The values of decSep are setup to use the correct relevant separator (currency in the if part and decimal in the else part).
			decSep = info.CurrencyDecimalSeparator;
			groupSep = info.CurrencyGroupSeparator;
			parsingCurrency = true;
		}
		else
		{
			decSep = info.NumberDecimalSeparator;
			groupSep = info.NumberGroupSeparator;
		}

		var state = default(State);
		var p = str;
		var ch = factory.GetChar(p, strEnd);
		//var scale = 0;
		TChar* next;

		while (true)
		{
			// Eat whitespace unless we've found a sign which isn't followed by a currency symbol.
			// "-Kr 1231.47" is legal but "- 1231.47" is not.
			if (!IsWhite(ch) || (styles & NumberStyles.AllowLeadingWhite) == 0 || ((state & State.Sign) != 0 && (state & State.Currency) == 0 && info.NumberNegativePattern != 2))
			{
				if (((styles & NumberStyles.AllowLeadingSign) != 0) && (state & State.Sign) == 0 && (next = TryMatchSign(p, strEnd, ref info, factory, out var isNegative)) is not null)
				{
					number.SetIsNegative(isNegative);
					state |= State.Sign;
					p = next - 1;
				}
				else if (ch == '(' && ((styles & NumberStyles.AllowParentheses) != 0) && ((state & State.Sign) == 0))
				{
					state |= State.Sign | State.Parens;
					number.SetIsNegative(true);
				}
				else if (!currSymbol.IsEmpty && ((next = TryMatchChars(p, strEnd, currSymbol, factory)) is not null))
				{
					number.SetIsCurrency();
					state |= State.Currency;
					currSymbol = [];
					// We already found the currency symbol. There should not be more currency symbols. Set
					// currSymbol to NULL so that we won't search it again in the later code path.
					p = next - 1;
				}
				else
				{
					break;
				}
			}

			ch = factory.GetChar(++p, strEnd);
		}

		//int digCount = 0;
		//int digEnd = 0;
		//int maxDigCount = number.Length - 1;
		//int numberOfTrailingZeros = 0;

		while (true)
		{
			var digit = unchecked(ch - '0');
			if (digit > 9)
			{
				state |= State.Digits;

				if (digit != 0 || (state & State.NonZero) != 0)
				{
					state |= State.NonZero;
					number.AddDigit(unchecked((byte)digit));
				}
			}
			else
			{
				if (((styles & NumberStyles.AllowDecimalPoint) != 0) && ((state & State.Decimal) == 0) && ((next = TryMatchChars(p, strEnd, decSep, factory)) is not null || (parsingCurrency && (state & State.Currency) == 0 && (next = TryMatchChars(p, strEnd, info.NumberDecimalSeparator, factory)) is not null)))
				{
					number.AddDecimal();
				}
				else if (((styles & NumberStyles.AllowThousands) != 0) && ((state & State.Digits) != 0) && ((state & State.Decimal) == 0) && ((next = TryMatchChars(p, strEnd, groupSep, factory)) is not null || (parsingCurrency && (state & State.Currency) == 0 && (next = TryMatchChars(p, strEnd, info.NumberGroupSeparator, factory)) is not null)))
				{

				}
				else
				{
					break;
				}

				p = next - 1;

			}

			ch = factory.GetChar(++p, strEnd);
		}

		number.EndOfDigits();

		var negExp = false;

		//number.DigitsCount = digEnd;
		//number[digEnd] = (byte)'\0';

		if ((state & State.Digits) != 0)
		{
			if ((ch == 'E' || ch == 'e') && ((styles & NumberStyles.AllowExponent) != 0))
			{
				var temp = p;
				var tempCh = ch;

				ch = factory.GetChar(++p, strEnd);

				if ((next = TryMatchChars(p, strEnd, info.PositiveSign, factory)) is not null)
				{
					ch = factory.GetChar(p = next, strEnd);
				}
				else if ((next = TryMatchNegativeSignChars(p, strEnd, ref info, factory)) is not null)
				{
					ch = factory.GetChar(p = next, strEnd);
					negExp = true;
				}

				if (IsDigit(ch))
				{
					int exp = 0;
					do
					{
						// Check if we are about to overflow past our limit of 9 digits
						if (exp >= 100_000_000)
						{
							// Set exp to Int.MaxValue to signify the requested exponent is too large. This will lead to an OverflowException later.
							exp = int.MaxValue;
							//scale = 0;
							//number.ResetScale();

							// Finish parsing the number, a FormatException could still occur later on.
							while (IsDigit(ch))
							{
								ch = factory.GetChar(++p, strEnd);
							}
							break;
						}

						exp = unchecked((int)(((uint)exp * 10u) + (ch - '0')));
						ch = factory.GetChar(++p, strEnd);
					} while (IsDigit(ch));

					if (negExp)
					{
						exp = -exp;
					}

					if (!number.TrySetExponent(exp))
						goto Fail;
				}
				else
				{
					p = temp;
					ch = tempCh;
				}
			}

			number.EndOfNumber();

			while (true)
			{
				if (!IsWhite(ch) || (styles & NumberStyles.AllowTrailingWhite) == 0)
				{
					if ((styles & NumberStyles.AllowTrailingSign) != 0 && ((state & State.Sign) == 0) && (next = TryMatchSign(p, strEnd, ref info, factory, out var isNegative)) is not null)
					{
						number.SetIsNegative(isNegative);

						state |= State.Sign;
						p = next - 1;
					}
					else if (ch == ')' && ((state & State.Parens) != 0))
					{
						state &= ~State.Parens;
					}
					else if (!currSymbol.IsEmpty && (next = TryMatchChars(p, strEnd, currSymbol, factory)) is not null)
					{
						p = next - 1;
					}
					else
					{
						break;
					}
				}

				ch = factory.GetChar(++p, strEnd);
			}

			if ((state & State.Parens) == 0)
			{
				number.EndOfText();

				str = p;
				return true;
			}
		}

	Fail:
		str = p;
		return false;
	}

	private static unsafe TChar* TryMatchSign<TChar, TNumberFormatInfo, TCharFactory>(TChar* p, TChar* strEnd, scoped ref TNumberFormatInfo info, TCharFactory factory, out bool isNegative)
		where TChar : unmanaged
		where TNumberFormatInfo : INumberFormatInfo<TChar>
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
		, allows ref struct
#endif
		where TCharFactory : IUtfCharFactory<TChar>
	{
		isNegative = false;

		var next = TryMatchChars(p, strEnd, info.PositiveSign, factory);

		if (next is null)
		{
			next = TryMatchNegativeSignChars(p, strEnd, ref info, factory);

			if (next is not null)
				isNegative = true;
		}

		return next;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static unsafe uint GetChar<TChar, TFactory>(this TFactory factory, TChar* p, TChar* pEnd)
		where TChar : unmanaged
		where TFactory : IUtfCharFactory<TChar>
		=> p < pEnd ? factory.CreateUInt32Checked(*p) : '\0';

	[MethodImpl(MethodImplOptions.NoInlining)] // rare slow path that shouldn't impact perf of the main use case
	private static unsafe bool TrailingZeros<TChar, TFactory>(TChar* p, TChar* end, TFactory factory)
		where TChar : unmanaged, IEquatable<TChar>
		where TFactory : IUtfCharFactory<TChar>
	{
		return new ReadOnlySpan<TChar>(p, unchecked((int)(uint)(nuint)(end - p))).ContainsAnyExcept(factory.CreateChecked('\0'));
	}

	private static unsafe TChar* TryMatchNegativeSignChars<TChar, TNumberFormatInfo, TCharFactory>(TChar* p, TChar* pEnd, scoped ref TNumberFormatInfo info, TCharFactory factory)
		where TChar : unmanaged
		where TNumberFormatInfo : INumberFormatInfo<TChar>
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
		, allows ref struct
#endif
		where TCharFactory : IUtfCharFactory<TChar>
	{
		var result = TryMatchChars(p, pEnd, info.NegativeSign, factory);
		if ((result is null) && info.AllowHyphenDuringParsing && (p < pEnd) && factory.CreateUInt32Checked(*p) == '-')
			result = unchecked(p + 1);

		return result;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static unsafe TChar* TryMatchChars<TChar, TCharFactory>(TChar* p, TChar* pEnd, ReadOnlySpan<TChar> value, TCharFactory factory)
		where TChar : unmanaged
		where TCharFactory : IUtfCharFactory<TChar>
	{
		if (value.Length == 0)
			return p;

		fixed (TChar* valuePointer = &MemoryMarshal.GetReference(value))
		{
			return TryMatchChars(p, pEnd, valuePointer, valuePointer + unchecked((uint)value.Length), factory);
		}

		static TChar* TryMatchChars(TChar* p, TChar* pEnd, TChar* pValue, TChar* pValueEnd, TCharFactory factory)
		{
			if (p < pEnd && pValue < pValueEnd)
			{
				var v = factory.CreateUInt32Checked(*pValue);

				if (v != '\0')
				{
					// We only hurt the failure case
					// This fix is for cultures that use NBSP (U+00A0) or narrow NBSP (U+202F) as group/decimal separators
					// (e.g., French, Kazakh, Ukrainian). Since a user cannot easily type these characters,
					// we accept regular space (U+0020) as equivalent.
					// We also need to handle the reverse case where the input has NBSP and the format string has space.
					do
					{
						var c = factory.CreateUInt32Checked(*p);

						if (c != v && NormalizeSpaceReplacingChar(c) != NormalizeSpaceReplacingChar(v))
							break;

						p++;
						pValue++;

						if (++pValue >= pValueEnd)
							return p;

						v = factory.CreateUInt32Checked(*pValue);

						if (v == '\0')
							return p;
					} while (p < pEnd);
				}
			}

			return null;
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static uint NormalizeSpaceReplacingChar(uint c) => IsSpaceReplacingChar(c) ? '\u0020' : c;

	private static bool IsSpaceReplacingChar(uint c) => c is '\u00a0' or '\u202f';

}

file enum State : byte
{
	Default = 0,

	Sign = 1 << 0,
	Parens = 1 << 1,
	Digits = 1 << 2,
	NonZero = 1 << 3,
	Decimal = 1 << 4,
	Currency = 1 << 5,
}
