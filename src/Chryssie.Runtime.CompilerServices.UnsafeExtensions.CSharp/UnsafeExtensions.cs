#pragma warning disable CS8500 // This takes the address of, gets the size of, or declares a pointer to a managed type

using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;

namespace System.Runtime.CompilerServices;

using static MethodImplOptions;
using static EditorBrowsableState;

/// <summary>Provides extensions for <see cref="Unsafe"/>.</summary>
/// <remarks>Most of these are to add overloads for the <c>ref readonly</c> signatures supported in later versions.</remarks>
internal static class UnsafeExtensions
{
	//#region Missing methods

#if NET5_0_OR_GREATER
	extension(UnsafeExtensions)
#else
	extension(Unsafe)
#endif
	{
#if NET5_0_OR_GREATER
		/// <inheritdoc cref="Unsafe.NullRef{T}"/>
		[EditorBrowsable(Never)]
#else
		/// <summary>Returns a by-ref to type <typeparamref name="T"/> that is a <see langword="null"/> reference.</summary>
#endif
		[MethodImpl(AggressiveInlining)]
		public static unsafe ref T NullRef<T>()
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
		where T : allows ref struct
#endif
#if NET5_0_OR_GREATER
			=> ref Unsafe.NullRef<T>();
#else
			=> ref Unsafe.AsRef<T>(null);
#endif
	}


//#if NET6_0_OR_GREATER
//	extension(UnsafeExtensions)
//#else
//	extension(Unsafe)
//#endif
//	{
//#if NET6_0_OR_GREATER
//		/// <inheritdoc cref="Unsafe.Add{T}(ref T, nuint)"/>
//		[EditorBrowsable(Never)]
//#else
//		/// <summary>Adds an element offset to the given managed pointer.</summary>
//		/// <typeparam name="T">The elemental type of the managed pointer.</typeparam>
//		/// <param name="source">The managed pointer to add the offset to.</param>
//		/// <param name="byteOffset">The offset to add.</param>
//		/// <returns>A new managed pointer that reflects the addition of the specified offset to the source pointer.</returns>
//		/// <remarks>
//		/// <para>The <paramref name="elementOffset"/> parameter is the number of <typeparamref name="T"/>-sized elements (not bytes) to add to the <paramref name="source"/> pointer. For example, given a source pointer ptr of type <c>ref int</c>, the call <c>Unsafe.Add&lt;int&gt;(ref ptr, (nuint)20)</c> will return a new pointer whose address points 80 bytes (= 20 elements * 4 bytes per element) before <c>ptr</c>.</para>
//		/// <para>If <paramref name="elementOffset"/> is a calculated value rather than a hardcoded literal, callers should consider the possibility of integer overflow. For example, in the call <c>Unsafe.Add&lt;int&gt;(ref ptr, a * b)</c>, the caller must ensure the intermediate value <c>a * b</c> does not overflow the bounds of <see cref="UIntPtr"/>.</para>
//		/// </remarks>
//#endif
//		[MethodImpl(AggressiveInlining)]
//		public static ref T Add<T>(ref T source, nuint elementOffset)
//#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
//			where T : allows ref struct
//#endif
//#if NET6_0_OR_GREATER
//			=> ref Unsafe.Add(ref source, elementOffset);
//#else
//			=> ref Unsafe.Add(ref source, unchecked((nint)elementOffset));
//#endif
//	}

//#if NET6_0_OR_GREATER
//	extension(UnsafeExtensions)
//#else
//	extension(Unsafe)
//#endif
//	{
//#if NET6_0_OR_GREATER
//		/// <inheritdoc cref="Unsafe.SubtractByteOffset{T}(ref T, nuint)"/>
//		[EditorBrowsable(Never)]
//#else
//		/// <summary>Subtracts an element offset from the given managed pointer.</summary>
//		/// <typeparam name="T">The elemental type of the managed pointer.</typeparam>
//		/// <param name="source">The managed pointer to subtract the offset from.</param>
//		/// <param name="byteOffset">The offset to subtract.</param>
//		/// <returns>A new managed pointer that reflects the subtraction of the specified offset from the source pointer.</returns>
//		/// <remarks>
//		/// <para>The <paramref name="elementOffset"/> parameter is the number of <typeparamref name="T"/>-sized elements (not bytes) to subtract from the <paramref name="source"/> pointer. For example, given a source pointer ptr of type <c>ref int</c>, the call <c>Unsafe.Subtract&lt;int&gt;(ref ptr, (nuint)20)</c> will return a new pointer whose address points 80 bytes (= 20 elements * 4 bytes per element) before <c>ptr</c>.</para>
//		/// <para>If <paramref name="elementOffset"/> is a calculated value rather than a hardcoded literal, callers should consider the possibility of integer overflow. For example, in the call <c>Unsafe.Subtract&lt;int&gt;(ref ptr, a * b)</c>, the caller must ensure the intermediate value <c>a * b</c> does not overflow the bounds of <see cref="UIntPtr"/>.</para>
//		/// </remarks>
//#endif
//		[MethodImpl(AggressiveInlining)]
//		public static ref T Subtract<T>(ref T source, nuint elementOffset)
//#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
//			where T : allows ref struct
//#endif
//#if NET6_0_OR_GREATER
//			=> ref Unsafe.Subtract(ref source, elementOffset);
//#else
//			=> ref Unsafe.Subtract(ref source, unchecked((nint)elementOffset));
//#endif
//	}

//#if NET6_0_OR_GREATER
//	extension(UnsafeExtensions)
//#else
//	extension(Unsafe)
//#endif
//	{
//#if NET6_0_OR_GREATER
//		/// <inheritdoc cref="Unsafe.AddByteOffset{T}(ref T, nuint)"/>
//		[EditorBrowsable(Never)]
//#else
//		/// <summary>Adds a byte offset to the given managed pointer.</summary>
//		/// <typeparam name="T">The elemental type of the managed pointer.</typeparam>
//		/// <param name="source">The managed pointer to add the offset to.</param>
//		/// <param name="byteOffset">The offset to add.</param>
//		/// <returns>A new managed pointer that reflects the addition of the specified byte offset to the source pointer.</returns>
//		/// <remarks>
//		/// <para>The <paramref name="byteOffset"/> parameter is the number of bytes to add to the <paramref name="source"/> pointer. For example, given a source pointer ptr of type <c>ref int</c>, the call <c>Unsafe.AddByteOffset&lt;int&gt;(ref ptr, (nuint)20)</c> will return a new pointer whose address points 20 bytes beyond <c>ptr</c>.</para>
//		/// <para>If <paramref name="byteOffset"/> is a calculated value rather than a hardcoded literal, callers should consider the possibility of integer overflow. For example, in the call <c>Unsafe.AddByteOffset&lt;int&gt;(ref ptr, a * b)</c>, the caller must ensure the intermediate value <c>a * b</c> does not overflow the bounds of <see cref="UIntPtr"/>.</para>
//		/// </remarks>
//#endif
//		[MethodImpl(AggressiveInlining)]
//		public static ref T AddByteOffset<T>(ref T source, nuint byteOffset)
//#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
//			where T : allows ref struct
//#endif
//#if NET6_0_OR_GREATER
//			=> ref Unsafe.AddByteOffset(ref source, byteOffset);
//#else
//			=> ref Unsafe.AddByteOffset(ref source, unchecked((nint)byteOffset));
//#endif
//	}

//#if NET6_0_OR_GREATER
//	extension(UnsafeExtensions)
//#else
//	extension(Unsafe)
//#endif
//	{
//#if NET6_0_OR_GREATER
//		/// <inheritdoc cref="Unsafe.SubtractByteOffset{T}(ref T, nuint)"/>
//		[EditorBrowsable(Never)]
//#else
//		/// <summary>Subtracts a byte offset to the given managed pointer.</summary>
//		/// <typeparam name="T">The elemental type of the managed pointer.</typeparam>
//		/// <param name="source">The managed pointer to subtract the offset from.</param>
//		/// <param name="byteOffset">The offset to subtract.</param>
//		/// <returns>A new managed pointer that reflects the subtraction of the specified byte offset from the source pointer.</returns>
//		/// <remarks>
//		/// <para>The <paramref name="byteOffset"/> parameter is the number of bytes to remove from the <paramref name="source"/> pointer. For example, given a source pointer ptr of type <c>ref int</c>, the call <c>Unsafe.SubtractByteOffset&lt;int&gt;(ref ptr, (nuint)20)</c> will return a new pointer whose address points 20 bytes before <c>ptr</c>.</para>
//		/// <para>If <paramref name="byteOffset"/> is a calculated value rather than a hardcoded literal, callers should consider the possibility of integer overflow. For example, in the call <c>Unsafe.SubtractByteOffset&lt;int&gt;(ref ptr, a * b)</c>, the caller must ensure the intermediate value <c>a * b</c> does not overflow the bounds of <see cref="UIntPtr"/>.</para>
//		/// </remarks>
//#endif
//		[MethodImpl(AggressiveInlining)]
//		public static ref T SubtractByteOffset<T>(ref T source, nuint byteOffset)
//#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
//			where T : allows ref struct
//#endif
//#if NET6_0_OR_GREATER
//			=> ref Unsafe.SubtractByteOffset(ref source, byteOffset);
//#else
//			=> ref Unsafe.SubtractByteOffset(ref source, unchecked((nint)byteOffset));
//#endif
//	}


//#if NET9_0_OR_GREATER
//	extension(UnsafeExtensions)
//#else
//	extension(Unsafe)
//#endif
//	{
//#if NET9_0_OR_GREATER
//		/// <inheritdoc cref="Unsafe.BitCast{TFrom, TTo}(TFrom)"/>
//		[EditorBrowsable(Never)]
//#else
//		/// <summary>Reinterprets the given value of type <typeparamref name="TFrom" /> as a value of type <typeparamref name="TTo" />.</summary>
//		/// <exception cref="NotSupportedException">The sizes of <typeparamref name="TFrom" /> and <typeparamref name="TTo" /> are not the same
//		/// or the type parameters are not <see langword="struct"/>s.</exception>
//#endif
//		[MethodImpl(AggressiveInlining)]
//		public static
//#if !NET9_0_OR_GREATER
//			unsafe
//#endif
//			TTo BitCast<TFrom, TTo>(TFrom source)
//#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
//				where TFrom : allows ref struct
//				where TTo : allows ref struct
//#endif
//#if NET9_0_OR_GREATER
//			=> Unsafe.BitCast<TFrom, TTo>(source);
//#else
//		{
//			if (sizeof(TFrom) != sizeof(TTo) || !typeof(TFrom).IsValueType || !typeof(TTo).IsValueType)
//				throw new NotSupportedException();

//			return Unsafe.As<TFrom, TTo>(ref source);
//		}
//#endif
//	}

//#if NET5_0_OR_GREATER
//	extension(UnsafeExtensions)
//#else
//	extension(Unsafe)
//#endif
//	{
//#if NET5_0_OR_GREATER
//		// ref readonly xmldoc
//		[EditorBrowsable(Never)]
//#else
//		// ref xmldoc
//#endif
//		[MethodImpl(AggressiveInlining)]
//		public static
//#if !NET8_0_OR_GREATER
//			unsafe
//#endif
//			void SkipInit<T>(out T value)
//#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
//			where T : allows ref struct
//#endif
//#if NET5_0_OR_GREATER
//			=> Unsafe.SkipInit(out value);
//#else
//		{
//			// TODO: Need to check if this just compiles into a ret or if it's likely to break.
//#pragma warning disable CS0642 // Possible mistaken empty statement
//			fixed (void* p = &value) ;
//#pragma warning restore CS0642 // Possible mistaken empty statement
//		}
//#endif
//	}

//	#endregion

//	#region `ref readonly` overloads

//#if NET10_0_OR_GREATER
//	extension(UnsafeExtensions)
//#else
//	extension(Unsafe)
//#endif
//	{
//#if NET10_0_OR_GREATER
//		/// <inheritdoc cref="Unsafe.AsPointer{T}(ref readonly T)"/>
//		[EditorBrowsable(Never)]
//#else
//		/// <inheritdoc cref="Unsafe.AsPointer{T}(ref T)"/>
//#endif
//		[MethodImpl(AggressiveInlining)]
//		public static unsafe void* AsPointer<T>(ref readonly T value)
//#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
//		where T : allows ref struct
//#endif
//#if NET10_0_OR_GREATER
//		=> Unsafe.AsPointer(in value);
//#else
//		=> Unsafe.AsPointer(ref Unsafe.AsRef(in value));
//#endif
//	}

//#if NET8_0_OR_GREATER
//	extension(UnsafeExtensions)
//#else
//	extension(Unsafe)
//#endif
//	{
//#if NET8_0_OR_GREATER
//		/// <inheritdoc cref="Unsafe.ByteOffset{T}(ref readonly T, ref readonly T)"/>
//		[EditorBrowsable(Never)]
//#elif NET5_0_OR_GREATER
//		/// <inheritdoc cref="Unsafe.ByteOffset{T}(ref T, ref T)"/>
//#else
//		/// <summary>Determines if a given managed pointer to a value of type <typeparamref name="T"/> is a null reference.</summary>
//		/// <typeparam name="T">The elemental type of the managed pointer.</typeparam>
//		/// <param name="source">The managed pointer to check.</param>
//		/// <returns><see langword="true"/> if <paramref name="source"/> is a null reference; otherwise, <see langword="false"/>.</returns>
//		/// <remarks>This check is conceptually similar to <c>(void*)(&amp;source) == nullptr</c>.</remarks>
//#endif
//		[MethodImpl(AggressiveInlining)]
//		public static bool IsNullRef<T>(ref readonly T source)
//#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
//			where T : allows ref struct
//#endif
//#if NET8_0_OR_GREATER
//			=> Unsafe.IsNullRef(in source);
//#elif NET5_0_OR_GREATER
//			=> Unsafe.IsNullRef(ref Unsafe.AsRef(in source));
//#else
//			=> Unsafe.AreSame(in source, in Unsafe.NullRef<T>());
//#endif
//	}


//#if NET8_0_OR_GREATER
//	extension(UnsafeExtensions)
//#else
//	extension(Unsafe)
//#endif
//	{
//#if NET8_0_OR_GREATER
//		/// <inheritdoc cref="Unsafe.ByteOffset{T}(ref readonly T, ref readonly T)"/>
//		[EditorBrowsable(Never)]
//#else
//		/// <inheritdoc cref="Unsafe.ByteOffset{T}(ref T, ref T)"/>
//#endif
//		[MethodImpl(AggressiveInlining)]
//		public static IntPtr ByteOffset<T>([AllowNull] ref readonly T origin, [AllowNull] ref readonly T target)
//#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
//			where T : allows ref struct
//#endif
//#if NET8_0_OR_GREATER
//			=> Unsafe.ByteOffset(in origin, in target);
//#else
//			=> Unsafe.ByteOffset(ref Unsafe.AsRef(in origin), ref Unsafe.AsRef(in target));
//#endif
//	}


//#if NET8_0_OR_GREATER
//	extension(UnsafeExtensions)
//#else
//	extension(Unsafe)
//#endif
//	{
//#if NET8_0_OR_GREATER
//		/// <inheritdoc cref="Unsafe.ReadUnaligned{T}(ref readonly byte)"/>
//		[EditorBrowsable(Never)]
//#else
//		/// <inheritdoc cref="Unsafe.ReadUnaligned{T}(ref byte)"/>
//#endif
//		[MethodImpl(AggressiveInlining)]
//		public static T ReadUnaligned<T>(ref readonly byte source)
//#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
//			where T : allows ref struct
//#endif
//#if NET8_0_OR_GREATER
//			=> Unsafe.ReadUnaligned<T>(in source);
//#else
//			=> Unsafe.ReadUnaligned<T>(ref Unsafe.AsRef(in source));
//#endif
//	}

//#if NET8_0_OR_GREATER
//	extension(UnsafeExtensions)
//#else
//	extension(Unsafe)
//#endif
//	{
//#if NET8_0_OR_GREATER
//		/// <inheritdoc cref="Unsafe.AreSame{T}(ref readonly T, ref readonly T)"/>
//		[EditorBrowsable(Never)]
//#else
//		/// <inheritdoc cref="Unsafe.AreSame{T}(ref T, ref T)"/>
//#endif
//		[MethodImpl(AggressiveInlining)]
//		public static bool AreSame<T>([AllowNull] ref readonly T left, [AllowNull] ref readonly T right)
//#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
//			where T : allows ref struct
//#endif
//#if NET8_0_OR_GREATER
//			=> Unsafe.AreSame(in left, in right);
//#else
//			=> Unsafe.AreSame(ref Unsafe.AsRef(in left), ref Unsafe.AsRef(in right));
//#endif
//	}

//#if NET8_0_OR_GREATER
//	extension(UnsafeExtensions)
//#else
//	extension(Unsafe)
//#endif
//	{
//#if NET8_0_OR_GREATER
//		/// <inheritdoc cref="Unsafe.IsAddressGreaterThan{T}(ref readonly T, ref readonly T)"/>
//		[EditorBrowsable(Never)]
//#else
//		/// <inheritdoc cref="Unsafe.IsAddressGreaterThan{T}(ref T, ref T)"/>
//#endif
//		[MethodImpl(AggressiveInlining)]
//		public static bool IsAddressGreaterThan<T>([AllowNull] ref readonly T left, [AllowNull] ref readonly T right)
//#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
//			where T : allows ref struct
//#endif
//#if NET8_0_OR_GREATER
//			=> Unsafe.IsAddressGreaterThan(in left, in right);
//#else
//			=> Unsafe.IsAddressGreaterThan(ref Unsafe.AsRef(in left), ref Unsafe.AsRef(in right));
//#endif
//	}

//#if NET8_0_OR_GREATER
//	extension(UnsafeExtensions)
//#else
//	extension(Unsafe)
//#endif
//	{
//#if NET8_0_OR_GREATER
//		/// <inheritdoc cref="Unsafe.IsAddressLessThan{T}(ref readonly T, ref readonly T)"/>
//		[EditorBrowsable(Never)]
//#else
//		/// <inheritdoc cref="Unsafe.IsAddressLessThan{T}(ref T, ref T)"/>
//#endif
//		[MethodImpl(AggressiveInlining)]
//		public static bool IsAddressLessThan<T>([AllowNull] ref readonly T left, [AllowNull] ref readonly T right)
//#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
//			where T : allows ref struct
//#endif
//#if NET8_0_OR_GREATER
//			=> Unsafe.IsAddressLessThan(in left, in right);
//#else
//			=> Unsafe.IsAddressLessThan(ref Unsafe.AsRef(in left), ref Unsafe.AsRef(in right));
//#endif
//	}

//#if NET8_0_OR_GREATER
//	extension(UnsafeExtensions)
//#else
//	extension(Unsafe)
//#endif
//	{
//#if NET8_0_OR_GREATER
//		/// <inheritdoc cref="Unsafe.CopyBlock(ref byte, ref readonly byte, uint)"/>
//		[EditorBrowsable(Never)]
//#else
//		/// <inheritdoc cref="Unsafe.CopyBlock(ref byte, ref byte, uint)"/>
//#endif
//		[MethodImpl(AggressiveInlining)]
//		public static void CopyBlock(ref byte destination, ref readonly byte source, uint byteCount)
//#if NET8_0_OR_GREATER
//			=> Unsafe.CopyBlock(ref destination, in source, byteCount);
//#else
//			=> Unsafe.CopyBlock(ref destination, ref Unsafe.AsRef(in source), byteCount);
//#endif
//	}

//#if NET8_0_OR_GREATER
//	extension(UnsafeExtensions)
//#else
//	extension(Unsafe)
//#endif
//	{
//#if NET8_0_OR_GREATER
//		/// <inheritdoc cref="Unsafe.CopyBlockUnaligned(ref byte, ref readonly byte, uint)"/>
//		[EditorBrowsable(Never)]
//#else
//		/// <inheritdoc cref="Unsafe.CopyBlockUnaligned(ref byte, ref byte, uint)"/>
//#endif
//		[MethodImpl(AggressiveInlining)]
//		public static void CopyBlockUnaligned(ref byte destination, ref readonly byte source, uint byteCount)
//#if NET8_0_OR_GREATER
//			=> Unsafe.CopyBlockUnaligned(ref destination, in source, byteCount);
//#else
//			=> Unsafe.CopyBlockUnaligned(ref destination, ref Unsafe.AsRef(in source), byteCount);
//#endif
//	}

//#endregion
}

