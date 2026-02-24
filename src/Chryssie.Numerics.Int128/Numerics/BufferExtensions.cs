using System.Runtime.CompilerServices;

namespace System;

internal static class BufferExtensions
{
	extension(Buffer)
	{
#pragma warning disable CS8500 // This takes the address of, gets the size of, or declares a pointer to a managed type
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static unsafe void Copy<T>(T* source, T* destination, long destinationLength, long sourceLength)
		{
			Buffer.MemoryCopy(
				source: source,
				sourceBytesToCopy: checked(sourceLength * unchecked((uint)sizeof(T))),
				destination: destination,
				destinationSizeInBytes: checked(destinationLength * unchecked((uint)sizeof(T)))
			);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static unsafe void Copy<T>(T* source, T* destination, ulong destinationLength, ulong sourceLength)
		{
			Buffer.MemoryCopy(
				source: source,
				sourceBytesToCopy: checked(sourceLength * unchecked((uint)sizeof(T))),
				destination: destination,
				destinationSizeInBytes: checked(destinationLength * unchecked((uint)sizeof(T)))
			);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static unsafe void Copy<T>(T* source, T* destination, int destinationLength, int sourceLength)
		{
			if (!TryGetValidLengths<T>(destinationLength, sourceLength, out var result))
			{
				ArgumentOutOfRangeException.ThrowIfNegative(destinationLength);
				ArgumentOutOfRangeException.ThrowIfNegative(sourceLength);

				if (unchecked((uint)sourceLength > (uint)destinationLength))
					ArgumentOutOfRangeException.ThrowGreaterThan(value: sourceLength, other: destinationLength);
			}
			if (destinationLength < 0 || sourceLength < 0 || unchecked((uint)sourceLength > (uint)destinationLength))
			{
				ArgumentOutOfRangeException.ThrowIfNegative(destinationLength);
				ArgumentOutOfRangeException.ThrowIfNegative(sourceLength);
				ArgumentOutOfRangeException.Throw(nameof(sourceLength));
			}

			Copy(
				source: source,
				sourceLength: unchecked((ulong)(uint)sourceLength * (uint)sizeof(T)),
				destination: destination,
				destinationLength: unchecked((ulong)(uint)destinationLength * (uint)sizeof(T))
			);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static unsafe void Copy<T>(T* source, T* destination, uint destinationLength, uint sourceLength)
		{
			Buffer.MemoryCopy(
				source: source,
				sourceBytesToCopy: unchecked((ulong)sourceLength * (uint)sizeof(T)),
				destination: destination,
				destinationSizeInBytes: unchecked((ulong)destinationLength * (uint)sizeof(T))
			);
		}


		public static unsafe bool TryCopy<T>(T* source, T* destination, int destinationLength, int sourceLength)
		{
			if (destinationLength < 0 || sourceLength < 0 || unchecked((uint)sourceLength > (uint)destinationLength))
				return false;

			Copy(
				source: source,
				sourceLength: unchecked((ulong)(uint)sourceLength * (uint)sizeof(T)),
				destination: destination,
				destinationLength: unchecked((ulong)(uint)destinationLength * (uint)sizeof(T))
			);

			return true;
		}

		public static unsafe bool TryCopy<T>(T* source, T* destination, uint destinationLength, uint sourceLength)
		{
			Buffer.MemoryCopy(
				source: source,
				sourceBytesToCopy: unchecked((ulong)sourceLength * (uint)sizeof(T)),
				destination: destination,
				destinationSizeInBytes: unchecked((ulong)destinationLength * (uint)sizeof(T))
			);
		}
	}

	private static unsafe bool TryGetValidLengths<T>(int destinationLength, int sourceLength, out (ulong SourceBytesToCopy, ulong DestinationSizeInBytes) result)
		=> unchecked(TryGetValidLengths<T>((uint)destinationLength, (uint)sourceLength, out result)) && destinationLength >= 0 && sourceLength >= 0;

	private static unsafe bool TryGetValidLengths<T>(uint destinationLength, uint sourceLength, out (ulong SourceBytesToCopy, ulong DestinationSizeInBytes) result)
	{
		var sourceBytesToCopy = unchecked((ulong)sourceLength * (uint)sizeof(T));
		var destinationSizeInBytes = unchecked((ulong)destinationLength * (uint)sizeof(T));

		result.SourceBytesToCopy = sourceBytesToCopy;
		result.DestinationSizeInBytes = destinationSizeInBytes;

		return destinationLength <= sourceLength
			&& sourceBytesToCopy == unchecked((nuint)sourceBytesToCopy)
			&& destinationSizeInBytes == unchecked((nuint)destinationSizeInBytes);
	}

	private static unsafe bool TryGetValidLengths<T>(long sourceLength, long destinationLength, out (ulong SourceBytesToCopy, ulong DestinationSizeInBytes) result)
	{
		if (sourceLength >= 0 && destinationLength >= 0)
			return unchecked(TryGetValidLengths<T>((ulong)sourceLength, (ulong)destinationLength, out result));

		Unsafe.SkipInit(out result);
		return false;
	}
	private static unsafe bool TryGetValidLengths<T>(ulong sourceLength, ulong destinationLength, out (ulong SourceBytesToCopy, ulong DestinationSizeInBytes) result)
	{
		if (destinationLength > sourceLength
			|| Math.BigMul(sourceLength, unchecked((uint)sizeof(T)), out var sourceBytesToCopy) != 0
			|| Math.BigMul(destinationLength, unchecked((uint)sizeof(T)), out var destinationSizeInBytes) != 0
			|| sourceBytesToCopy != unchecked((nuint)sourceBytesToCopy)
			|| destinationSizeInBytes != unchecked((nuint)destinationSizeInBytes))
		{
			Unsafe.SkipInit(out result);
			return false;
		}

		result.SourceBytesToCopy = sourceBytesToCopy;
		result.DestinationSizeInBytes = destinationSizeInBytes;

		return true;
	}
#pragma warning restore CS8500 // This takes the address of, gets the size of, or declares a pointer to a managed type
}