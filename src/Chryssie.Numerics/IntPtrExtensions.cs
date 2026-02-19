namespace System;

internal static class IntPtrExtensions
{
	extension(nint)
	{
		public static nint MaxValue => unchecked((nint)ulong.MaxValue >>> 1);
		public static nint MinValue => unchecked((nint)ulong.MaxValue << -1);
	}
}