//internal static class UnsafeExtensions2
//{
//	/// <summary>Adds new overloads for <c>ref readonly</c> signatures that change the return from a <c>ref</c> to <c>ref readonly</c>.</summary>
//	/// <param name=""></param>
//#if NET6_0_OR_GREATER
//	extension(UnsafeExtensions2)
//#else
//	extension(Unsafe)
//#endif
//	{
//		/// <inheritdoc cref="Unsafe.Add{T}(ref T, nuint)"/>
//		[MethodImpl(AggressiveInlining)]
//		public static ref T Add<T>(ref T source, uint elementOffset)
//#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
//			where T : allows ref struct
//#endif
//			=> ref Unsafe.Add(ref source,
//#if NET6_0_OR_GREATER
//				elementOffset
//#else
//				unchecked((nint)(nuint)elementOffset)
//#endif
//			);

//		/// <inheritdoc cref="Unsafe.AddByteOffset{T}(ref T, nuint)"/>
//		[MethodImpl(AggressiveInlining)]
//		public static ref T AddByteOffset<T>(ref T source, uint byteOffset)
//#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
//			where T : allows ref struct
//#endif
//			=> ref Unsafe.AddByteOffset(ref source,
//#if NET6_0_OR_GREATER
//				byteOffset
//#else
//				unchecked((nint)(nuint)byteOffset)
//#endif
//			);

