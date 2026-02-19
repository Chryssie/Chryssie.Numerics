#if NET7_0_OR_GREATER
using System.Numerics;
using System.Runtime.CompilerServices;

namespace System;

internal static class BinaryInteger
{
	internal static bool TryReadBigEndian<T>(ReadOnlySpan<byte> source, bool isUnsigned, out T value)
		where T : IBinaryInteger<T>
		=> T.TryReadBigEndian(source, isUnsigned, out value);

	internal static bool TryReadLittleEndian<T>(ReadOnlySpan<byte> source, bool isUnsigned, out T value)
		where T : IBinaryInteger<T>
		=> T.TryReadLittleEndian(source, isUnsigned, out value);

	internal static bool TryWriteLittleEndian<T>(in T value, Span<byte> destination, out int bytesWritten)
		where T : unmanaged, IBinaryInteger<T>
		=> value.TryWriteLittleEndian(destination, out bytesWritten);

	internal static bool TryWriteBigEndian<T>(in T value, Span<byte> destination, out int bytesWritten)
		where T : unmanaged, IBinaryInteger<T>
		=> value.TryWriteBigEndian(destination, out bytesWritten);

	internal static int GetByteCount<T>(in T value)
		where T : unmanaged, IBinaryInteger<T>
		=> value.GetByteCount();

	internal static int GetShortestBitLength<T>(in T value)
		where T : unmanaged, IBinaryInteger<T>
		=> value.GetShortestBitLength();
}
#endif
