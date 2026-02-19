global using static System.Extensions.NotSupportedExceptionExtensions;

using System.Diagnostics.CodeAnalysis;

namespace System.Extensions;

internal static class NotSupportedExceptionExtensions
{
	extension(NotSupportedException)
	{
		[DoesNotReturn]
		internal static void Throw() => throw new NotSupportedException();
	}
}
