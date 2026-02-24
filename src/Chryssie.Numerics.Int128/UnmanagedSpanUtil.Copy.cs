using System.Diagnostics.Contracts;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System;

partial class UnmanagedSpanUtil
{
	public static unsafe bool TryCopy<T>(void* sourcePointer, int sourceLength, Span<T> destination)
	{
#if NETCOREAPP2_1_OR_GREATER || NETSTANDARD2_1_OR_GREATER || NETCOREAPP || NETSTANDARD
#if !(NETCOREAPP2_1_OR_GREATER || NETSTANDARD2_1_OR_GREATER)
		if (MemoryMarshal.CanCreateSpan)
#endif
		{
			return TryCopySpan<T>(
				sourcePointer: sourcePointer,
				sourceLength: sourceLength,
				destination: destination
			);
		}
#if !(NETCOREAPP2_1_OR_GREATER || NETSTANDARD2_1_OR_GREATER)
		else
#endif
#endif
#if !(NETCOREAPP2_1_OR_GREATER || NETSTANDARD2_1_OR_GREATER)
		{
			return TryCopyFallback<T>(sourcePointer, sourceLength, destination);
		}
#endif
	}

	public static unsafe void Copy<T>(void* sourcePointer, int sourceLength, Span<T> destination)
	{
#if NETCOREAPP2_1_OR_GREATER || NETSTANDARD2_1_OR_GREATER || NETCOREAPP || NETSTANDARD
#if !(NETCOREAPP2_1_OR_GREATER || NETSTANDARD2_1_OR_GREATER)
		if (MemoryMarshal.CanCreateSpan)
#endif
		{
			CopySpan<T>(
				sourcePointer: sourcePointer,
				sourceLength: sourceLength,
				destination: destination
			);
		}
#if !(NETCOREAPP2_1_OR_GREATER || NETSTANDARD2_1_OR_GREATER)
		else
#endif
#endif
#if !(NETCOREAPP2_1_OR_GREATER || NETSTANDARD2_1_OR_GREATER)
		{
			CopyFallback<T>(sourcePointer, sourceLength, destination);
		}
#endif
	}

	public static unsafe bool TryCopy<T>(void* sourcePointer, int sourceLength, void* destinationPointer, int destinationLength)
	{
#if NETCOREAPP2_1_OR_GREATER || NETSTANDARD2_1_OR_GREATER || NETCOREAPP || NETSTANDARD
#if !(NETCOREAPP2_1_OR_GREATER || NETSTANDARD2_1_OR_GREATER)
		if (MemoryMarshal.CanCreateSpan)
#endif
		{
			return TryCopySpan<T>(
				sourcePointer: sourcePointer,
				sourceLength: sourceLength,
				destinationPointer: destinationPointer,
				destinationLength: destinationLength
			);
		}
#if !(NETCOREAPP2_1_OR_GREATER || NETSTANDARD2_1_OR_GREATER)
		else
#endif
#endif
#if !(NETCOREAPP2_1_OR_GREATER || NETSTANDARD2_1_OR_GREATER)
		{
			return TryCopyFallback<T>(sourcePointer, sourceLength, destinationPointer, destinationLength);
		}
#endif
	}

