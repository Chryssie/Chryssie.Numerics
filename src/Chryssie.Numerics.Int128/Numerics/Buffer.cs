using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace System;

#if RUNTIME_FEATURE_BYREFLIKE_GENERICS && RUNTIME_FEATURE_BYREF_FIELDS

internal static partial class GenericReference
{
	public static GenericReference<T> FromArray<T>(T[] array)
		where T : unmanaged
		=> new(ref MemoryMarshal.GetReference(new Span<T>(array)));
}
internal static partial class ReadOnlyGenericReference
{
	public static ReadOnlyGenericReference<T> FromArray<T>(T[] array)
		where T : unmanaged
		=> new(in MemoryMarshal.GetReference(new ReadOnlySpan<T>(array)));
}

internal readonly ref partial struct GenericReference<T> where T : unmanaged
{
	public static GenericReference<T> Null => default;

	private readonly ref T reference;

	public GenericReference(ref T reference) => this.reference = ref reference;

	public unsafe GenericReference(T* pointer) => this.reference = ref *pointer;

	public ref T Reference => ref this.reference;

	public static implicit operator ReadOnlyGenericReference<T>(GenericReference<T> value) => new(in value.reference);

	public ref T GetPinnableReference() => ref reference;

	public static GenericReference<T> operator +(GenericReference<T> left, nuint right) => new(ref Unsafe.Add(ref left.reference, right));
	public static GenericReference<T> operator -(GenericReference<T> left, nuint right) => new(ref Unsafe.Subtract(ref left.reference, right));
	public static GenericReference<T> operator +(GenericReference<T> left, nint right) => new(ref Unsafe.Add(ref left.reference, right));
	public static GenericReference<T> operator -(GenericReference<T> left, nint right) => new(ref Unsafe.Subtract(ref left.reference, right));

	public static bool operator ==(GenericReference<T> left, GenericReference<T> right) => Unsafe.AreSame(ref left.reference, ref right.reference);
	public static bool operator !=(GenericReference<T> left, GenericReference<T> right) => !(left == right);
}

internal readonly ref partial struct ReadOnlyGenericReference<T>
	where T : unmanaged
{
	public static ReadOnlyGenericReference<T> Null => default;

	private readonly ref T reference;

	public ReadOnlyGenericReference(ref readonly T reference) => this.reference = ref Unsafe.AsRef(in reference);

	public unsafe ReadOnlyGenericReference(T* pointer) => this.reference = ref *pointer;

	public ref readonly T Reference => ref this.reference;

	public ref readonly T GetPinnableReference() => ref this.reference;

	public static ReadOnlyGenericReference<T> operator +(ReadOnlyGenericReference<T> left, nuint right) => new(in Unsafe.Add(ref left.reference, right));
	public static ReadOnlyGenericReference<T> operator -(ReadOnlyGenericReference<T> left, nuint right) => new(in Unsafe.Subtract(ref left.reference, right));
	public static ReadOnlyGenericReference<T> operator +(ReadOnlyGenericReference<T> left, nint right) => new(in Unsafe.Add(ref left.reference, right));
	public static ReadOnlyGenericReference<T> operator -(ReadOnlyGenericReference<T> left, nint right) => new(in Unsafe.Subtract(ref left.reference, right));

	public static bool operator ==(ReadOnlyGenericReference<T> left, ReadOnlyGenericReference<T> right) => Unsafe.AreSame(ref left.reference, ref right.reference);
	public static bool operator !=(ReadOnlyGenericReference<T> left, ReadOnlyGenericReference<T> right) => !(left == right);
}

