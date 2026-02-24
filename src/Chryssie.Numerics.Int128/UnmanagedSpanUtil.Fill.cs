namespace System;

partial class UnmanagedSpanUtil
{
	public static unsafe void Fill<T>(void* sourcePointer, int sourceLength, T value)
#if NETCOREAPP2_1_OR_GREATER || NETSTANDARD2_1_OR_GREATER
	{
		var span = MemoryMarshal.CreateSpan(ref *(T*)sourcePointer, sourceLength);
		span.Fill(value);
	}
#else
		=> Fill<T>(sourcePointer, unchecked((uint)sourceLength), value);
#endif
	public static unsafe void Fill<T>(void* sourcePointer, uint sourceLength, T value)
#if NETCOREAPP2_1_OR_GREATER || NETSTANDARD2_1_OR_GREATER
		=> Fill<T>(sourcePointer, unchecked((int)sourceLength), value);
#else
	{

	}
#endif
}