//		/// <inheritdoc cref="Unsafe.Subtract{T}(ref T, nuint)"/>
//		[MethodImpl(AggressiveInlining)]
//		public static ref T Subtract<T>(ref T source, uint elementOffset)
//#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
//			where T : allows ref struct
//#endif
//			=> ref Unsafe.Subtract(ref source,
//#if NET6_0_OR_GREATER
//				elementOffset
//#else
//				unchecked((nint)(nuint)elementOffset)
//#endif
//			);

//		/// <inheritdoc cref="Unsafe.SubtractByteOffset{T}(ref T, nuint)"/>
//		[MethodImpl(AggressiveInlining)]
//		public static ref T SubtractByteOffset<T>(ref T source, uint byteOffset)
//#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
//			where T : allows ref struct
//#endif
//			=> ref Unsafe.SubtractByteOffset(ref source,
//#if NET6_0_OR_GREATER
//				byteOffset
//#else
//				unchecked((nint)(nuint)byteOffset)
//#endif
//			);
//	}
//}

//internal static class UnsafeExtensions3
//{
//	extension(Unsafe)
//	{
//		[MethodImpl(AggressiveInlining)]
//		public static unsafe ref T AsRef<T>(T* source)
//#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
//			where T : allows ref struct
//#endif
//			=> ref Unsafe.AsRef<T>(source);