internal readonly ref partial struct GenericSpan<T>
	where T : unmanaged
{
	private readonly Span<T> span;

	[OverloadResolutionPriority(1)]
	public GenericSpan(Span<T> span)
		=> this.span = span;

	public GenericSpan(ref T reference) => this.span = new(ref reference);
	public GenericSpan(GenericReference<T> reference) : this(ref reference.Reference) { }
	public GenericSpan(T[]? array) => this.span = new(array);
	public unsafe GenericSpan(T* pointer, int length)
		: this(ref *pointer, length) { }
	public GenericSpan(T[]? array, int start, int length) => this.span = new Span<T>(array, start, length);
	internal GenericSpan(ref T reference, int length) => this.span = MemoryMarshal.CreateSpan(ref reference, length);
	internal GenericSpan(GenericReference<T> reference, int length) : this(ref reference.Reference, length) { }

	public static GenericSpan<T> Empty => new(Span<T>.Empty);

	public ref T this[int index]
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get => ref this.span[index];
	}

	public int Length => this.span.Length;

	public bool IsEmpty => this.span.IsEmpty;

	public void Clear() => this.span.Clear();
	public void CopyTo(GenericSpan<T> destination) => this.CopyTo(destination.span);
	public void CopyTo(Span<T> destination) => this.span.CopyTo(destination);
	//public void Fill(T value) => this.span.Fill(value);
	internal GenericReference<T> GetReference() => new(ref MemoryMarshal.GetReference(this.span));
	public ref T GetPinnableReference() => ref this.span.GetPinnableReference();
	public GenericSpan<T> Slice(int start) => this.span.Slice(start);
	public GenericSpan<T> Slice(int start, int length) => this.span.Slice(start, length);

	public T[] ToArray() => this.span.ToArray();
	public override string ToString()
	{
		if (typeof(T) == typeof(char))
			return this.span.ToString();

		return this.ToGenericString();
	}


	public bool TryCopyTo(Span<T> destination) => this.span.TryCopyTo(destination);
	public bool TryCopyTo(GenericSpan<T> destination) => this.span.TryCopyTo(destination.span);

	public static bool operator ==(GenericSpan<T> left, GenericSpan<T> right) => left.span == right.span;
	public static bool operator !=(GenericSpan<T> left, GenericSpan<T> right) => left.span != right.span;

	public static implicit operator GenericSpan<T>(ArraySegment<T> segment) => new(span: segment);
	public static implicit operator GenericSpan<T>(Span<T> span) => new(span);
	public static implicit operator Span<T>(GenericSpan<T> span) => span.span;
	public static implicit operator ReadOnlySpan<T>(GenericSpan<T> span) => span.span;
	public static implicit operator ReadOnlyGenericSpan<T>(GenericSpan<T> span) => span.span;
}

internal readonly ref partial struct ReadOnlyGenericSpan<T>
	where T : unmanaged
{
	private readonly ReadOnlySpan<T> span;

	private ReadOnlyGenericSpan(ReadOnlySpan<T> span)
		=> this.span = span;

	public ReadOnlyGenericSpan(ref readonly T reference) => this.span = new(in reference);
	public ReadOnlyGenericSpan(ReadOnlyGenericReference<T> reference) : this(in reference.Reference) { }

	public ReadOnlyGenericSpan(T[]? array) => this.span = new(array);
	public unsafe ReadOnlyGenericSpan(T* pointer, int length)
		: this(ref *pointer, length) { }
	public ReadOnlyGenericSpan(T[]? array, int start, int length) => this.span = new Span<T>(array, start, length);
	internal ReadOnlyGenericSpan(ref readonly T reference, int length) => this.span = MemoryMarshal.CreateReadOnlySpan(in reference, length);
	internal ReadOnlyGenericSpan(ReadOnlyGenericReference<T> reference, int length) : this(in reference.Reference, length) { }

	public static ReadOnlyGenericSpan<T> Empty => new(Span<T>.Empty);

	public ref readonly T this[int index]
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get => ref this.span[index];
	}

	public int Length => this.span.Length;

	public bool IsEmpty => this.span.IsEmpty;

	public void CopyTo(GenericSpan<T> destination) => this.CopyTo((Span<T>)destination);
	public void CopyTo(Span<T> destination) => this.span.CopyTo(destination);
	internal ReadOnlyGenericReference<T> GetReference() => new(in MemoryMarshal.GetReference(this.span));
	public ref readonly T GetPinnableReference() => ref this.span.GetPinnableReference();
	public ReadOnlyGenericSpan<T> Slice(int start) => this.span.Slice(start);
	public ReadOnlyGenericSpan<T> Slice(int start, int length) => this.span.Slice(start, length);

	public T[] ToArray() => this.span.ToArray();
	public override string ToString()
	{
		if (typeof(T) == typeof(char))
			return this.span.ToString();

		return this.ToGenericString();
	}

	public bool TryCopyTo(Span<T> destination) => this.span.TryCopyTo(destination);
	public bool TryCopyTo(GenericSpan<T> destination) => this.span.TryCopyTo((Span<T>)destination);

	public static bool operator ==(ReadOnlyGenericSpan<T> left, ReadOnlyGenericSpan<T> right) => left.span == right.span;
	public static bool operator !=(ReadOnlyGenericSpan<T> left, ReadOnlyGenericSpan<T> right) => left.span != right.span;

	public static implicit operator ReadOnlyGenericSpan<T>(ArraySegment<T> segment) => new(span: segment);
	public static implicit operator ReadOnlyGenericSpan<T>(Span<T> span) => new(span);
	public static implicit operator ReadOnlyGenericSpan<T>(ReadOnlySpan<T> span) => new(span);
	public static implicit operator ReadOnlySpan<T>(ReadOnlyGenericSpan<T> span) => span.span;
}

