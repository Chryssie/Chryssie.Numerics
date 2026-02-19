global using static System.Extensions.OverflowExceptionExtensions;
using System.Diagnostics.CodeAnalysis;

namespace System.Extensions;

internal static class OverflowExceptionExtensions
{
	extension(OverflowException)
	{
		[DoesNotReturn]
		internal static void Throw() => throw new OverflowException();
	}
}