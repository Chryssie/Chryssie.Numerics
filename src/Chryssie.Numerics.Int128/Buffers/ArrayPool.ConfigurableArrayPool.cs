#if !SUPPORTS_ARRAY_POOL
// https://github.com/dotnet/runtime/blob/213a41d3d95b44fc903a6f2783c58aca6d774ad5/src/libraries/System.Private.CoreLib/src/System/Buffers/ConfigurableArrayPool.cs
// https://github.com/dotnet/runtime/blob/213a41d3d95b44fc903a6f2783c58aca6d774ad5/src/libraries/System.Private.CoreLib/src/System/Buffers/ArrayPoolEventSource.cs
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Diagnostics.Tracing;
using System.Threading;

namespace System.Buffers;

partial class ArrayPool<T>
{
	/// <summary>Gets a shared <see cref="ArrayPool{T}"/> instance.</summary>
	/// <remarks>The shared pool provides a default implementation of the <see cref="ArrayPool{T}"/> class that's intended for general applicability. A shared class maintains arrays of multiple sizes, and may hand back a larger array than was actually requested, but it will never hand back a smaller array than was requested. Renting a buffer from a shared class using the <see cref="Rent(int)"/> method will result in an existing buffer being taken from the pool if an appropriate buffer is available or in a new buffer being allocated if one is not available.</remarks>
	public static ArrayPool<T> Shared => SharedArrayPool<T>.Instance;

	/// <summary>Creates a new instance of the <see cref="ArrayPool{T}"/> class.</summary>
	/// <returns>A new instance of the <see cref="ArrayPool{T}"/> class.</returns>
	public static ArrayPool<T> Create() => new ConfigurableArrayPool<T>();
	/// <summary>Creates a new instance of the <see cref="ArrayPool{T}"/> class using the specified configuration.</summary>
	/// <param name="maxArrayLength">The maximum length of an array instance that may be stored in the pool.</param>
	/// <param name="maxArraysPerBucket">The maximum number of array instances that may be stored in each bucket in the pool. The pool groups arrays of similar lengths into buckets for faster access.</param>
	/// <returns>A new instance of the <see cref="ArrayPool{T}"/> class with the specified configuration.</returns>
	/// <remarks>The instance of the <see cref="ArrayPool{T}"/> class created by this method will group arrays into buckets, with no more than <paramref name="maxArraysPerBucket"/> in each bucket, and with those arrays not exceeding <paramref name="maxArrayLength"/> in length.</remarks>
	public static ArrayPool<T> Create(int maxArrayLength, int maxArraysPerBucket) => new ConfigurableArrayPool<T>(maxArrayLength, maxArraysPerBucket);
}

/// <remarks>We're not porting the actual shared array pool implementation as it's not possible to fully implement it in .NET Standard</remarks>
file static class SharedArrayPool<T>
{
	public static readonly ConfigurableArrayPool<T> Instance = new();
}

