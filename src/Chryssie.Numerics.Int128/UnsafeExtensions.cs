#pragma warning disable CS8500 // This takes the address of, gets the size of, or declares a pointer to a managed type

using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System;

/// <summary>Provides extensions for <see cref="Unsafe"/>.</summary>
/// <remarks>Most of these are to add overloads for the <c>ref readonly</c> signatures supported in later versions.</remarks>
internal static class UnsafeExtensions
{
	/// <summary>Adds polyfills for missing methods.</summary>
	extension(Unsafe)
	{
		/// <inheritdoc cref="Unsafe.AddByteOffset{T}(ref T, nuint)"/>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref T AddByteOffset<T>(ref T source, nuint byteOffset)
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
			where T : allows ref struct
#endif
#if NET6_0_OR_GREATER
			=> ref Unsafe.AddByteOffset(ref source, byteOffset);
#else
			=> ref Unsafe.AddByteOffset(ref source, unchecked((nint)byteOffset));
#endif
		/// <inheritdoc cref="Unsafe.SubtractByteOffset{T}(ref T, nuint)"/>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref T SubtractByteOffset<T>(ref T source, nuint byteOffset)
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
			where T : allows ref struct
#endif
#if NET6_0_OR_GREATER
			=> ref Unsafe.SubtractByteOffset(ref source, byteOffset);
#else
			=> ref Unsafe.SubtractByteOffset(ref source, unchecked((nint)byteOffset));
#endif

#if NET8_0_OR_GREATER
		/// <inheritdoc cref="Unsafe.BitCast{TFrom, TTo}(TFrom)"/>
#else
		/// <summary>Reinterprets the given value of type <typeparamref name="TFrom" /> as a value of type <typeparamref name="TTo" />.</summary>
		/// <exception cref="NotSupportedException">The sizes of <typeparamref name="TFrom" /> and <typeparamref name="TTo" /> are not the same
		/// or the type parameters are not <see langword="struct"/>s.</exception>
#endif
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static
#if !NET8_0_OR_GREATER
			unsafe
#endif
			TTo BitCast<TFrom, TTo>(TFrom source)
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
			where TFrom : allows ref struct
			where TTo : allows ref struct
#endif
#if NET8_0_OR_GREATER
			=> Unsafe.BitCast<TFrom, TTo>(source);
#else
		{
			if (sizeof(TFrom) != sizeof(TTo) || !typeof(TFrom).IsValueType || !typeof(TTo).IsValueType)
				ThrowHelper.ThrowNotSupportedException();

			return Unsafe.As<TFrom, TTo>(ref source);
		}
#endif

		public static
#if !NET8_0_OR_GREATER
			unsafe
#endif
			void SkipInit<T>(out T value)
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
			where T : allows ref struct
#endif
#if NET5_0_OR_GREATER
			=> Unsafe.SkipInit(out value);
#else
		{
			// TODO: Need to check if this just compiles into a ret or if it's likely to break.
#pragma warning disable CS0642 // Possible mistaken empty statement
			fixed (void* p = &value) ;
#pragma warning restore CS0642 // Possible mistaken empty statement
		}
#endif
	}

