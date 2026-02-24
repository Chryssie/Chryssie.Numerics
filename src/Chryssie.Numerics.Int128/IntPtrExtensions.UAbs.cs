using System.Runtime.CompilerServices;

namespace System.Extensions;

static partial class IntPtrExtensions
{
	extension(nint)
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static nuint UAbs(nint value) => Math.UAbs(value);
	}
}
