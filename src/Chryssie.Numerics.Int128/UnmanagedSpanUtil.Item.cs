using System.Runtime.CompilerServices;

namespace System;

partial class UnmanagedSpanUtil
{


	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static unsafe ref T ItemRef<T>(void* pointer, int length, Index index) => ref ItemRef<T>(pointer, unchecked((uint)length), unchecked((nuint)(uint)index.GetOffset(length)));
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static unsafe ref T ItemRef<T>(void* pointer, int length, int index) => ref ItemRef<T>(pointer, unchecked((uint)length), unchecked((nuint)(uint)index));
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static unsafe ref T ItemRef<T>(void* pointer, int length, uint index) => ref ItemRef<T>(pointer, unchecked((uint)length), unchecked((nuint)index));
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static unsafe ref T ItemRef<T>(void* pointer, int length, nint index) => ref ItemRef<T>(pointer, unchecked((uint)length), unchecked((nuint)index));
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static unsafe ref T ItemRef<T>(void* pointer, int length, nuint index) => ref ItemRef<T>(pointer, unchecked((uint)length), index);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static unsafe ref T ItemRef<T>(void* pointer, uint length, Index index) => ref ItemRef<T>(pointer, length, unchecked((nuint)(uint)index.GetOffset((int)length)));
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static unsafe ref T ItemRef<T>(void* pointer, uint length, int index) => ref ItemRef<T>(pointer, length, unchecked((nuint)(uint)index));
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static unsafe ref T ItemRef<T>(void* pointer, uint length, uint index) => ref ItemRef<T>(pointer, length, unchecked((nuint)index));
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static unsafe ref T ItemRef<T>(void* pointer, uint length, nint index) => ref ItemRef<T>(pointer, length, unchecked((nuint)index));
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static unsafe ref T ItemRef<T>(void* pointer, uint length, nuint index)
	{
		if (index > length)
			ThrowHelper.ThrowIndexOutOfRangeException();

#pragma warning disable CS8500 // This takes the address of, gets the size of, or declares a pointer to a managed type
		return ref *(T*)unchecked((nuint)pointer + (index * (uint)sizeof(T)));
#pragma warning restore CS8500 // This takes the address of, gets the size of, or declares a pointer to a managed type
	}
}