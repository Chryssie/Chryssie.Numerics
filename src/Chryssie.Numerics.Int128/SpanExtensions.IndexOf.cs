using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Diagnostics.Contracts;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System;

internal static partial class SpanExtensions
{
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool ContainsAnyExcept<T>(this ReadOnlySpan<T> span, T value)
		where T : IEquatable<T>
#if NET8_0_OR_GREATER
		=> MemoryExtensions.ContainsAnyExcept(span, value);
#else
		=> IndexOfAnyExcept(span, value) >= 0;
#endif

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int IndexOf<T, TEquatable>(this ReadOnlySpan<T> span, TEquatable value)
		where TEquatable : IEquatable<T>?
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
		, allows ref struct
#endif
	{
		if (typeof(T) == typeof(TEquatable))
			return IndexOfNative(span, value);

		return IndexOfCore(in MemoryMarshal.GetReference(span), span.Length, value);
	}


#if NET10_0_OR_GREATER
	/// <inheritdoc cref="MemoryExtensions.IndexOfAnyExcept{T}(ReadOnlySpan{T}, T, Collections.Generic.IEqualityComparer{T}?)"/>
	[EditorBrowsable(EditorBrowsableState.Never)]
#else
	/// <summary>
	/// Searches for the specified value and returns the index of its first occurrence. If not found, returns -1. Values are compared using IEquatable{T}.Equals(T).
	/// </summary>
	/// <param name="span">The span to search.</param>
	/// <param name="value">The value to search for.</param>
	/// <param name="comparer">The <see cref="IEqualityComparer{T}"/> implementation to use when comparing elements, or <see langword="null"/> to use the default <see cref="IEqualityComparer{T}"/> for the type of an element.</param>
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static unsafe int IndexOf<T>(
#if !NET10_0_OR_GREATER
		this
#endif
		ReadOnlySpan<T> span, T value, IEqualityComparer<T>? comparer = null)
#if NET10_0_OR_GREATER
		=> MemoryExtensions.IndexOf(span, value, comparer);
#else
	{
		if (typeof(T).IsValueType && (comparer is null || comparer == EqualityComparer<T>.Default))
		{
			if (RuntimeHelpers.IsBitwiseEquatable<T>())
			{
#pragma warning disable CS8500 // This takes the address of, gets the size of, or declares a pointer to a managed type
				if (sizeof(T) == sizeof(byte))
					return IndexOfAs<byte>(span, value);
				if (sizeof(T) == sizeof(short))
					return IndexOfAs<short>(span, value);
				if (sizeof(T) == sizeof(int))
					return IndexOfAs<int>(span, value);
				if (sizeof(T) == sizeof(long))
					return IndexOfAs<long>(span, value);
#pragma warning restore CS8500 // This takes the address of, gets the size of, or declares a pointer to a managed type
			}

			static int IndexOfAs<TAs>(ReadOnlySpan<T> span, T value)
				where TAs : IEquatable<TAs>
			{
#if NETCOREAPP2_1_OR_GREATER || NETSTANDARD2_1_OR_GREATER
				return IndexOfNative
				return MemoryExtensions.IndexOf(MemoryMarshal.CreateReadOnlySpan(ref Unsafe.As<T, TAs>(ref MemoryMarshal.GetReference(span)), span.Length), Unsafe.As<T, TAs>(ref value))
#else

#endif
			}
		}
	}

#endif

	internal static int IndexOf<T, TEquatable>(ref readonly T reference, int length, TEquatable value)
		where TEquatable : IEquatable<T>?
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
		, allows ref struct
#endif
	{
#if NETSTANDARD2_1_OR_GREATER || NETCOREAPP2_1_OR_GREATER
		if (typeof(T) == typeof(TEquatable))
			return IndexOfNative(MemoryMarshal.CreateReadOnlySpan(ref Unsafe.AsRef(in reference), length), value);
#endif

		return IndexOfCore(in reference, length, value);
	}

	private static int? TryIndexOfNative<T, TValue>(ReadOnlySpan<T> span, TValue value)
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
		where TValue : allows ref struct
#endif
	{
		if (typeof(TValue) != typeof(T))
			return null;

		return IndexOfNative<T>(span, Unsafe.As<TValue, T>(ref value));
	}

