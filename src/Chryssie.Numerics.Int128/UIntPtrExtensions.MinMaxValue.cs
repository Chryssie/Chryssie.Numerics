namespace System;

static partial class UIntPtrExtensions
{
	extension(nuint)
	{
		public static nuint MinValue => default;
		public static nuint MaxValue => unchecked((nuint)ulong.MaxValue);
	}
}