//		[MethodImpl(AggressiveInlining)]
//		public static unsafe void* Add<T>(void* source, nint elementOffset) => unchecked((byte*)source + (elementOffset * (nint)(nuint)(uint)sizeof(T)));
//		[MethodImpl(AggressiveInlining)]
//		public static unsafe void* Add<T>(void* source, nuint elementOffset) => unchecked((byte*)source + (elementOffset * (uint)sizeof(T)));
//		[MethodImpl(AggressiveInlining)]
//		public static unsafe void* Subtract<T>(void* source, nint elementOffset) => unchecked((byte*)source - (elementOffset * (nint)(nuint)(uint)sizeof(T)));
//		[MethodImpl(AggressiveInlining)]
//		public static unsafe void* Subtract<T>(void* source, nuint elementOffset) => unchecked((byte*)source - (elementOffset * (uint)sizeof(T)));

//		[MethodImpl(AggressiveInlining)]
//		public static unsafe void* AddByteOffset(void* source, nint byteOffset) => unchecked((byte*)source + byteOffset);
//		[MethodImpl(AggressiveInlining)]
//		public static unsafe void* SubtractByteOffset(void* source, nint byteOffset) => unchecked((byte*)source - byteOffset);
//		[MethodImpl(AggressiveInlining)]
//		public static unsafe void* AddByteOffset(void* source, nuint byteOffset) => unchecked((byte*)source + byteOffset);
//		[MethodImpl(AggressiveInlining)]
//		public static unsafe void* SubtractByteOffset(void* source, nuint byteOffset) => unchecked((byte*)source - byteOffset);
//	}
//	/// <summary>Adds new overloads for <c>ref readonly</c> signatures that change the return from a <c>ref</c> to <c>ref readonly</c>.</summary>
//	/// <param name=""></param>
//#if NET6_0_OR_GREATER
//	extension(UnsafeExtensions3)
//#else
//	extension(Unsafe)
//#endif
//	{
//		/// <inheritdoc cref="Unsafe.Add{T}(ref T, nuint)"/>
//		[MethodImpl(AggressiveInlining)]
//		public static ref readonly T Add<T>(ref readonly T source, uint elementOffset)
//#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
//			where T : allows ref struct
//#endif
//			=> ref Unsafe.Add(ref Unsafe.AsRef(in source),
//#if NET6_0_OR_GREATER
//				elementOffset
//#else
//				unchecked((nint)(nuint)elementOffset)
//#endif
//			);

