using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace System;

internal static partial class StringExtensions
{
#if NET6_0_OR_GREATER
	/// <inheritdoc cref="string.CopyTo(Span{char})"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void CopyTo(string s, Span<char> destination)
		=> s.CopyTo(destination);
#else
	/// <summary>Copies the contents of this string into the destination span.</summary>
	/// <param name="destination">The span into which to copy this string's contents.</param>
	/// <returns>true if the data was copied; false if the destination was too short to fit the contents of the string.</returns>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void CopyTo(this string s, Span<char> destination)
	{
		// Ensure that a NullReferenceException is thrown if s is null.
		_ = s.Length;

		s.AsSpan().CopyTo(destination);
	}
#endif

#if NET6_0_OR_GREATER
	/// <inheritdoc cref="string.TryCopyTo(Span{char})"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool TryCopyTo(string s, Span<char> destination)
		=> s.TryCopyTo(destination);
#else
	/// <summary>Copies the contents of this string into the destination span.</summary>
	/// <param name="destination">The span into which to copy this string's contents.</param>
	/// <returns>true if the data was copied; false if the destination was too short to fit the contents of the string.</returns>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool TryCopyTo(this string s, Span<char> destination)
	{
		var success = false;
		if (unchecked((uint)s.Length <= (uint)destination.Length))
		{
			s.AsSpan().CopyTo(destination);
			success = true;
		}

		return success;
	}
#endif

#if NET6_0_OR_GREATER
	extension(StringExtensions)
#else
	extension(string)
#endif
	{
#if NET6_0_OR_GREATER
		/// <inheritdoc cref="string.Create(IFormatProvider?, ref DefaultInterpolatedStringHandler)"/>
		[MethodImpl(MethodImplOptions.AggressiveInlining), EditorBrowsable(EditorBrowsableState.Never)]
#else
		/// <summary>Creates a new string by using the specified provider to control the formatting of the specified interpolated string.</summary>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <param name="handler">The interpolated string, passed by reference.</param>
		/// <returns>The string that results for formatting the interpolated string using the specified format provider.</returns>
#endif
		public static string Create(IFormatProvider? provider, [InterpolatedStringHandlerArgument(nameof(provider))] ref System.Runtime.CompilerServices.DefaultInterpolatedStringHandler handler)
#if NET6_0_OR_GREATER
			=> string.Create(provider, ref handler);
#else
			=> handler.ToStringAndClear();
#endif

#if NET6_0_OR_GREATER
		/// <inheritdoc cref="string.Create(IFormatProvider?, Span{char}, ref DefaultInterpolatedStringHandler)"/>
		[MethodImpl(MethodImplOptions.AggressiveInlining), EditorBrowsable(EditorBrowsableState.Never)]
#else
		/// <summary>Creates a new string by using the specified provider to control the formatting of the specified interpolated string.</summary>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <param name="initialBuffer">The initial buffer that may be used as temporary space as part of the formatting operation. The contents of this buffer may be overwritten.</param>
		/// <param name="handler">The interpolated string.</param>
		/// <returns>The string that results for formatting the interpolated string using the specified format provider.</returns>
#endif
		public static string Create(IFormatProvider? provider, Span<char> initialBuffer, [InterpolatedStringHandlerArgument(nameof(provider), nameof(initialBuffer))] ref System.Runtime.CompilerServices.DefaultInterpolatedStringHandler handler)
#if NET6_0_OR_GREATER
			=> string.Create(provider, initialBuffer, ref handler);
#else
			=> handler.ToStringAndClear();
#endif
	}
}

