using System;
using System.Buffers;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Diagnostics.Contracts;
using System.Text;

namespace System;

internal static partial class ThrowHelper
{
	/// <summary>Throws an <see cref="OverflowException"/>.</summary>
	/// <exception cref="OverflowException">Always thrown.</exception>
	[DoesNotReturn]
	internal static void ThrowOverflowException() => throw new OverflowException();

	[DoesNotReturn]
#warning Need a more specific message.
	internal static void ThrowValueArgumentOutOfRange_NeedNonNegNumException() => throw new ArgumentOutOfRangeException();

	[DoesNotReturn]
	internal static void ThrowArgumentOutOfRangeException() => throw new ArgumentOutOfRangeException();

	[DoesNotReturn]
	internal static void ThrowNotSupportedException() => throw new NotSupportedException();

#warning Need a more specific message.
	[DoesNotReturn]
	internal static void ThrowArg_MustBeInt128() => throw new ArgumentException();
#warning Need a more specific message.
	[DoesNotReturn]
	internal static void ThrowArg_MustBeUInt128() => throw new ArgumentException();
#warning Need a more specific message.
	[DoesNotReturn]
	internal static void ThrowArg_MustBeHalf() => throw new ArgumentException();

	[DoesNotReturn]
	internal static void ThrowIndexOutOfRangeException() => throw new IndexOutOfRangeException();

	[DoesNotReturn]
	internal static void ThrowArrayTypeMismatchException() => throw new ArrayTypeMismatchException();

	[DoesNotReturn]
#warning Need a more specific message.
	internal static void ThrowArgumentException_BufferNotFromPool(string? paramName) => throw new ArgumentException();

#warning Need a more specific message.
	[DoesNotReturn]
	internal static void ThrowArgumentException_DestinationTooShort() => throw new ArgumentException(message: "Destination is too short.");
}