#else

internal readonly unsafe partial struct GenericReference<T>(T* pointer)
	where T : unmanaged
{
	public static GenericReference<T> Null => default;

	private readonly T* pointer = pointer;

	public ref T Reference => ref Unsafe.AsRef<T>(this.pointer);

	public static explicit operator T*(GenericReference<T> value) => value.pointer;

	public static implicit operator ReadOnlyGenericReference<T>(GenericReference<T> value) => new(value.pointer);

	public ref T GetPinnableReference() => ref Unsafe.AsRef<T>(this.pointer); // Should already be pinned.

	public static GenericReference<T> operator +(GenericReference<T> left, nuint right) => new(left.pointer + right);
	public static GenericReference<T> operator -(GenericReference<T> left, nuint right) => new(left.pointer - right);
	public static GenericReference<T> operator +(GenericReference<T> left, nint right) => new(left.pointer + right);
	public static GenericReference<T> operator -(GenericReference<T> left, nint right) => new(left.pointer - right);

	public static bool operator ==(GenericReference<T> left, GenericReference<T> right) => left.pointer == right.pointer;
	public static bool operator !=(GenericReference<T> left, GenericReference<T> right) => left.pointer != right.pointer;
}

internal readonly unsafe partial struct ReadOnlyGenericReference<T>(T* pointer)
	where T : unmanaged
{
	public static ReadOnlyGenericReference<T> Null => default;

	private readonly T* pointer = pointer;

	public ref readonly T Reference => ref Unsafe.AsRef<T>(this.pointer);

	public static explicit operator T*(ReadOnlyGenericReference<T> value) => value.pointer;

	public ref readonly T GetPinnableReference() => ref Unsafe.AsRef<T>(this.pointer); // Should already be pinned.

	public static ReadOnlyGenericReference<T> operator +(ReadOnlyGenericReference<T> left, nuint right) => new(left.pointer + right);
	public static ReadOnlyGenericReference<T> operator -(ReadOnlyGenericReference<T> left, nuint right) => new(left.pointer - right);
	public static ReadOnlyGenericReference<T> operator +(ReadOnlyGenericReference<T> left, nint right) => new(left.pointer + right);
	public static ReadOnlyGenericReference<T> operator -(ReadOnlyGenericReference<T> left, nint right) => new(left.pointer - right);

	public static bool operator ==(ReadOnlyGenericReference<T> left, ReadOnlyGenericReference<T> right) => left.pointer == right.pointer;
	public static bool operator !=(ReadOnlyGenericReference<T> left, ReadOnlyGenericReference<T> right) => left.pointer != right.pointer;
}

