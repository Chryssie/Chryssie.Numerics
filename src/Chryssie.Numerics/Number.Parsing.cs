using System.Diagnostics.CodeAnalysis;
using System.Diagnostics.Contracts;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System;

partial struct Number
{


}

internal record struct Exponent
{
	private uint negative, positive;

	public Exponent(int value)
	{
		var mask = unchecked((uint)(value >> -1));
		var magnitude = Math.UAbs(value);

		this.negative = mask & magnitude;
		this.positive = ~mask & magnitude;
	}
	public Exponent(long value)
	{
		var mask = unchecked((uint)(ulong)(value >> -1));
		var magnitude = checked((uint)Math.UAbs(value));

		negative = ~magnitude & mask;
		positive = ~magnitude & mask;
	}

	public uint Negative
	{
		readonly get => this.negative;
		set => this.negative = value;
	}
	public uint Positive
	{
		readonly get => this.positive;
		set => this.positive = value;
	}

	public long Value
	{
		readonly get => unchecked((long)this.positive - this.negative);
		set
		{
			if (value is < -uint.MaxValue or > uint.MaxValue)
				OverflowException.Throw();

			var @this = this;

			bool add;
			uint delta;

			{
				var sdelta = unchecked(value - @this.Value);

				if (sdelta == 0)
					return;

				add = sdelta >= 0;

				Contract.Assert(sdelta is >= -uint.MaxValue and <= uint.MaxValue);

				var udelta = Math.UAbs(sdelta);

				Contract.Assert(udelta is >= uint.MinValue and <= uint.MaxValue);

				delta = unchecked((uint)udelta);
			}

			if (@this.positive >= @this.negative)
			{
				if (add)
				{
					if ((@this.positive = unchecked(@this.positive + delta)) < delta)
					{
						// We overflowed need to carry it over to negative.
						delta = unchecked(@this.positive - uint.MaxValue);
						@this.positive = uint.MaxValue;
						@this.negative = checked(@this.negative - delta);
					}
					this = @this;
				}
				else
				{

				}
			}
			else
			{
				if (add)
				{

				}
				else
				{

				}
			}

		}
	}

	public uint InsignificantZeroCount
	{
		readonly get => Math.Min(this.negative, this.positive);
		set
		{
			var @this = this;

			var delta = unchecked((long)value - @this.InsignificantZeroCount);

			// Don't produce a partial write if it overflows.
			@this.negative = checked((uint)(@this.negative + delta));
			@this.positive = checked((uint)(@this.positive + delta));

			this = @this;
		}
	}

	public readonly void Deconstruct(out uint negative, out uint positive)
	{
		negative = this.negative;
		positive = this.positive;
	}

	public static long GetValue(Exponent value) => unchecked((long)value.Positive - value.Negative);

	public readonly bool Equals(Exponent other)
		=> this.positive == other.positive
		&& this.negative == other.negative;
	public override readonly int GetHashCode() => GetValue(this).GetHashCode();

	public static Exponent operator +(int left, Exponent right) => right + left;
	public static Exponent operator checked +(int left, Exponent right) => checked(right + left);
	public static Exponent operator +(Exponent left, int right)
	{
		Exponent result;
		if (left.negative >= left.positive)
		{
			result.negative = unchecked(left.negative - (uint)right);

			if (result.negative <= left.negative)
			{
				result.positive = left.positive;
			}
			else
			{
				result.positive =
			}
		}
		else
		{

		}
	}
	public static Exponent operator checked +(Exponent left, int right)
	{

	}
	public static Exponent operator +(Exponent value) => value;
	public static Exponent operator -(Exponent value) => new() { negative = value.positive, positive = value.negative, };

	public static implicit operator Exponent(int value) => new(value);
	public static explicit operator Exponent(long value)
	{
		var mask = unchecked((uint)(ulong)(value >> -1));
		var magnitude = unchecked((uint)Math.UAbs(value));

		return new Exponent()
		{
			positive = ~magnitude & mask,
			negative = ~magnitude & mask,
		};
	}
	public static explicit operator checked Exponent(long value) => new(value);
	public static implicit operator long(Exponent value) => unchecked((long)value.Positive - value.Negative);
}