	/// <summary>Adds polyfill overloads for the <c>ref readonly</c> signatures.</summary>
	extension(Unsafe)
	{
#if NET8_0_OR_GREATER
		/// <inheritdoc cref="Unsafe.IsNullRef{T}(ref readonly T)"/>
		[EditorBrowsable(EditorBrowsableState.Never)]
#else
		/// <inheritdoc cref="Unsafe.IsNullRef{T}(ref T)"/>
#endif
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsNullRef<T>(ref readonly T source)
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
			where T : allows ref struct
#endif
#if NET8_0_OR_GREATER
			=> Unsafe.IsNullRef(in source);
#else
			=> Unsafe.IsNullRef(ref Unsafe.AsRef(in source));
#endif

#if NET8_0_OR_GREATER
		/// <inheritdoc cref="Unsafe.ByteOffset{T}(ref readonly T, ref readonly T)"/>
		[EditorBrowsable(EditorBrowsableState.Never)]
#else
		/// <inheritdoc cref="Unsafe.ByteOffset{T}(ref T, ref T)"/>
#endif
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static IntPtr ByteOffset<T>([AllowNull] ref readonly T origin, [AllowNull] ref readonly T target)
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
			where T : allows ref struct
#endif
#if NET8_0_OR_GREATER
			=> Unsafe.ByteOffset(in origin, in target);
#else
			=> Unsafe.ByteOffset(ref Unsafe.AsRef(in origin), ref Unsafe.AsRef(in target));
#endif

#if NET8_0_OR_GREATER
		/// <inheritdoc cref="Unsafe.ReadUnaligned{T}(ref readonly byte)"/>
		[EditorBrowsable(EditorBrowsableState.Never)]
#else
		/// <inheritdoc cref="Unsafe.ReadUnaligned{T}(ref byte)"/>
#endif
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static T ReadUnaligned<T>(ref readonly byte source)
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
			where T : allows ref struct
#endif
#if NET8_0_OR_GREATER
			=> Unsafe.ReadUnaligned<T>(in source);
#else
			=> Unsafe.ReadUnaligned<T>(ref Unsafe.AsRef(in source));
#endif

#if NET8_0_OR_GREATER
		/// <inheritdoc cref="Unsafe.AreSame{T}(ref readonly T, ref readonly T)"/>
		[EditorBrowsable(EditorBrowsableState.Never)]
#else
		/// <inheritdoc cref="Unsafe.AreSame{T}(ref T, ref T)"/>
#endif
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool AreSame<T>([AllowNull] ref readonly T left, [AllowNull] ref readonly T right)
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
			where T : allows ref struct
#endif
#if NET8_0_OR_GREATER
			=> Unsafe.AreSame(in left, in right);
#else
			=> Unsafe.AreSame(ref Unsafe.AsRef(in left), ref Unsafe.AsRef(in right));
#endif

#if NET8_0_OR_GREATER
		/// <inheritdoc cref="Unsafe.IsAddressGreaterThan{T}(ref readonly T, ref readonly T)"/>
		[EditorBrowsable(EditorBrowsableState.Never)]
#else
		/// <inheritdoc cref="Unsafe.IsAddressGreaterThan{T}(ref T, ref T)"/>
#endif
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsAddressGreaterThan<T>([AllowNull] ref readonly T left, [AllowNull] ref readonly T right)
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
			where T : allows ref struct
#endif
#if NET8_0_OR_GREATER
			=> Unsafe.IsAddressGreaterThan(in left, in right);
#else
			=> Unsafe.IsAddressGreaterThan(ref Unsafe.AsRef(in left), ref Unsafe.AsRef(in right));
#endif

#if NET8_0_OR_GREATER
		/// <inheritdoc cref="Unsafe.IsAddressLessThan{T}(ref readonly T, ref readonly T)"/>
		[EditorBrowsable(EditorBrowsableState.Never)]
#else
		/// <inheritdoc cref="Unsafe.IsAddressLessThan{T}(ref T, ref T)"/>
#endif
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsAddressLessThan<T>([AllowNull] ref readonly T left, [AllowNull] ref readonly T right)
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
			where T : allows ref struct
#endif
#if NET8_0_OR_GREATER
			=> Unsafe.IsAddressLessThan(in left, in right);
#else
			=> Unsafe.IsAddressLessThan(ref Unsafe.AsRef(in left), ref Unsafe.AsRef(in right));
#endif

#if NET8_0_OR_GREATER
		/// <inheritdoc cref="Unsafe.CopyBlock(ref byte, ref readonly byte, uint)"/>
		[EditorBrowsable(EditorBrowsableState.Never)]
#else
		/// <inheritdoc cref="Unsafe.CopyBlock(ref byte, ref byte, uint)"/>
#endif
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void CopyBlock(ref byte destination, ref readonly byte source, uint byteCount)
#if NET8_0_OR_GREATER
			=> Unsafe.CopyBlock(ref destination, in source, byteCount);
#else
			=> Unsafe.CopyBlock(ref destination, ref Unsafe.AsRef(in source), byteCount);
#endif

#if NET8_0_OR_GREATER
		/// <inheritdoc cref="Unsafe.CopyBlockUnaligned(ref byte, ref readonly byte, uint)"/>
		[EditorBrowsable(EditorBrowsableState.Never)]
#else
		/// <inheritdoc cref="Unsafe.CopyBlockUnaligned(ref byte, ref byte, uint)"/>
#endif
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void CopyBlockUnaligned(ref byte destination, ref readonly byte source, uint byteCount)
#if NET8_0_OR_GREATER
			=> Unsafe.CopyBlockUnaligned(ref destination, in source, byteCount);
#else
			=> Unsafe.CopyBlockUnaligned(ref destination, ref Unsafe.AsRef(in source), byteCount);
#endif

	}
}

