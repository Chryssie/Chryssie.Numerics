#if !NET7_0_OR_GREATER
using System;
using System.Collections.Generic;
using System.Text;

namespace System;

internal static class IntPtrExtensions
{
	extension(nint)
	{
		public static nint MaxValue => unchecked(((nint)0xFFFF_FFFF_FFFF_FFFFuL) >>> 1);
		public static nint MinValue => unchecked((nint)0xFFFF_FFFF_FFFF_FFFFuL << -1);
	}
}

#endif