//		/// <inheritdoc cref="Unsafe.AddByteOffset{T}(ref T, nuint)"/>
//		[MethodImpl(AggressiveInlining)]
//		public static ref readonly T AddByteOffset<T>(ref readonly T source, uint byteOffset)
//#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
//			where T : allows ref struct
//#endif
//			=> ref Unsafe.AddByteOffset(ref Unsafe.AsRef(in source),
//#if NET6_0_OR_GREATER
//				byteOffset
//#else
//				unchecked((nint)(nuint)byteOffset)
//#endif
//			);
//		/// <inheritdoc cref="Unsafe.Subtract{T}(ref readonly T, nuint)"/>
//		[MethodImpl(AggressiveInlining)]
//		public static ref readonly T Subtract<T>(ref readonly T source, uint elementOffset)
//#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
//			where T : allows ref struct
//#endif
//			=> ref Unsafe.Subtract(ref Unsafe.AsRef(in source),
//#if NET6_0_OR_GREATER
//				elementOffset
//#else
//				unchecked((nint)(nuint)elementOffset)
//#endif
//			);

//		/// <inheritdoc cref="Unsafe.SubtractByteOffset{T}(ref T, nuint)"/>
//		[MethodImpl(AggressiveInlining)]
//		public static ref readonly T SubtractByteOffset<T>(ref readonly T source, uint byteOffset)
//#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
//			where T : allows ref struct
//#endif
//			=> ref Unsafe.SubtractByteOffset(ref Unsafe.AsRef(in source),
//#if NET6_0_OR_GREATER
//				byteOffset
//#else
//				unchecked((nint)(nuint)byteOffset)
//#endif
//			);
//	}

