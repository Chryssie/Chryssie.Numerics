global using static System.Extensions.ArgumentOutOfRangeExceptionExtensions;

using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace System.Extensions;

internal static class ArgumentOutOfRangeExceptionExtensions
{
	extension(ArgumentOutOfRangeException)
	{
		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/>.</summary>
		/// <exception cref="ArgumentOutOfRangeException">Always thrown.</exception>
		[DoesNotReturn]
		public static void Throw() => throw new ArgumentOutOfRangeException();

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/>.</summary>
		/// <exception cref="ArgumentOutOfRangeException">Always thrown.</exception>
		[DoesNotReturn]
		public static void Throw(string? paramName) => throw new ArgumentOutOfRangeException(paramName);

		#region Char

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is zero.</summary>
		/// <param name="value">The argument to validate as non-zero.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>

		public static void ThrowIfZero(char value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
			if (value == 0)
				ThrowZero(value, paramName: paramName);
		}

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative.</summary>
		/// <param name="value">The argument to validate as non-negative.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
		public static void ThrowIfNegative(char value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
			if (value < 0)
				ThrowNegative(value, paramName: paramName);
		}

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative or zero.</summary>
		/// <param name="value">The argument to validate as non-zero or non-negative.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
		public static void ThrowIfNegativeOrZero(char value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
			if (value < 0 || value == 0)
				ThrowNegativeOrZero(value, paramName: paramName);
		}

		#endregion

		#region Single

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is zero.</summary>
		/// <param name="value">The argument to validate as non-zero.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>

		public static void ThrowIfZero(float value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
			if (value == 0)
				ThrowZero(value, paramName: paramName);
		}

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative.</summary>
		/// <param name="value">The argument to validate as non-negative.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
		public static void ThrowIfNegative(float value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
			if (float.IsNegative(value))
				ThrowNegative(value, paramName: paramName);
		}

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative or zero.</summary>
		/// <param name="value">The argument to validate as non-zero or non-negative.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
		public static void ThrowIfNegativeOrZero(float value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
			if (float.IsNegative(value) || value == 0)
				ThrowNegativeOrZero(value, paramName: paramName);
		}

		#endregion

		#region Double

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is zero.</summary>
		/// <param name="value">The argument to validate as non-zero.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>

		public static void ThrowIfZero(double value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
			if (value == 0)
				ThrowZero(value, paramName: paramName);
		}

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative.</summary>
		/// <param name="value">The argument to validate as non-negative.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
		public static void ThrowIfNegative(double value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
			if (double.IsNegative(value))
				ThrowNegative(value, paramName: paramName);
		}

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative or zero.</summary>
		/// <param name="value">The argument to validate as non-zero or non-negative.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
		public static void ThrowIfNegativeOrZero(double value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
			if (double.IsNegative(value) || value == 0)
				ThrowNegativeOrZero(value, paramName: paramName);
		}

		#endregion

		#region Decimal

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is zero.</summary>
		/// <param name="value">The argument to validate as non-zero.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>

		public static void ThrowIfZero(decimal value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
			if (value == 0)
				ThrowZero(value, paramName: paramName);
		}

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative.</summary>
		/// <param name="value">The argument to validate as non-negative.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
		public static void ThrowIfNegative(decimal value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
			if (decimal.IsNegative(value))
				ThrowNegative(value, paramName: paramName);
		}

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative or zero.</summary>
		/// <param name="value">The argument to validate as non-zero or non-negative.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
		public static void ThrowIfNegativeOrZero(decimal value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
			if (decimal.IsNegative(value) || value == 0)
				ThrowNegativeOrZero(value, paramName: paramName);
		}

		#endregion

		#region Complex

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is zero.</summary>
		/// <param name="value">The argument to validate as non-zero.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>

		public static void ThrowIfZero(Complex value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
			if (Complex.IsZero(value))
				ThrowZero(value, paramName: paramName);
		}

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative.</summary>
		/// <param name="value">The argument to validate as non-negative.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
		public static void ThrowIfNegative(Complex value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
			if (Complex.IsNegative(value))
				ThrowNegative(value, paramName: paramName);
		}

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative or zero.</summary>
		/// <param name="value">The argument to validate as non-zero or non-negative.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
		public static void ThrowIfNegativeOrZero(Complex value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
			if (Complex.IsNegative(value) || Complex.IsZero(value))
				ThrowNegativeOrZero(value, paramName: paramName);
		}

