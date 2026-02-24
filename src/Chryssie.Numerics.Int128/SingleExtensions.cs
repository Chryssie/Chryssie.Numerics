using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace System;

using static MethodImplOptions;
using static EditorBrowsableState;

static partial class SingleExtensions
{
#if NETSTANDARD2_1_OR_GREATER || NETCOREAPP2_1_OR_GREATER
	extension(SingleExtensions)
#else
	extension(float)
#endif
	{
#if NETSTANDARD2_1_OR_GREATER || NETCOREAPP2_1_OR_GREATER
		/// <inheritdoc cref="float.IsNegative(float)"/>
		[EditorBrowsable(Never)]
#else
		/// <summary>Determines whether the specified value is negative.</summary>
#endif
		[MethodImpl(AggressiveInlining)]
		public static bool IsNegative(float f)
#if NETSTANDARD2_1_OR_GREATER || NETCOREAPP2_1_OR_GREATER
			=> float.IsNegative(f);
#else
			=> BitConverter.SingleToInt32Bits(f) < 0;
#endif
	}
}
