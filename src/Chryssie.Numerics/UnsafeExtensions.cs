//global using static System.Runtime.CompilerServices.Extensions.UnsafeExtensions;

//namespace System.Runtime.CompilerServices.Extensions;

//internal static class UnsafeExtensions
//{
//	extension(Unsafe)
//	{
//		/// <summary>Reinterprets the given value of type <typeparamref name="TFrom" /> as a value of type <typeparamref name="TTo" />.</summary>
//		/// <exception cref="NotSupportedException">The size of <typeparamref name="TFrom" /> and <typeparamref name="TTo" /> are not the same.</exception>
//		[MethodImpl(MethodImplOptions.AggressiveInlining)]
//		public static unsafe TTo BitCast<TFrom, TTo>(TFrom source)
//			where TFrom : unmanaged
//#if RUNTIME_FEATURE_BY_REF_LIKE_GENERICS
//			, allows ref struct
//#endif
//			where TTo : unmanaged
//#if RUNTIME_FEATURE_BY_REF_LIKE_GENERICS
//			, allows ref struct
//#endif
//		{
//			if (sizeof(TFrom) != sizeof(TTo))
//				NotSupportedException.Throw();

//			return Unsafe.ReadUnaligned<TTo>(ref Unsafe.As<TFrom, byte>(ref source));
//		}

//		/// <inheritdoc cref="Unsafe.Add{T}(ref T, int)"/>
//		[MethodImpl(MethodImplOptions.AggressiveInlining)]
//		public static ref readonly T Add<T>(ref readonly T source, int elementOffset)
//#if RUNTIME_FEATURE_BY_REF_LIKE_GENERICS
//			where T : allows ref struct
//#endif
//			=> ref Unsafe.Add(ref Unsafe.AsRef(in source), elementOffset);

//		/// <inheritdoc cref="Unsafe.Add{T}(ref T, nint)"/>
//		[MethodImpl(MethodImplOptions.AggressiveInlining)]
//		public static ref readonly T Add<T>(ref readonly T source, nint elementOffset)
//#if RUNTIME_FEATURE_BY_REF_LIKE_GENERICS
//			where T : allows ref struct
//#endif
//			=> ref Unsafe.Add(ref Unsafe.AsRef(in source), elementOffset);

//		/// <inheritdoc cref="Unsafe.Add{T}(ref T, nuint)"/>
//		[MethodImpl(MethodImplOptions.AggressiveInlining)]
//		public static ref readonly T Add<T>(ref readonly T source, nuint elementOffset)
//#if RUNTIME_FEATURE_BY_REF_LIKE_GENERICS
//			where T : allows ref struct
//#endif
//			=> ref Unsafe.Add(ref Unsafe.AsRef(in source), elementOffset);

//		/// <inheritdoc cref="Unsafe.Add{T}(ref T, nint)"/>
//		[MethodImpl(MethodImplOptions.AggressiveInlining)]
//		public static ref readonly T AddByteOffset<T>(ref readonly T source, nint elementOffset)
//#if RUNTIME_FEATURE_BY_REF_LIKE_GENERICS
//			where T : allows ref struct
//#endif
//			=> ref Unsafe.AddByteOffset(ref Unsafe.AsRef(in source), elementOffset);
//		/// <inheritdoc cref="Unsafe.Add{T}(ref T, nuint)"/>
//		[MethodImpl(MethodImplOptions.AggressiveInlining)]
//		public static ref readonly T AddByteOffset<T>(ref readonly T source, nuint elementOffset)
//#if RUNTIME_FEATURE_BY_REF_LIKE_GENERICS
//			where T : allows ref struct
//#endif
//			=> ref Unsafe.AddByteOffset(ref Unsafe.AsRef(in source), elementOffset);

//		/// <inheritdoc cref="Unsafe.Subtract{T}(ref T, int)"/>
//		[MethodImpl(MethodImplOptions.AggressiveInlining)]
//		public static ref readonly T Subtract<T>(ref readonly T source, int elementOffset)
//#if RUNTIME_FEATURE_BY_REF_LIKE_GENERICS
//			where T : allows ref struct
//#endif
//			=> ref Unsafe.Subtract(ref Unsafe.AsRef(in source), elementOffset);

//		/// <inheritdoc cref="Unsafe.Subtract{T}(ref T, nint)"/>
//		[MethodImpl(MethodImplOptions.AggressiveInlining)]
//		public static ref readonly T Subtract<T>(ref readonly T source, nint elementOffset)
//#if RUNTIME_FEATURE_BY_REF_LIKE_GENERICS
//			where T : allows ref struct
//#endif
//			=> ref Unsafe.Subtract(ref Unsafe.AsRef(in source), elementOffset);

//		/// <inheritdoc cref="Unsafe.Subtract{T}(ref T, nuint)"/>
//		[MethodImpl(MethodImplOptions.AggressiveInlining)]
//		public static ref readonly T Subtract<T>(ref readonly T source, nuint elementOffset)
//#if RUNTIME_FEATURE_BY_REF_LIKE_GENERICS
//			where T : allows ref struct
//#endif
//			=> ref Unsafe.Subtract(ref Unsafe.AsRef(in source), elementOffset);

