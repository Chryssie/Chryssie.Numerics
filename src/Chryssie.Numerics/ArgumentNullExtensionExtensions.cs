global using static System.Extensions.ArgumentNullExceptionExtensions;

using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace System.Extensions;

internal static class ArgumentNullExceptionExtensions
{
	extension(ArgumentNullException)
	{
		/// <summary>Throws a <see cref="ArgumentNullException"/>.</summary>
		/// <exception cref="ArgumentNullException">Always thrown.</exception>
		[DoesNotReturn]
		public static void Throw() => throw new ArgumentNullException();
		/// <summary>Throws a <see cref="ArgumentNullException"/> with the name of the parameter that causes this exception.</summary>
		/// <param name="paramName">The name of the parameter that caused the exception.</param>
		/// <exception cref="ArgumentNullException">Always thrown.</exception>
		[DoesNotReturn]
		public static void Throw(string? paramName) => throw new ArgumentNullException(paramName: paramName);
	}

#if !NET7_0_OR_GREATER // Avoid overloading with unnecessary extensions.
	extension(ArgumentNullException)
	{
#endif
	/// <summary>Throws an <see cref="ArgumentNullException"/> if <paramref name="argument"/> is <see langword="null"/>.</summary>
	/// <param name="argument">The pointer argument to validate as non-null.</param>
	/// <param name="paramName">The name of the parameter with which <paramref name="argument"/> corresponds.</param>
	/// <exception cref="ArgumentNullException"><paramref name="argument"/> is <see langword="null"/>.</exception>
	public static unsafe void ThrowIfNull([NotNull] void* argument, [CallerArgumentExpression(nameof(argument))] string? paramName = null)
#if NET7_0_OR_GREATER // Defer to built-in method where possible.
		=> ArgumentNullException.ThrowIfNull(argument, paramName: paramName);
#else
	{
		if (argument is null)
			Throw(paramName);
	}
#endif
#if !NET7_0_OR_GREATER
	}
#endif

#if !NET6_0_OR_GREATER // Avoid overloading with unnecessary extensions.
	extension(ArgumentNullException)
	{
#endif
	/// <summary>Throws an <see cref="ArgumentNullException"/> if <paramref name="argument"/> is <see langword="null"/>.</summary>
	/// <param name="argument">The reference type argument to validate as non-null.</param>
	/// <param name="paramName">The name of the parameter with which <paramref name="argument"/> corresponds.</param>
	/// <exception cref="ArgumentNullException"><paramref name="argument"/> is <see langword="null"/>.</exception>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void ThrowIfNull([NotNull] object? argument, [CallerArgumentExpression(nameof(argument))] string? paramName = null)
#if NET6_0_OR_GREATER // Defer to built-in method where possible.
		=> ArgumentNullException.ThrowIfNull(argument, paramName);
#else
		{
			if (argument is null)
				Throw(paramName);
		}
#endif

	/// <summary>Throws an <see cref="ArgumentNullException"/> if <paramref name="argument"/> is <see langword="null"/>.</summary>
	/// <param name="argument">The reference type argument to validate as non-null.</param>
	/// <param name="paramName">The name of the parameter with which <paramref name="argument"/> corresponds.</param>
	/// <exception cref="ArgumentNullException"><paramref name="argument"/> is <see langword="null"/>.</exception>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void ThrowIfNull<T>(T argument, [CallerArgumentExpression(nameof(argument))] string? paramName = null)
		where T : class
#if NET6_0_OR_GREATER // Defer to built-in method where possible.
		=> ArgumentNullException.ThrowIfNull(argument, paramName);
#else
		{
			if (argument is null)
				Throw(paramName);
		}
#endif

	/// <summary>Throws an <see cref="ArgumentNullException"/> if <paramref name="argument"/> is <see langword="null"/>.</summary>
	/// <param name="argument">The reference type argument to validate as non-null.</param>
	/// <param name="paramName">The name of the parameter with which <paramref name="argument"/> corresponds.</param>
	/// <exception cref="ArgumentNullException"><paramref name="argument"/> is <see langword="null"/>.</exception>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void ThrowIfNull<T>(in T argument, [CallerArgumentExpression(nameof(argument))] string? paramName = null)
#if NET9_0_OR_GREATER // Take advantage of .NET 9 tier-0 optimisation for this method.
		=> ArgumentNullException.ThrowIfNull(argument, paramName);
#else
		{
#if NET6_0_OR_GREATER // Defer to built-in method where possible without boxing.
		if (!typeof(T).IsValueType)
			ArgumentNullException.ThrowIfNull(argument, paramName);
#endif
			if (argument is null)
				Throw(paramName);
		}
#endif

	/// <summary>Throws an <see cref="ArgumentNullException"/> if <paramref name="argument"/> is <see langword="null"/>.</summary>
	/// <param name="argument">The reference type argument to validate as non-null.</param>
	/// <param name="paramName">The name of the parameter with which <paramref name="argument"/> corresponds.</param>
	/// <exception cref="ArgumentNullException"><paramref name="argument"/> is <see langword="null"/>.</exception>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[SuppressMessage("Performance", "CA1871:Do not pass a nullable struct to 'ArgumentNullException.ThrowIfNull'", Justification = "Only being used for .NET 9 and above which has a tier-0 optimisation for this.")]
	public static void ThrowIfNull<T>(in T? argument, [CallerArgumentExpression(nameof(argument))] string? paramName = null)
				where T : struct
#if NET9_0_OR_GREATER // Take advantage of .NET 9 tier-0 optimisation for this method.
		=> ArgumentNullException.ThrowIfNull(argument, paramName);
#else
		{
			if (!argument.HasValue)
				Throw(paramName);
		}
#endif
#if !NET6_0_OR_GREATER
	}
#endif
}
