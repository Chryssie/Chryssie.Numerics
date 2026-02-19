namespace System.Extensions;

static partial class MathExtensions
{
	extension(Math)
	{
		public static int CountDecimalDigits(uint value) => value switch
		{
#pragma warning disable format // To keep the numbers aligned.
			<             1u =>  0, // 10^0
			<            10u =>  1, // 10^1
			<           100u =>  2, // 10^2
			<         1_000u =>  3, // 10^3
			<        10_000u =>  4, // 10^4
			<       100_000u =>  5, // 10^5
			<     1_000_000u =>  6, // 10^6
			<    10_000_000u =>  7, // 10^7
			<   100_000_000u =>  8, // 10^8
			< 1_000_000_000u =>  9, // 10^9
#pragma warning restore format
			_ => 10,
		};

		public static int CountDecimalDigits(ulong value) => value switch
		{
#pragma warning disable format // To keep the numbers aligned.
			<                          1uL =>  0, // 10^0
			<                         10uL =>  1, // 10^1
			<                        100uL =>  2, // 10^2
			<                      1_000uL =>  3, // 10^3
			<                     10_000uL =>  4, // 10^4
			<                    100_000uL =>  5, // 10^5
			<                  1_000_000uL =>  6, // 10^6
			<                 10_000_000uL =>  7, // 10^7
			<                100_000_000uL =>  8, // 10^8
			<              1_000_000_000uL =>  9, // 10^9
			<             10_000_000_000uL => 10, // 10^10
			<            100_000_000_000uL => 11, // 10^11
			<          1_000_000_000_000uL => 12, // 10^12
			<         10_000_000_000_000uL => 13, // 10^13
			<        100_000_000_000_000uL => 14, // 10^14
			<       1000_000_000_000_000uL => 15, // 10^15
			<     10_000_000_000_000_000uL => 16, // 10^16
			<    100_000_000_000_000_000uL => 17, // 10^17
			<  1_000_000_000_000_000_000uL => 18, // 10^18
			< 10_000_000_000_000_000_000uL => 19, // 10^19
#pragma warning restore format
			_ => 20,
		};

		public static unsafe int CountDecimalDigits(nuint value)
		{
			if (sizeof(nuint) == sizeof(uint))
				return Math.CountDecimalDigits(checked((uint)value));
			else
				return Math.CountDecimalDigits(checked((ulong)value));
		}
	}
}