		#endregion

		#region SByte

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is zero.</summary>
		/// <param name="value">The argument to validate as non-zero.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>

		public static void ThrowIfZero(sbyte value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
			if (value == 0)
				ThrowZero(value, paramName: paramName);
		}

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative.</summary>
		/// <param name="value">The argument to validate as non-negative.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
		public static void ThrowIfNegative(sbyte value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
			if (value < 0)
				ThrowNegative(value, paramName: paramName);
		}

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative or zero.</summary>
		/// <param name="value">The argument to validate as non-zero or non-negative.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
		public static void ThrowIfNegativeOrZero(sbyte value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
			if (value <= 0)
				ThrowNegativeOrZero(value, paramName: paramName);
		}

		#endregion

		#region Byte

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is zero.</summary>
		/// <param name="value">The argument to validate as non-zero.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>

		public static void ThrowIfZero(byte value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
			if (value == 0)
				ThrowZero(value, paramName: paramName);
		}

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative.</summary>
		/// <param name="value">The argument to validate as non-negative.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
		public static void ThrowIfNegative(byte value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
			if (value < 0)
				ThrowNegative(value, paramName: paramName);
		}

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative or zero.</summary>
		/// <param name="value">The argument to validate as non-zero or non-negative.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
		public static void ThrowIfNegativeOrZero(byte value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
			if (value <= 0)
				ThrowNegativeOrZero(value, paramName: paramName);
		}

		#endregion

		#region UInt16

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is zero.</summary>
		/// <param name="value">The argument to validate as non-zero.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>

		public static void ThrowIfZero(ushort value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
			if (value == 0)
				ThrowZero(value, paramName: paramName);
		}

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative.</summary>
		/// <param name="value">The argument to validate as non-negative.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
		public static void ThrowIfNegative(ushort value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
			if (value < 0)
				ThrowNegative(value, paramName: paramName);
		}

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative or zero.</summary>
		/// <param name="value">The argument to validate as non-zero or non-negative.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
		public static void ThrowIfNegativeOrZero(ushort value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
			if (value <= 0)
				ThrowNegativeOrZero(value, paramName: paramName);
		}

		#endregion

		#region Int16

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is zero.</summary>
		/// <param name="value">The argument to validate as non-zero.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>

		public static void ThrowIfZero(short value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
			if (value == 0)
				ThrowZero(value, paramName: paramName);
		}

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative.</summary>
		/// <param name="value">The argument to validate as non-negative.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
		public static void ThrowIfNegative(short value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
			if (value < 0)
				ThrowNegative(value, paramName: paramName);
		}

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative or zero.</summary>
		/// <param name="value">The argument to validate as non-zero or non-negative.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
		public static void ThrowIfNegativeOrZero(short value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
			if (value <= 0)
				ThrowNegativeOrZero(value, paramName: paramName);
		}

		#endregion

		#region UInt32

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is zero.</summary>
		/// <param name="value">The argument to validate as non-zero.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>

		public static void ThrowIfZero(uint value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
			if (value == 0)
				ThrowZero(value, paramName: paramName);
		}

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative.</summary>
		/// <param name="value">The argument to validate as non-negative.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
		public static void ThrowIfNegative(uint value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
			if (value < 0)
				ThrowNegative(value, paramName: paramName);
		}

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative or zero.</summary>
		/// <param name="value">The argument to validate as non-zero or non-negative.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
		public static void ThrowIfNegativeOrZero(uint value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
			if (value <= 0)
				ThrowNegativeOrZero(value, paramName: paramName);
		}

		#endregion

		#region Int32

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is zero.</summary>
		/// <param name="value">The argument to validate as non-zero.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>