file sealed class ConfigurableArrayPool<T> : ArrayPool<T>
{
	/// <summary>The default maximum length of each array in the pool (2^20).</summary>
	private const int DefaultMaxArrayLength = 1024 * 1024;
	/// <summary>The default maximum number of arrays per bucket that are available for rent.</summary>
	private const int DefaultMaxNumberOfArraysPerBucket = 50;

	private readonly Bucket[] _buckets;

	public ConfigurableArrayPool()
		: this(maxArrayLength: DefaultMaxArrayLength, maxArraysPerBucket: DefaultMaxNumberOfArraysPerBucket) { }
	public ConfigurableArrayPool(int maxArrayLength, int maxArraysPerBucket)
	{
		ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxArrayLength);
		ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxArraysPerBucket);

		// Our bucketing algorithm has a min length of 2^4 and a max length of 2^30.
		// Constrain the actual max used to those values.
		const int MinimumArrayLength = 0x10, MaximumArrayLength = 0x40000000;
		if (maxArrayLength > MaximumArrayLength)
		{
			maxArrayLength = MaximumArrayLength;
		}
		else if (maxArrayLength < MinimumArrayLength)
		{
			maxArrayLength = MinimumArrayLength;
		}

		// Create the buckets.
		var poolId = Id;
		var maxBuckets = Utilities.SelectBucketIndex(maxArrayLength);
		var buckets = new Bucket[maxBuckets + 1];
		for (int i = 0; i < buckets.Length; i++)
		{
			buckets[i] = new Bucket(Utilities.GetMaxSizeForBucket(i), maxArraysPerBucket, poolId);
		}
		_buckets = buckets;
	}
	/// <summary>Gets an ID for the pool to use with events.</summary>
	private int Id => GetHashCode();

	public override T[] Rent(int minimumLength)
	{
		// Arrays can't be smaller than zero.  We allow requesting zero-length arrays (even though
		// pooling such an array isn't valuable) as it's a valid length array, and we want the pool
		// to be usable in general instead of using `new`, even for computed lengths.
		ArgumentOutOfRangeException.ThrowIfNegative(minimumLength);
		if (minimumLength == 0)
		{
			// No need for events with the empty array.  Our pool is effectively infinite
			// and we'll never allocate for rents and never store for returns.
			return [];
		}

		ArrayPoolEventSource log = ArrayPoolEventSource.Log;
		T[]? buffer;

		int index = Utilities.SelectBucketIndex(minimumLength);
		if (index < _buckets.Length)
		{
			// Search for an array starting at the 'index' bucket. If the bucket is empty, bump up to the
			// next higher bucket and try that one, but only try at most a few buckets.
			const int MaxBucketsToTry = 2;
			int i = index;
			do
			{
				// Attempt to rent from the bucket.  If we get a buffer from it, return it.
				buffer = _buckets[i].Rent();
				if (buffer != null)
				{
					if (log.IsEnabled())
					{
						log.BufferRented(buffer.GetHashCode(), buffer.Length, Id, _buckets[i].Id);
					}
					return buffer;
				}
			}
			while (++i < _buckets.Length && i != index + MaxBucketsToTry);

			// The pool was exhausted for this buffer size.  Allocate a new buffer with a size corresponding
			// to the appropriate bucket.
			buffer = new T[_buckets[index]._bufferLength];
		}
		else
		{
			// The request was for a size too large for the pool.  Allocate an array of exactly the requested length.
			// When it's returned to the pool, we'll simply throw it away.
			buffer = new T[minimumLength];
		}

		if (log.IsEnabled())
		{
			int bufferId = buffer.GetHashCode();
			log.BufferRented(bufferId, buffer.Length, Id, ArrayPoolEventSource.NoBucketId);
			log.BufferAllocated(bufferId, buffer.Length, Id, ArrayPoolEventSource.NoBucketId, index >= _buckets.Length ?
				ArrayPoolEventSource.BufferAllocatedReason.OverMaximumSize :
				ArrayPoolEventSource.BufferAllocatedReason.PoolExhausted);
		}

		return buffer;
	}

	public override void Return(T[] array, bool clearArray = false)
	{
		ArgumentNullException.ThrowIfNull(array);

		if (array.Length == 0)
		{
			// Ignore empty arrays.  When a zero-length array is rented, we return a singleton
			// rather than actually taking a buffer out of the lowest bucket.
			return;
		}

		// Determine with what bucket this array length is associated
		int bucket = Utilities.SelectBucketIndex(array.Length);

		// If we can tell that the buffer was allocated, drop it. Otherwise, check if we have space in the pool
		bool haveBucket = bucket < _buckets.Length;
		if (haveBucket)
		{
			// Clear the array if the user requests
			if (clearArray)
			{
				Array.Clear(array);
			}

			// Return the buffer to its bucket.  In the future, we might consider having Return return false
			// instead of dropping a bucket, in which case we could try to return to a lower-sized bucket,
			// just as how in Rent we allow renting from a higher-sized bucket.
			_buckets[bucket].Return(array);
		}

		// Log that the buffer was returned
		ArrayPoolEventSource log = ArrayPoolEventSource.Log;
		if (log.IsEnabled())
		{
			int bufferId = array.GetHashCode();
			log.BufferReturned(bufferId, array.Length, Id);
			if (!haveBucket)
			{
				log.BufferDropped(bufferId, array.Length, Id, ArrayPoolEventSource.NoBucketId, ArrayPoolEventSource.BufferDroppedReason.OverMaximumSize);
			}
		}
	}

	/// <summary>Provides a thread-safe bucket containing buffers that can be Rent'd and Return'd.</summary>
	private sealed class Bucket
	{
		internal readonly int _bufferLength;
		private readonly T[]?[] _buffers;
		private readonly int _poolId;

		private SpinLock _lock; // do not make this readonly; it's a mutable struct
		private int _index;

		/// <summary>
		/// Creates the pool with numberOfBuffers arrays where each buffer is of bufferLength length.
		/// </summary>
		internal Bucket(int bufferLength, int numberOfBuffers, int poolId)
		{
			_lock = new SpinLock(Debugger.IsAttached); // only enable thread tracking if debugger is attached; it adds non-trivial overheads to Enter/Exit
			_buffers = new T[numberOfBuffers][];
			_bufferLength = bufferLength;
			_poolId = poolId;
		}

		/// <summary>Gets an ID for the bucket to use with events.</summary>
		internal int Id => GetHashCode();

		/// <summary>Takes an array from the bucket.  If the bucket is empty, returns null.</summary>
		internal T[]? Rent()
		{
			T[]?[] buffers = _buffers;
			T[]? buffer = null;

			// While holding the lock, grab whatever is at the next available index and
			// update the index.  We do as little work as possible while holding the spin
			// lock to minimize contention with other threads.  The try/finally is
			// necessary to properly handle thread aborts on platforms which have them.
			bool lockTaken = false, allocateBuffer = false;
			try
			{
				_lock.Enter(ref lockTaken);

				if (_index < buffers.Length)
				{
					buffer = buffers[_index];
					buffers[_index++] = null;
					allocateBuffer = buffer == null;
				}
			}
			finally
			{
				if (lockTaken) _lock.Exit(false);
			}

			// While we were holding the lock, we grabbed whatever was at the next available index, if
			// there was one.  If we tried and if we got back null, that means we hadn't yet allocated
			// for that slot, in which case we should do so now.
			if (allocateBuffer)
			{
				buffer = new T[_bufferLength];

				ArrayPoolEventSource log = ArrayPoolEventSource.Log;
				if (log.IsEnabled())
				{
					log.BufferAllocated(buffer.GetHashCode(), _bufferLength, _poolId, Id,
						ArrayPoolEventSource.BufferAllocatedReason.Pooled);
				}
			}

			return buffer;
		}

		/// <summary>
		/// Attempts to return the buffer to the bucket.  If successful, the buffer will be stored
		/// in the bucket and true will be returned; otherwise, the buffer won't be stored, and false
		/// will be returned.
		/// </summary>
		internal void Return(T[] array)
		{
			// Check to see if the buffer is the correct size for this bucket
			if (array.Length != _bufferLength)
			{
				ThrowHelper.ThrowArgumentException_BufferNotFromPool(nameof(array));
			}

			bool returned;

			// While holding the spin lock, if there's room available in the bucket,
			// put the buffer into the next available slot.  Otherwise, we just drop it.
			// The try/finally is necessary to properly handle thread aborts on platforms
			// which have them.
			bool lockTaken = false;
			try
			{
				_lock.Enter(ref lockTaken);

				returned = _index != 0;
				if (returned)
				{
					_buffers[--_index] = array;
				}
			}
			finally
			{
				if (lockTaken) _lock.Exit(false);
			}

			if (!returned)
			{
				ArrayPoolEventSource log = ArrayPoolEventSource.Log;
				if (log.IsEnabled())
				{
					log.BufferDropped(array.GetHashCode(), _bufferLength, _poolId, Id, ArrayPoolEventSource.BufferDroppedReason.Full);
				}
			}
		}
	}
}

