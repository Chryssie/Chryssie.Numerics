using System.Runtime.CompilerServices;

namespace System;

internal static class SByteExtensions
{
#if NET7_0_OR_GREATER
	/// <inheritdoc cref="sbyte.IsNegative(sbyte)"/>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool IsNegative(sbyte value) => sbyte.IsNegative(value);
#else
	extension(sbyte)
	{
		/// <summary>Determines if a value is negative.</summary>
		/// <returns><see langword="true"/> if <paramref name="value"/> is negative; otherwise, <see langword="false"/>.</returns>
		public static bool IsNegative(sbyte value) => value < 0;
	}
#endif
}
