using System.Globalization;
using System.Runtime.CompilerServices;

namespace System.Numerics;

partial class NumberParser
{
	internal static unsafe bool TryStringToNumber<TNumber>(string text, NumberStyles styles, ref TNumber number, NumberFormatInfo info)
		where TNumber : struct, INumberBufferWriter
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
		, allows ref struct
#endif
	{
		ArgumentNullException.ThrowIfNull(info);

		if (text is null)
			return TryStringToNumber(null, 0, styles, ref number, info);

		fixed (char* c = text)
		{
			return TryStringToNumber(c, text.Length, styles, ref number, info);
		}
	}

	internal static unsafe bool TryStringToNumber<TNumber>(ReadOnlySpan<char> text, NumberStyles styles, ref TNumber number, NumberFormatInfo info)
		where TNumber : struct, INumberBufferWriter
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
		, allows ref struct
#endif
	{
		ArgumentNullException.ThrowIfNull(info);

		fixed (char* c = text)
		{
			return TryStringToNumber(c, text.Length, styles, ref number, info);
		}
	}

	private static unsafe bool TryStringToNumber<TNumber>(char* str, int length, NumberStyles styles, ref TNumber number, NumberFormatInfo info)
		where TNumber : struct, INumberBufferWriter
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
		, allows ref struct
#endif
	{
		var strEnd = str + unchecked((nint)(uint)length);

		var internalInfo = new Utf16NumberFormatInfo(info);

		return TryStringToNumber(str, strEnd, styles, ref number, ref internalInfo, new Utf16CharFactory());
	}
}

file struct Utf16CharFactory : IUtfCharFactory<char>
{
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	readonly char IUtfCharFactory<char>.CreateChecked(byte value) => checked((char)value);
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	readonly char IUtfCharFactory<char>.CreateChecked(char value) => value;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	readonly char IUtfCharFactory<char>.CreateChecked(int value) => checked((char)value);
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	readonly char IUtfCharFactory<char>.CreateChecked(uint value) => checked((char)value);
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	readonly char IUtfCharFactory<char>.CreateChecked(ulong value) => checked((char)value);
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	readonly uint IUtfCharFactory<char>.CreateUInt32Checked(char value) => value;
}

file readonly struct Utf16NumberFormatInfo(NumberFormatInfo info) : INumberFormatInfo<char>
{
	private readonly NumberFormatInfo info = info;

	public readonly ReadOnlySpan<char> CurrencySymbol => this.info.CurrencySymbol;
	public readonly ReadOnlySpan<char> CurrencyDecimalSeparator => this.info.CurrencyDecimalSeparator;
	public readonly ReadOnlySpan<char> CurrencyGroupSeparator => this.info.CurrencyGroupSeparator;
	public readonly ReadOnlySpan<char> NumberDecimalSeparator => this.info.NumberDecimalSeparator;
	public readonly ReadOnlySpan<char> NumberGroupSeparator => this.info.NumberGroupSeparator;
	public readonly ReadOnlySpan<char> PositiveSign => this.info.PositiveSign;
	public readonly ReadOnlySpan<char> NegativeSign => this.info.NegativeSign;
	public readonly int NumberNegativePattern => this.info.NumberNegativePattern;
	public readonly bool AllowHyphenDuringParsing => NumberParser.ShouldAllowHyphenDuringParsing(this.info.NegativeSign);
}
