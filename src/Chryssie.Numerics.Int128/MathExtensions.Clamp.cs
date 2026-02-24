using System.Net.Security;
using System.Runtime.CompilerServices;

namespace System;

static partial class MathExtensions
{
	extension(Math)
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static decimal Clamp(decimal value, decimal min, decimal max)
		{
			ArgumentOutOfRangeException.ThrowIfGreaterThan(min, max);

			if (value < min)
				return min;
			if (value > max)
				return max;

			return value;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static float Clamp(float value, float min, float max)
		{
			ArgumentOutOfRangeException.ThrowIfGreaterThan(min, max);

			if (value < min)
				return min;
			if (value > max)
				return max;

			return value;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static double Clamp(double value, double min, double max)
		{
			ArgumentOutOfRangeException.ThrowIfGreaterThan(min, max);

			if (value < min)
				return min;
			if (value > max)
				return max;

			return value;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ushort Clamp(ushort value, ushort min, ushort max)
		{
			ArgumentOutOfRangeException.ThrowIfGreaterThan(min, max);

			if (value < min)
				return min;
			if (value > max)
				return max;

			return value;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static short Clamp(short value, short min, short max)
		{
			ArgumentOutOfRangeException.ThrowIfGreaterThan(min, max);

			if (value < min)
				return min;
			if (value > max)
				return max;

			return value;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int Clamp(int value, int min, int max)
		{
			ArgumentOutOfRangeException.ThrowIfGreaterThan(min, max);

			if (value < min)
				return min;
			if (value > max)
				return max;

			return value;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static uint Clamp(uint value, uint min, uint max)
		{
			ArgumentOutOfRangeException.ThrowIfGreaterThan(min, max);

			if (value < min)
				return min;
			if (value > max)
				return max;

			return value;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static long Clamp(long value, long min, long max)
		{
			ArgumentOutOfRangeException.ThrowIfGreaterThan(min, max);

			if (value < min)
				return min;
			if (value > max)
				return max;

			return value;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ulong Clamp(ulong value, ulong min, ulong max)
		{
			ArgumentOutOfRangeException.ThrowIfGreaterThan(min, max);

			if (value < min)
				return min;
			if (value > max)
				return max;

			return value;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static nint Clamp(nint value, nint min, nint max)
		{
			ArgumentOutOfRangeException.ThrowIfGreaterThan(min, max);

			if (value < min)
				return min;
			if (value > max)
				return max;

			return value;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static nuint Clamp(nuint value, nuint min, nuint max)
		{
			ArgumentOutOfRangeException.ThrowIfGreaterThan(min, max);

			if (value < min)
				return min;
			if (value > max)
				return max;

			return value;
		}
	}
}
