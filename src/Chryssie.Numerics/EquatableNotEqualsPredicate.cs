using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System.Numerics;

internal readonly
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
	ref
#endif
	struct EquatableNotEqualsPredicate<T, TEquatable>([DisallowNull] TEquatable value) : IRefReadOnlyFunc<T, bool>
		where TEquatable : IEquatable<T>?
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
		, allows ref struct
#endif
{
	[NotNull]
	private readonly TEquatable value = value;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Invoke(ref readonly T arg) => !this.value!.Equals(arg);
}
