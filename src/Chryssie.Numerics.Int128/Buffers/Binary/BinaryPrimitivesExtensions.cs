#if !NET7_0_OR_GREATER
using System.Buffers.Binary;
using System.Runtime.CompilerServices;

namespace System.Buffers.Binary;

internal static class BinaryPrimitivesExtensions
{
	extension(BinaryPrimitives)
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static Int128 ReverseEndianness(Int128 value) => new(
			BinaryPrimitives.ReverseEndianness(value.Lower),
			BinaryPrimitives.ReverseEndianness(value.Upper)
		);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static UInt128 ReverseEndianness(UInt128 value) => new(
			BinaryPrimitives.ReverseEndianness(value.Lower),
			BinaryPrimitives.ReverseEndianness(value.Upper)
		);
	}
}
#endif