internal static class UnsafeExtensions2
{
	/// <summary>Adds new overloads for <c>ref readonly</c> signatures that change the return from a <c>ref</c> to <c>ref readonly</c>.</summary>
	/// <param name=""></param>
	extension(Unsafe)
	{
		/// <inheritdoc cref="Unsafe.Add{T}(ref T, int)"/>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref readonly T Add<T>(ref readonly T source, int elementOffset)
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
			where T : allows ref struct
#endif
			=> ref Unsafe.Add(ref Unsafe.AsRef(in source), elementOffset);
		/// <inheritdoc cref="Unsafe.Add{T}(ref T, IntPtr)"/>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref readonly T Add<T>(ref readonly T source, IntPtr elementOffset)
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
			where T : allows ref struct
#endif
			=> ref Unsafe.Add(ref Unsafe.AsRef(in source), elementOffset);
		/// <inheritdoc cref="Unsafe.Add{T}(ref T, nuint)"/>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref readonly T Add<T>(ref readonly T source, nuint elementOffset)
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
			where T : allows ref struct
#endif
			=> ref Unsafe.Add(ref Unsafe.AsRef(in source), elementOffset);

		/// <inheritdoc cref="Unsafe.AddByteOffset{T}(ref T, IntPtr)"/>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref readonly T AddByteOffset<T>(ref readonly T source, IntPtr byteOffset)
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
			where T : allows ref struct
#endif
			=> ref Unsafe.AddByteOffset(ref Unsafe.AsRef(in source), byteOffset);

		/// <inheritdoc cref="Unsafe.AddByteOffset{T}(ref T, nuint)"/>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref readonly T AddByteOffset<T>(ref readonly T source, nuint byteOffset)
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
			where T : allows ref struct
#endif
			=> ref Unsafe.AddByteOffset(ref Unsafe.AsRef(in source), byteOffset);

		/// <inheritdoc cref="Unsafe.Subtract{T}(ref T, int)"/>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref readonly T Subtract<T>(ref readonly T source, int elementOffset)
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
			where T : allows ref struct
#endif
			=> ref Unsafe.Subtract(ref Unsafe.AsRef(in source), elementOffset);
		/// <inheritdoc cref="Unsafe.Subtract{T}(ref T, IntPtr)"/>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref readonly T Subtract<T>(ref readonly T source, IntPtr elementOffset)
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
			where T : allows ref struct
#endif
			=> ref Unsafe.Subtract(ref Unsafe.AsRef(in source), elementOffset);
		/// <inheritdoc cref="Unsafe.Subtract{T}(ref T, nuint)"/>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref readonly T Subtract<T>(ref readonly T source, nuint elementOffset)
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
			where T : allows ref struct
#endif
			=> ref Unsafe.Subtract(ref Unsafe.AsRef(in source), elementOffset);

		/// <inheritdoc cref="Unsafe.SubtractByteOffset{T}(ref T, IntPtr)"/>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref readonly T SubtractByteOffset<T>(ref readonly T source, IntPtr byteOffset)
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
			where T : allows ref struct
#endif
			=> ref Unsafe.SubtractByteOffset(ref Unsafe.AsRef(in source), byteOffset);

		/// <inheritdoc cref="Unsafe.SubtractByteOffset{T}(ref T, nuint)"/>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref readonly T SubtractByteOffset<T>(ref readonly T source, nuint byteOffset)
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
			where T : allows ref struct
#endif
			=> ref Unsafe.SubtractByteOffset(ref Unsafe.AsRef(in source), byteOffset);

		/// <inheritdoc cref="Unsafe.As{TFrom, TTo}(ref TFrom)"/>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref readonly TTo As<TFrom, TTo>(ref readonly TFrom source)
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
			where TFrom : allows ref struct
			where TTo : allows ref struct
#endif
			=> ref Unsafe.As<TFrom, TTo>(ref Unsafe.AsRef(in source));
	}
}
