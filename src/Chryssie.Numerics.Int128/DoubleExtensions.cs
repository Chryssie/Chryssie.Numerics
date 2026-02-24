using System.ComponentModel;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace System;

using static MethodImplOptions;
using static EditorBrowsableState;

static partial class DoubleExtensions
{
#if NETSTANDARD2_1_OR_GREATER || NETCOREAPP2_1_OR_GREATER
	extension(DoubleExtensions)
#else
	extension(double)
#endif
	{
#if NETSTANDARD2_1_OR_GREATER || NETCOREAPP2_1_OR_GREATER
		/// <inheritdoc cref="double.IsNegative(double)"/>
		[EditorBrowsable(Never)]
#else
		/// <summary>Determines whether the specified value is negative.</summary>
#endif
		[MethodImpl(AggressiveInlining)]
		public static bool IsNegative(double d)
#if NETSTANDARD2_1_OR_GREATER || NETCOREAPP2_1_OR_GREATER
			=> double.IsNegative(d);
#else
			=> BitConverter.DoubleToInt64Bits(d) < 0;
#endif
	}

#if NET7_0_OR_GREATER
	extension(DoubleExtensions)
#else
	extension(double)
#endif
	{
#if NET7_0_OR_GREATER
		/// <inheritdoc cref="double.IsPositive(double)"/>
		[EditorBrowsable(Never)]
#else
		/// <summary>Determines whether the specified value is positive.</summary>
#endif
		[MethodImpl(AggressiveInlining)]
		public static bool IsPositive(double d)
#if NET7_0_OR_GREATER
			=> double.IsPositive(d);
#else
			=> BitConverter.DoubleToInt64Bits(d) >= 0;
#endif
	}
}