internal readonly unsafe partial struct GenericSpan<T>
	where T : unmanaged
{
	private readonly GenericReference<T> reference;
	private readonly int length;

	public GenericSpan(GenericReference<T> reference, int length)
	{
		this.reference = reference;
		this.length = length;
	}

	[OverloadResolutionPriority(1)]
	public GenericSpan(T* pointer, int length)
	{
		this.reference = new(pointer);
		this.length = length;
	}

	public static GenericSpan<T> Empty => default;

	public ref T this[int index]
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			if (unchecked((uint)index) >= (uint)this.length)
				ThrowHelper.ThrowIndexOutOfRangeException();


			return ref (this.reference + unchecked((nint)(nuint)(uint)index)).Reference;
		}
	}

	public ref T this[Index index]
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			var length = this.length;

			var offset = index.GetOffset(length);

			if (unchecked((uint)offset) >= (uint)length)
				ThrowHelper.ThrowIndexOutOfRangeException();

			return ref (this.reference + unchecked((nint)(nuint)(uint)offset)).Reference;
		}
	}

	public int Length => this.length;

	private uint ByteLength => checked(unchecked((uint)sizeof(T)) * unchecked((uint)this.length));

	public bool IsEmpty => this.length == 0;

	public void Clear() => Unsafe.InitBlockUnaligned((T*)this.reference, 0, ByteLength);
	//public void Fill(T value)
	//{

	//}

	internal GenericReference<T> GetReference() => this.reference;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public ref T GetPinnableReference() => ref this.reference.GetPinnableReference();

	public GenericSpan<T> Slice(int start)
	{
		return this.SliceCore(start, this.length);
	}
	private GenericSpan<T> SliceCore(int start, int thisLength)
	{
		if (unchecked((uint)start > (uint)length))
			ThrowHelper.ThrowArgumentOutOfRangeException();

		return new(this.reference + unchecked((nint)(nuint)(uint)start), unchecked(length - start));
	}
	public GenericSpan<T> Slice(int start, int length)
	{
		if (unchecked(((ulong)(uint)start + (uint)length) > (uint)this.length))
			ThrowHelper.ThrowArgumentOutOfRangeException();

		return new(this.reference + unchecked((nint)(nuint)(uint)start), length);
	}
	public GenericSpan<T> Slice(Index start)
	{
		var length = this.length;
		return this.SliceCore(start.GetOffset(length), length);
	}
	public GenericSpan<T> Slice(Range range)
	{
		var (offset, length) = range.GetOffsetAndLength(this.length);

		return new(this.reference + unchecked((nint)(nuint)(uint)offset), length);
	}

	private Span<T> AsSpan() => new((T*)this.reference, this.length);
	private ReadOnlySpan<T> AsReadOnlySpan() => new((T*)this.reference, this.length);
	private ReadOnlyGenericSpan<T> AsReadonly() => new(this.reference, this.length);

	public T[] ToArray() => this.AsReadonly().ToArray();
	public override string ToString()
	{
		if (typeof(T) == typeof(char))
			return new string((char*)(void*)(T*)this.reference, 0, this.length);

		return this.ToGenericString();
	}

	public void CopyTo(GenericSpan<T> destination) => this.CopyTo((T*)destination.reference, destination.length);
	public void CopyTo(Span<T> destination)
	{
		fixed (T* d = destination)
		{
			this.CopyTo(d, destination.Length);
		}
	}
	private void CopyTo(T* destPtr, int destLength)
	{
		Buffer.MemoryCopy(
			source: (T*)this.reference,
			destination: destPtr,
			destinationSizeInBytes: unchecked((ulong)(uint)this.length * (uint)sizeof(T)),
			sourceBytesToCopy: unchecked((ulong)(uint)destLength * (uint)sizeof(T))
		);
	}
	public bool TryCopyTo(Span<T> destination)
	{
		var length = this.length;

		if (unchecked((uint)length > (uint)destination.Length))
			return false;

		new GenericSpan<T>(this.reference, length).CopyTo(destination);
		return true;
	}
	public bool TryCopyTo(GenericSpan<T> destination)
	{
		var length = this.length;

		if (unchecked((uint)length > (uint)destination.Length))
			return false;

		new GenericSpan<T>(this.reference, length).CopyTo(destination);
		return true;
	}

	public static bool operator ==(GenericSpan<T> left, GenericSpan<T> right) => left.length == right.length && left.reference == right.reference;
	public static bool operator !=(GenericSpan<T> left, GenericSpan<T> right) => !(left == right);

	public static implicit operator Span<T>(GenericSpan<T> span) => span.AsSpan();
	public static implicit operator ReadOnlySpan<T>(GenericSpan<T> span) => span.AsReadOnlySpan();
	public static implicit operator ReadOnlyGenericSpan<T>(GenericSpan<T> span) => new(span.reference, span.length);
}