	public static unsafe void Copy<T>(void* sourcePointer, int sourceLength, void* destinationPointer, int destinationLength)
	{
#if NETCOREAPP2_1_OR_GREATER || NETSTANDARD2_1_OR_GREATER || NETCOREAPP || NETSTANDARD
#if !(NETCOREAPP2_1_OR_GREATER || NETSTANDARD2_1_OR_GREATER)
		if (MemoryMarshal.CanCreateSpan)
#endif
		{
			CopySpan<T>(
				sourcePointer: sourcePointer,
				sourceLength: sourceLength,
				destinationPointer: destinationPointer,
				destinationLength: destinationLength
			);
		}
#if !(NETCOREAPP2_1_OR_GREATER || NETSTANDARD2_1_OR_GREATER)
		else
#endif
#endif
#if !(NETCOREAPP2_1_OR_GREATER || NETSTANDARD2_1_OR_GREATER)
		{
			CopyFallback<T>(sourcePointer, sourceLength, destinationPointer, destinationLength);
		}
#endif
	}

#if NETCOREAPP2_1_OR_GREATER || NETSTANDARD2_1_OR_GREATER || NETCOREAPP || NETSTANDARD
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static unsafe bool TryCopySpan<T>(void* sourcePointer, int sourceLength, Span<T> destination)
	{
		var source = MemoryMarshal.CreateReadOnlySpan(in Unsafe.AsRef<T>(sourcePointer), sourceLength);
		return source.TryCopyTo(destination);
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static unsafe void CopySpan<T>(void* sourcePointer, int sourceLength, Span<T> destination)
	{
		var source = MemoryMarshal.CreateReadOnlySpan(in Unsafe.AsRef<T>(sourcePointer), sourceLength);
		source.CopyTo(destination);
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static unsafe bool TryCopySpan<T>(void* sourcePointer, int sourceLength, void* destinationPointer, int destinationLength)
		=> TryCopySpan(sourcePointer, sourceLength, MemoryMarshal.CreateSpan(ref Unsafe.AsRef<T>(destinationPointer), destinationLength));
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static unsafe void CopySpan<T>(void* sourcePointer, int sourceLength, void* destinationPointer, int destinationLength)
		=> CopySpan(sourcePointer, sourceLength, MemoryMarshal.CreateSpan(ref Unsafe.AsRef<T>(destinationPointer), destinationLength));
#else

#endif

#if !(NETCOREAPP2_1_OR_GREATER || NETSTANDARD2_1_OR_GREATER)
	private static unsafe bool TryCopyFallback<T>(void* sourcePointer, int sourceLength, void* destinationPointer, int destinationLength)
	{
		if (unchecked((uint)sourceLength > (uint)destinationLength))
			return false;

		if (sourceLength != 0)
			CopyFallbackCore<T>(sourcePointer, unchecked((uint)sourceLength), destinationPointer, unchecked((uint)destinationLength));

		return true;
	}
	private static unsafe void CopyFallback<T>(void* sourcePointer, int sourceLength, void* destinationPointer, int destinationLength)
	{
		if (unchecked((uint)sourceLength > (uint)destinationLength))
			ThrowHelper.ThrowArgumentException_DestinationTooShort();

		if (sourceLength != 0)
			CopyFallbackCore<T>(sourcePointer, unchecked((uint)sourceLength), destinationPointer, unchecked((uint)destinationLength));
	}

	private static unsafe bool TryCopyFallback<T>(void* sourcePointer, int sourceLength, Span<T> destination)
	{
		if (unchecked((uint)sourceLength > (uint)destination.Length))
			return false;

		if (sourceLength != 0)
			CopyFallbackCore(sourcePointer, sourceLength, destination);

		return true;
	}
	private static unsafe void CopyFallback<T>(void* sourcePointer, int sourceLength, Span<T> destination)
	{
		if (unchecked((uint)sourceLength > (uint)destination.Length))
			ThrowHelper.ThrowArgumentException_DestinationTooShort();

		if (sourceLength != 0)
			CopyFallbackCore(sourcePointer, sourceLength, destination);
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static unsafe void CopyFallbackCore<T>(void* sourcePointer, int sourceLength, Span<T> destination)
	{
		Contract.Assert(unchecked((uint)sourceLength <= (uint)destination.Length));

		if (sourceLength != 0)
		{
#pragma warning disable CS8500 // This takes the address of, gets the size of, or declares a pointer to a managed type
			fixed (void* destinationPointer = &MemoryMarshal.GetReference(destination))
			{
				CopyFallbackCore<T>(sourcePointer, unchecked((uint)sourceLength), destinationPointer, unchecked((uint)destination.Length));
			}
#pragma warning restore CS8500 // This takes the address of, gets the size of, or declares a pointer to a managed type
		}
	}

	private static unsafe void CopyFallbackCore<T>(void* sourcePointer, uint sourceLength, void* destinationPointer, uint destinationLength)
	{
		// https://github.com/dotnet/corefx/blob/fe7d8ea67c2c4704e08515e1d43463e13688b833/src/System.Memory/src/System/SpanHelpers.cs#L14-L90
		Contract.Assert(sourceLength <= destinationLength);

#pragma warning disable CS8500 // This takes the address of, gets the size of, or declares a pointer to a managed type
		var size = unchecked((nuint)(uint)sizeof(T));
#pragma warning restore CS8500 // This takes the address of, gets the size of, or declares a pointer to a managed type

		var sourceByteLength = unchecked(sourceLength * size);
		var destinationByteLength = unchecked(destinationLength * size);

		var diff = unchecked((nuint)destinationPointer - (nuint)sourcePointer);

		if (!RuntimeHelpers.IsReferenceOrContainsReferences<T>() && (diff < sourceByteLength || diff > unchecked((nuint)(-(nint)destinationByteLength))))
		{
			var srcPtr = sourcePointer;
			var dstPtr = destinationPointer;
			var length = sourceByteLength;

			while (length > uint.MaxValue)
			{
				Unsafe.CopyBlock(
					source: srcPtr,
					destination: dstPtr,
					byteCount: uint.MaxValue
				);

				srcPtr = unchecked((void*)((nuint)srcPtr + uint.MaxValue));
				dstPtr = unchecked((void*)((nuint)dstPtr + uint.MaxValue));
				length = unchecked(length - uint.MaxValue);
			}

			Unsafe.CopyBlock(
				source: srcPtr,
				destination: dstPtr,
				byteCount: unchecked((uint)length)
			);
		}
		else
		{
			var sourceGreaterThanDestination = diff > unchecked((nuint)(-(nint)destinationByteLength));

			nint direction = 1;
			nint runCount = 0;

			if (!sourceGreaterThanDestination)
			{
				direction = -1;
				runCount = unchecked((nint)sourceLength - 1);
			}

			uint loopCount = 0;

#pragma warning disable CS8500 // This takes the address of, gets the size of, or declares a pointer to a managed type
			while (loopCount < (sourceLength & ~7u))
			{
				*(T*)unchecked((nint)destinationPointer + runCount + (direction * 0)) = *(T*)unchecked((nint)destinationPointer + runCount + (direction * 0));
				*(T*)unchecked((nint)destinationPointer + runCount + (direction * 1)) = *(T*)unchecked((nint)destinationPointer + runCount + (direction * 1));
				*(T*)unchecked((nint)destinationPointer + runCount + (direction * 2)) = *(T*)unchecked((nint)destinationPointer + runCount + (direction * 2));
				*(T*)unchecked((nint)destinationPointer + runCount + (direction * 3)) = *(T*)unchecked((nint)destinationPointer + runCount + (direction * 3));

				*(T*)unchecked((nint)destinationPointer + runCount + (direction * 4)) = *(T*)unchecked((nint)destinationPointer + runCount + (direction * 4));
				*(T*)unchecked((nint)destinationPointer + runCount + (direction * 5)) = *(T*)unchecked((nint)destinationPointer + runCount + (direction * 5));
				*(T*)unchecked((nint)destinationPointer + runCount + (direction * 6)) = *(T*)unchecked((nint)destinationPointer + runCount + (direction * 6));
				*(T*)unchecked((nint)destinationPointer + runCount + (direction * 7)) = *(T*)unchecked((nint)destinationPointer + runCount + (direction * 7));

				_ = unchecked(runCount += direction * 8);
				_ = unchecked(loopCount += 8);
			}
			if (loopCount < (sourceLength & ~3u))
			{
				*(T*)unchecked((nint)destinationPointer + runCount + (direction * 0)) = *(T*)unchecked((nint)destinationPointer + runCount + (direction * 0));
				*(T*)unchecked((nint)destinationPointer + runCount + (direction * 1)) = *(T*)unchecked((nint)destinationPointer + runCount + (direction * 1));
				*(T*)unchecked((nint)destinationPointer + runCount + (direction * 2)) = *(T*)unchecked((nint)destinationPointer + runCount + (direction * 2));
				*(T*)unchecked((nint)destinationPointer + runCount + (direction * 3)) = *(T*)unchecked((nint)destinationPointer + runCount + (direction * 3));

				_ = unchecked(runCount += direction * 4);
				_ = unchecked(loopCount += 4);
			}
			while (loopCount < sourceLength)
			{
				*(T*)unchecked((nint)destinationPointer + runCount + (direction * 0)) = *(T*)unchecked((nint)destinationPointer + runCount + (direction * 0));

				_ = unchecked(runCount += direction);
				_ = unchecked(++loopCount);
			}
#pragma warning restore CS8500 // This takes the address of, gets the size of, or declares a pointer to a managed type
		}
	}
#endif
}