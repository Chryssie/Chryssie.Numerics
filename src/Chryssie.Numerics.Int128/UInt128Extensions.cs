using System;
using System.Collections.Generic;
using System.Text;

namespace System;

public static class UInt128Extensions
{
	extension(UInt128)
	{
		/// <inheritdoc cref="IBinaryInteger{TSelf}.TryReadBigEndian(ReadOnlySpan{byte}, bool, out TSelf)" />
		internal static bool TryReadBigEndian(ReadOnlySpan<byte> source, bool isUnsigned, out UInt128 value)
#if NET7_0_OR_GREATER
		=> BinaryInteger.TryReadBigEndian(source, isUnsigned, out value);
#else
		=> UInt128.TryReadBigEndian(source, isUnsigned, out value);
#endif

		/// <inheritdoc cref="IBinaryInteger{TSelf}.TryReadLittleEndian(ReadOnlySpan{byte}, bool, out TSelf)" />
		internal static bool TryReadLittleEndian(ReadOnlySpan<byte> source, bool isUnsigned, out UInt128 value)
#if NET7_0_OR_GREATER
		=> BinaryInteger.TryReadLittleEndian(source, isUnsigned, out value);
#else
		=> UInt128.TryReadLittleEndian(source, isUnsigned, out value);
#endif
	}
	public static bool TryWriteBigEndian(this in UInt128 value, Span<byte> destination, out int bytesWritten)
#if NET7_0_OR_GREATER
		=> BinaryInteger.TryWriteBigEndian(in value, destination, out bytesWritten);
#else
		=> value.TryWriteBigEndian(destination, out bytesWritten);
#endif

	public static bool TryWriteLittleEndian(this in UInt128 value, Span<byte> destination, out int bytesWritten)
#if NET7_0_OR_GREATER
		=> BinaryInteger.TryWriteLittleEndian(in value, destination, out bytesWritten);
#else
		=> value.TryWriteLittleEndian(destination, out bytesWritten);
#endif

	public static int GetByteCount(this in UInt128 value)
#if NET7_0_OR_GREATER
		=> BinaryInteger.GetByteCount(in value);
#else
		=> value.GetByteCount();
#endif

	public static int GetShortestBitLength(this in UInt128 value)
#if NET7_0_OR_GREATER
		=> BinaryInteger.GetShortestBitLength(in value);
#else
		=> value.GetShortestBitLength();
#endif
}
