global using static System.Text.Extensions.EncodingExtensions;

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System.Text.Extensions;

internal static class EncodingExtensions
{
#if NETCOREAPP2_1_OR_GREATER || NETSTANDARD2_1_OR_GREATER
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int GetBytes(this Encoding encoding, ReadOnlySpan<char> chars, Span<byte> bytes)
		=> encoding.GetBytes(chars, bytes);
#else
	public static unsafe int GetBytes(this Encoding encoding, ReadOnlySpan<char> chars, Span<byte> bytes)
	{
		fixed (char* charsPtr = &GetNonNullPinnableReference(chars))
		fixed (byte* bytesPtr = &GetNonNullPinnableReference(bytes))
		{
			return encoding.GetBytes(charsPtr, chars.Length, bytesPtr, bytes.Length);
		}
	}
#endif

	/// <summary>Returns a reference to the 0th element of the Span. If the Span is empty, returns a reference to fake non-null pointer. Such a reference can be used for pinning but must never be dereferenced. This is useful for interop with methods that do not accept null pointers for zero-sized buffers.</summary>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static unsafe ref T GetNonNullPinnableReference<T>(Span<T> span) => ref (span.Length != 0) ? ref Unsafe.AsRef(in MemoryMarshal.GetReference(span)) : ref Unsafe.AsRef<T>((void*)1);

	/// <summary>Returns a reference to the 0th element of the ReadOnlySpan. If the ReadOnlySpan is empty, returns a reference to fake non-null pointer. Such a reference can be used for pinning but must never be dereferenced. This is useful for interop with methods that do not accept null pointers for zero-sized buffers.</summary>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static unsafe ref readonly T GetNonNullPinnableReference<T>(ReadOnlySpan<T> span) => ref (span.Length != 0) ? ref Unsafe.AsRef(in MemoryMarshal.GetReference(span)) : ref Unsafe.AsRef<T>((void*)1);

}
