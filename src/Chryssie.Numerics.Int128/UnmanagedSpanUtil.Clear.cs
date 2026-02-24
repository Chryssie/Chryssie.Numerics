using System.Reflection;
using System.Runtime.InteropServices;

namespace System;

partial class UnmanagedSpanUtil
{
	public static unsafe void Clear<T>(void* pointer, int length)
#if NETCOREAPP2_1_OR_GREATER || NETSTANDARD2_1_OR_GREATER
	{
#pragma warning disable CS8500 // This takes the address of, gets the size of, or declares a pointer to a managed type
		var span = MemoryMarshal.CreateSpan(ref *(T*)pointer, length);
#pragma warning restore CS8500 // This takes the address of, gets the size of, or declares a pointer to a managed type
		span.Clear();
	}
#else
		=> Clear<T>(pointer, unchecked((uint)length));
#endif
	public static unsafe void Clear<T>(void* pointer, uint length)
#if NETCOREAPP2_1_OR_GREATER || NETSTANDARD2_1_OR_GREATER
		=> Clear<T>(pointer, unchecked((int)length));
#else
	{

		static void ClearLessThanPointerSized(void* pointer, uint length)
		{

		}
		static void ClearPointerSizedWithoutReferences(void* pointer, uint length)
		{

		}
		static void ClearPointerSizedWithReferences(void* pointer, uint length)
		{

		}
	}
#endif
}