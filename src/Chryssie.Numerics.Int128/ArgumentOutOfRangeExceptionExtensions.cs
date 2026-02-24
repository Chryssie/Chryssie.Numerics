global using static System.Extensions.ArgumentOutOfRangeExceptionExtensions;

using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace System.Extensions;

internal static class ArgumentOutOfRangeExceptionExtensions
{
#if SUPPORTS_GENERIC_MATH
	extension(ArgumentOutOfRangeExceptionExtensions)
#else
	extension(ArgumentOutOfRangeException)
#endif
	{
		#region Char

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is zero.</summary>
		/// <param name="value">The argument to validate as non-zero.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>

		public static void ThrowIfZero(char value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
#if SUPPORTS_GENERIC_MATH
			ThrowIfZero<char>(value, paramName: paramName);
#else
			if (value == 0)
				ThrowZero(value, paramName: paramName);
#endif
		}

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative.</summary>
		/// <param name="value">The argument to validate as non-negative.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
		public static void ThrowIfNegative(char value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
#if SUPPORTS_GENERIC_MATH
			ThrowNegative<char>(value, paramName: paramName);
#else
			if (value < 0)
				ThrowNegative(value, paramName: paramName);
#endif
		}

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative or zero.</summary>
		/// <param name="value">The argument to validate as non-zero or non-negative.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
		public static void ThrowIfNegativeOrZero(char value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
#if SUPPORTS_GENERIC_MATH
			ThrowIfNegativeOrZero<char>(value, paramName: paramName);
#else
			if (value < 0 || value == 0)
				ThrowNegativeOrZero(value, paramName: paramName);
#endif
		}

		#endregion

		#region Single

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is zero.</summary>
		/// <param name="value">The argument to validate as non-zero.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>

		public static void ThrowIfZero(float value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
#if SUPPORTS_GENERIC_MATH
			ThrowIfZero<float>(value, paramName: paramName);
#else
			if (value == 0)
				ThrowZero(value, paramName: paramName);
#endif
		}

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative.</summary>
		/// <param name="value">The argument to validate as non-negative.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
		public static void ThrowIfNegative(float value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
#if SUPPORTS_GENERIC_MATH
			ThrowIfNegative<float>(value, paramName: paramName);
#else
			if (float.IsNegative(value))
				ThrowNegative(value, paramName: paramName);
#endif
		}

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative or zero.</summary>
		/// <param name="value">The argument to validate as non-zero or non-negative.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
		public static void ThrowIfNegativeOrZero(float value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
#if SUPPORTS_GENERIC_MATH
			ThrowIfNegativeOrZero<float>(value, paramName: paramName);
#else
			if (float.IsNegative(value) || value == 0)
				ThrowNegativeOrZero(value, paramName: paramName);
#endif
		}

		#endregion

		#region Double

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is zero.</summary>
		/// <param name="value">The argument to validate as non-zero.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>

		public static void ThrowIfZero(double value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
#if SUPPORTS_GENERIC_MATH
			ThrowIfZero<double>(value, paramName: paramName);
#else
			if (value == 0)
				ThrowZero(value, paramName: paramName);
#endif
		}

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative.</summary>
		/// <param name="value">The argument to validate as non-negative.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
		public static void ThrowIfNegative(double value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
#if SUPPORTS_GENERIC_MATH
			ThrowIfNegative<double>(value, paramName: paramName);
#else
			if (double.IsNegative(value))
				ThrowNegative(value, paramName: paramName);
#endif
		}

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative or zero.</summary>
		/// <param name="value">The argument to validate as non-zero or non-negative.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
		public static void ThrowIfNegativeOrZero(double value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
#if SUPPORTS_GENERIC_MATH
			ThrowIfNegativeOrZero<double>(value, paramName: paramName);
#else
			if (double.IsNegative(value) || value == 0)
				ThrowNegativeOrZero(value, paramName: paramName);
#endif
		}

		#endregion

		#region Decimal

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is zero.</summary>
		/// <param name="value">The argument to validate as non-zero.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>

		public static void ThrowIfZero(decimal value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
#if SUPPORTS_GENERIC_MATH
			ThrowIfZero<decimal>(value, paramName: paramName);
#else
			if (value == 0)
				ThrowZero(value, paramName: paramName);
#endif
		}

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative.</summary>
		/// <param name="value">The argument to validate as non-negative.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
		public static void ThrowIfNegative(decimal value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
#if SUPPORTS_GENERIC_MATH
			ThrowIfNegative<decimal>(value, paramName: paramName);
#else
			if (decimal.IsNegative(value))
				ThrowNegative(value, paramName: paramName);
#endif
		}

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative or zero.</summary>
		/// <param name="value">The argument to validate as non-zero or non-negative.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
		public static void ThrowIfNegativeOrZero(decimal value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
#if SUPPORTS_GENERIC_MATH
			ThrowIfNegativeOrZero<decimal>(value, paramName: paramName);
#else
			if (decimal.IsNegative(value) || value == 0)
				ThrowNegativeOrZero(value, paramName: paramName);
#endif
		}

		#endregion

		#region Complex

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is zero.</summary>
		/// <param name="value">The argument to validate as non-zero.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>

		public static void ThrowIfZero(Complex value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
#if SUPPORTS_GENERIC_MATH
			ThrowIfZero<Complex>(value, paramName: paramName);
#else
			if (Complex.IsZero(value))
				ThrowZero(value, paramName: paramName);
#endif
		}

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative.</summary>
		/// <param name="value">The argument to validate as non-negative.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
		public static void ThrowIfNegative(Complex value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
#if SUPPORTS_GENERIC_MATH
			ThrowIfNegative<Complex>(value, paramName: paramName);
#else
			if (Complex.IsNegative(value))
				ThrowNegative(value, paramName: paramName);
#endif
		}

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative or zero.</summary>
		/// <param name="value">The argument to validate as non-zero or non-negative.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
		public static void ThrowIfNegativeOrZero(Complex value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
#if SUPPORTS_GENERIC_MATH
			ThrowIfNegativeOrZero<Complex>(value, paramName: paramName);
#else
			if (Complex.IsNegative(value) || Complex.IsZero(value))
				ThrowNegativeOrZero(value, paramName: paramName);
#endif
		}

		#endregion

		#region SByte

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is zero.</summary>
		/// <param name="value">The argument to validate as non-zero.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>

		public static void ThrowIfZero(sbyte value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
#if SUPPORTS_GENERIC_MATH
			ThrowIfZero<sbyte>(value, paramName: paramName);
#else
			if (value == 0)
				ThrowZero(value, paramName: paramName);
#endif
		}

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative.</summary>
		/// <param name="value">The argument to validate as non-negative.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
		public static void ThrowIfNegative(sbyte value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
#if SUPPORTS_GENERIC_MATH
			ThrowIfNegative<sbyte>(value, paramName: paramName);
#else
			if (value < 0)
				ThrowNegative(value, paramName: paramName);
#endif
		}

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative or zero.</summary>
		/// <param name="value">The argument to validate as non-zero or non-negative.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
		public static void ThrowIfNegativeOrZero(sbyte value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
#if SUPPORTS_GENERIC_MATH
			ThrowIfNegativeOrZero<sbyte>(value, paramName: paramName);
#else
			if (value <= 0)
				ThrowNegativeOrZero(value, paramName: paramName);
#endif
		}

		#endregion

		#region Byte

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is zero.</summary>
		/// <param name="value">The argument to validate as non-zero.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>

		public static void ThrowIfZero(byte value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
#if SUPPORTS_GENERIC_MATH
			ThrowIfZero<byte>(value, paramName: paramName);
#else
			if (value == 0)
				ThrowZero(value, paramName: paramName);
#endif
		}

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative.</summary>
		/// <param name="value">The argument to validate as non-negative.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
		public static void ThrowIfNegative(byte value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
#if SUPPORTS_GENERIC_MATH
			ThrowIfNegative<byte>(value, paramName: paramName);
#else
			if (value < 0)
				ThrowNegative(value, paramName: paramName);
#endif
		}

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative or zero.</summary>
		/// <param name="value">The argument to validate as non-zero or non-negative.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
		public static void ThrowIfNegativeOrZero(byte value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
#if SUPPORTS_GENERIC_MATH
			ThrowIfNegativeOrZero<byte>(value, paramName: paramName);
#else
			if (value <= 0)
				ThrowNegativeOrZero(value, paramName: paramName);
#endif
		}

		#endregion

		#region UInt16

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is zero.</summary>
		/// <param name="value">The argument to validate as non-zero.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>

		public static void ThrowIfZero(ushort value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
#if SUPPORTS_GENERIC_MATH
			ThrowIfZero<ushort>(value, paramName: paramName);
#else
			if (value == 0)
				ThrowZero(value, paramName: paramName);
#endif
		}

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative.</summary>
		/// <param name="value">The argument to validate as non-negative.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
		public static void ThrowIfNegative(ushort value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
#if SUPPORTS_GENERIC_MATH
			ThrowIfNegative<ushort>(value, paramName: paramName);
#else
			if (value < 0)
				ThrowNegative(value, paramName: paramName);
#endif
		}

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative or zero.</summary>
		/// <param name="value">The argument to validate as non-zero or non-negative.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
		public static void ThrowIfNegativeOrZero(ushort value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
#if SUPPORTS_GENERIC_MATH
			ThrowIfNegativeOrZero<ushort>(value, paramName: paramName);
#else
			if (value <= 0)
				ThrowNegativeOrZero(value, paramName: paramName);
#endif
		}

		#endregion

		#region Int16

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is zero.</summary>
		/// <param name="value">The argument to validate as non-zero.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>

		public static void ThrowIfZero(short value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
#if SUPPORTS_GENERIC_MATH
			ThrowIfZero<short>(value, paramName: paramName);
#else
			if (value == 0)
				ThrowZero(value, paramName: paramName);
#endif
		}

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative.</summary>
		/// <param name="value">The argument to validate as non-negative.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
		public static void ThrowIfNegative(short value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
#if SUPPORTS_GENERIC_MATH
			ThrowIfNegative<short>(value, paramName: paramName);
#else
			if (value < 0)
				ThrowNegative(value, paramName: paramName);
#endif
		}

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative or zero.</summary>
		/// <param name="value">The argument to validate as non-zero or non-negative.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
		public static void ThrowIfNegativeOrZero(short value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
#if SUPPORTS_GENERIC_MATH
			ThrowIfNegativeOrZero<short>(value, paramName: paramName);
#else
			if (value <= 0)
				ThrowNegativeOrZero(value, paramName: paramName);
#endif
		}

		#endregion

		#region UInt32

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is zero.</summary>
		/// <param name="value">The argument to validate as non-zero.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>

		public static void ThrowIfZero(uint value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
#if SUPPORTS_GENERIC_MATH
			ThrowIfZero<uint>(value, paramName: paramName);
#else
			if (value == 0)
				ThrowZero(value, paramName: paramName);
#endif
		}

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative.</summary>
		/// <param name="value">The argument to validate as non-negative.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
		public static void ThrowIfNegative(uint value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
#if SUPPORTS_GENERIC_MATH
			ThrowIfNegative<uint>(value, paramName: paramName);
#else
			if (value < 0)
				ThrowNegative(value, paramName: paramName);
#endif
		}

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative or zero.</summary>
		/// <param name="value">The argument to validate as non-zero or non-negative.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
		public static void ThrowIfNegativeOrZero(uint value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
#if SUPPORTS_GENERIC_MATH
			ThrowIfNegativeOrZero<uint>(value, paramName: paramName);
#else
			if (value <= 0)
				ThrowNegativeOrZero(value, paramName: paramName);
#endif
		}

		#endregion

		#region Int32

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is zero.</summary>
		/// <param name="value">The argument to validate as non-zero.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>

		public static void ThrowIfZero(int value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
#if SUPPORTS_GENERIC_MATH
			ThrowIfZero<int>(value, paramName: paramName);
#else
			if (value == 0)
				ThrowZero(value, paramName: paramName);
#endif
		}

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative.</summary>
		/// <param name="value">The argument to validate as non-negative.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
		public static void ThrowIfNegative(int value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
#if SUPPORTS_GENERIC_MATH
			ThrowIfNegative<int>(value, paramName: paramName);
#else
			if (value < 0)
				ThrowNegative(value, paramName: paramName);
#endif
		}

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative or zero.</summary>
		/// <param name="value">The argument to validate as non-zero or non-negative.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
		public static void ThrowIfNegativeOrZero(int value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
#if SUPPORTS_GENERIC_MATH
			ThrowIfNegativeOrZero<int>(value, paramName: paramName);
#else
			if (value <= 0)
				ThrowNegativeOrZero(value, paramName: paramName);
#endif
		}

		#endregion

		#region UInt64

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is zero.</summary>
		/// <param name="value">The argument to validate as non-zero.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>

		public static void ThrowIfZero(ulong value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
#if SUPPORTS_GENERIC_MATH
			ThrowIfZero<ulong>(value, paramName: paramName);
#else
			if (value == 0)
				ThrowZero(value, paramName: paramName);
#endif
		}

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative.</summary>
		/// <param name="value">The argument to validate as non-negative.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
		public static void ThrowIfNegative(ulong value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
#if SUPPORTS_GENERIC_MATH
			ThrowIfNegative<ulong>(value, paramName: paramName);
#else
			if (value < 0)
				ThrowNegative(value, paramName: paramName);
#endif
		}

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative or zero.</summary>
		/// <param name="value">The argument to validate as non-zero or non-negative.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
		public static void ThrowIfNegativeOrZero(ulong value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
#if SUPPORTS_GENERIC_MATH
			ThrowIfNegativeOrZero<ulong>(value, paramName: paramName);
#else
			if (value <= 0)
				ThrowNegativeOrZero(value, paramName: paramName);
#endif
		}

		#endregion

		#region Int64

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is zero.</summary>
		/// <param name="value">The argument to validate as non-zero.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>

		public static void ThrowIfZero(long value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
#if SUPPORTS_GENERIC_MATH
			ThrowIfZero<long>(value, paramName: paramName);
#else
			if (value == 0)
				ThrowZero(value, paramName: paramName);
#endif
		}

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative.</summary>
		/// <param name="value">The argument to validate as non-negative.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
		public static void ThrowIfNegative(long value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
#if SUPPORTS_GENERIC_MATH
			ThrowIfNegative<long>(value, paramName: paramName);
#else
			if (value < 0)
				ThrowNegative(value, paramName: paramName);
#endif
		}

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative or zero.</summary>
		/// <param name="value">The argument to validate as non-zero or non-negative.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
		public static void ThrowIfNegativeOrZero(long value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
#if SUPPORTS_GENERIC_MATH
			ThrowIfNegativeOrZero<long>(value, paramName: paramName);
#else
			if (value <= 0)
				ThrowNegativeOrZero(value, paramName: paramName);
#endif
		}

		#endregion

		#region UIntPtr

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is zero.</summary>
		/// <param name="value">The argument to validate as non-zero.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>

		public static void ThrowIfZero(nuint value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
#if SUPPORTS_GENERIC_MATH
			ThrowIfZero<nuint>(value, paramName: paramName);
#else
			if (value == 0)
				ThrowZero(value, paramName: paramName);
#endif
		}

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative.</summary>
		/// <param name="value">The argument to validate as non-negative.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
		public static void ThrowIfNegative(nuint value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
#if SUPPORTS_GENERIC_MATH
			ThrowIfNegative<nuint>(value, paramName: paramName);
#else
			if (value < 0)
				ThrowNegative(value, paramName: paramName);
#endif
		}

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative or zero.</summary>
		/// <param name="value">The argument to validate as non-zero or non-negative.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
		public static void ThrowIfNegativeOrZero(nuint value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
#if SUPPORTS_GENERIC_MATH
			ThrowIfNegativeOrZero<nuint>(value, paramName: paramName);
#else
			if (value <= 0)
				ThrowNegativeOrZero(value, paramName: paramName);
#endif
		}

		#endregion

		#region IntPtr

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is zero.</summary>
		/// <param name="value">The argument to validate as non-zero.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>

		public static void ThrowIfZero(nint value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
#if SUPPORTS_GENERIC_MATH
			ThrowIfZero<nint>(value, paramName: paramName);
#else
			if (value == 0)
				ThrowZero(value, paramName: paramName);
#endif
		}

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative.</summary>
		/// <param name="value">The argument to validate as non-negative.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
		public static void ThrowIfNegative(nint value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
#if SUPPORTS_GENERIC_MATH
			ThrowIfNegative<nint>(value, paramName: paramName);
#else
			if (value < 0)
				ThrowNegative(value, paramName: paramName);
#endif
		}

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative or zero.</summary>
		/// <param name="value">The argument to validate as non-zero or non-negative.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
		public static void ThrowIfNegativeOrZero(nint value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
#if SUPPORTS_GENERIC_MATH
			ThrowIfNegativeOrZero<nint>(value, paramName: paramName);
#else
			if (value <= 0)
				ThrowNegativeOrZero(value, paramName: paramName);
#endif
		}

		#endregion

		#region Int128

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is zero.</summary>
		/// <param name="value">The argument to validate as non-zero.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>

		public static void ThrowIfZero(Int128 value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
#if SUPPORTS_GENERIC_MATH
			ThrowIfZero<Int128>(value, paramName: paramName);
#else
			if (value == 0)
				ThrowZero(value, paramName: paramName);
#endif
		}

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative.</summary>
		/// <param name="value">The argument to validate as non-negative.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
		public static void ThrowIfNegative(Int128 value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
#if SUPPORTS_GENERIC_MATH
			ThrowIfNegative<Int128>(value, paramName: paramName);
#else
			if (value < 0)
				ThrowNegative(value, paramName: paramName);
#endif
		}

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative or zero.</summary>
		/// <param name="value">The argument to validate as non-zero or non-negative.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
		public static void ThrowIfNegativeOrZero(Int128 value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
#if SUPPORTS_GENERIC_MATH
			ThrowIfNegativeOrZero<Int128>(value, paramName: paramName);
#else
			if (value <= 0)
				ThrowNegativeOrZero(value, paramName: paramName);
#endif
		}

		#endregion

		#region UInt128

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is zero.</summary>
		/// <param name="value">The argument to validate as non-zero.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>

		public static void ThrowIfZero(UInt128 value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
#if SUPPORTS_GENERIC_MATH
			ThrowIfZero<UInt128>(value, paramName: paramName);
#else
			if (value == 0)
				ThrowZero(value, paramName: paramName);
#endif
		}

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative.</summary>
		/// <param name="value">The argument to validate as non-negative.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
		public static void ThrowIfNegative(UInt128 value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
#if SUPPORTS_GENERIC_MATH
			ThrowIfNegative<UInt128>(value, paramName: paramName);
#else
			if (value < 0)
				ThrowNegative(value, paramName: paramName);
#endif
		}

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative or zero.</summary>
		/// <param name="value">The argument to validate as non-zero or non-negative.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
		public static void ThrowIfNegativeOrZero(UInt128 value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
#if SUPPORTS_GENERIC_MATH
			ThrowIfNegativeOrZero<UInt128>(value, paramName: paramName);
#else
			if (value <= 0)
				ThrowNegativeOrZero(value, paramName: paramName);
#endif
		}

		#endregion

		#region BigInteger

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is zero.</summary>
		/// <param name="value">The argument to validate as non-zero.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>

		public static void ThrowIfZero(BigInteger value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
#if SUPPORTS_GENERIC_MATH
			ThrowIfZero<BigInteger>(value, paramName: paramName);
#else
			if (value == 0)
				ThrowZero(value, paramName: paramName);
#endif
		}

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative.</summary>
		/// <param name="value">The argument to validate as non-negative.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
		public static void ThrowIfNegative(BigInteger value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
#if SUPPORTS_GENERIC_MATH
			ThrowIfNegative<BigInteger>(value, paramName: paramName);
#else
			if (value < 0)
				ThrowNegative(value, paramName: paramName);
#endif
		}

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative or zero.</summary>
		/// <param name="value">The argument to validate as non-zero or non-negative.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
		public static void ThrowIfNegativeOrZero(BigInteger value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		{
#if SUPPORTS_GENERIC_MATH
			ThrowIfNegativeOrZero<BigInteger>(value, paramName: paramName);
#else
			if (value <= 0)
				ThrowNegativeOrZero(value, paramName: paramName);
#endif
		}

		#endregion
	}

	extension(ArgumentOutOfRangeException)
	{
		#region UIntPtr

		/// <inheritdoc cref="ThrowIfGreaterThan{T}(T, T, string?, string?)"/>
#if NET5_0_OR_GREATER
		[MethodImpl(MethodImplOptions.AggressiveInlining), EditorBrowsable(EditorBrowsableState.Never), OverloadResolutionPriority(-1)]
#endif
		public static void ThrowIfGreaterThan(nuint value, nuint other, [CallerArgumentExpression(nameof(value))] string? paramName = null, [CallerArgumentExpression(nameof(other))] string? otherParamName = null)
		{
#if NET5_0_OR_GREATER
			ThrowIfGreaterThan(value: value, other: other, paramName: paramName, otherParamName: otherParamName);
#else
			if (value > other)
				ThrowGreaterThan(value, other, paramName: paramName, otherParamName: otherParamName);
#endif
		}

		/// <inheritdoc cref="ThrowIfGreaterThanOrEqual{T}(T, T, string?, string?)"/>
#if NET5_0_OR_GREATER
		[MethodImpl(MethodImplOptions.AggressiveInlining), EditorBrowsable(EditorBrowsableState.Never), OverloadResolutionPriority(-1)]
#endif
		public static void ThrowIfGreaterThanOrEqual(nuint value, nuint other, [CallerArgumentExpression(nameof(value))] string? paramName = null, [CallerArgumentExpression(nameof(other))] string? otherParamName = null)
		{
#if NET5_0_OR_GREATER
			ThrowIfGreaterThan(value: value, other: other, paramName: paramName, otherParamName: otherParamName);
#else
			if (value >= other)
				ThrowGreaterThanOrEqual(value, other, paramName: paramName, otherParamName: otherParamName);
#endif
		}

		/// <inheritdoc cref="ThrowIfLessThan{T}(T, T, string?, string?)"/>
#if NET5_0_OR_GREATER
		[MethodImpl(MethodImplOptions.AggressiveInlining), EditorBrowsable(EditorBrowsableState.Never), OverloadResolutionPriority(-1)]
#endif
		public static void ThrowIfLessThan(nuint value, nuint other, [CallerArgumentExpression(nameof(value))] string? paramName = null, [CallerArgumentExpression(nameof(other))] string? otherParamName = null)
		{
#if NET5_0_OR_GREATER
			ThrowIfGreaterThan(value: value, other: other, paramName: paramName, otherParamName: otherParamName);
#else
			if (value < other)
				ThrowLessThan(value, other, paramName: paramName, otherParamName: otherParamName);
#endif
		}

		/// <inheritdoc cref="ThrowIfLessThanOrEqual{T}(T, T, string?, string?)"/>
#if NET5_0_OR_GREATER
		[MethodImpl(MethodImplOptions.AggressiveInlining), EditorBrowsable(EditorBrowsableState.Never), OverloadResolutionPriority(-1)]
#endif
		public static void ThrowIfLessThanOrEqual(nuint value, nuint other, [CallerArgumentExpression(nameof(value))] string? paramName = null, [CallerArgumentExpression(nameof(other))] string? otherParamName = null)
		{
#if NET5_0_OR_GREATER
			ThrowIfGreaterThan(value: value, other: other, paramName: paramName, otherParamName: otherParamName);
#else
			if (value <= other)
				ThrowLessThanOrEqual(value, other, paramName: paramName, otherParamName: otherParamName);
#endif
		}

		/// <inheritdoc cref="ThrowIfEqual{T}(T, T, string?, string?)"/>
#if NET5_0_OR_GREATER
		[MethodImpl(MethodImplOptions.AggressiveInlining), EditorBrowsable(EditorBrowsableState.Never), OverloadResolutionPriority(-1)]
#endif
		public static void ThrowIfEqual(nuint value, nuint other, [CallerArgumentExpression(nameof(value))] string? paramName = null, [CallerArgumentExpression(nameof(other))] string? otherParamName = null)
		{
#if NET5_0_OR_GREATER
			ThrowIfGreaterThan(value: value, other: other, paramName: paramName, otherParamName: otherParamName);
#else
			if (value == other)
				ThrowEqual(value, other, paramName: paramName, otherParamName: otherParamName);
#endif
		}

		/// <inheritdoc cref="ThrowIfNotEqual{T}(T, T, string?, string?)"/>
#if NET5_0_OR_GREATER
		[MethodImpl(MethodImplOptions.AggressiveInlining), EditorBrowsable(EditorBrowsableState.Never), OverloadResolutionPriority(-1)]
#endif
		public static void ThrowIfNotEqual(nuint value, nuint other, [CallerArgumentExpression(nameof(value))] string? paramName = null, [CallerArgumentExpression(nameof(other))] string? otherParamName = null)
		{
#if NET5_0_OR_GREATER
			ThrowIfGreaterThan(value: value, other: other, paramName: paramName, otherParamName: otherParamName);
#else
			if (value != other)
				ThrowEqual(value, other, paramName: paramName, otherParamName: otherParamName);
#endif
		}

		#endregion

		#region IntPtr

		/// <inheritdoc cref="ThrowIfGreaterThan{T}(T, T, string?, string?)"/>
#if NET5_0_OR_GREATER
		[MethodImpl(MethodImplOptions.AggressiveInlining), EditorBrowsable(EditorBrowsableState.Never), OverloadResolutionPriority(-1)]
#endif
		public static void ThrowIfGreaterThan(nint value, nint other, [CallerArgumentExpression(nameof(value))] string? paramName = null, [CallerArgumentExpression(nameof(other))] string? otherParamName = null)
		{
#if NET5_0_OR_GREATER
			ThrowIfGreaterThan(value: value, other: other, paramName: paramName, otherParamName: otherParamName);
#else
			if (value > other)
				ThrowGreaterThan(value, other, paramName: paramName, otherParamName: otherParamName);
#endif
		}

		/// <inheritdoc cref="ThrowIfGreaterThanOrEqual{T}(T, T, string?, string?)"/>
#if NET5_0_OR_GREATER
		[MethodImpl(MethodImplOptions.AggressiveInlining), EditorBrowsable(EditorBrowsableState.Never), OverloadResolutionPriority(-1)]
#endif
		public static void ThrowIfGreaterThanOrEqual(nint value, nint other, [CallerArgumentExpression(nameof(value))] string? paramName = null, [CallerArgumentExpression(nameof(other))] string? otherParamName = null)
		{
#if NET5_0_OR_GREATER
			ThrowIfGreaterThan(value: value, other: other, paramName: paramName, otherParamName: otherParamName);
#else
			if (value >= other)
				ThrowGreaterThanOrEqual(value, other, paramName: paramName, otherParamName: otherParamName);
#endif
		}

		/// <inheritdoc cref="ThrowIfLessThan{T}(T, T, string?, string?)"/>
#if NET5_0_OR_GREATER
		[MethodImpl(MethodImplOptions.AggressiveInlining), EditorBrowsable(EditorBrowsableState.Never), OverloadResolutionPriority(-1)]
#endif
		public static void ThrowIfLessThan(nint value, nint other, [CallerArgumentExpression(nameof(value))] string? paramName = null, [CallerArgumentExpression(nameof(other))] string? otherParamName = null)
		{
#if NET5_0_OR_GREATER
			ThrowIfGreaterThan(value: value, other: other, paramName: paramName, otherParamName: otherParamName);
#else
			if (value < other)
				ThrowLessThan(value, other, paramName: paramName, otherParamName: otherParamName);
#endif
		}

		/// <inheritdoc cref="ThrowIfLessThanOrEqual{T}(T, T, string?, string?)"/>
#if NET5_0_OR_GREATER
		[MethodImpl(MethodImplOptions.AggressiveInlining), EditorBrowsable(EditorBrowsableState.Never), OverloadResolutionPriority(-1)]
#endif
		public static void ThrowIfLessThanOrEqual(nint value, nint other, [CallerArgumentExpression(nameof(value))] string? paramName = null, [CallerArgumentExpression(nameof(other))] string? otherParamName = null)
		{
#if NET5_0_OR_GREATER
			ThrowIfGreaterThan(value: value, other: other, paramName: paramName, otherParamName: otherParamName);
#else
			if (value <= other)
				ThrowLessThanOrEqual(value, other, paramName: paramName, otherParamName: otherParamName);
#endif
		}

		/// <inheritdoc cref="ThrowIfEqual{T}(T, T, string?, string?)"/>
#if NET5_0_OR_GREATER
		[MethodImpl(MethodImplOptions.AggressiveInlining), EditorBrowsable(EditorBrowsableState.Never), OverloadResolutionPriority(-1)]
#endif
		public static void ThrowIfEqual(nint value, nint other, [CallerArgumentExpression(nameof(value))] string? paramName = null, [CallerArgumentExpression(nameof(other))] string? otherParamName = null)
		{
#if NET5_0_OR_GREATER
			ThrowIfGreaterThan(value: value, other: other, paramName: paramName, otherParamName: otherParamName);
#else
			if (value == other)
				ThrowEqual(value, other, paramName: paramName, otherParamName: otherParamName);
#endif
		}

		/// <inheritdoc cref="ThrowIfNotEqual{T}(T, T, string?, string?)"/>
#if NET5_0_OR_GREATER
		[MethodImpl(MethodImplOptions.AggressiveInlining), EditorBrowsable(EditorBrowsableState.Never), OverloadResolutionPriority(-1)]
#endif
		public static void ThrowIfNotEqual(nint value, nint other, [CallerArgumentExpression(nameof(value))] string? paramName = null, [CallerArgumentExpression(nameof(other))] string? otherParamName = null)
		{
#if NET5_0_OR_GREATER
			ThrowIfGreaterThan(value: value, other: other, paramName: paramName, otherParamName: otherParamName);
#else
			if (value != other)
				ThrowEqual(value, other, paramName: paramName, otherParamName: otherParamName);
#endif
		}

		#endregion
	}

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

#if SUPPORTS_GENERIC_MATH
		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is zero.</summary>
		/// <param name="value">The argument to validate as non-zero.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>

		public static void ThrowIfZero<T>(T value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
			where T : INumberBase<T>
		{
			if (T.IsZero(value))
				ThrowZero(value, paramName: paramName);
		}

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative.</summary>
		/// <param name="value">The argument to validate as non-negative.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
		public static void ThrowIfNegative<T>(T value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
			where T : INumberBase<T>
		{
			if (T.IsNegative(value))
				ThrowNegative(value, paramName: paramName);
		}

		/// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative or zero.</summary>
		/// <param name="value">The argument to validate as non-zero or non-negative.</param>
		/// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
		public static void ThrowIfNegativeOrZero<T>(T value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
			where T : INumberBase<T>
		{
			if (T.IsNegative(value) || T.IsZero(value))
				ThrowNegativeOrZero(value, paramName: paramName);
		}
#endif

		public static void ThrowIfGreaterThan<T>(T value, T other, [CallerArgumentExpression(nameof(value))] string? paramName = null, [CallerArgumentExpression(nameof(other))] string? otherParamName = null)
			where T : IComparable<T>
		{
			if (value.CompareTo(other) > 0)
				ThrowGreaterThan(value, other, paramName: paramName, otherParamName: otherParamName);
		}

		public static void ThrowIfGreaterThanOrEqual<T>(T value, T other, [CallerArgumentExpression(nameof(value))] string? paramName = null, [CallerArgumentExpression(nameof(other))] string? otherParamName = null)
			where T : IComparable<T>
		{
			if (value.CompareTo(other) >= 0)
				ThrowGreaterThanOrEqual(value, other, paramName: paramName, otherParamName: otherParamName);
		}

		public static void ThrowIfLessThan<T>(T value, T other, [CallerArgumentExpression(nameof(value))] string? paramName = null, [CallerArgumentExpression(nameof(other))] string? otherParamName = null)
			where T : IComparable<T>
		{
			if (value.CompareTo(other) < 0)
				ThrowLessThan(value, other, paramName: paramName, otherParamName: otherParamName);
		}

		public static void ThrowIfLessThanOrEqual<T>(T value, T other, [CallerArgumentExpression(nameof(value))] string? paramName = null, [CallerArgumentExpression(nameof(other))] string? otherParamName = null)
			where T : IComparable<T>
		{
			if (value.CompareTo(other) <= 0)
				ThrowLessThanOrEqual(value, other, paramName: paramName, otherParamName: otherParamName);
		}

		public static void ThrowIfEqual<T>(T value, T other, [CallerArgumentExpression(nameof(value))] string? paramName = null, [CallerArgumentExpression(nameof(other))] string? otherParamName = null)
			where T : IEquatable<T>
		{
			if (EqualityComparer<T>.Default.Equals(value, other))
				ThrowEqual(value, other, paramName: paramName, otherParamName: otherParamName);
		}

		public static void ThrowIfNotEqual<T>(T value, T other, [CallerArgumentExpression(nameof(value))] string? paramName = null, [CallerArgumentExpression(nameof(other))] string? otherParamName = null)
			where T : IEquatable<T>
		{
			if (!EqualityComparer<T>.Default.Equals(value, other))
				ThrowEqual(value, other, paramName: paramName, otherParamName: otherParamName);
		}




		public static void ThrowZero<T>(T value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
			=> throw new ArgumentOutOfRangeException(paramName: paramName, actualValue: value, message: $"{paramName} ('{value}') must be a non-zero value.");

		public static void ThrowNegative<T>(T value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
			=> throw new ArgumentOutOfRangeException(paramName: paramName, actualValue: value, message: $"{paramName} ('{value}') must be a non-negative value.");

		public static void ThrowNegativeOrZero<T>(T value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
			=> throw new ArgumentOutOfRangeException(paramName: paramName, actualValue: value, message: $"{paramName} ('{value}') must be a non-negative and non-zero value.");

		//public static void ThrowGreaterThan<T>(T value, T other, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		//	=> throw new ArgumentOutOfRangeException(paramName: paramName, actualValue: value, message: $"{paramName} ('{value}') must be less than or equal to '{other}'.");

		//public static void ThrowGreaterThanOrEqual<T>(T value, T other, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		//	=> throw new ArgumentOutOfRangeException(paramName: paramName, actualValue: value, message: $"{paramName} ('{value}') must be less than '{other}'.");

		//public static void ThrowLessThan<T>(T value, T other, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		//	=> throw new ArgumentOutOfRangeException(paramName: paramName, actualValue: value, message: $"{paramName} ('{value}') must be greater than or equal to '{other}'.");

		//public static void ThrowLessThanOrEqual<T>(T value, T other, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		//	=> throw new ArgumentOutOfRangeException(paramName: paramName, actualValue: value, message: $"{paramName} ('{value}') must be greater than '{other}'.");

		//public static void ThrowEqual<T>(T value, T other, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		//	=> throw new ArgumentOutOfRangeException(paramName: paramName, actualValue: value, message: $"{paramName} ('{value}') must not be equal to '{other}'.");

		//public static void ThrowNotEqual<T>(T value, T other, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		//	=> throw new ArgumentOutOfRangeException(paramName: paramName, actualValue: value, message: $"{paramName} ('{value}') must be equal to '{other}'.");

		public static void ThrowGreaterThan<T>(T value, T other, [CallerArgumentExpression(nameof(value))] string? paramName = null, [CallerArgumentExpression(nameof(other))] string? otherParamName = null)
			=> throw new ArgumentOutOfRangeException(paramName: paramName, actualValue: value, message: (otherParamName is null ? $"{paramName} ('{value}') must be less than or equal to '{other}'." : $"{paramName} ('{value}') must be less than or equal to {otherParamName} ('{other}')."));
		public static void ThrowGreaterThanOrEqual<T>(T value, T other, [CallerArgumentExpression(nameof(value))] string? paramName = null, [CallerArgumentExpression(nameof(other))] string? otherParamName = null)
			=> throw new ArgumentOutOfRangeException(paramName: paramName, actualValue: value, message: otherParamName is null ? $"{paramName} ('{value}') must be less than '{other}'." : $"{paramName} ('{value}') must be less than {otherParamName} ('{other}').");
		public static void ThrowLessThan<T>(T value, T other, [CallerArgumentExpression(nameof(value))] string? paramName = null, [CallerArgumentExpression(nameof(other))] string? otherParamName = null)
			=> throw new ArgumentOutOfRangeException(paramName: paramName, actualValue: value, message: otherParamName is null ? $"{paramName} ('{value}') must be greater than or equal to '{other}'." : $"{paramName} ('{value}') must be greater than or equal to {otherParamName} ('{other}').");
		public static void ThrowLessThanOrEqual<T>(T value, T other, [CallerArgumentExpression(nameof(value))] string? paramName = null, [CallerArgumentExpression(nameof(other))] string? otherParamName = null)
			=> throw new ArgumentOutOfRangeException(paramName: paramName, actualValue: value, message: otherParamName is null ? $"{paramName} ('{value}') must be greater than '{other}'." : $"{paramName} ('{value}') must be greater than {otherParamName} ('{other}').");
		public static void ThrowEqual<T>(T value, T other, [CallerArgumentExpression(nameof(value))] string? paramName = null, [CallerArgumentExpression(nameof(other))] string? otherParamName = null)
			=> throw new ArgumentOutOfRangeException(paramName: paramName, actualValue: value, message: otherParamName is null ? $"{paramName} ('{value}') must not be equal to '{other}'." : $"{paramName} ('{value}') must not be equal to {otherParamName} ('{other}').");
		public static void ThrowNotEqual<T>(T value, T other, [CallerArgumentExpression(nameof(value))] string? paramName = null, [CallerArgumentExpression(nameof(other))] string? otherParamName = null)
			=> throw new ArgumentOutOfRangeException(paramName: paramName, actualValue: value, message: otherParamName is null ? $"{paramName} ('{value}') must be equal to '{other}'." : $"{paramName} ('{value}') must be equal to {otherParamName} ('{other}').");
	}
}