		public static void ThrowIfZero(int value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
			if (value == 0)
				ThrowZero(value, paramName: paramName);
		}

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative.</summary>
		/// <param name="value">The argument to validate as non-negative.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
		public static void ThrowIfNegative(int value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
			if (value < 0)
				ThrowNegative(value, paramName: paramName);
		}

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative or zero.</summary>
		/// <param name="value">The argument to validate as non-zero or non-negative.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
		public static void ThrowIfNegativeOrZero(int value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
			if (value <= 0)
				ThrowNegativeOrZero(value, paramName: paramName);
		}

		#endregion

		#region UInt64

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is zero.</summary>
		/// <param name="value">The argument to validate as non-zero.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>

		public static void ThrowIfZero(ulong value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
			if (value == 0)
				ThrowZero(value, paramName: paramName);
		}

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative.</summary>
		/// <param name="value">The argument to validate as non-negative.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
		public static void ThrowIfNegative(ulong value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
			if (value < 0)
				ThrowNegative(value, paramName: paramName);
		}

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative or zero.</summary>
		/// <param name="value">The argument to validate as non-zero or non-negative.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
		public static void ThrowIfNegativeOrZero(ulong value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
			if (value <= 0)
				ThrowNegativeOrZero(value, paramName: paramName);
		}

		#endregion

		#region Int64

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is zero.</summary>
		/// <param name="value">The argument to validate as non-zero.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>

		public static void ThrowIfZero(long value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
			if (value == 0)
				ThrowZero(value, paramName: paramName);
		}

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative.</summary>
		/// <param name="value">The argument to validate as non-negative.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
		public static void ThrowIfNegative(long value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
			if (value < 0)
				ThrowNegative(value, paramName: paramName);
		}

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative or zero.</summary>
		/// <param name="value">The argument to validate as non-zero or non-negative.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
		public static void ThrowIfNegativeOrZero(long value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
			if (value <= 0)
				ThrowNegativeOrZero(value, paramName: paramName);
		}

		#endregion

		#region UIntPtr

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is zero.</summary>
		/// <param name="value">The argument to validate as non-zero.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>

		public static void ThrowIfZero(nuint value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
			if (value == 0)
				ThrowZero(value, paramName: paramName);
		}

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative.</summary>
		/// <param name="value">The argument to validate as non-negative.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
		public static void ThrowIfNegative(nuint value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
			if (value < 0)
				ThrowNegative(value, paramName: paramName);
		}

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative or zero.</summary>
		/// <param name="value">The argument to validate as non-zero or non-negative.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
		public static void ThrowIfNegativeOrZero(nuint value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
			if (value <= 0)
				ThrowNegativeOrZero(value, paramName: paramName);
		}

		#endregion

		#region IntPtr

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is zero.</summary>
		/// <param name="value">The argument to validate as non-zero.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>

		public static void ThrowIfZero(nint value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
			if (value == 0)
				ThrowZero(value, paramName: paramName);
		}

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative.</summary>
		/// <param name="value">The argument to validate as non-negative.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
		public static void ThrowIfNegative(nint value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
			if (value < 0)
				ThrowNegative(value, paramName: paramName);
		}

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative or zero.</summary>
		/// <param name="value">The argument to validate as non-zero or non-negative.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
		public static void ThrowIfNegativeOrZero(nint value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
			if (value <= 0)
				ThrowNegativeOrZero(value, paramName: paramName);
		}

		#endregion

		#region BigInteger

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is zero.</summary>
		/// <param name="value">The argument to validate as non-zero.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>

		public static void ThrowIfZero(BigInteger value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
			if (value == 0)
				ThrowZero(value, paramName: paramName);
		}

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative.</summary>
		/// <param name="value">The argument to validate as non-negative.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
		public static void ThrowIfNegative(BigInteger value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
			if (value < 0)
				ThrowNegative(value, paramName: paramName);
		}

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative or zero.</summary>
		/// <param name="value">The argument to validate as non-zero or non-negative.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
		public static void ThrowIfNegativeOrZero(BigInteger value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
			if (value <= 0)
				ThrowNegativeOrZero(value, paramName: paramName);
		}

		#endregion

