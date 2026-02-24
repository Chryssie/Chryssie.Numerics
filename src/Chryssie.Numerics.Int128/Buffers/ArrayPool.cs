#if SUPPORTS_ARRAY_POOL
using System.Buffers;
using System.Runtime.CompilerServices;

[assembly: TypeForwardedTo(typeof(ArrayPool<>))]
#else
// https://github.com/dotnet/runtime/blob/213a41d3d95b44fc903a6f2783c58aca6d774ad5/src/libraries/System.Private.CoreLib/src/System/Buffers/ArrayPool.cs
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;

namespace System.Buffers;

/// <summary>Provides a resource pool that enables reusing instances of type T[].</summary>
/// <typeparam name="T">The type of the objects that are in the resource pool.</typeparam>
/// <remarks>Using the <see cref="ArrayPool{T}"/> class to rent and return buffers (using the <see cref="Rent(int)"/> and <see cref="Return(T[], bool)"/> methods) can improve performance in situations where arrays are created and destroyed frequently, resulting in significant memory pressure on the garbage collector.</remarks>
internal abstract partial class ArrayPool<T>
{
	/// <summary>Initializes a new instance of the <see cref="ArrayPool{T}"/> class.</summary>
	protected ArrayPool() { }

	/// <summary>Retrieves a buffer that is at least the requested length.</summary>
	/// <param name="minimumLength">The minimum length of the array.</param>
	/// <returns>An array of type T that is at least <paramref name="minimumLength"/> in length.</returns>
	/// <remarks>
	/// <para>This buffer is loaned to the caller and should be returned to the same pool using the <see cref="Return(T[], bool)"/> method, so that it can be reused in subsequent calls to the <see cref="Rent(int)"/> method. Failure to return a rented buffer is not a fatal error. However, it may lead to decreased application performance, as the pool may need to create a new buffer to replace the lost one.</para>
	/// <para>The array returned by this method may not be zero-initialized.</para>
	/// </remarks>
	public abstract T[] Rent(int minimumLength);

	/// <summary>Returns an array to the pool that was previously obtained using the <see cref="Rent(int)"/> method on the same <see cref="ArrayPool{T}"/> instance.</summary>
	/// <param name="array">A buffer to return to the pool that was previously obtained using the <see cref="Rent(int)"/> method.</param>
	/// <param name="clearArray">Indicates whether the contents of the buffer should be cleared before reuse. If <paramref name="clearArray"/> is set to <see langword="true"/>, and if the pool will store the buffer to enable subsequent reuse, the <see cref="Return(T[], bool)"/> method will clear the array of its contents so that a subsequent caller using the <see cref="Rent(int)"/> method will not see the content of the previous caller. If <paramref name="clearArray"/> is set to <see langword="false"/> or if the pool will release the buffer, the array's contents are left unchanged.</param>
	/// <remarks>
	/// <para>Once a buffer has been returned to the pool, the caller gives up all ownership of the buffer and must not use it. The reference returned from a given call to the <see cref="Rent(int)"/> method must only be returned using the <see cref="Return(T[], bool)"/> method once. The default <see cref="ArrayPool{T}"/> may hold onto the returned buffer in order to rent it again, or it may release the returned buffer if it's determined that the pool already has enough buffers stored.</para>
	/// <para>Important! Returning the same array reference twice or continuing to use the array reference after it has been returned is a high-severity security issue. These actions can lead to <see href="https://cwe.mitre.org/data/definitions/415.html">double-free</see> and <see href="https://cwe.mitre.org/data/definitions/416.html">use-after-free</see> vulnerabilities, which might result in data corruption, data leaks, and denial of service.</para>
	/// </remarks>
	public abstract void Return(T[] array, bool clearArray);
}

#endif
