global using static System.Extensions.NullReferenceExceptionExtensions;

using System.Diagnostics.CodeAnalysis;

namespace System.Extensions;

internal static class NullReferenceExceptionExtensions
{
	extension(NullReferenceException)
	{
		/// <summary>Throws a <see cref="NullReferenceException"/>.</summary>
		/// <exception cref="NullReferenceException">Always thrown.</exception>
		[DoesNotReturn]
		public static void Throw() => throw new NullReferenceException();
	}
}