		public static void ThrowIfGreaterThan<T>(T value, T other, [CallerArgumentExpression(nameof(value))] string? paramName = null)
			where T : IComparable<T>
		{
			if (value.CompareTo(other) > 0)
				ThrowGreaterThan(value, other, paramName: paramName);
		}

		public static void ThrowIfGreaterThanOrEqual<T>(T value, T other, [CallerArgumentExpression(nameof(value))] string? paramName = null)
			where T : IComparable<T>
		{
			if (value.CompareTo(other) >= 0)
				ThrowGreaterThanOrEqual(value, other, paramName: paramName);
		}

		public static void ThrowIfLessThan<T>(T value, T other, [CallerArgumentExpression(nameof(value))] string? paramName = null)
			where T : IComparable<T>
		{
			if (value.CompareTo(other) < 0)
				ThrowLessThan(value, other, paramName: paramName);
		}

		public static void ThrowIfLessThanOrEqual<T>(T value, T other, [CallerArgumentExpression(nameof(value))] string? paramName = null)
			where T : IComparable<T>
		{
			if (value.CompareTo(other) <= 0)
				ThrowLessThanOrEqual(value, other, paramName: paramName);
		}

		public static void ThrowIfEqual<T>(T value, T other, [CallerArgumentExpression(nameof(value))] string? paramName = null)
			where T : IEquatable<T>
		{
			if (EqualityComparer<T>.Default.Equals(value, other))
				ThrowEqual(value, other, paramName: paramName);
		}

		public static void ThrowIfNotEqual<T>(T value, T other, [CallerArgumentExpression(nameof(value))] string? paramName = null)
			where T : IEquatable<T>
		{
			if (!EqualityComparer<T>.Default.Equals(value, other))
				ThrowEqual(value, other, paramName: paramName);
		}




		public static void ThrowZero<T>(T value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
			=> throw new ArgumentOutOfRangeException(paramName: paramName, actualValue: value, message: $"{paramName} ('{value}') must be a non-zero value.");

		public static void ThrowNegative<T>(T value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
			=> throw new ArgumentOutOfRangeException(paramName: paramName, actualValue: value, message: $"{paramName} ('{value}') must be a non-negative value.");

		public static void ThrowNegativeOrZero<T>(T value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
			=> throw new ArgumentOutOfRangeException(paramName: paramName, actualValue: value, message: $"{paramName} ('{value}') must be a non-negative and non-zero value.");

		public static void ThrowGreaterThan<T>(T value, T other, [CallerArgumentExpression(nameof(value))] string? paramName = null)
			=> throw new ArgumentOutOfRangeException(paramName: paramName, actualValue: value, message: $"{paramName} ('{value}') must be less than or equal to '{other}'.");

		public static void ThrowGreaterThanOrEqual<T>(T value, T other, [CallerArgumentExpression(nameof(value))] string? paramName = null)
			=> throw new ArgumentOutOfRangeException(paramName: paramName, actualValue: value, message: $"{paramName} ('{value}') must be less than '{other}'.");

		public static void ThrowLessThan<T>(T value, T other, [CallerArgumentExpression(nameof(value))] string? paramName = null)
			=> throw new ArgumentOutOfRangeException(paramName: paramName, actualValue: value, message: $"{paramName} ('{value}') must be greater than or equal to '{other}'.");

		public static void ThrowLessThanOrEqual<T>(T value, T other, [CallerArgumentExpression(nameof(value))] string? paramName = null)
			=> throw new ArgumentOutOfRangeException(paramName: paramName, actualValue: value, message: $"{paramName} ('{value}') must be greater than '{other}'.");

		public static void ThrowEqual<T>(T value, T other, [CallerArgumentExpression(nameof(value))] string? paramName = null)
			=> throw new ArgumentOutOfRangeException(paramName: paramName, actualValue: value, message: $"{paramName} ('{value}') must not be equal to '{other}'.");

		public static void ThrowNotEqual<T>(T value, T other, [CallerArgumentExpression(nameof(value))] string? paramName = null)
			=> throw new ArgumentOutOfRangeException(paramName: paramName, actualValue: value, message: $"{paramName} ('{value}') must be equal to '{other}'.");

	}
}
