using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace System.Numerics;

using static EditorBrowsableState;
using static MethodImplOptions;

static partial class ComplexExtensions
{
	extension(Complex)
	{
#if SUPPORTS_GENERIC_MATH
		/// <inheritdoc cref="INumberBase{TSelf}.IsZero(TSelf)"/>
#else
		/// <summary>Determines whether the specified value is zero.</summary>
#endif
		[MethodImpl(AggressiveInlining)]
		public static bool IsZero(Complex value)
#if SUPPORTS_GENERIC_MATH
			=> INumberBase.IsZero(value);
#else
			=> (value.Real == 0.0) && (value.Imaginary == 0.0);
#endif
	}

#if SUPPORTS_GENERIC_MATH
	extension(ComplexExtensions)
#else
	extension(Complex)
#endif
	{

#if SUPPORTS_GENERIC_MATH
		/// <inheritdoc cref="Complex.IsNegative(Complex)"/>
		[EditorBrowsable(Never)]
#else
		/// <summary>Determines if a value is negative.</summary>
		/// <param name="value">The value to be checked.</param>
		/// <returns><see langword="true"/> if <paramref name="value"/> is negative; otherwise, <see langword="false"/>.</returns>
		/// <remarks>A return value of <see langword="false"/> does not imply that <see cref="IsPositive(Complex)"/> will return <see langword="true"/>. a complex number, <c>a + bi</c> for a non-zero <c>b</c>, is not positive or negative.</remarks>
#endif
		[MethodImpl(AggressiveInlining)]
		public static bool IsNegative(Complex value)
#if SUPPORTS_GENERIC_MATH
			=> Complex.IsNegative(value);
#else
			=> value.Imaginary == 0.0 && double.IsNegative(value.Real);
#endif

#if SUPPORTS_GENERIC_MATH
		/// <inheritdoc cref="Complex.IsPositive(Complex)"/>
		[EditorBrowsable(Never)]
#else
		/// <summary>Determines if a value is positive.</summary>
		/// <param name="value">The value to be checked.</param>
		/// <returns><see langword="true"/> if <paramref name="value"/> is positive; otherwise, <see langword="false"/>.</returns>
		/// <remarks>A return value of <see langword="false"/> does not imply that <see cref="IsPositive(Complex)"/> will return <see langword="true"/>. a complex number, <c>a + bi</c> for a non-zero <c>b</c>, is not positive or negative.</remarks>
#endif
		[MethodImpl(AggressiveInlining)]
		public static bool IsPositive(Complex value)
#if SUPPORTS_GENERIC_MATH
		=> Complex.IsPositive(value);
#else
			=> value.Imaginary == 0.0 && double.IsPositive(value.Real);
#endif
	}
}
