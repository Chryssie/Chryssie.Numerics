namespace System.Numerics;

internal interface IRefReadOnlyFunc<T, out TResult>
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
		where T : allows ref struct
#endif
{
	TResult Invoke(ref readonly T arg);
}
