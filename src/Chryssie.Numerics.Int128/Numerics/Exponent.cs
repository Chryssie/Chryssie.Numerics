using System.Diagnostics.CodeAnalysis;
using System.Diagnostics.Contracts;
using System.Extensions;
using System.Runtime.CompilerServices;

namespace System;

internal struct Exponent : IEquatable<Exponent>
{
	private const long MinInt64Value = -0xFFFF_FFFF;
	private const long MaxInt64Value = +0xFFFF_FFFF;

	internal uint negative, positive;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public Exponent(uint value)
	{
		this.negative = 0;
		this.positive = value;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public Exponent(int value)
	{
		var high = int.UAbs(value);

		if (value < 0)
		{
			this.negative = high;
			this.positive = 0;
		}
		else
		{
			this.negative = 0;
			this.positive = high;
		}
	}
	public Exponent(long value)
	{
		if (value is < MinInt64Value or > MaxInt64Value)
			ThrowHelper.ThrowArgumentOutOfRangeException();

		InitTruncating(value, out this);
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static Exponent WithoutFractionTrailingZeroCount(Exponent value)
	{
		_ = InitWithoutFractionTrailingZeroCount(value, out var result);
		return result;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static Exponent WithoutFractionTrailingZeroCount(Exponent value, out uint fractionTrailingZeroCount)
	{
		fractionTrailingZeroCount = InitWithoutFractionTrailingZeroCount(value, out var result);
		return result;
	}

	private static uint InitWithoutFractionTrailingZeroCount(Exponent value, out Exponent result)
	{
		if (value.negative < value.positive)
		{
			result.negative = 0;
			result.positive = unchecked(value.positive - value.negative);

			return value.negative;
		}
		else
		{
			result.negative = unchecked(value.negative - value.positive);
			result.positive = 0;

			return value.positive;
		}
	}

	public static Exponent FromFractionTrailingZeroCount(uint value) => new()
	{
		negative = value,
		positive = value,
	};

	public readonly long Value
	{
		get => unchecked((long)this.positive - this.negative);
	}

	public readonly uint TrailingZeroCount
	{
		get => this.positive;
		// Should set the TrailingZeroCount without adjusting the Value
		//set
		//{
		//	this.positive = value;
		//}
	}
	//public uint SignificandFractionCount
	//{
	//	get
	//	{

	//	}
	//}

	public uint FractionTrailingZeroCount
	{
		readonly get => Math.Min(this.negative, this.positive);
		set
		{
			var (negative, positive) = SetFractionTrailingZeroCountCore(this, value);

			// However, the actual result we want might overflow.
			if (negative > uint.MaxValue || positive > uint.MaxValue)
				ThrowHelper.ThrowArgumentOutOfRangeException();

			this.negative = unchecked((uint)negative);
			this.positive = unchecked((uint)positive);
		}
	}

	private static (ulong Negative, ulong Positive) SetFractionTrailingZeroCountCore(Exponent exponent, uint value)
	{
		var delta = unchecked((long)value - Math.Min(exponent.negative, exponent.positive));

		// Neither of the long operations should overflow (as longs) as both sides are -(long)uint.MaxValue <= x <= uint.MaxValue
		var negative = unchecked(exponent.negative + delta);
		Contract.Assert(!Math.IsAddOverflow(exponent.negative, delta, negative));

		var positive = unchecked(exponent.positive + delta);
		Contract.Assert(!Math.IsAddOverflow(exponent.positive, delta, positive));

		return (Negative: unchecked((ulong)negative), Positive: unchecked((ulong)positive));

		//// However, the actual result we want might overflow.
		//if (unchecked((ulong)negative) > uint.MaxValue || unchecked((ulong)positive) > uint.MaxValue)
		//	ThrowHelper.ThrowArgumentOutOfRangeException();

	}

	public override readonly bool Equals([NotNullWhen(true)] object? obj) => obj is Exponent other && this.Equals(other);
	public readonly bool Equals(Exponent other) => this.positive == other.positive && this.negative == other.negative;
	public override readonly int GetHashCode() => unchecked(this.positive - this.negative).GetHashCode(); // Computing the hash-code like this should allow the user of it to ignore the FractionTrailingZeroCount if they want.
	public override readonly string ToString()
	{
		var positive = this.positive;
		var negative = this.negative;

		if (positive > negative)
			return $"E+{unchecked(positive - negative)}";
		else if (negative < positive)
			return $"E-{unchecked(negative - positive)}";
		else
			return "";
	}

	#region Init

	private static void InitTruncating(long value, out Exponent result)
	{
		var sign = unchecked((int)(uint)(ulong)(value >>> 1));
		var high = unchecked((unchecked((uint)(ulong)value) ^ (uint)(sign >> -1)) + (uint)(sign >>> -1));

		if (sign < 0)
		{
			result.negative = high;
			result.positive = 0;
		}
		else
		{
			result.negative = 0;
			result.positive = high;
		}
	}
	private static void InitTruncating(long value, uint fractionTrailingZeroCount, out Exponent result)
	{
		var sign = unchecked((int)(uint)(ulong)(value >>> 1));
		var magnitude = unchecked((unchecked((uint)(ulong)value) ^ (uint)(sign >> -1)) + (uint)(sign >>> -1));

		var high = unchecked(magnitude + fractionTrailingZeroCount);
		var low = fractionTrailingZeroCount;

		if (sign < 0)
		{
			result.negative = high;
			result.positive = low;
		}
		else
		{
			result.negative = low;
			result.positive = high;
		}
	}
	private static bool TryInitChecked(long value, uint fractionTrailingZeroCount, out Exponent result)
	{
		if (value is >= MinInt64Value and <= MaxInt64Value)
		{
			var sign = unchecked((int)(uint)(ulong)(value >>> 1));
			var magnitude = unchecked((unchecked((uint)(ulong)value) ^ (uint)(sign >> -1)) + (uint)(sign >>> -1));

			var high = unchecked(magnitude + fractionTrailingZeroCount);
			var low = fractionTrailingZeroCount;

			if (high >= magnitude)
			{
				if (sign < 0)
				{
					result.negative = high;
					result.positive = low;
				}
				else
				{
					result.negative = low;
					result.positive = high;
				}

				return true;
			}
		}

		Unsafe.SkipInit(out result);
		return false;
	}

	#endregion

	#region Add

	public static bool TryAddChecked(Exponent left, int right, out Exponent result)
	{
		var leftValue = left.Value;
		var value = unchecked(leftValue + right);

		Contract.Assert(!Math.IsAddOverflow(leftValue, right, value), "This should not be capable of overflowing during the 64-bit addition.");

		return TryInitChecked(value, left.FractionTrailingZeroCount, out result);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool TryAddChecked(Exponent left, uint right, out Exponent result)
	{
		var leftValue = left.Value;
		var value = unchecked(leftValue + right);

		Contract.Assert(!Math.IsAddOverflow(leftValue, right, value), "This should not be capable of overflowing during the 64-bit addition.");

		return TryInitChecked(value, left.FractionTrailingZeroCount, out result);
	}

	public static bool TryAddChecked(Exponent left, long right, out Exponent result)
	{
		var leftValue = left.Value;
		var value = unchecked(leftValue + right);

		if (!Math.IsAddOverflow(leftValue, right, value))
			return TryInitChecked(value, left.FractionTrailingZeroCount, out result);

		Unsafe.SkipInit(out result);
		return false;
	}

	public static bool TryAddChecked(Exponent left, Exponent right, out Exponent result)
	{
		var leftFractionTrailingZeroCount = left.FractionTrailingZeroCount;
		var rightFractionTrailingZeroCount = right.FractionTrailingZeroCount;

		var fractionTrailingZeroCount = unchecked(leftFractionTrailingZeroCount + rightFractionTrailingZeroCount);

		if (fractionTrailingZeroCount >= leftFractionTrailingZeroCount)
		{
			var leftValue = left.Value;
			var rightValue = right.Value;

			var value = unchecked(leftValue + rightValue);

			if (!Math.IsAddOverflow(leftValue, rightValue, value))
				return TryInitChecked(value, fractionTrailingZeroCount, out result);
		}

		Unsafe.SkipInit(out result);
		return false;
	}

	#endregion

	#region Subtract

	public static bool TrySubtractChecked(Exponent left, int right, out Exponent result)
	{
		var leftValue = left.Value;
		var value = unchecked(leftValue - right);

		Contract.Assert(!Math.IsSubtractOverflow(leftValue, right, value), "This should not be capable of overflowing during the 64-bit addition.");

		return TryInitChecked(value, left.FractionTrailingZeroCount, out result);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool TrySubtractChecked(Exponent left, uint right, out Exponent result)
	{
		var leftValue = left.Value;
		var value = unchecked(leftValue - right);

		Contract.Assert(!Math.IsSubtractOverflow(leftValue, right, value), "This should not be capable of overflowing during the 64-bit addition.");

		return TryInitChecked(value, left.FractionTrailingZeroCount, out result);
	}

	public static bool TrySubtractChecked(Exponent left, long right, out Exponent result)
	{
		var leftValue = left.Value;
		var value = unchecked(leftValue - right);

		if (!Math.IsSubtractOverflow(leftValue, right, value))
			return TryInitChecked(value, left.FractionTrailingZeroCount, out result);

		Unsafe.SkipInit(out result);
		return false;
	}

	public static bool TrySubtractChecked(Exponent left, Exponent right, out Exponent result)
	{
		var leftFractionTrailingZeroCount = left.FractionTrailingZeroCount;
		var rightFractionTrailingZeroCount = right.FractionTrailingZeroCount;

		var fractionTrailingZeroCount = unchecked(leftFractionTrailingZeroCount - rightFractionTrailingZeroCount);

		if (fractionTrailingZeroCount <= leftFractionTrailingZeroCount)
		{
			var leftValue = left.Value;
			var rightValue = right.Value;

			var value = unchecked(leftValue - rightValue);

			if (!Math.IsSubtractOverflow(leftValue, rightValue, value))
				return TryInitChecked(value, fractionTrailingZeroCount, out result);
		}

		Unsafe.SkipInit(out result);
		return false;
	}

	#endregion

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Exponent operator +(Exponent left, uint right)
	{
		var value = unchecked(left.Value + right);

		Contract.Assert(!Math.IsAddOverflow(left.Value, right, value), "This should not be capable of overflowing during the 64-bit addition.");

		InitTruncating(value, left.FractionTrailingZeroCount, out var result);

		return result;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Exponent operator +(Exponent left, int right)
	{
		var value = unchecked(left.Value + right);

		Contract.Assert(!Math.IsAddOverflow(left.Value, right, value), "This should not be capable of overflowing during the 64-bit addition.");

		InitTruncating(value, left.FractionTrailingZeroCount, out var result);

		return result;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Exponent operator checked +(Exponent left, uint right)
	{
		var value = unchecked(left.Value + right);

		Contract.Assert(!Math.IsAddOverflow(left.Value, right, value), "This should not be capable of overflowing during the 64-bit addition.");

		if (!TryInitChecked(value, left.FractionTrailingZeroCount, out var result))
			OverflowException.Throw();

		return result;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Exponent operator checked +(Exponent left, int right)
	{
		var value = unchecked(left.Value + right);

		Contract.Assert(!Math.IsAddOverflow(left.Value, right, value), "This should not be capable of overflowing during the 64-bit addition.");

		if (!TryInitChecked(value, left.FractionTrailingZeroCount, out var result))
			OverflowException.Throw();

		return result;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Exponent operator -(Exponent left, uint right)
	{
		var value = unchecked(left.Value - right);

		Contract.Assert(!Math.IsAddOverflow(left.Value, right, value), "This should not be capable of overflowing during the 64-bit subtraction.");

		InitTruncating(value, left.FractionTrailingZeroCount, out var result);

		return result;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Exponent operator -(Exponent left, int right)
	{
		var value = unchecked(left.Value - right);

		Contract.Assert(!Math.IsAddOverflow(left.Value, right, value), "This should not be capable of overflowing during the 64-bit subtraction.");

		InitTruncating(value, left.FractionTrailingZeroCount, out var result);

		return result;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Exponent operator checked -(Exponent left, uint right)
	{
		var value = unchecked(left.Value - right);

		Contract.Assert(!Math.IsAddOverflow(left.Value, right, value), "This should not be capable of overflowing during the 64-bit subtraction.");

		if (!TryInitChecked(value, left.FractionTrailingZeroCount, out var result))
			OverflowException.Throw();

		return result;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Exponent operator checked -(Exponent left, int right)
	{
		var value = unchecked(left.Value - right);

		Contract.Assert(!Math.IsAddOverflow(left.Value, right, value), "This should not be capable of overflowing during the 64-bit subtraction.");

		if (!TryInitChecked(value, left.FractionTrailingZeroCount, out var result))
			OverflowException.Throw();

		return result;
	}

	public static Exponent operator +(Exponent left, long right)
	{
		InitTruncating(unchecked(left.Value + right), left.FractionTrailingZeroCount, out var result);
		return result;
	}
	public static Exponent operator -(Exponent left, long right)
	{
		InitTruncating(unchecked(left.Value - right), left.FractionTrailingZeroCount, out var result);
		return result;
	}
	public static Exponent operator checked +(Exponent left, long right)
	{
		if (!TryInitChecked(unchecked(left.Value + right), left.FractionTrailingZeroCount, out var result))
			OverflowException.Throw();
		return result;
	}
	public static Exponent operator checked -(Exponent left, long right)
	{
		if (!TryInitChecked(unchecked(left.Value - right), left.FractionTrailingZeroCount, out var result))
			OverflowException.Throw();
		return result;
	}

	public static Exponent operator +(Exponent left, Exponent right)
	{
		if (!TryInitChecked(unchecked(left.Value + right.Value), unchecked(left.FractionTrailingZeroCount + right.FractionTrailingZeroCount), out var result))
			OverflowException.Throw();
		return result;
	}
	public static Exponent operator -(Exponent left, Exponent right)
	{
		InitTruncating(unchecked(left.Value - right.Value), unchecked(left.FractionTrailingZeroCount - right.FractionTrailingZeroCount), out var result);
		return result;
	}
	public static Exponent operator checked +(Exponent left, Exponent right)
	{
		if (!TryInitChecked(unchecked(left.Value + right.Value), checked(left.FractionTrailingZeroCount + right.FractionTrailingZeroCount), out var result))
			OverflowException.Throw();
		return result;
	}
	public static Exponent operator checked -(Exponent left, Exponent right)
	{
		if (!TryInitChecked(unchecked(left.Value - right.Value), checked(left.FractionTrailingZeroCount + right.FractionTrailingZeroCount), out var result))
			OverflowException.Throw();
		return result;
	}

	public static bool operator ==(Exponent left, Exponent right) => left.Equals(right);
	public static bool operator !=(Exponent left, Exponent right) => !(left == right);

	public static Exponent operator +(Exponent value) => value;
	public static Exponent operator -(Exponent value) => new() { negative = value.positive, positive = value.negative, };
	public static Exponent operator checked -(Exponent value) => unchecked(-value); // Cannot overflow, so just use the unchecked operation.

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static implicit operator Exponent(uint value) => new(value);
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static implicit operator Exponent(int value) => new(value);
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static explicit operator Exponent(long value)
	{
		InitTruncating(value, out var result);
		return result;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static explicit operator checked Exponent(long value)
	{
		if (value is < MinInt64Value or > MaxInt64Value)
			OverflowException.Throw();

		return unchecked((Exponent)value);
	}
}
