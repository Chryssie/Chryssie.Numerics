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
#if NET7_0_OR_GREATER
		public static UInt128 UAbs(Int128 value) => unchecked((UInt128)((value ^ (value >> -1)) + (value >>> -1)));
#endif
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
static partial class Int16Extensions
{
	extension(short)
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ushort UAbs(short value) => Math.UAbs(value);
	}
}
static partial class Int32Extensions
{
	extension(int)
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static uint UAbs(int value) => Math.UAbs(value);
	}
}
static partial class Int64Extensions
{
	extension(long)
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ulong UAbs(long value) => Math.UAbs(value);
	}
}
static partial class IntPtrExtensions
{
	extension(nint)
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static nuint UAbs(nint value) => Math.UAbs(value);
	}
}
#if NET7_0_OR_GREATER
static partial class Int128Extensions
{
	extension(Int128)
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static UInt128 UAbs(Int128 value) => Math.UAbs(value);
	}
}
#endif