//		/// <inheritdoc cref="Unsafe.Subtract{T}(ref T, nint)"/>
//		[MethodImpl(MethodImplOptions.AggressiveInlining)]
//		public static ref readonly T SubtractByteOffset<T>(ref readonly T source, nint elementOffset)
//#if RUNTIME_FEATURE_BY_REF_LIKE_GENERICS
//			where T : allows ref struct
//#endif
//			=> ref Unsafe.SubtractByteOffset(ref Unsafe.AsRef(in source), elementOffset);
//		/// <inheritdoc cref="Unsafe.Subtract{T}(ref T, nuint)"/>
//		[MethodImpl(MethodImplOptions.AggressiveInlining)]
//		public static ref readonly T SubtractByteOffset<T>(ref readonly T source, nuint elementOffset)
//#if RUNTIME_FEATURE_BY_REF_LIKE_GENERICS
//			where T : allows ref struct
//#endif
//			=> ref Unsafe.SubtractByteOffset(ref Unsafe.AsRef(in source), elementOffset);

//		/// <inheritdoc cref="Unsafe.As{TFrom, TTo}(ref TFrom)"/>
//		[MethodImpl(MethodImplOptions.AggressiveInlining)]
//		public static ref readonly TTo As<TFrom, TTo>(ref readonly TFrom source)
//#if RUNTIME_FEATURE_BY_REF_LIKE_GENERICS
//			where T : allows ref struct
//#endif
//			=> ref Unsafe.As<TFrom,TTo>(ref Unsafe.AsRef(in source));

//		/// <inheritdoc cref="Unsafe.IsAddressGreaterThan{T}(ref T, ref T)"/>
//		[MethodImpl(MethodImplOptions.AggressiveInlining)]
//		public static bool IsAddressGreaterThan<T>(ref readonly T left, ref readonly T right)
//#if RUNTIME_FEATURE_BY_REF_LIKE_GENERICS
//			where T : allows ref struct
//#endif
//			=> Unsafe.IsAddressGreaterThan(ref Unsafe.AsRef(in left), ref Unsafe.AsRef(in right));

//		/// <inheritdoc cref="Unsafe.IsAddressLessThan{T}(ref T, ref T)"/>
//		[MethodImpl(MethodImplOptions.AggressiveInlining)]
//		public static bool IsAddressLessThan<T>(ref readonly T left, ref readonly T right)
//#if RUNTIME_FEATURE_BY_REF_LIKE_GENERICS
//			where T : allows ref struct
//#endif
//			=> Unsafe.IsAddressLessThan(ref Unsafe.AsRef(in left), ref Unsafe.AsRef(in right));

//		/// <inheritdoc cref="Unsafe.AreSame{T}(ref T, ref T)"/>
//		[MethodImpl(MethodImplOptions.AggressiveInlining)]
//		public static bool AreSame<T>(ref readonly T left, ref readonly T right)
//#if RUNTIME_FEATURE_BY_REF_LIKE_GENERICS
//			where T : allows ref struct
//#endif
//			=> Unsafe.AreSame(ref Unsafe.AsRef(in left), ref Unsafe.AsRef(in right));

//		/// <inheritdoc cref="Unsafe.IsNullRef{T}(ref T)"/>
//		[MethodImpl(MethodImplOptions.AggressiveInlining)]
//		public static bool IsNullRef<T>(ref readonly T source)
//#if RUNTIME_FEATURE_BY_REF_LIKE_GENERICS
//			where T : allows ref struct
//#endif
//			=> Unsafe.IsNullRef(ref Unsafe.AsRef(in source));

//		/// <inheritdoc cref="Unsafe.ByteOffset{T}(ref T, ref T)"/>
//		[MethodImpl(MethodImplOptions.AggressiveInlining)]
//		public static nint ByteOffset<T>(ref readonly T origin, ref readonly T target)
//#if RUNTIME_FEATURE_BY_REF_LIKE_GENERICS
//			where T : allows ref struct
//#endif
//			=> Unsafe.ByteOffset(ref Unsafe.AsRef(in origin), ref Unsafe.AsRef(in target));

//		/// <inheritdoc cref="Unsafe.CopyBlock(ref byte, ref byte, uint)"/>
//		[MethodImpl(MethodImplOptions.AggressiveInlining)]
//		public static void CopyBlock(ref byte destination, ref readonly byte source, uint byteCount)
//			=> Unsafe.CopyBlock(ref destination, ref Unsafe.AsRef(in source), byteCount);

//		/// <inheritdoc cref="Unsafe.CopyBlockUnaligned(ref byte, ref byte, uint)"/>
//		[MethodImpl(MethodImplOptions.AggressiveInlining)]
//		public static void CopyBlockUnaligned(ref byte destination, ref readonly byte source, uint byteCount)
//			=> Unsafe.CopyBlockUnaligned(ref destination, ref Unsafe.AsRef(in source), byteCount);

//		/// <inheritdoc cref="Unsafe.ReadUnaligned{T}(ref byte)"/>
//		[MethodImpl(MethodImplOptions.AggressiveInlining)]
//		public static T ReadUnaligned<T>(ref readonly byte source)
//#if RUNTIME_FEATURE_BY_REF_LIKE_GENERICS
//			where T : allows ref struct
//#endif
//			=> Unsafe.ReadUnaligned<T>(ref Unsafe.AsRef(in source));
//	}
//}
