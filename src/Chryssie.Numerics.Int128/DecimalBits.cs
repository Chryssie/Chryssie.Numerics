using System.Diagnostics.CodeAnalysis;
using System.Diagnostics.Contracts;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System;

[StructLayout(LayoutKind.Sequential, Size = Size)]
[SuppressMessage("Style", "IDE0032:Use auto property", Justification = "Want to ensure a specific struct layout.")]
internal struct DecimalBits : IEquatable<DecimalBits>, IFormattable
{
	private const int SignMask = unchecked((int)0x8000_0000u);
	private const int ScaleMask = 0x00FF_0000;
	private const int ScaleShift = 16;
	private const int MinScale = 0;
	private const int MaxScale = 28;
	private const ulong MidMask = 0xFFFF_FFFF_0000_0000uL;
	private const ulong LowMask = 0x0000_0000_FFFF_FFFFuL;
	private const int MidShift = 32;

	private static readonly bool CanReinterpret = false;

	internal const int Size = sizeof(decimal);

	// Layout is designed to match the decimal struct, which as per the source shouldn't change.
	// https://github.com/dotnet/runtime/blob/20046b051a00069fd700c61d33584643b8848351/src/libraries/System.Private.CoreLib/src/System/Decimal.cs#L125-L129

	private int _flags;
	private uint _hi32;
	private ulong _lo64;