//	/// <summary>Adds new overloads for <c>ref readonly</c> signatures that change the return from a <c>ref</c> to <c>ref readonly</c>.</summary>
//	/// <param name=""></param>
//	extension(Unsafe)
//	{
//		/// <inheritdoc cref="Unsafe.Add{T}(ref T, int)"/>
//		[MethodImpl(AggressiveInlining)]
//		public static ref readonly T Add<T>(ref readonly T source, int elementOffset)
//#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
//			where T : allows ref struct
//#endif
//			=> ref Unsafe.Add(ref Unsafe.AsRef(in source), elementOffset);
//		/// <inheritdoc cref="Unsafe.Add{T}(ref T, IntPtr)"/>
//		[MethodImpl(AggressiveInlining)]
//		public static ref readonly T Add<T>(ref readonly T source, IntPtr elementOffset)
//#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
//			where T : allows ref struct
//#endif
//			=> ref Unsafe.Add(ref Unsafe.AsRef(in source), elementOffset);
//		/// <inheritdoc cref="Unsafe.Add{T}(ref T, nuint)"/>
//		[MethodImpl(AggressiveInlining)]
//		public static ref readonly T Add<T>(ref readonly T source, nuint elementOffset)
//#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
//			where T : allows ref struct
//#endif
//			=> ref Unsafe.Add(ref Unsafe.AsRef(in source), elementOffset);

