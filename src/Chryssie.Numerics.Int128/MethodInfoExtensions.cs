global using static System.Reflection.Extensions.MethodInfoExtensions;

using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace System.Reflection.Extensions;

internal static class MethodInfoExtensions
{
	extension(MethodInfo @this)
	{
		/// <summary>Creates a delegate of type <typeparamref name="T"/> from this method.</summary>
		/// <typeparam name="T">The type of the delegate to create.</typeparam>
		/// <returns>The delegate for this method.</returns>
#if NET5_0_OR_GREATER
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[EditorBrowsable(EditorBrowsableState.Never)]
#endif
		public T CreateDelegate<T>()
			where T : Delegate
#if NET5_0_OR_GREATER
			=> @this.CreateDelegate<T>();
#else
			=> (T)@this.CreateDelegate(typeof(T));
#endif

		/// <summary>Creates a delegate of type <typeparamref name="T"/> with the specified target from this method.</summary>
		/// <typeparam name="T">The type of the delegate to create.</typeparam>
		/// <param name="target">The object targeted by the delegate.</param>
		/// <returns>The delegate for this method.</returns>
#if NET5_0_OR_GREATER
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[EditorBrowsable(EditorBrowsableState.Never)]
#endif
		public T CreateDelegate<T>(object? target)
			where T : Delegate
#if NET5_0_OR_GREATER
			=> @this.CreateDelegate<T>(target);
#else
			=> (T)@this.CreateDelegate(typeof(T), target);
#endif
	}
}
