using System.Runtime.CompilerServices;

namespace System;

partial class SignificandAccumulator
{
	private static unsafe void Clear(ref uint reference, int length)
	{
		if (length != 0)
		{
			fixed (uint* pointer = &reference)
			{
				Clear(pointer, length);
			}
		}
	}

	private static unsafe void Clear(uint* pointer, int length)
	{
		if (length != 0)
		{
			var byteLength = unchecked((nuint)(ulong)(length * sizeof(uint)));

			var ptr = (byte*)(void*)pointer;

			if (sizeof(nuint) == sizeof(uint))
			{
				Unsafe.InitBlockUnaligned(ptr, 0, checked((uint)byteLength));
			}
			else
			{
				uint clearLength;
				do
				{
					clearLength = unchecked((uint)byteLength);

					Unsafe.InitBlockUnaligned(ptr, 0, clearLength);

					ptr += clearLength;
				} while (unchecked(byteLength -= clearLength) != 0);
			}
		}
	}
}
