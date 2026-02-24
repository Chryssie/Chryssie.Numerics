using System.Runtime.CompilerServices;

namespace System.Extensions;

static partial class Int64Extensions
{
	extension(long)
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ulong UAbs(long value) => Math.UAbs(value);
	}
}
