namespace System;

static partial class IntPtrExtensions
{
	extension(nint)
	{
		public static nint MaxValue => unchecked(((nint)0xFFFF_FFFF_FFFF_FFFFuL) >>> 1);
		public static nint MinValue => unchecked((nint)0xFFFF_FFFF_FFFF_FFFFuL << -1);
	}
}
