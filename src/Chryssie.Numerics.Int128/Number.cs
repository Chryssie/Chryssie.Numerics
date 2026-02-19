using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace System;

internal static class Number
{
	internal enum ParsingStatus
	{
		OK,
		Failed,
		Overflow,
	}

	internal static bool TryParseFloat<TChar, TFloat>(ReadOnlySpan<TChar> s, NumberStyles style, NumberFormatInfo info, out TFloat result)
	{

	}
	internal static TFloat ParseFloat<TChar, TFloat>(ReadOnlySpan<TChar> s, NumberStyles style, NumberFormatInfo info)
	{

	}
	internal static string FormatHalf(Half value, [StringSyntax(StringSyntaxAttribute.NumericFormat)] string? format, IFormatProvider? provider)
	{

	}
	internal static bool TryFormatHalf<TChar>(Half value, [StringSyntax(StringSyntaxAttribute.NumericFormat)] ReadOnlySpan<char> format, IFormatProvider? provider, Span<TChar> destination, out int charsWritten)
	{

	}


	internal static ParsingStatus TryParseInt128(ReadOnlySpan<char> s, NumberStyles style, NumberFormatInfo info, out Int128 result)
	{

	}
	internal static ParsingStatus TryParseInt128IntegerStyle(ReadOnlySpan<char> s, NumberStyles style, NumberFormatInfo info, out Int128 result)
	{

	}
	internal static string Int128ToDecStr(Int128 value)
	{

	}
	internal static string FormatInt128(Int128 value, [StringSyntax(StringSyntaxAttribute.NumericFormat)] string? format, IFormatProvider? provider)
	{

	}
	internal static bool TryFormatInt128(Int128 value, [StringSyntax(StringSyntaxAttribute.NumericFormat)] ReadOnlySpan<char> format, IFormatProvider? provider, Span<char> destination, out int charsWritten)
	{

	}

	internal static Int128 ParseInt128(ReadOnlySpan<char> s, NumberStyles style, NumberFormatInfo info)
	{

	}

	internal static ParsingStatus TryParseUInt128(ReadOnlySpan<char> s, NumberStyles style, NumberFormatInfo info, out UInt128 result)
	{

	}
	internal static ParsingStatus TryParseUInt128IntegerStyle(ReadOnlySpan<char> s, NumberStyles style, NumberFormatInfo info, out UInt128 result)
	{

	}
	internal static string UInt128ToDecStr(UInt128 value)
	{

	}
	internal static string FormatUInt128(UInt128 value, [StringSyntax(StringSyntaxAttribute.NumericFormat)] string? format, IFormatProvider? provider)
	{

	}
	internal static bool TryFormatUInt128(UInt128 value, [StringSyntax(StringSyntaxAttribute.NumericFormat)] ReadOnlySpan<char> format, IFormatProvider? provider, Span<char> destination, out int charsWritten)
	{

	}

	internal static UInt128 ParseUInt128(ReadOnlySpan<char> s, NumberStyles style, NumberFormatInfo info)
	{

	}

	[DoesNotReturn]
	internal static void ThrowOverflowException(TypeCode typeCode)
	{
#warning Need a more specific message.
		throw new OverflowException();
	}
}