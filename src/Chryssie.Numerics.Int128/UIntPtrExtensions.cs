#if !NET7_0_OR_GREATER
using System;
using System.Collections.Generic;
using System.Text;

namespace System;

internal static class UIntPtrExtensions
{
	extension(nuint)
	{
		public static nuint MaxValue => unchecked((nuint)0xFFFF_FFFF_FFFF_FFFFuL);
		public static nuint MinValue => unchecked((nuint)0x0000_0000_0000_0000uL);
	}
}

#endif
