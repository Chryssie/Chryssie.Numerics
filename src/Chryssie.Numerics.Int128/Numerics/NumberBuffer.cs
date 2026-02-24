
using System.Buffers;
using System.Diagnostics.Contracts;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System;



internal unsafe struct UnsafeNumberBuffer : INumberBufferWriter, IDisposable
{

}

#if RUNTIME_FEATURE_BYREFLIKE_GENERICS

internal struct NumberBuffer : INumberBufferWriter, IDisposable
{


}

#endif

internal interface ISignificandAccumulatorBuffer
{
	int Count { get; set; }
	int Capacity { get; }

	ref uint this[int index] { get; }

	ref uint GetReference();
	ref uint GetPinnableReference();

	/// <returns>The updated <see cref="Capacity"/>.</returns>
	int TryEnsureCapacity(int requiredCapacity);

	Span<uint> AsSpan();
	Span<uint> AsSpan(int start);
	Span<uint> AsSpan(int start, int length);
}

internal interface ISignificandAccumulator
{
	bool TryMultiplyPow10ThenAdd(ulong exponent, ulong addend);
}

internal struct SignificandAccumulatorCore
{

}