#if !NET7_0_OR_GREATER
namespace System;

internal static class MemoryExtensions2
{
	public static int IndexOfAnyExcept<T>(this ReadOnlySpan<T> span, T value)
		where T : IEquatable<T>
	{

	}
}
#endif
