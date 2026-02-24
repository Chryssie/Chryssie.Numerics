using System.Diagnostics.CodeAnalysis;
using System.Diagnostics.Contracts;
using System.Extensions;
using System.Runtime.CompilerServices;
using System.Text;

namespace System.Numerics;

internal interface IUIntAccumulator<TValue>
{
	/// <summary>The exponent to apply <b>BEFORE</b> adding the <see cref="Value"/> to the integral value.</summary>
	uint PreExponent { get; }
	/// <summary>The value to add <b>AFTER</b> applying the <see cref="PreExponent"/> and <b>BEFORE</b> applying the <see cref="PostExponent"/> to the integral value.</summary>
	TValue Value { get; }
	/// <summary>The exponent to apply <b>AFTER</b> adding the <see cref="Value"/> to the integral value.</summary>
	uint PostExponent { get; }

	/// <summary>Adds a new digit to the accumulator.</summary>
	/// <param name="digit">A number in the range <c>0 ≤ x ≤ 9</c>.</param>
	/// <exception cref="OverflowException">The operation resulted in an overflow.</exception>
	void AppendDigit(byte digit);
	/// <summary>Adds a new digit to the accumulator.</summary>
	/// <param name="digit">A number in the range <c>0 ≤ x ≤ 9</c>.</param>
	/// <returns><see langword="true"/> if the operation completed successfully; <see langword="false"/> if the operation would have resulted in an overflow.</returns>
	bool TryAppendDigit(byte digit);

	public void Reset();
	public void Reset(uint preExponent);
	public void Reset(uint preExponent, TValue value);
	public void Reset(uint preExponent, TValue value, uint postExponent);
	public void ResetToDigit(byte digit);

	void Deconstruct(out uint preExponent, out TValue value, out uint postExponent);
}

/// <summary>Allows us to accumulate digits into an unsigned integer allowing us to reduce big number arithemtic.</summary>
internal record struct UIntAccumulator<TCore, TValue> : IUIntAccumulator<TValue>, IEquatable<UIntAccumulator<TCore, TValue>>
	where TCore : struct, UIntAccumulator<TCore, TValue>.ICore
{
	internal interface ICore : IEquatable<TCore>, IComparable<TCore>
	{
		internal byte InitialDigit { init; }
		internal TValue Value { get; init; }
		internal bool IsZero { get; }
		internal uint CountDecimalDigits();

		internal bool TryAddDigit(uint exponent, byte digit);
	}

	private uint preExponent, postExponent;
	private TCore core;

	public readonly uint PreExponent => this.preExponent;
	public readonly TValue Value
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get => this.core.Value;
	}
	public readonly uint PostExponent => this.postExponent;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public UIntAccumulator(byte digit)
	{
		Contract.Assert(digit is >= 0 and <= 9);

		this.preExponent = 1;
		this.core = new() { InitialDigit = digit, };
		this.postExponent = 0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public UIntAccumulator(uint preExponent)
	{
		this.preExponent = preExponent;
		this.core = new();
		this.postExponent = 0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public UIntAccumulator(uint preExponent, TValue value)
	{
		this.preExponent = preExponent;
		this.core = new() { Value = value, };
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public UIntAccumulator(uint preExponent, TValue value, uint postExponent)
	{
		var core = new TCore() { Value = value, };
		if (core.IsZero && postExponent is not 0)
			ThrowBadValueAndPostExponent();

		this.preExponent = preExponent;
		this.core = core;
		this.postExponent = postExponent;

		static void ThrowBadValueAndPostExponent() => throw new ArgumentException(message: $"The post exponent must be zero if the value is zero.");
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly void Deconstruct(out uint preExponent, out TValue value, out uint postExponent)
	{
		preExponent = this.preExponent;
		value = this.core.Value;
		postExponent = this.postExponent;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public bool TryAppendDigit(byte digit)
	{
		Contract.Assert(digit is >= 0 and <= 9);

		return digit == 0 ? this.TryAppendZero() : this.TryAppendNonZero(digit);
	}

	public void AppendDigit(byte digit)
	{
		if (!this.TryAppendDigit(digit))
			OverflowException.Throw();
	}

	private bool TryAppendZero()
	{
		var core = this.core;

		Contract.Assert(this.postExponent is 0 || !core.IsZero);
		Contract.Assert(core.CountDecimalDigits() <= this.preExponent);

		ref var expLocation = ref core.IsZero ? ref this.preExponent : ref this.postExponent;

		var exp = unchecked(expLocation + 1);

		if (exp == 0)
			return false;

		expLocation = exp;
		return true;
	}

	private bool TryAppendNonZero(byte digit)
	{
		Contract.Assert(digit is >= 1 and <= 9);

		var preExponent = unchecked(this.preExponent + 1);
		if (preExponent == 0)
			return false;

		var core = this.core;

		Contract.Assert(core.CountDecimalDigits() <= unchecked(preExponent - 1));

		if (core.IsZero)
		{
			Contract.Assert(this.postExponent == 0);

			this.core = new() { InitialDigit = digit, };
		}
		else
		{
			if (!core.TryAddDigit(this.postExponent, digit))
				return false;

			this.core = core;
			this.postExponent = 0;
		}

		this.preExponent = preExponent;

		return true;
	}

	public void Reset() => this = new();

	public void ResetToDigit(byte digit) => this = new(digit);

	public void Reset(uint preExponent) => this = new(preExponent);
	public void Reset(uint preExponent, TValue value) => this = new(preExponent, value);
	public void Reset(uint preExponent, TValue value, uint postExponent) => this = new(preExponent, value, postExponent);

	public readonly bool Equals(UIntAccumulator<TCore, TValue> other)
		=> this.preExponent == other.preExponent
		&& this.postExponent == other.postExponent
		&& this.core.Equals(other.core);

	public override readonly int GetHashCode()
		=> this.preExponent.GetHashCode() ^ this.postExponent.GetHashCode() ^ this.core.GetHashCode();
}