file static class NumberParser
{
	private
#if RUNTIME_FEATURE_BYREF_FIELDS
		ref
#else
		unsafe
#endif
		struct NumberBuffer : INumberBufferWriter, IDisposable
	{
		private enum State
		{
			Default = 0,

			NonZero = 1 << 0,
			Decimal = 1 << 1,
		}


#if RUNTIME_FEATURE_BYREF_FIELDS
		private readonly ref uint bufferReference;
		private readonly int bufferLength;
#else
		private readonly uint* bufferPtr;
		private readonly int bufferLength;
#endif

		/// <summary>The count of <see cref="Buffer"/> that is actually consumed.</summary>
		private int count;

		/// <summary>Rented array to return when we're disposed</summary>
		private uint[]? rentedArray;

		//private int digitCount;
		// TODO: Need to figure out how to track these both effectively with respects to significant and non-significant zeros.

		/// <summary>The accumulator</summary>
		private UInt64Accumulator accumulator;
		private State state;

		private readonly Span<uint> Buffer
#if RUNTIME_FEATURE_BYREF_FIELDS
			=> MemoryMarshal.CreateSpan(ref this.bufferReference, this.bufferLength);
#else
			=> new(this.bufferPtr, this.bufferLength);
#endif

		private bool IsNonZero
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			readonly get => (this.state & State.NonZero) != 0;
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			set
			{
				if (value)
					this.state |= State.NonZero;
				else
					this.state &= State.NonZero;
			}
		}
		private bool HasDecimal
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			readonly get => (this.state & State.Decimal) != 0;
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			set
			{
				if (value)
					this.state |= State.Decimal;
				else
					this.state &= State.Decimal;
			}
		}

		private Exponent exponent;

		/// <summary>The positive exponent value.</summary>
		/// <remarks>This is tracked alongside <see cref="NegativeExponent"/> separately to keep track of insignificant trailing zeros.</remarks>
		public readonly Exponent Exponent => this.exponent;
		/// <summary>The negative exponent value.</summary>
		/// <remarks>This is tracked alongside <see cref="PositiveExponent"/> separately to keep track of insignificant trailing zeros.</remarks>
		public uint NegativeExponent { readonly get; private set; }

		/// <summary>The exponent.</summary>
		public readonly long Exponent => (long)this.PositiveExponent - this.NegativeExponent;
		public readonly uint InsignificantZeroCount => Math.Min(this.PositiveExponent, this.NegativeExponent);

		///<summary><see langword="true"/> if the value is negative; otherwise, <see langword="false"/>.</summary>
		public bool IsNegative { readonly get; private set; }

		void INumberBufferWriter.SetIsNegative(bool value) => this.IsNegative = value;
		bool INumberBufferWriter.TrySetExponent(int value)
		{
			var positiveExponent = this.PositiveExponent;
			var negativeExponent = this.NegativeExponent;

			// We want to try and leave the smaller exponent alone as it's tracking our insigificant zeros.
			if (positiveExponent >= negativeExponent)
			{

			}
			else
			{

			}

			uint uvalue;

			if (value >= 0)
			{
				uvalue = unchecked((uint)value);
				if (positiveExponent >= negativeExponent)
				{

				}
				else
				{

				}
			}
			else
			{
				uvalue = unchecked((uint)-value);

				if (positiveExponent >= negativeExponent)
				{

				}
				else
				{

				}
			}

			var positiveExponent = this.PositiveExponent + value;

			if (unchecked((ulong)positiveExponent) <= uint.MaxValue) // (lPositiveExponent is >= 0 and <= uint.MaxValue)
			{
				this.PositiveExponent = unchecked((uint)(ulong)positiveExponent);
			}
			else if (positiveExponent < 0)
			{

			}
			else
			{
				// This will loose some trailing zeros, but that's better than failing the parse.
				// Maybe want to mark that we've lost them though.
				var remainder = unchecked((uint)((ulong)positiveExponent - uint.MaxValue));
				var negativeExponent = this.NegativeExponent;
				var newNegativeExponent = unchecked(negativeExponent - remainder);

				if (newNegativeExponent > negativeExponent)
					return false;

				this.PositiveExponent = uint.MaxValue;
				this.NegativeExponent = newNegativeExponent;
			}
		}

		void INumberBufferWriter.AddDecimal()
		{
			Contract.Assert(!this.HasDecimal);

			this.HasDecimal = true;
		}

		public void AddDigit(byte digit)
		{
			if (!this.accumulator.TryAppendDigit(digit))
				this.ResetAccumulatorThenAddDigit(digit);
			else
				this.IsNonZero = true;

			//if (digit != 0 || (state & StateNonZero) != 0)
			//{
			//	var addedDigit = false;

			//	if (number.TryAddDigit((byte)digit))
			//	{
			//		addedDigit = true;
			//		//number[digCount] = (byte)ch;
			//		if ((ch != '0') || (number.Kind != NumberBufferKind.Integer))
			//		{
			//			digEnd = digCount + 1;
			//		}
			//	}
			//	else if (digit != 0)
			//	{
			//		// For decimal and binary floating-point numbers, we only
			//		// need to store digits up to maxDigCount. However, we still
			//		// need to keep track of whether any additional digits past
			//		// maxDigCount were non-zero, as that can impact rounding
			//		// for an input that falls evenly between two representable
			//		// results.

			//		hasNonZeroTail = true;
			//		number.SetHasNonZeroTail();
			//	}

			//	if ((state & StateDecimal) == 0)
			//	{
			//		scale++;
			//		number.AddScale(1);
			//	}

			//	if (addedDigit)
			//	{
			//		// Handle a case like "53.0". We need to ignore trailing zeros in the fractional part for floating point numbers, so we keep a count of the number of trailing zeros and update digCount later
			//		if (digit == 0)
			//		{
			//			numberOfTrailingZeros++;
			//		}
			//		else
			//		{
			//			numberOfTrailingZeros = 0;
			//		}
			//	}
			//	digCount++;
			//	state |= StateNonZero;
			//}
			//else if ((state & StateDecimal) != 0)
			//{
			//	scale--;
			//	number.SubtractScale(1);
			//}
		}
		private void ResetAccumulator()
		{
			this.BeforeResetAccumulator();
			this.accumulator = new();
		}
		private void ResetAccumulatorThenAddDigit(byte digit)
		{
			this.BeforeResetAccumulator();
			this.accumulator = new(digit);
		}
		private void BeforeResetAccumulator()
		{
			var value = this.accumulator.Value;
			//var (nAccumulatorPreExponent, value, nAccumulatorPostExponent) = this.accumulator;

			var pe = this.accumulator.PreExponent;
			if (value == 0)
			{
				Contract.Assert(this.accumulator.PostExponent == 0);


				// Track the, potentially, significant trailing zeros by incrementing the pre-exponent.
				var preExponent = checked(this.PositiveExponent + pe);

				if (this.HasDecimal)
				{
					// We track the fact that the zeros are insignificant by also decreasing the post exponent.
					var postExponent = checked((int)(this.NegativeExponent - pe));
					this.NegativeExponent = postExponent;
				}
				else
				{
					Contract.Assert(this.NegativeExponent == 0);
				}

				this.PositiveExponent = preExponent;
			}
			else
			{
				// We need to add all of the zero's we've skipped as they're now important.

				var exp = this.exponent;

				Contract.Assert(exp >= 0 || this.HasDecimal); *

				var preMultiply = checked(this.expo)
				var newExponent = !this.HasDecimal ? exp : checked((int)(exp - accumulatorPreExponent));

				exp =
			}
		}

		private void MulPow10(uint exponent)
		{

		}

		void INumberBufferWriter.EndOfDigits()
		{
			//number.DigitsCount = digEnd;
			//number[digEnd] = (byte)'\0';
		}

		void INumberBufferWriter.EndOfText()
		{
			//if (number.Kind != NumberBufferKind.Decimal)
			//{
			//	number.ResetScale();
			//	scale = 0;
			//}

			//if ((number.Kind == NumberBufferKind.Integer) && (state & StateDecimal) == 0)
			//{
			//	number.IsNegative = false;
			//}
		}


		readonly void INumberBufferWriter.EndOfNumber()
		{
			//if (number.Kind == NumberBufferKind.FloatingPoint && !hasNonZeroTail)
			//{
			//	// Adjust the number buffer for trailing zeros
			//	int numberOfFractionalDigits = digEnd - scale;
			//	if (numberOfFractionalDigits > 0)
			//	{
			//		numberOfTrailingZeros = Math.Min(numberOfTrailingZeros, numberOfFractionalDigits);
			//		Debug.Assert(numberOfTrailingZeros >= 0);
			//		number.DigitsCount = digEnd - numberOfTrailingZeros;
			//		//number[number.DigitsCount] = (byte)'\0';
			//	}
			//}
		}


		readonly void INumberBufferWriter.SetIsCurrency() { }

		public void Dispose()
		{
			throw new NotImplementedException();
		}
	}
}