//		/// <inheritdoc cref="Unsafe.AddByteOffset{T}(ref T, IntPtr)"/>
//		[MethodImpl(AggressiveInlining)]
//		public static ref readonly T AddByteOffset<T>(ref readonly T source, IntPtr byteOffset)
//#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
//			where T : allows ref struct
//#endif
//			=> ref Unsafe.AddByteOffset(ref Unsafe.AsRef(in source), byteOffset);

//		/// <inheritdoc cref="Unsafe.AddByteOffset{T}(ref T, nuint)"/>
//		[MethodImpl(AggressiveInlining)]
//		public static ref readonly T AddByteOffset<T>(ref readonly T source, nuint byteOffset)
//#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
//			where T : allows ref struct
//#endif
//			=> ref Unsafe.AddByteOffset(ref Unsafe.AsRef(in source), byteOffset);

//		/// <inheritdoc cref="Unsafe.Subtract{T}(ref T, int)"/>
//		[MethodImpl(AggressiveInlining)]
//		public static ref readonly T Subtract<T>(ref readonly T source, int elementOffset)
//#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
//			where T : allows ref struct
//#endif
//			=> ref Unsafe.Subtract(ref Unsafe.AsRef(in source), elementOffset);
//		/// <inheritdoc cref="Unsafe.Subtract{T}(ref T, IntPtr)"/>
//		[MethodImpl(AggressiveInlining)]
//		public static ref readonly T Subtract<T>(ref readonly T source, IntPtr elementOffset)
//#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
//			where T : allows ref struct
//#endif
//			=> ref Unsafe.Subtract(ref Unsafe.AsRef(in source), elementOffset);
//		/// <inheritdoc cref="Unsafe.Subtract{T}(ref T, nuint)"/>
//		[MethodImpl(AggressiveInlining)]
//		public static ref readonly T Subtract<T>(ref readonly T source, nuint elementOffset)
//#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
//			where T : allows ref struct
//#endif
//			=> ref Unsafe.Subtract(ref Unsafe.AsRef(in source), elementOffset);