	private static

#pragma warning disable CS8500 // This takes the address of, gets the size of, or declares a pointer to a managed type
	private static unsafe int? TryIndexOfNative<T>(ReadOnlySpan<T> span, T value)
	{
		if (RuntimeHelpers.IsBitwiseEquatable<T>())
		{
			if (sizeof(T) == sizeof(byte))
				return IndexOfAs<byte>(span, value);
			if (sizeof(T) == sizeof(short))
				return IndexOfAs<short>(span, value);
			if (sizeof(T) == sizeof(int))
				return IndexOfAs<int>(span, value);
			if (sizeof(T) == sizeof(long))
				return IndexOfAs<long>(span, value);
		}

		if (!typeof(IEquatable<T>).IsAssignableFrom(typeof(T)))
			return null;

#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
		var methodDefinition = new Func<ReadOnlySpan<int>, int, int>(MemoryExtensions.IndexOf).Method.GetGenericMethodDefinition();
		var method = methodDefinition.MakeGenericMethod(typeof(T));
		var func = method.CreateDelegate<Func<ReadOnlySpan<T>, T, int>>();
#else
		var methodDefinition = new ReadOnlySpanFunc<int, int, int>(MemoryExtensions.IndexOf).Method.GetGenericMethodDefinition();
		var method = methodDefinition.MakeGenericMethod(typeof(T));
		var func = method.CreateDelegate<ReadOnlySpanFunc<T, T, int>>();
#endif

		return func(span, value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		static int IndexOfAs<TAs>(ReadOnlySpan<T> span, T value)
			where TAs : IEquatable<TAs>
		{
			Contract.Assert(sizeof(T) == sizeof(TAs));

#if NETSTANDARD2_1_OR_GREATER || NETCOREAPP2_1_OR_GREATER
			return MemoryExtensions.IndexOf(MemoryMarshal.CreateReadOnlySpan(ref Unsafe.As<T, TAs>(ref MemoryMarshal.GetReference(span)), span.Length), Unsafe.As<T, TAs>(ref value));
#else
			if (span.Length < 0)
				return IndexOfAsLarge(span, value);

			var result = -1;

			if (span.Length != 0)
			{
				fixed (void* pointer = &MemoryMarshal.GetReference(span))
				{
					result = MemoryExtensions.IndexOf(new(pointer, span.Length), Unsafe.As<T, TAs>(ref value));
				}
			}

			return result;

			static int IndexOfAsLarge(ReadOnlySpan<T> span, T value)
			{
				ref readonly var valueAs = ref Unsafe.As<T, TAs>(ref value);
				Contract.Assert(span.Length < 0);

				int result;
				var offset = 0;
				var length = span.Length;

				fixed (T* pointer = &MemoryMarshal.GetReference(span))
				{
					result = MemoryExtensions.IndexOf<TAs>(new(pointer, int.MaxValue), Unsafe.As<T, TAs>(ref value));
				}

				if (result >= 0)
					goto Found;

				offset = int.MaxValue;
				length = unchecked(length - int.MaxValue);

				Contract.Assert(length is int.MinValue or >= 0);

				if (length < 0)
				{
					fixed (T* pointer = &MemoryMarshal.GetReference(span))
					{
						result = MemoryExtensions.IndexOf<TAs>(new(pointer + unchecked((uint)offset), int.MaxValue), Unsafe.As<T, TAs>(ref value));
					}

					if (result >= 0)
						goto Found;

					offset = unchecked(offset + int.MaxValue);
					length = unchecked(length - int.MaxValue);

					Contract.Assert(length is 1);
				}

				Contract.Assert(length >= 0);
				fixed (T* pointer = &MemoryMarshal.GetReference(span))
				{
					result = MemoryExtensions.IndexOf<TAs>(new(pointer + unchecked((uint)offset), length), Unsafe.As<T, TAs>(ref value));
				}

				if (result >= 0)
					goto Found;

				return -1;
			Found:
				return unchecked(result + offset);
			}
#endif
		}
	}
#pragma warning restore CS8500 // This takes the address of, gets the size of, or declares a pointer to a managed type

	internal static int IndexOfCore<T, TEquatable>(ref readonly T reference, int length, TEquatable value)
		where TEquatable : IEquatable<T>?
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
		, allows ref struct
#endif
	{
		if (value is null)
		{
			// Special handling for null. `Nullable<>` doesn't implement any interfaces, so TEquatable cannot be any `Nullable<>` meaning that we're only dealing with reference types here and we don't have to account for non-standard implementation of `IEquatable<T>.Equals(T)` for `null` values.
			if (default(T) is not null)
				return -1;

			return FindIndexOf(in reference, length, new IsNullPredicate<T>());
		}

		return FindIndexOf(in reference, length, new EquatableEqualsPredicate<T, TEquatable>(value));
	}

	/// <summary>Searches for the first index of any value other than the specified <paramref name="value"/>.</summary>
	/// <typeparam name="T">The type of the span and values.</typeparam>
	/// <param name="span">The span to search.</param>
	/// <param name="value">A value to avoid.</param>
	/// <returns>
	/// The index in the span of the first occurrence of any value other than <paramref name="value"/>.
	/// If all of the values are <paramref name="value"/>, returns -1.
	/// </returns>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[OverloadResolutionPriority(-1)]
	public static int IndexOfAnyExcept<T, TEquatable>(this ReadOnlySpan<T> span, TEquatable value) where TEquatable : IEquatable<T>?
		=> IndexOfAnyExcept(in MemoryMarshal.GetReference(span), span.Length, value);

	/// <summary>Searches for the first index of any value other than the specified <paramref name="value"/>.</summary>
	/// <typeparam name="T">The type of the span and values.</typeparam>
	/// <param name="span">The span to search.</param>
	/// <param name="value">A value to avoid.</param>
	/// <returns>
	/// The index in the span of the first occurrence of any value other than <paramref name="value"/>.
	/// If all of the values are <paramref name="value"/>, returns -1.
	/// </returns>
	[OverloadResolutionPriority(-1)]
	internal static int IndexOfAnyExcept<T, TEquatable>(ref readonly T reference, int length, TEquatable value) where TEquatable : IEquatable<T>?
	{
#if NET7_0_OR_GREATER
		if (typeof(T) == typeof(TEquatable))
		{
			return IndexOfAnyExcept(in reference, length, value);

			static int IndexOfAnyExcept(ref readonly T reference, int length, TEquatable value)
			{
				// Can't call the method directly as `T` does not implement `TEquatable` in this context.

				Contract.Assert(typeof(T) == typeof(TEquatable));
				Contract.Assert(!typeof(TEquatable).IsByRefLike);

#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
				var methodDefinition = new Func<ReadOnlySpan<int>, int, int>(MemoryExtensions.IndexOfAnyExcept).Method.GetGenericMethodDefinition();
				var method = methodDefinition.MakeGenericMethod(typeof(T));
				var func = method.CreateDelegate<Func<ReadOnlySpan<T>, TEquatable, int>>();
#else
				var methodDefinition = new ReadOnlySpanFunc<int, int, int>(MemoryExtensions.IndexOfAnyExcept).Method.GetGenericMethodDefinition();
				var method = methodDefinition.MakeGenericMethod(typeof(T));
				var func = method.CreateDelegate<ReadOnlySpanFunc<T, TEquatable, int>>();
#endif

				return func(MemoryMarshal.CreateReadOnlySpan(in reference, length), value);
			}
		}
#endif
		if (value is null)
		{
			if (default(T) is not null)
				return length == 0 ? -1 : 0;

			return FindIndexOf(in reference, length, new IsNotNullPredicate<T>());
		}

		return FindIndexOf(in reference, length, new EquatableNotEqualsPredicate<T, TEquatable>(value));
	}

#if NET8_0_OR_GREATER

#endif

	/// <summary>Searches for the first index of any value other than the specified <paramref name="value"/>.</summary>
	/// <typeparam name="T">The type of the span and values.</typeparam>
	/// <param name="span">The span to search.</param>
	/// <param name="value">A value to avoid.</param>
	/// <returns>
	/// The index in the span of the first occurrence of any value other than <paramref name="value"/>.
	/// If all of the values are <paramref name="value"/>, returns -1.
	/// </returns>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
#if NET7_0_OR_GREATER
	[EditorBrowsable(EditorBrowsableState.Never)]
#endif
	public static int IndexOfAnyExcept<T>(this ReadOnlySpan<T> span, T value) where T : IEquatable<T>?
#if NET7_0_OR_GREATER
		=> MemoryExtensions.IndexOfAnyExcept(span, value);
#else
		=> IndexOfAnyExcept<T, T>(in MemoryMarshal.GetReference(span), span.Length, value);
#endif

	/// <summary>Searches for the first index of any value other than the specified <paramref name="value"/>.</summary>
	/// <typeparam name="T">The type of the span and values.</typeparam>
	/// <param name="span">The span to search.</param>
	/// <param name="value">A value to avoid.</param>
	/// <returns>
	/// The index in the span of the first occurrence of any value other than <paramref name="value"/>.
	/// If all of the values are <paramref name="value"/>, returns -1.
	/// </returns>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
#if NET7_0_OR_GREATER
	[EditorBrowsable(EditorBrowsableState.Never)]
#endif
	internal static int IndexOfAnyExcept<T>(ref readonly T reference, int length, T value) where T : IEquatable<T>?
#if NET7_0_OR_GREATER
		=> MemoryExtensions.IndexOfAnyExcept(MemoryMarshal.CreateReadOnlySpan(in reference, length), value);
#else
		=> IndexOfAnyExcept<T, T>(in reference, length, value);
#endif

	internal static int FindIndexOf<T, TPredicate>(ref readonly T reference, int length, [DisallowNull] TPredicate predicate)
		where TPredicate : IRefReadOnlyFunc<T, bool>
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
		, allows ref struct
#endif
	{
		Contract.Assert(length is 0 || !Unsafe.IsNullRef(in reference));
		Contract.Assert(predicate is not null);

		nuint offset = 0;

		while (unchecked((uint)length) >= 8)
		{
			_ = unchecked(length -= 8);

			if (predicate!.Invoke(in Unsafe.Add(in reference, offset))) goto Found0;
			if (predicate.Invoke(in Unsafe.Add(in reference, unchecked(offset + 1)))) goto Found1;
			if (predicate.Invoke(in Unsafe.Add(in reference, unchecked(offset + 2)))) goto Found2;
			if (predicate.Invoke(in Unsafe.Add(in reference, unchecked(offset + 3)))) goto Found3;
			if (predicate.Invoke(in Unsafe.Add(in reference, unchecked(offset + 4)))) goto Found4;
			if (predicate.Invoke(in Unsafe.Add(in reference, unchecked(offset + 5)))) goto Found5;
			if (predicate.Invoke(in Unsafe.Add(in reference, unchecked(offset + 6)))) goto Found6;
			if (predicate.Invoke(in Unsafe.Add(in reference, unchecked(offset + 7)))) goto Found7;

			_ = unchecked(offset += 8);
		}

		if (unchecked((uint)length) >= 4)
		{
			_ = unchecked(length -= 4);

			if (predicate!.Invoke(in Unsafe.Add(in reference, offset))) goto Found0;
			if (predicate.Invoke(in Unsafe.Add(in reference, unchecked(offset + 1)))) goto Found1;
			if (predicate.Invoke(in Unsafe.Add(in reference, unchecked(offset + 2)))) goto Found2;
			if (predicate.Invoke(in Unsafe.Add(in reference, unchecked(offset + 3)))) goto Found3;

			_ = unchecked(offset += 4);
		}

		while (unchecked((uint)length > 0))
		{
			_ = unchecked(--length);

			if (predicate!.Invoke(in Unsafe.Add(in reference, offset))) goto Found0;

			_ = unchecked(++offset);
		}

		return -1;
	Found7:
		return unchecked((int)(offset + 7));
	Found6:
		return unchecked((int)(offset + 6));
	Found5:
		return unchecked((int)(offset + 5));
	Found4:
		return unchecked((int)(offset + 4));
	Found3:
		return unchecked((int)(offset + 3));
	Found2:
		return unchecked((int)(offset + 2));
	Found1:
		return unchecked((int)(offset + 1));
	Found0:
		return unchecked((int)offset);
	}
}

file static class IndexOfNative
{
	private delegate int IndexOfFunc<T>(ReadOnlySpan<T> span, T value);

	private static readonly MethodInfo IndexOfMethodDefinition = new IndexOfFunc<int>(MemoryExtensions.IndexOf).Method.GetGenericMethodDefinition();

	private static MethodInfo IndexOfMethod(Type type) => IndexOfMethodDefinition.MakeGenericMethod(type);

	public static bool TryInvoke<T, TValue>(ReadOnlySpan<T> span, TValue value, out int result)
	{
		if (typeof(TValue) != typeof(T))
		{
			Unsafe.SkipInit(out result);
			return false;
		}

		return TryInvoke<T>(span, Unsafe.As<TValue, T>(ref value), out result);
	}

	private static bool TryGetValue<T, TValue>(TValue value, [MaybeNullWhen(false), NotNullIfNotNull(nameof(value))] out T result)
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
		where TValue : allows ref struct
#endif
	{
		if (typeof(TValue) == typeof(T))
		{
			result = Unsafe.As<TValue, T>(ref value);
			return true;
		}

		if (value is null)
		{
			result = default!;
			return default(T) is null;
		}


	}

	public static bool TryInvoke<T>(ReadOnlySpan<T> span, T value, out int result)
	{
		if (!typeof(IEquatable<T>).IsAssignableFrom(typeof(T)))
		{
			Unsafe.SkipInit(out result);
			return false;
		}

		result = Invoke<T>(span, value);
		return true;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int Invoke<T, TValue>(ReadOnlySpan<T> span, TValue value)
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
		where TValue : allows ref struct
#endif
	{
		if (typeof(TValue) != typeof(T))
			throw new InvalidCastException();

		return Invoke<T>(span, Unsafe.As<TValue, T>(ref value));
	}

	public static int Invoke<T>(ReadOnlySpan<T> span, T value)
		=> FuncCache<T>.Func.Invoke(span, value);

	private static class FuncCache<T>
	{
		public static readonly IndexOfFunc<T> Func = IndexOfMethod(typeof(T)).CreateDelegate<IndexOfFunc<T>>();
	}
}