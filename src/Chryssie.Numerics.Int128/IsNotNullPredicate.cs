namespace System.Numerics;

internal readonly struct IsNotNullPredicate<T> : IRefReadOnlyFunc<T, bool>
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
		where T : allows ref struct
#endif
{
	public readonly bool Invoke(ref readonly T arg) => arg is not null;
}
