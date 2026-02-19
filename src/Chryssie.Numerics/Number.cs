using System.Collections.Immutable;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System;

public partial struct Number
{
	private const int DecimalNumberBufferLength = 29 + 1 + 1;  // 29 for the longest input + 1 for rounding
	private const int DoubleNumberBufferLength = 767 + 1 + 1;  // 767 for the longest input + 1 for rounding: 4.9406564584124654E-324
	private readonly int scale;
	private readonly int sign;
	private readonly ImmutableArray<byte> value;

	private interface IParser<TChar>
	{
		internal uint CastToUInt32(TChar value);
		internal ReadOnlySpan<TChar> PositiveSign(NumberFormatInfo info);
		internal ReadOnlySpan<TChar> NegativeSign(NumberFormatInfo info);
	}

	private struct ParseState
	{
		private Flags value;

		public bool HasSign
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			readonly get => (this.value & Flags.HasSign) != 0;
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			set
			{
				if (value)
					this.value |= Flags.HasSign;
				else
					this.value &= ~Flags.HasSign;
			}
		}

		public bool HasDigits
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			readonly get => (this.value & Flags.HasDigits) != 0;
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			set
			{
				if (value)
					this.value |= Flags.HasDigits;
				else
					this.value &= ~Flags.HasDigits;
			}
		}

		public bool IsNonZero
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			readonly get => (this.value & Flags.IsNonZero) != 0;
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			set
			{
				if (value)
					this.value |= Flags.IsNonZero;
				else
					this.value &= ~Flags.IsNonZero;
			}
		}

		public bool HasDecimal
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			readonly get => (this.value & Flags.HasDecimal) != 0;
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			set
			{
				if (value)
					this.value |= Flags.HasDecimal;
				else
					this.value &= ~Flags.HasDecimal;
			}
		}

		public bool IsNegative
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			readonly get => (this.value & Flags.IsNegative) != 0;
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			set
			{
				if (value)
					this.value |= Flags.IsNegative;
				else
					this.value &= ~Flags.IsNegative;
			}
		}

		public bool HasNonZeroTail
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			readonly get => (this.value & Flags.HasNonZeroTail) != 0;
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			set
			{
				if (value)
					this.value |= Flags.HasNonZeroTail;
				else
					this.value &= ~Flags.HasNonZeroTail;
			}
		}

		[Flags]
		private enum Flags : uint
		{
			Default = 0,

			HasSign = 0x0001,
			HasDigits = 0x0004,
			IsNonZero = 0x0008,
			HasDecimal = 0x0010,
			IsNegative = 0x0020,
			HasNonZeroTail = 0x0040,
		}
	}

	private struct ParsedNumber
	{
		public int Exponent;
		public bool IsNegative;
		public ValueBigInteger Significand;

		private enum State : uint
		{
			Default = 0,

			HasSign = 0x0001,
			HasDigits = 0x0004,
			IsNonZero = 0x0008,
			HasDecimal = 0x0010,
			IsNegative = 0x0020,
			HasNonZeroTail = 0x0040,
		}

		public static bool TryParse(ReadOnlySpan<char> span, out ParsedNumber result)
		{
			return TryParse(in MemoryMarshal.GetReference(span), unchecked((uint)span.Length), out result);
		}

		private static bool TryParse(ref readonly char reference, uint length, out ParsedNumber result)
		{
			result.Exponent = 0;
			result.IsNegative = false;
			ValueBigInteger.SetZero(out result.Significand);

			if (length == 0)
				return false;

			var state = default(State);
			var i = 0u;
			var c = reference;
			var digCount = 0u;
			var fractionTrailingZeros = 0u;

			switch (c)
			{
				case '-':
					if (length == 1)
						return false;

					result.IsNegative = true;

					state |= State.HasSign;

					i = 1;
					c = Unsafe.Add(in reference, 1u);
					break;
				case '+':
					if (length == 1)
						return false;

					state |= State.HasSign;

					i = 1;
					c = Unsafe.Add(in reference, 1u);
					break;
			}

			const int MaxDigCount = DoubleNumberBufferLength - 1;
			{
				var numberOfTrailingZeros = 0u;
				var significandTrailingZeros = 0u;

				while (true)
				{
					var digit = unchecked((uint)c - '0');

					// TODO: we, in theory, might be able to adjust the scale for trailing zeros.
					if (digit <= 9)
					{
						state |= State.HasDigits;

						if (digit == 0)
						{
							if ((state & State.IsNonZero) != 0)
							{
								if (unchecked(++digCount) <= MaxDigCount)
								{
									//// Don't multiply as that is expensive, instead just track the trailing zero count.
									numberOfTrailingZeros++;
								}
							}
						}
						else
						{
							state |= State.IsNonZero;

							if (unchecked(++digCount) <= MaxDigCount)
							{
								var exp = unchecked(numberOfTrailingZeros + 1);

								// Take any of the trailing zeros that we skipped and apply them as the exponent.
								ValueBigInteger.MultiplyPow10(ref result.Significand, exp);
								ValueBigInteger.Add(ref result.Significand, digit);

								if ((state & State.HasDecimal) != 0)
								{
									// Since we're dealing with the fraction we should adjust the exponent.
									// However, some of them might still be from the significand, so don't reduce it for those.
									result.Exponent -= unchecked((int)(exp - significandTrailingZeros));
									significandTrailingZeros = 0u;
								}

								numberOfTrailingZeros = 0;

							}
							else
							{
								state |= State.HasNonZeroTail;
							}

							digCount++;
						}
					}
					else if ((state & State.HasDecimal) == 0 && c == '.')
					{
						// Want to avoid multiplying to get a significand without an exponent as it's uncessary and we may cancel that out later anyway.
						state |= State.HasDecimal;
						// Track the number of trailing zeros in the significand so that we may correctly adjust the exponent later.
						significandTrailingZeros = numberOfTrailingZeros;
					}
					else
					{
						// We got something that isn't a digit or a decimal, it might be an exponent.
						break;
					}

					if (unchecked(++i) >= length)
					{
						c = '\0';
						break;
					}

					c = Unsafe.Add(in reference, i);
				}

				// Take the trailing zeros we're tracking from the significand and put them in the exponent.
				if (significandTrailingZeros != 0)
				{
					result.Exponent += unchecked((int)significandTrailingZeros);
					fractionTrailingZeros = numberOfTrailingZeros - significandTrailingZeros;
					significandTrailingZeros = 0;
				}

			}

			if ((state & State.HasDigits) != 0)
			{
				if (c is 'E' or 'e')
				{
					var temp = i;
					var tempC = c;

					var exponent = 0;
					var isNegativeExponent = false;

					c = '\0';

					if (unchecked(++i) >= length)
						return false;

					c = Unsafe.Add(in reference, i);

					switch (c)
					{
						case '+':
							if (unchecked(++i) >= length)
								return false;

							c = Unsafe.Add(in reference, i);
							break;
						case '-':
							if (unchecked(++i) >= length)
								return false;

							isNegativeExponent = true;
							c = Unsafe.Add(in reference, i);
							break;
					}

					var digit = unchecked((uint)c - '0');

					if (digit > 9)
						return false;

					while (true)
					{
						// Check if we are about to overflow past our limit of 9 digits
						if (unchecked((uint)exponent) >= 100_000_000)
							return false;

						exponent = unchecked((int)(((uint)exponent * 10) + ((uint)c - '0')));

						if (unchecked(++i) >= length)
						{
							c = '\0';
							break;
						}

						c = Unsafe.Add(in reference, i);
					}

					if (exponent != 0)
					{
						if (isNegativeExponent)
							result.Exponent = unchecked(result.Exponent - exponent);
						else
							result.Exponent = unchecked(result.Exponent + exponent);
					}
				}
			}

			return true;
		}
	}

	//public static bool TryParse(ReadOnlySpan<char> span, out Number result)
	//{
	//	if (!ParsedNumber.TryParse(span, out var parsedNumber))
	//	{
	//		result = default;
	//		return false;
	//	}
	//}
}
