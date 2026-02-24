using System.Runtime.CompilerServices;

namespace System.Extensions;

static partial class Int32Extensions
{
	extension(int)
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static uint UAbs(int value) => Math.UAbs(value);
	}
}
