using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace System;

internal static class ArrayExtensions
{
#if NET6_0_OR_GREATER
	extension(ArrayExtensions)
#else
	extension(Array)
#endif
	{
#if NET6_0_OR_GREATER
		/// <inheritdoc cref="Array.Clear(Array)"/>
		[MethodImpl(MethodImplOptions.AggressiveInlining), EditorBrowsable(EditorBrowsableState.Never)]
#else
		/// <summary>Clears the contents of an array.</summary>
		/// <param name="array">The array to clear.</param>
		/// <exception cref="ArgumentNullException"><paramref name="array"/> is <see langword="null"/>.</exception>
#endif
		public static void Clear(Array array)
		{
			ArgumentNullException.ThrowIfNull(array);

			Array.Clear(array, 0, array.Length);
		}
	}
}
