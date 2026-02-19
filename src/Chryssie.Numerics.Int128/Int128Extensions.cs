using System;
using System.Collections.Generic;
using System.Text;

namespace System;

public static class Int128Extensions
{
	public static bool TryWriteBigEndian(this in Int128 value, Span<byte> destination, out int bytesWritten)
#if NET7_0_OR_GREATER
		=> BinaryInteger.TryWriteBigEndian(in value, destination, out bytesWritten);
#else
		=> value.TryWriteBigEndian(destination, out bytesWritten);
#endif

	public static bool TryWriteLittleEndian(this in Int128 value, Span<byte> destination, out int bytesWritten)
#if NET7_0_OR_GREATER
		=> BinaryInteger.TryWriteLittleEndian(in value, destination, out bytesWritten);
#else
		=> value.TryWriteLittleEndian(destination, out bytesWritten);
#endif

	public static int GetByteCount(this in Int128 value)
#if NET7_0_OR_GREATER
		=> BinaryInteger.GetByteCount(in value);
#else
		=> value.GetByteCount();
#endif

	public static int GetShortestBitLength(this in Int128 value)
#if NET7_0_OR_GREATER
		=> BinaryInteger.GetShortestBitLength(in value);
#else
		=> value.GetShortestBitLength();
#endif
}
