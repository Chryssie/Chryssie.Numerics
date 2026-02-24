using System.Runtime.CompilerServices;

namespace System.Extensions;

static partial class MathExtensions
{
	extension(Math)
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static byte UAbs(sbyte value) => unchecked((byte)UAbs(checked((int)value)));
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ushort UAbs(short value) => unchecked((ushort)UAbs(checked((int)value)));

		public static uint UAbs(int value) => unchecked((uint)((value ^ (value >> -1)) + (value >>> -1)));
		public static ulong UAbs(long value) => unchecked((ulong)((value ^ (value >> -1)) + (value >>> -1)));
		public static nuint UAbs(nint value) => unchecked((nuint)((value ^ (value >> -1)) + (value >>> -1)));
		public static UInt128 UAbs(Int128 value) => unchecked((UInt128)((value ^ (value >> -1)) + (value >>> -1)));
	}
}

static partial class SByteExtensions
{
	extension(sbyte)
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static byte UAbs(sbyte value) => Math.UAbs(value);
	}
}
