global using static System.Extensions.OutOfMemoryExceptionExtensions;
using System.Diagnostics.CodeAnalysis;

namespace System.Extensions;

internal static class OutOfMemoryExceptionExtensions
{
	extension(OutOfMemoryException)
	{
		[DoesNotReturn]
		internal static void Throw() => throw new OutOfMemoryException();
	}
}
