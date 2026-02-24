using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System;

internal interface IReadOnlySpan<T>
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
	where T : allows ref struct
#endif
{
	internal unsafe void* Pointer { get; }
	int Length { get; }

	ref readonly T this[uint index] { get; }
	ref readonly T this[int index] { get; }
	ref readonly T this[nuint index] { get; }
	ref readonly T this[nint index] { get; }
}
internal interface ISpan<T> : IReadOnlySpan<T>
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
	where T : allows ref struct
#endif
{
	//new ref T this[uint index] { get; }
	new ref T this[int index] { get; }
	//new ref T this[nuint index] { get; }
	//new ref T this[nint index] { get; }

#if RUNTIME_FEATURE_DEFAULT_IMPLEMENTATIONS_OF_INTERFACES

	ref readonly T IReadOnlySpan<T>.this[uint index] { [MethodImpl(MethodImplOptions.AggressiveInlining)] get => ref this[index]; }
	ref readonly T IReadOnlySpan<T>.this[int index] { [MethodImpl(MethodImplOptions.AggressiveInlining)] get => ref this[index]; }
	ref readonly T IReadOnlySpan<T>.this[nuint index] { [MethodImpl(MethodImplOptions.AggressiveInlining)] get => ref this[index]; }
	ref readonly T IReadOnlySpan<T>.this[nint index] { [MethodImpl(MethodImplOptions.AggressiveInlining)] get => ref this[index]; }

#endif
}

internal readonly unsafe struct ReadOnlyUnmanagedSpan<T> : IReadOnlySpan<T>
{
	public static ReadOnlyUnmanagedSpan<T> Empty => default;

}

internal readonly unsafe struct UnmanagedSpan<T> : IEquatable<UnmanagedSpan<T>>
{
	public static UnmanagedSpan<T> Empty => default;

	private readonly void* pointer;
	private readonly int length;

	public UnmanagedSpan(void* pointer, int length)
	{
		this.pointer = pointer;
		this.length = length;
	}

	public int Length
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get => this.length;
	}

	public UnmanagedSpan<T> this[Range range]
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get => this.Slice(range);
	}

	public ref T this[Index index]
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get => ref UnmanagedSpanUtil.ItemRef<T>(this.pointer, this.length, index);
	}

	public ref T this[int index]
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get => ref UnmanagedSpanUtil.ItemRef<T>(this.pointer, this.length, index);
	}

	public ref T this[uint index]
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get => ref UnmanagedSpanUtil.ItemRef<T>(this.pointer, this.length, index);
	}

	public ref T this[nint index]
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get => ref UnmanagedSpanUtil.ItemRef<T>(this.pointer, this.length, index);
	}

	public ref T this[nuint index]
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			if (index >= unchecked((uint)this.length))
				ThrowHelper.ThrowIndexOutOfRangeException();

			return ref Unsafe.Add(ref Unsafe.AsRef<T>(this.pointer), index);
		}
	}

	public ref T GetPinnableReference()
		=> ref Unsafe.AsRef<T>(this.pointer);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public UnmanagedSpan<T> Slice(int start)
	{
		var length = this.length;

		if (unchecked((uint)start > (uint)length))
			ThrowHelper.ThrowArgumentOutOfRangeException();

		return new(Unsafe.Add<T>(this.pointer, unchecked((uint)start)), unchecked(length - start));
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public UnmanagedSpan<T> Slice(Index start)
	{
		var length = this.length;

		var offset = start.GetOffset(length);

		if (unchecked((uint)offset > (uint)length))
			ThrowHelper.ThrowArgumentOutOfRangeException();

		return new(Unsafe.Add<T>(this.pointer, unchecked((uint)offset)), unchecked(length - offset));
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public UnmanagedSpan<T> Slice(int start, int length)
	{
		if (unchecked((ulong)(uint)start + (uint)length) > (uint)this.length)
			ThrowHelper.ThrowArgumentOutOfRangeException();

		return new(Unsafe.Add<T>(this.pointer, unchecked((uint)start)), length);
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public UnmanagedSpan<T> Slice(Range range)
	{
		var (offset, length) = range.GetOffsetAndLength(this.length);

		return new(Unsafe.Add<T>(this.pointer, unchecked((uint)offset)), length);
	}

	#region Copy

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void CopyTo(UnmanagedSpan<T> span) => UnmanagedSpanUtil.Copy<T>(this.pointer, this.length, span.pointer, span.length);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void CopyTo(Span<T> span) => UnmanagedSpanUtil.Copy(this.pointer, this.length, span);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public bool TryCopyTo(UnmanagedSpan<T> span) => UnmanagedSpanUtil.TryCopy<T>(this.pointer, this.length, span.pointer, span.length);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public bool TryCopyTo(Span<T> span) => UnmanagedSpanUtil.TryCopy(this.pointer, this.length, span);

	#endregion

	public readonly bool Equals(UnmanagedSpan<T> other) => this.length == other.length && this.pointer == other.pointer;

	public void Clear()
	{
#if NETCOREAPP2_1_OR_GREATER || NETSTANDARD2_1_OR_GREATER

#else

#endif
		new Span<T>(this.pointer, this.length);
	}

	public Enumerator GetEnumerator() => new(this);

	public static bool operator ==(UnmanagedSpan<T> left, UnmanagedSpan<T> right) => left.Equals(right);
	public static bool operator !=(UnmanagedSpan<T> left, UnmanagedSpan<T> right) => !(left == right);

	public struct Enumerator : IEnumerator<T>
	{
		private readonly UnmanagedSpan<T> span;
		private int index;

		internal Enumerator(UnmanagedSpan<T> span)
		{
			this.span = span;
			this.index = -1;
		}

		public readonly ref T Current
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get => ref this.span[this.index];
		}

		readonly T IEnumerator<T>.Current => this.Current;
		readonly object? IEnumerator.Current => this.Current;

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public bool MoveNext()
		{
			var index = unchecked(this.index + 1);

			if (unchecked((uint)index >= (uint)this.span.length))
				return false;

			this.index = index;
			return true;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void Reset() => this.index = -1;

		readonly void IDisposable.Dispose() { }
	}
}