	static DecimalBits()
	{
		const bool IsNegative = true;
		const int Scale = 1 << 1;
		const int Low = 1 << 2;
		const int Mid = 1 << 3;
		const int High = 1 << 4;

		const uint Hi32 = High;
		const ulong Lo64 = unchecked(((ulong)Mid << MidShift) | Low);

		var dsentinel = new decimal(1 << 2, 1 << 3, 1 << 4, true, scale: 1 << 1);

		var rparts = Unsafe.As<decimal, DecimalBits>(ref dsentinel);
		var sparts = new DecimalBits(dsentinel);

		Contract.Assert(sparts._hi32 == Hi32 && sparts._lo64 == Lo64 && sparts.IsNegative == IsNegative && sparts.Scale == Scale && IsValidFlags(sparts.Flags));

		CanReinterpret = rparts == sparts;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private DecimalBits(decimal value)
	{
		const int BitCount = 4;

#if NET5_0_OR_GREATER
		Span<int> bits = stackalloc int[BitCount];
		var count = decimal.GetBits(value, bits);

		Contract.Assert(count is BitCount);
#else
		var bits = decimal.GetBits(value);
		Contract.Assert(bits is { Length: BitCount, });
#endif

		Contract.Assert(IsValidFlags(bits[3]));

		_lo64 = unchecked((uint)bits[0] | ((ulong)(uint)bits[1] << MidShift));
		_hi32 = unchecked((uint)bits[2]);
		_flags = bits[3];
	}
	public static DecimalBits FromDecimal(decimal value) => CanReinterpret ? Unsafe.As<decimal, DecimalBits>(ref value) : new(value);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private DecimalBits(int lo, int mid, int hi, int flags)
	{
		Contract.Assert(IsValidFlags(flags));

		_flags = flags;
		_hi32 = unchecked((uint)hi);
		_lo64 = unchecked(((ulong)(uint)mid << MidShift) | (uint)lo);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private DecimalBits(int flags, uint hi32, ulong lo64)
	{
		_flags = flags;
		_hi32 = hi32;
		_lo64 = lo64;
	}

	public uint High
	{
		readonly get => _hi32;
		set => _hi32 = value;
	}

	public uint Low
	{
		readonly get => unchecked((uint)_lo64);
		set => _lo64 = (_lo64 & ~LowMask) | value;
	}

	public uint Mid
	{
		readonly get => unchecked((uint)(_lo64 >>> MidShift));
		set => _lo64 = (_lo64 & ~MidMask) | ((ulong)value << MidShift);
	}

	public readonly ulong Low64 => _lo64;

	public byte Scale
	{
		readonly get => unchecked((byte)(uint)((_flags & ScaleMask) >>> ScaleShift));
		set
		{
			ThrowIfInvalidScale(value);

			_flags = (_flags & ~ScaleMask) | (value << ScaleShift);
		}
	}

	public UInt128 Significand
	{
		readonly get => new(_hi32, _lo64);
		set
		{
			if (value.Upper > uint.MaxValue)
				ThrowHelper.ThrowArgumentOutOfRangeException();

			_hi32 = unchecked((uint)value.Upper);
			_lo64 = value.Lower;
		}
	}

	public bool IsNegative
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		readonly get => _flags < 0;
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		set
		{
			if (value)
				_flags |= SignMask;
			else
				_flags &= SignMask;
		}
	}

	public int Flags
	{
		readonly get => _flags;
		set
		{
			ThrowIfInvalidFlags(value);

			_flags = value;
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static decimal AsDecimal(DecimalBits source)
	{
		Contract.Assert(Size == sizeof(decimal));

		return Unsafe.As<DecimalBits, decimal>(ref source);
	}

	private static DecimalBits ToDecimalParts(decimal value)
	{
		var bits = decimal.GetBits(value);

		Contract.Assert(bits is { Length: 4, });

		return new(bits[0], bits[1], bits[2], bits[3]);
	}

	internal static void ThrowIfInvalidScale(byte scale) => _ = new decimal(0, 0, 0, false, scale);

	public override readonly bool Equals([NotNullWhen(true)] object? obj)
		=> obj is DecimalBits other && this.Equals(in other);

	public readonly bool Equals(in DecimalBits other)
		=> Unsafe.AreSame(ref Unsafe.AsRef(in this), ref Unsafe.AsRef(in other))
		|| (_flags == other._flags && _hi32 == other._hi32 && _lo64 == other._lo64);

	public readonly bool Equals(DecimalBits other)
		=> _flags == other._flags && _hi32 == other._hi32 && _lo64 == other._lo64;
	public override readonly int GetHashCode()
		=> this.ToDecimal().GetHashCode();

	public readonly decimal ToDecimal()
	{
		return CanReinterpret ? Unsafe.As<DecimalBits, decimal>(ref Unsafe.AsRef(in this)) : ToDecimal(this);

		static decimal ToDecimal(DecimalBits value)
		{
			if (!IsValidFlags(value._flags))
				return GetDecimalSlowUncommon(value);

			return new(unchecked((int)value.Low), unchecked((int)value.Mid), unchecked((int)value.High), value.IsNegative, value.Scale);

			static decimal GetDecimalSlowUncommon(in DecimalBits value)
				=> new([unchecked((int)value.Low), unchecked((int)value.Mid), unchecked((int)value.High), value._flags]);
		}
	}

	public override readonly string ToString() => this.ToDecimal().ToString();
	public readonly string ToString(IFormatProvider? provider) => this.ToDecimal().ToString(provider);
	public readonly string ToString(string? format) => this.ToDecimal().ToString(format);
	public readonly string ToString(string? format, IFormatProvider? provider) => this.ToDecimal().ToString(format, provider);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static bool IsValidFlags(int value) => ((value & ~(SignMask | ScaleMask)) == 0) && (((value & ScaleMask) >>> ScaleShift) is >= MinScale and <= MaxScale);
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static void ThrowIfInvalidFlags(int value)
	{
		if (!IsValidFlags(value))
			ThrowIfInvalidFlagsCore(value);

		static void ThrowIfInvalidFlagsCore(int value) => _ = new decimal([0, 0, 0, value]);
	}

	public static bool operator ==(in DecimalBits left, in DecimalBits right) => left.Equals(in right);
	public static bool operator !=(in DecimalBits left, in DecimalBits right) => !(left == right);
}
