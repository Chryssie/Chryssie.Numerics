global using static System.Text.Extensions.StringBuilderExtensions;

using System.Diagnostics.Contracts;
using System.Runtime.CompilerServices;

namespace System.Text.Extensions;

internal static class StringBuilderExtensions
{
	extension(StringBuilder @this)
	{
		/// <summary>Appends the string representation of a specified read-only character span to this instance.</summary>
		/// <param name="value">The read-only character span to append.</param>
#if NETCOREAPP2_1_OR_GREATER || NETSTANDARD2_1_OR_GREATER
		public StringBuilder Append(ReadOnlySpan<char> value)
			=> @this.Append(value);
#else
		public unsafe StringBuilder Append(ReadOnlySpan<char> value)
		{
			fixed (char* valuePointer = value)
			{
				return value.Length < 0 ? AppendLarge(@this, valuePointer, value.Length) : @this.Append(valuePointer, value.Length);
			}

			[MethodImpl(MethodImplOptions.NoInlining)]
			static StringBuilder AppendLarge(StringBuilder @this, char* p, int length)
			{
				Contract.Assert(@this is not null);
				Contract.Assert(length < 0);

				// The pointer method will throw if the length is negative, so we need to break it up. 
				@this!.Append(p, int.MaxValue);

				p += int.MaxValue;
				length = unchecked(length - int.MaxValue);

				Contract.Assert(length is > 0 or int.MinValue);

				if (length < 0)
				{
					// If the length was -1 then this will be true.
					@this.Append(p, int.MaxValue);

					p += int.MaxValue;
					length = unchecked(length - int.MaxValue);

					Contract.Assert(length == 1);
				}

				return @this.Append(p, length);
			}
		}
#endif
	}
}