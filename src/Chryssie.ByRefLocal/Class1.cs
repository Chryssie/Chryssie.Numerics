using System;
using System.Runtime.InteropServices;

namespace Chryssie.ByRefLocal
{
	[StructLayout(LayoutKind.Sequential)]
	internal sealed class Pinnable<T>
	{
		public T Data;
	}
}
