using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System.Runtime.InteropServices;

internal static partial class MemoryMarshalExtensions
{
#if NET5_0_OR_GREATER
	extension(MemoryMarshalExtensions)
#else
extension(MemoryMarshal)
#endif
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref T GetArrayDataReference<T>(T[] array)
#if NET5_0_OR_GREATER
			=> ref MemoryMarshal.GetArrayDataReference(array);
#else
		{
			ref var reference = ref Unsafe.AddByteOffset(ref Unsafe.As<byte, T>(ref Unsafe.As<Pinnable>(array).Data), ArrayDataOffset<T>.Offset);
			GC.KeepAlive(array);
			return ref reference!;
		}
#endif
	}
}

file static class ArrayDataOffset<T>
{
	public static readonly nint Offset = MeasureArrayDataOffset();

	private static nint MeasureArrayDataOffset()
	{
		var array = new T[1];

		return Unsafe.ByteOffset(ref Unsafe.As<Pinnable>(array).Data, ref Unsafe.As<T, byte>(ref array[0]));
	}
}

[StructLayout(LayoutKind.Sequential)]
file sealed class Pinnable
{
	[AllowNull]
	public byte Data;
}