internal readonly unsafe partial struct ReadOnlyGenericSpan<T> where T : unmanaged
{
	private readonly ReadOnlyGenericReference<T> reference;
	private readonly int length;

	public ReadOnlyGenericSpan(T* pointer, int length)
	{
		this.reference = new(pointer);
		this.length = length;
	}

	public ReadOnlyGenericSpan(ReadOnlyGenericReference<T> reference, int length)
	{
		this.reference = reference;
		this.length = length;
	}

	public static ReadOnlyGenericSpan<T> Empty => default;

	public ref readonly T this[int index]
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			if (unchecked((uint)index) >= (uint)length)
				ThrowHelper.ThrowIndexOutOfRangeException();

			return ref (this.reference + unchecked((nint)(nuint)(uint)index)).Reference;
		}
	}

	public ref readonly T this[Index index]
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			var length = this.length;

			var offset = index.GetOffset(length);

			if (unchecked((uint)offset) >= (uint)length)
				ThrowHelper.ThrowIndexOutOfRangeException();

			return ref (this.reference + unchecked((nint)(nuint)(uint)offset)).Reference;
		}
	}

	public ReadOnlyGenericSpan<T> this[Range range]
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get => this.Slice(range);
	}

	public int Length
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get => length;
	}

	public bool IsEmpty
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get => length == 0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void CopyTo(GenericSpan<T> destination) => new GenericSpan<T>((T*)this.reference, length).CopyTo(destination);
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void CopyTo(Span<T> destination) => new GenericSpan<T>((T*)this.reference, length).CopyTo(destination);

	internal ReadOnlyGenericReference<T> GetReference() => this.reference;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public ref readonly T GetPinnableReference() => ref Unsafe.AsRef<T>((T*)this.reference); // This should already be pinned.

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public ReadOnlyGenericSpan<T> Slice(int start) => new GenericSpan<T>((T*)this.reference, length).Slice(start);
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public ReadOnlyGenericSpan<T> Slice(int start, int length) => new GenericSpan<T>((T*)this.reference, this.length).Slice(start, length);
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public ReadOnlyGenericSpan<T> Slice(Index start) => new GenericSpan<T>((T*)this.reference, length).Slice(start);
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public ReadOnlyGenericSpan<T> Slice(Range range) => new GenericSpan<T>((T*)this.reference, length).Slice(range);

	public T[] ToArray()
	{
		var length = this.length;

		if (length == 0)
			return Array.Empty<T>();

		var size = checked(unchecked((ulong)(uint)length) * unchecked((uint)sizeof(T)));

		var destination = new T[length];
		fixed (T* d = destination)
		{
			Buffer.MemoryCopy(
				source: (T*)this.reference,
				destination: d,
				destinationSizeInBytes: size,
				sourceBytesToCopy: size
			);
		}

		return destination;
	}
	public override string ToString()
	{
		if (typeof(T) == typeof(char))
			return new string((char*)(void*)(T*)this.reference, 0, length);

		return this.ToGenericString();
	}

	public bool TryCopyTo(Span<T> destination) => new GenericSpan<T>((T*)this.reference, length).TryCopyTo(destination);
	public bool TryCopyTo(GenericSpan<T> destination) => new GenericSpan<T>((T*)this.reference, length).TryCopyTo(destination);

	public static bool operator ==(ReadOnlyGenericSpan<T> left, ReadOnlyGenericSpan<T> right) => left.length == right.length && left.reference == right.reference;
	public static bool operator !=(ReadOnlyGenericSpan<T> left, ReadOnlyGenericSpan<T> right) => !(left == right);

	public static implicit operator ReadOnlySpan<T>(ReadOnlyGenericSpan<T> span) => new((T*)span.reference, span.length);
}

internal static class EncodingExtensions
{
	public static unsafe int GetChars(this Encoding encoding, ReadOnlyGenericSpan<byte> bytes, GenericSpan<char> chars)
		=> encoding.GetChars(bytes.GetPointer(), bytes.Length, chars.GetPointer(), chars.Length);
	public static unsafe int GetBytes(this Encoding encoding, ReadOnlyGenericSpan<char> chars, GenericSpan<byte> bytes)
		=> encoding.GetBytes(chars.GetPointer(), chars.Length, bytes.GetPointer(), bytes.Length);
	public static unsafe int GetByteCount(this Encoding encoding, ReadOnlyGenericSpan<char> chars)
		=> encoding.GetByteCount(chars.GetPointer(), chars.Length);
	public static unsafe int GetCharCount(this Encoding encoding, ReadOnlyGenericSpan<byte> bytes)
		=> encoding.GetCharCount(bytes.GetPointer(), bytes.Length);
	public static unsafe int GetBytes(this Encoding encoding, ReadOnlySpan<char> chars, GenericSpan<byte> bytes)
	{
		fixed (char* charsPtr = chars)
		{
			return encoding.GetBytes(charsPtr, chars.Length, bytes.GetPointer(), bytes.Length);
		}
	}
	public static unsafe int GetBytes(this Encoding encoding, string chars, GenericSpan<byte> bytes)
	{
		ArgumentNullException.ThrowIfNull(chars);

		fixed (char* charsPtr = chars)
		{
			return encoding.GetBytes(charsPtr, chars.Length, bytes.GetPointer(), bytes.Length);
		}
	}
	public static unsafe int GetChars(this Encoding encoding, ReadOnlySpan<byte> bytes, GenericSpan<char> chars)
	{
		fixed (byte* bytesPtr = bytes)
		{
			return encoding.GetChars(bytesPtr, bytes.Length, chars.GetPointer(), chars.Length);
		}
	}
}

#endif

partial struct GenericSpan<T>
{
	private string ToGenericString() => $"System.{nameof(GenericSpan<>)}<{typeof(T).Name}>[{this.Length}]";
}
partial struct ReadOnlyGenericSpan<T>
{
	private string ToGenericString() => $"System.{nameof(ReadOnlyGenericSpan<>)}<{typeof(T).Name}>[{this.Length}]";
}