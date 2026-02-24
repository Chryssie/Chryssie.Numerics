using System.Runtime.CompilerServices;

namespace System.Extensions;

static partial class Int128Extensions
{
	extension(Int128)
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static UInt128 UAbs(Int128 value) => Math.UAbs(value);
	}
}
