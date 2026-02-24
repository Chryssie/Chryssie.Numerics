using System.Runtime.CompilerServices;

namespace System.Extensions;

static partial class Int16Extensions
{
	extension(short)
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ushort UAbs(short value) => Math.UAbs(value);
	}
}