//		/// <inheritdoc cref="Unsafe.SubtractByteOffset{T}(ref T, IntPtr)"/>
//		[MethodImpl(AggressiveInlining)]
//		public static ref readonly T SubtractByteOffset<T>(ref readonly T source, IntPtr byteOffset)
//#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
//			where T : allows ref struct
//#endif
//			=> ref Unsafe.SubtractByteOffset(ref Unsafe.AsRef(in source), byteOffset);

//		/// <inheritdoc cref="Unsafe.SubtractByteOffset{T}(ref T, nuint)"/>
//		[MethodImpl(AggressiveInlining)]
//		public static ref readonly T SubtractByteOffset<T>(ref readonly T source, nuint byteOffset)
//#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
//			where T : allows ref struct
//#endif
//			=> ref Unsafe.SubtractByteOffset(ref Unsafe.AsRef(in source), byteOffset);

//		/// <inheritdoc cref="Unsafe.As{TFrom, TTo}(ref TFrom)"/>
//		[MethodImpl(AggressiveInlining)]
//		public static ref readonly TTo As<TFrom, TTo>(ref readonly TFrom source)
//#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
//			where TFrom : allows ref struct
//			where TTo : allows ref struct
//#endif
//			=> ref Unsafe.As<TFrom, TTo>(ref Unsafe.AsRef(in source));
//	}
//}
