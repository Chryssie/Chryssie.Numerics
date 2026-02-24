#define USE_SPAN

#if !(RUNTIME_FEATURE_BYREFLIKE_GENERICS && RUNTIME_FEATURE_BYREF_FIELDS)
#undef USE_SPAN
#endif
using System.Diagnostics.Contracts;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace System;

internal struct NumberBufferState
{
	private enum Flags
	{
		Default = 0,

		NonZero = 1 << 0,
		Decimal = 1 << 1,
	}

	/// <summary>The accumulator</summary>
	private UInt64Accumulator accumulator;
	private Flags flags;
	private Exponent exponent;

	public bool IsNonZero
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		readonly get => (this.flags & Flags.NonZero) != 0;
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private set
		{
			if (value)
				this.flags |= Flags.NonZero;
			else
				this.flags &= Flags.NonZero;
		}
	}
	public bool HasDecimal
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		readonly get => (this.flags & Flags.Decimal) != 0;
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private set
		{
			if (value)
				this.flags |= Flags.Decimal;
			else
				this.flags &= Flags.Decimal;
		}
	}

	public readonly Exponent Exponent => this.exponent;

	///<summary><see langword="true"/> if the value is negative; otherwise, <see langword="false"/>.</summary>
	public bool IsNegative { readonly get; set; }

	public bool TrySetExponent(int value)
	{
		if (!Exponent.TryAddChecked(this.exponent, value, out var result))
			return false;

		this.exponent = result;
		return true;
	}

	public bool TryAddDecimal<TSignificand>(ref TSignificand significand)
	{
		if (this.HasDecimal)
			return false;

#error May need to reset the accumulator // May be able to partially reset it.
		this.HasDecimal = true;
		return true;
	}

	public bool TryAddDigit<TSignificand>(scoped ref TSignificand significand, byte digit)
		where TSignificand : struct, ISignificandAccumulator
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
		, allows ref struct
#endif
	{
		if (digit > 9 || (!this.accumulator.TryAppendDigit(digit) && !this.TryFlushThenAddDigit(ref significand, digit)))
			return false;

		if (digit != 0)
			this.IsNonZero = true;

		return true;
	}
	public bool TryFlush<TSignificand>(scoped ref TSignificand significand)
		where TSignificand : struct, ISignificandAccumulator
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
		, allows ref struct
#endif
	{
		if (!this.TryBeginFlush(ref significand))
			return false;

		this.accumulator = new();
		return true;
	}
	private bool TryFlushThenAddDigit<TSignificand>(scoped ref TSignificand significand, byte digit)
		where TSignificand : struct, ISignificandAccumulator
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
		, allows ref struct
#endif
	{
		if (!this.TryBeginFlush(ref significand))
			return false;

		this.accumulator = new(digit);
		return true;
	}
	private bool TryBeginFlush<TSignificand>(scoped ref TSignificand significand)
		where TSignificand : struct, ISignificandAccumulator
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
		, allows ref struct
#endif
	{
		var value = this.accumulator.Value;
		//var (nAccumulatorPreExponent, value, nAccumulatorPostExponent) = this.accumulator;

		var preExponent = this.accumulator.PreExponent;
		if (value == 0)
		{
			Contract.Assert(this.accumulator.PostExponent == 0);

#error not correct

			if (!Exponent.TryAddChecked(this.exponent, !this.HasDecimal ? preExponent : Exponent.FromFractionTrailingZeroCount(preExponent), out var exponent))
			{
				// May be able to recover from this for `this.HasDecimal`.
				// Two options are available:
				// 1. Multiply the integral value by the pow10 so we can fit it. This might be unecessarily expensive, especially if the rest of the value is only trailing zeros.
				// 2. Continue onward, but flag that we've dropped some zeros so that we can return a failure if a non-zero digit is added.
				return false;
			}

			this.exponent = exponent;
			return true;
		}
		else
		{
			// Need put all of the significant zeros from exponent into the big integral value.
			// * How does this interact with the positive/negative.
			// * If the exponent is negative what do?

			// Following scenarios:
			// TODO: Is it just the entire trailing zero count that I need to apply to the integral?
			// 1. negative = 0 && negative < positive: pure-positive exponent: need to put this into the integral value before we can add the accumulator.
			// 2. positive = 0 && negative > positive: pure-negative exponent: need to subtract preExponent from the exponent.
			// 3. negative ≠ 0 && negative < positive: postive exponent with trailing fraction zeros: need to put the trailing fraction zeros into the integral value, then reset them to zero.
			// 4. positive ≠ 0 && negative > positive: negative exponent with trailing fraction zeros: need to put the trailing fraction zeros into the integral value, then reset them to zero.
			// 5. negative ≠ 0 && negative = positive: exponent is only tracking fraction trailing zeros: need to put the trailing fraction zeros into the integral value, then put the trailing fraction zeros as a negative exponent before adding the accumulator.
			// 6. negative = 0 && negative = positive: Nothing to do in this case.

			var integralExponent = unchecked((ulong)this.exponent.positive + preExponent);

			var exponent = new Exponent()
			{
				negative = this.exponent.negative,
				positive = this.accumulator.PostExponent,
			};

			if (exponent.negative > exponent.positive)
			{
				exponent.negative = unchecked(exponent.negative - exponent.positive);
				exponent.positive = 0;
			}
			else
			{
				exponent.negative = 0;
				exponent.positive = unchecked(exponent.positive - exponent.negative);
			}

			if (!significand.TryMultiplyPow10ThenAdd(integralExponent, value))
				return false;

			this.exponent = exponent;
			return true;
		}
	}
	
	//public readonly bool TryEndText()
	//{
	//	//if (number.Kind != NumberBufferKind.Decimal)
	//	//{
	//	//	number.ResetScale();
	//	//	scale = 0;
	//	//}

	//	//if ((number.Kind == NumberBufferKind.Integer) && (state & StateDecimal) == 0)
	//	//{
	//	//	number.IsNegative = false;
	//	//}
	//}


	//public readonly bool TryEndNumber()
	//{
	//	//if (number.Kind == NumberBufferKind.FloatingPoint && !hasNonZeroTail)
	//	//{
	//	//	// Adjust the number buffer for trailing zeros
	//	//	int numberOfFractionalDigits = digEnd - scale;
	//	//	if (numberOfFractionalDigits > 0)
	//	//	{
	//	//		numberOfTrailingZeros = Math.Min(numberOfTrailingZeros, numberOfFractionalDigits);
	//	//		Debug.Assert(numberOfTrailingZeros >= 0);
	//	//		number.DigitsCount = digEnd - numberOfTrailingZeros;
	//	//		//number[number.DigitsCount] = (byte)'\0';
	//	//	}
	//	//}
	//}

	public void Dispose()
	{
		throw new NotImplementedException();
	}
}
