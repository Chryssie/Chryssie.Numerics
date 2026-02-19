namespace System.Numerics;

internal partial class SpanExtensions
{
#if !RUNTIME_FEATURE_BYREFLIKE_GENERICS
	private delegate TResult ReadOnlySpanFunc<T, in T1, out TResult>(ReadOnlySpan<T> span, T1 arg1);
#endif
}
