using System.Diagnostics.CodeAnalysis;
using System.Diagnostics.Contracts;
using System.Runtime.CompilerServices;

namespace System.Numerics;

/// <summary>Allows us to accumulate digits into a <see cref="ulong"/> allowing us to reduce big number arithemtic.</summary>
internal record struct UInt64Accumulator : IUIntAccumulator<ulong>
{
	private UIntAccumulator<Core, ulong> accumulator;

	/// <summary>The exponent to apply <b>BEFORE</b> adding the <see cref="Value"/> to the integral value.</summary>
	public readonly uint PreExponent { [MethodImpl(MethodImplOptions.AggressiveInlining)] get => this.accumulator.PreExponent; }

	/// <summary>The value to add <b>AFTER</b> applying the <see cref="PreExponent"/> and <b>BEFORE</b> applying the <see cref="PostExponent"/> to the integral value.</summary>
	public readonly ulong Value { [MethodImpl(MethodImplOptions.AggressiveInlining)] get => this.accumulator.Value; }

	/// <summary>The exponent to apply <b>AFTER</b> adding the <see cref="Value"/> to the integral value.</summary>
	public readonly uint PostExponent { [MethodImpl(MethodImplOptions.AggressiveInlining)] get => this.accumulator.PostExponent; }

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public UInt64Accumulator(byte digit) => this.accumulator = new(digit);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public UInt64Accumulator(uint preExponent) => this.accumulator = new(preExponent);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public UInt64Accumulator(uint preExponent, ulong value) => this.accumulator = new(preExponent, value);
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public UInt64Accumulator(uint preExponent, ulong value, uint postExponent) => this.accumulator = new(preExponent, value, postExponent);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public bool TryAppendDigit(byte digit) => this.accumulator.TryAppendDigit(digit);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void AppendDigit(byte digit) => this.accumulator.AppendDigit(digit);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly void Deconstruct(out uint preExponent, out ulong value, out uint postExponent) => this.accumulator.Deconstruct(out preExponent, out value, out postExponent);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Reset() => this.accumulator.Reset();
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Reset(uint preExponent) => this.accumulator.Reset(preExponent);
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Reset(uint preExponent, ulong value) => this.accumulator.Reset(preExponent, value);
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Reset(uint preExponent, ulong value, uint postExponent) => this.accumulator.Reset(preExponent, value, postExponent);
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void ResetToDigit(byte digit) => this.accumulator.ResetToDigit(digit);

	public readonly bool Equals(UInt64Accumulator other) => this.accumulator.Equals(other.accumulator);
	public override readonly int GetHashCode() => this.accumulator.GetHashCode();

	private struct Core : UIntAccumulator<Core, ulong>.ICore
	{
		private ulong value;

		ulong UIntAccumulator<Core, ulong>.ICore.Value
		{
			readonly get => this.value;
			init => this.value = value;
		}

		byte UIntAccumulator<Core, ulong>.ICore.InitialDigit
		{
			init
			{
				Contract.Assert(value is >= 0 and <= 9);
				this.value = value;
			}
		}

		readonly bool UIntAccumulator<Core, ulong>.ICore.IsZero => this.value is 0;

		public readonly int CompareTo(Core other) => this.value.CompareTo(other.value);

		public override readonly bool Equals([NotNullWhen(true)] object? obj) => obj is Core other && this.Equals(other);
		public readonly bool Equals(Core other) => this.value.Equals(other.value);
		public override readonly int GetHashCode() => this.value.GetHashCode();

		public override readonly string ToString() => this.value.ToString();

		readonly uint UIntAccumulator<Core, ulong>.ICore.CountDecimalDigits() => Math.CountDecimalDigits(this.value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		bool UIntAccumulator<Core, ulong>.ICore.TryAddDigit(uint exponent, byte digit)
		{
			var pow10 = Math.Pow10OrDefault((ulong)exponent);

			if (pow10 == 0 || Math.BigMul(this.value, pow10, out this.value) != 0)
				return false;

			this.value = unchecked(this.value + digit);

			return this.value >= digit;
		}
	}
}
