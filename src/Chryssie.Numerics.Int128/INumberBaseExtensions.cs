#if SUPPORTS_GENERIC_MATH
using System.Runtime.CompilerServices;

namespace System.Numerics;

internal static class INumberBase
{
	/// <inheritdoc cref="INumberBase{TSelf}.IsZero(TSelf)"/>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool IsZero<T>(T value) where T : INumberBase<T>
		=> T.IsZero(value);
}
#endif