[EventSource(Guid = "0866B2B8-5CEF-5DB9-2612-0C0FFD814A44", Name = "System.Buffers.ArrayPoolEventSource")]
file sealed partial class ArrayPoolEventSource : EventSource
{
	private const string EventSourceSuppressMessage = "Parameters to this method are primitive and are trimmer safe";
	internal static readonly ArrayPoolEventSource Log = new ArrayPoolEventSource();

	/// <summary>Bucket ID used when renting/returning an array that's too large for a pool.</summary>
	internal const int NoBucketId = -1;

	/// <summary>The reason for a BufferAllocated event.</summary>
	internal enum BufferAllocatedReason : int
	{
		/// <summary>The pool is allocating a buffer to be pooled in a bucket.</summary>
		Pooled,
		/// <summary>The requested buffer size was too large to be pooled.</summary>
		OverMaximumSize,
		/// <summary>The pool has already allocated for pooling as many buffers of a particular size as it's allowed.</summary>
		PoolExhausted
	}

	/// <summary>The reason for a BufferDropped event.</summary>
	internal enum BufferDroppedReason : int
	{
		/// <summary>The pool is full for buffers of the specified size.</summary>
		Full,
		/// <summary>The buffer size was too large to be pooled.</summary>
		OverMaximumSize,
	}

	/// <summary>
	/// Event for when a buffer is rented.  This is invoked once for every successful call to Rent,
	/// regardless of whether a buffer is allocated or a buffer is taken from the pool.  In a
	/// perfect situation where all rented buffers are returned, we expect to see the number
	/// of BufferRented events exactly match the number of BuferReturned events, with the number
	/// of BufferAllocated events being less than or equal to those numbers (ideally significantly
	/// less than).
	/// </summary>
	[UnconditionalSuppressMessage("ReflectionAnalysis", "IL2026:UnrecognizedReflectionPattern",
			   Justification = EventSourceSuppressMessage)]
	[Event(1, Level = EventLevel.Verbose)]
	internal unsafe void BufferRented(int bufferId, int bufferSize, int poolId, int bucketId)
	{
		EventData* payload = stackalloc EventData[4];
		payload[0] = new()
		{
			Size = sizeof(int),
			DataPointer = (IntPtr)(&bufferId),
		};
		payload[1] = new()
		{
			Size = sizeof(int),
			DataPointer = (IntPtr)(&bufferSize),
		};
		payload[2] = new()
		{
			Size = sizeof(int),
			DataPointer = (IntPtr)(&poolId),
		};
		payload[3] = new()
		{
			Size = sizeof(int),
			DataPointer = (IntPtr)(&bucketId),
		};
		WriteEventCore(1, 4, payload);
	}

	/// <summary>
	/// Event for when a buffer is allocated by the pool.  In an ideal situation, the number
	/// of BufferAllocated events is significantly smaller than the number of BufferRented and
	/// BufferReturned events.
	/// </summary>
	[UnconditionalSuppressMessage("ReflectionAnalysis", "IL2026:UnrecognizedReflectionPattern",
			   Justification = EventSourceSuppressMessage)]
	[Event(2, Level = EventLevel.Informational)]
	internal unsafe void BufferAllocated(int bufferId, int bufferSize, int poolId, int bucketId, BufferAllocatedReason reason)
	{
		EventData* payload = stackalloc EventData[5];
		payload[0] = new()
		{
			Size = sizeof(int),
			DataPointer = (IntPtr)(&bufferId),
		};
		payload[1] = new()
		{
			Size = sizeof(int),
			DataPointer = (IntPtr)(&bufferSize),
		};
		payload[2] = new()
		{
			Size = sizeof(int),
			DataPointer = (IntPtr)(&poolId),
		};
		payload[3] = new()
		{
			Size = sizeof(int),
			DataPointer = (IntPtr)(&bucketId),
		};
		payload[4] = new()
		{
			Size = sizeof(BufferAllocatedReason),
			DataPointer = (IntPtr)(&reason),
		};
		WriteEventCore(2, 5, payload);
	}

	/// <summary>
	/// Event raised when a buffer is returned to the pool.  This event is raised regardless of whether
	/// the returned buffer is stored or dropped.  In an ideal situation, the number of BufferReturned
	/// events exactly matches the number of BufferRented events.
	/// </summary>
	[Event(3, Level = EventLevel.Verbose)]
	internal void BufferReturned(int bufferId, int bufferSize, int poolId) => WriteEvent(3, bufferId, bufferSize, poolId);

	/// <summary>
	/// Event raised when we attempt to free a buffer due to inactivity or memory pressure (by no longer
	/// referencing it). It is possible (although not common) this buffer could be rented as we attempt
	/// to free it. A rent event before or after this event for the same ID, is a rare, but expected case.
	/// </summary>
	[Event(4, Level = EventLevel.Informational)]
	internal void BufferTrimmed(int bufferId, int bufferSize, int poolId) => WriteEvent(4, bufferId, bufferSize, poolId);

	/// <summary>
	/// Event raised when we check to trim buffers.
	/// </summary>
	[Event(5, Level = EventLevel.Informational)]
	internal void BufferTrimPoll(int milliseconds, int pressure) => WriteEvent(5, milliseconds, pressure);

	/// <summary>
	/// Event raised when a buffer returned to the pool is dropped.
	/// </summary>
	[UnconditionalSuppressMessage("ReflectionAnalysis", "IL2026:RequiresUnreferencedCode",
			   Justification = EventSourceSuppressMessage)]
	[Event(6, Level = EventLevel.Informational)]
	internal unsafe void BufferDropped(int bufferId, int bufferSize, int poolId, int bucketId, BufferDroppedReason reason)
	{
		EventData* payload = stackalloc EventData[5];
		payload[0] = new()
		{
			Size = sizeof(int),
			DataPointer = (IntPtr)(&bufferId),
		};
		payload[1] = new()
		{
			Size = sizeof(int),
			DataPointer = (IntPtr)(&bufferSize),
		};
		payload[2] = new()
		{
			Size = sizeof(int),
			DataPointer = (IntPtr)(&poolId),
		};
		payload[3] = new()
		{
			Size = sizeof(int),
			DataPointer = (IntPtr)(&bucketId),
		};
		payload[4] = new()
		{
			Size = sizeof(BufferDroppedReason),
			DataPointer = (IntPtr)(&reason),
		};
		WriteEventCore(6, 5, payload);
	}
}

#endif
