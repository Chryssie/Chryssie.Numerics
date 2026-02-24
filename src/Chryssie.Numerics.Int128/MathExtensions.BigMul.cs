using System.ComponentModel;
using System.Diagnostics.Contracts;
using System.Runtime.CompilerServices;

namespace System;

static partial class MathExtensions
{
#if NET9_0_OR_GREATER

	/// <inheritdoc cref="Math.BigMul(ulong, ulong, out ulong)"/>
	[MethodImpl(MethodImplOptions.AggressiveInlining), EditorBrowsable(EditorBrowsableState.Never)]
	public static UInt128 BigMul(ulong a, ulong b) => Math.BigMul(a, b);

	/// <inheritdoc cref="Math.BigMul(long, long, out long)"/>
	[MethodImpl(MethodImplOptions.AggressiveInlining), EditorBrowsable(EditorBrowsableState.Never)]
	public static Int128 BigMul(long a, long b) => Math.BigMul(a, b);

	/// <inheritdoc cref="Math.BigMul(uint, uint)"/>
	[MethodImpl(MethodImplOptions.AggressiveInlining), EditorBrowsable(EditorBrowsableState.Never)]
	public static ulong BigMul(uint a, uint b) => Math.BigMul(a, b);

#else
	extension(Math)
	{
		/// <summary>Produces the full product of two unsigned 64-bit numbers.</summary>
		/// <param name="a">The first number to multiply.</param>
		/// <param name="b">The second number to multiply.</param>
		/// <returns>The full product of the specified numbers.</returns>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static UInt128 BigMul(ulong a, ulong b) => new(Math.BigMul(a, b, out var low), low);

		/// <summary>Produces the full product of two signed 64-bit numbers.</summary>
		/// <param name="a">The first number to multiply.</param>
		/// <param name="b">The second number to multiply.</param>
		/// <returns>The full product of the specified numbers.</returns>
		public static Int128 BigMul(long a, long b) => new(unchecked((ulong)Math.BigMul(a, b, out var low)), unchecked((ulong)low));

		/// <summary>Produces the full product of two unsigned 32-bit numbers.</summary>
		/// <param name="a">The first number to multiply.</param>
		/// <param name="b">The second number to multiply.</param>
		/// <returns>The number containing the product of the specified numbers.</returns>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ulong BigMul(uint a, uint b) => unchecked((ulong)a * b);
	}

#endif

#if NET5_0_OR_GREATER

	/// <inheritdoc cref="Math.BigMul(ulong, ulong, out ulong)"/>
	[MethodImpl(MethodImplOptions.AggressiveInlining), EditorBrowsable(EditorBrowsableState.Never)]
	public static ulong BigMul(ulong a, ulong b, out ulong low) => Math.BigMul(a, b, out low);

	/// <inheritdoc cref="Math.BigMul(long, long, out long)"/>
	[MethodImpl(MethodImplOptions.AggressiveInlining), EditorBrowsable(EditorBrowsableState.Never)]
	public static long BigMul(long a, long b, out long low) => Math.BigMul(a, b, out low);

#else
	extension(Math)
	{
		/// <summary>Produces the full product of two 64-bit numbers.</summary>
		/// <param name="a">The first number to multiply.</param>
		/// <param name="b">The second number to multiply.</param>
		/// <param name="low">The low 64-bit of the product of the specified numbers.</param>
		/// <returns>The high 64-bit of the product of the specified numbers.</returns>
		public static long BigMul(long a, long b, out long low)
		{
			var uhigh = BigMul(unchecked((ulong)a), unchecked((ulong)b), out var ulow);
			low = unchecked((long)ulow);
			return unchecked((long)uhigh - ((a >> 63) & b) - ((b >> 63) & a));
		}

		/// <summary>Produces the full product of two unsigned 64-bit numbers.</summary>
		/// <param name="a">The first number to multiply.</param>
		/// <param name="b">The second number to multiply.</param>
		/// <param name="low">The low 64-bit of the product of the specified numbers.</param>
		/// <returns>The high 64-bit of the product of the specified numbers.</returns>
		public static ulong BigMul(ulong a, ulong b, out ulong low)
		{
			// Adaptation of algorithm for multiplication
			// of 32-bit unsigned integers described
			// in Hacker's Delight by Henry S. Warren, Jr. (ISBN 0-201-91465-4), Chapter 8
			// Basically, it's an optimized version of FOIL method applied to
			// low and high dwords of each operand

			// Use 32-bit uints to optimize the fallback for 32-bit platforms.
			var al = unchecked((uint)a);
			var ah = unchecked((uint)(a >>> 32));
			var bl = unchecked((uint)b);
			var bh = unchecked((uint)(b >>> 32));

			var mull = unchecked(((ulong)al) * bl);
			var t = unchecked((((ulong)ah) * bl) + (mull >> 32));
			var tl = unchecked((((ulong)al) * bh) + (uint)t);

			low = unchecked((tl << 32) | (uint)mull);

			return unchecked((((ulong)ah) * bh) + (t >>> 32) + (tl >>> 32));
		}
	}
#endif

	extension(Math)
	{
#if NET10_0_OR_GREATER
		/// <inheritdoc cref="nint.BigMul(nint, nint, out nint)"/>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static nint BigMul(nint a, nint b, out nint low) => nint.BigMul(a, b, out low);
		/// <inheritdoc cref="nuint.BigMul(nuint, nuint, out nuint)"/>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static nuint BigMul(nuint a, nuint b, out nuint low) => nuint.BigMul(a, b, out low);
#else
		/// <summary>Produces the full product of two unsigned native integers.</summary>
		/// <param name="a">The first number to multiply.</param>
		/// <param name="b">The second number to multiply.</param>
		/// <param name="low">The lower half of the product of the specified unsigned native integers.</param>
		/// <returns>The upper half of the product of the specified unsigned native integers.</returns>
		public static unsafe nint BigMul(nint a, nint b, out nint low)
		{
			if (sizeof(nint) == sizeof(int))
			{
				// If the size check is right, then the `checked` conversions should optimise away.
				var result64 = Math.BigMul(checked((int)a), checked((int)b));

				low = unchecked((int)(uint)(ulong)result64);
				return unchecked((int)(uint)(ulong)(result64 >>> 32));
			}
			else
			{
				Contract.Assert(sizeof(nint) == sizeof(long));

				var high64 = Math.BigMul(a, b, out long low64);

				// If the size check is right, then the `checked` conversions should optimise away.
				low = checked((nint)low64);
				return checked((nint)high64);
			}
		}

		/// <summary>Produces the full product of two signed native integers.</summary>
		/// <param name="a">The first number to multiply.</param>
		/// <param name="b">The second number to multiply.</param>
		/// <param name="low">The lower half of the product of the specified signed native integers.</param>
		/// <returns>The upper half of the product of the specified signed native integers.</returns>
		public static unsafe nuint BigMul(nuint a, nuint b, out nuint low)
		{
			if (sizeof(nuint) == sizeof(uint))
			{
				// If the size check is right, then the `checked` conversions should optimise away.
				var result64 = unchecked((ulong)checked((uint)a) * checked((uint)b));

				low = unchecked((uint)result64);
				return unchecked((uint)(result64 >>> 32));
			}
			else
			{
				Contract.Assert(sizeof(nuint) == sizeof(ulong));

				var high64 = Math.BigMul(a, b, out ulong low64);

				// If the size check is right, then the `checked` conversions should optimise away.
				low = checked((nuint)low64);
				return checked((nuint)high64);
			}
		}
#endif
	}
}
