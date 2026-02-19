using System.Buffers;
using System.Diagnostics.Contracts;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace System.Numerics;

partial class NumberParser
{
	internal static unsafe bool TryStringToNumber<TNumber>(ReadOnlySpan<byte> utf8Text, NumberStyles styles, ref TNumber number, NumberFormatInfo info)
		where TNumber : struct, INumberBufferWriter
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
		, allows ref struct
#endif
	{
		const int StackallocSize = 32;

		ArgumentNullException.ThrowIfNull(info);

		fixed (byte* str = utf8Text)
		{
			var strEnd = str + unchecked((nint)(uint)utf8Text.Length);

#if RUNTIME_FEATURE_BYREF_FIELDS
			Span<byte> buffer = stackalloc byte[StackallocSize];
			var internalInfo = new Utf8NumberFormatInfo(info, buffer);
#else
			byte* bufferPtr = stackalloc byte[StackallocSize];
			var internalInfo = new Utf8NumberFormatInfo(info, bufferPtr, StackallocSize);
#endif

			return TryStringToNumber(str, strEnd, styles, ref number, ref internalInfo, new Utf8CharFactory());
		}
	}
}

file struct Utf8CharFactory : IUtfCharFactory<byte>
{
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	readonly byte IUtfCharFactory<byte>.CreateChecked(byte value) => value;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	readonly byte IUtfCharFactory<byte>.CreateChecked(char value) => checked((byte)value);
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	readonly byte IUtfCharFactory<byte>.CreateChecked(int value) => checked((byte)value);
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	readonly byte IUtfCharFactory<byte>.CreateChecked(uint value) => checked((byte)value);
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	readonly byte IUtfCharFactory<byte>.CreateChecked(ulong value) => checked((byte)value);
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	readonly uint IUtfCharFactory<byte>.CreateUInt32Checked(byte value) => value;
}

file
#if RUNTIME_FEATURE_BYREF_FIELDS
	ref
#else
		unsafe
#endif
	struct Utf8NumberFormatInfo : INumberFormatInfo<byte>, IDisposable
{
	private readonly NumberFormatInfo info;
#if RUNTIME_FEATURE_BYREF_FIELDS
	private readonly Span<byte> buffer;
#else
		private readonly byte* bufferPtr;
		private readonly int bufferLength;
#endif
	private int bufferStart;

	[Flags]
	private enum Property : byte
	{
		None = 0,

		CurrencySymbol = 1 << 0,
		CurrencyDecimalSeparator = 1 << 1,
		CurrencyGroupSeparator = 1 << 2,
		NumberDecimalSeparator = 1 << 3,
		NumberGroupSeparator = 1 << 4,
		PositiveSign = 1 << 5,
		NegativeSign = 1 << 6,
	}

	private Property initialisedProperties;
	private Utf8Bytes currencySymbol, currencyDecimalSeparator, currencyGroupSeparator, numberDecimalSeparator, numberGroupSeparator, positiveSign, negativeSign;
	private bool allowHyphenDuringParsing;

	private Utf8Bytes CreateUtf8Bytes(string value)
	{
		ArgumentNullException.ThrowIfNull(value);

		var byteCount = Encoding.UTF8.GetByteCount(value);

		var bufferStart = this.bufferStart;
#if RUNTIME_FEATURE_BYREF_FIELDS
		var buffer = this.buffer.Slice(bufferStart);

		if (unchecked((uint)byteCount <= (uint)buffer.Length))
		{
			var writtenCount = Encoding.UTF8.GetBytes(value.AsSpan(), buffer);

			Contract.Assert(writtenCount == byteCount);

			ReadOnlySpan<byte> span = buffer.Slice(0, writtenCount);
			this.bufferStart = unchecked(bufferStart + writtenCount);

			return new Utf8Bytes(span);
		}
#else
			var bufferLength = this.bufferLength;

			Contract.Assert(unchecked((uint)bufferStart <= (uint)bufferLength));

			var remainingBufferLength = unchecked(bufferLength - bufferStart);

			if (unchecked((uint)byteCount <= (uint)remainingBufferLength))
			{
				var ptr = this.bufferPtr + unchecked((nint)(uint)bufferStart);
				fixed (char* valuePtr = value)
				{
					var writtenCount = Encoding.UTF8.GetBytes(valuePtr, value.Length, ptr, remainingBufferLength);

					Contract.Assert(writtenCount == byteCount);

					this.bufferStart = unchecked(bufferStart + writtenCount);

					return new(ptr, writtenCount);
				}
			}
#endif
		var rentedArray = ArrayPool<byte>.Shared.Rent(byteCount);
		try
		{
			var writtenCount = Encoding.UTF8.GetBytes(value, 0, value.Length, rentedArray, 0);

			Contract.Assert(writtenCount == byteCount);

			return new(rentedArray, writtenCount);
		}
		catch (Exception)
		{
			ArrayPool<byte>.Shared.Return(rentedArray);
			throw;
		}
	}



#if RUNTIME_FEATURE_BYREF_FIELDS
	public Utf8NumberFormatInfo(NumberFormatInfo info, Span<byte> buffer)
	{
		this.info = info;
		this.buffer = buffer;
		this.bufferStart = 0;
	}
#else
		public Utf8NumberFormatInfo(NumberFormatInfo info, byte* buffer, int bufferLength)
		{
			this.info = info;
			this.bufferPtr = buffer;
			this.bufferLength = bufferLength;
			this.bufferStart = 0;
		}
#endif

	public ReadOnlySpan<byte> CurrencySymbol
	{
		get
		{
			if ((this.initialisedProperties & Property.CurrencySymbol) != 0)
				return this.currencySymbol.Span;

			return this.Init(ref this.currencySymbol, Property.CurrencySymbol, this.info.CurrencySymbol).Span;
		}
	}
	public ReadOnlySpan<byte> CurrencyDecimalSeparator
	{
		get
		{
			if ((this.initialisedProperties & Property.CurrencyDecimalSeparator) != 0)
				return this.currencyDecimalSeparator.Span;

			return this.Init(ref this.currencyDecimalSeparator, Property.CurrencyDecimalSeparator, this.info.CurrencyDecimalSeparator).Span;
		}
	}
	public ReadOnlySpan<byte> CurrencyGroupSeparator
	{
		get
		{
			if ((this.initialisedProperties & Property.CurrencyGroupSeparator) != 0)
				return this.currencyGroupSeparator.Span;

			return this.Init(ref this.currencyGroupSeparator, Property.CurrencyGroupSeparator, this.info.CurrencyGroupSeparator).Span;
		}
	}
	public ReadOnlySpan<byte> NumberDecimalSeparator
	{
		get
		{
			if ((this.initialisedProperties & Property.NumberDecimalSeparator) != 0)
				return this.numberDecimalSeparator.Span;

			return this.Init(ref this.numberDecimalSeparator, Property.NumberDecimalSeparator, this.info.NumberDecimalSeparator).Span;
		}
	}
	public ReadOnlySpan<byte> NumberGroupSeparator
	{
		get
		{
			if ((this.initialisedProperties & Property.NumberGroupSeparator) != 0)
				return this.numberGroupSeparator.Span;

			return this.Init(ref this.numberGroupSeparator, Property.NumberGroupSeparator, this.info.NumberGroupSeparator).Span;
		}
	}
	public ReadOnlySpan<byte> PositiveSign
	{
		get
		{
			if ((this.initialisedProperties & Property.PositiveSign) != 0)
				return this.positiveSign.Span;

			return this.Init(ref this.positiveSign, Property.PositiveSign, this.info.PositiveSign).Span;
		}
	}
	public ReadOnlySpan<byte> NegativeSign => this.GetNegativeSign(out _).Span;
	private Utf8Bytes GetNegativeSign(out bool allowHyphenDuringParsing)
	{
		if ((this.initialisedProperties & Property.NegativeSign) != 0)
		{
			allowHyphenDuringParsing = this.allowHyphenDuringParsing;
			return this.negativeSign;
		}

		var text = this.info.NegativeSign;

		this.allowHyphenDuringParsing = allowHyphenDuringParsing = NumberParser.ShouldAllowHyphenDuringParsing(text);
		return this.Init(ref this.negativeSign, Property.NegativeSign, text);
	}

	private Utf8Bytes Init(scoped ref Utf8Bytes location, Property property, string text)
	{
		var utf8Bytes = this.CreateUtf8Bytes(text);
		location = utf8Bytes;
		this.initialisedProperties |= property;
		return utf8Bytes;
	}

	public readonly int NumberNegativePattern => this.info.NumberNegativePattern;
	public bool AllowHyphenDuringParsing
	{
		get
		{
			_ = GetNegativeSign(out var allowHyphenDuringParsing);
			return allowHyphenDuringParsing;
		}
	}


	public void Dispose()
	{
		this.initialisedProperties = default;
		this.currencySymbol.Dispose();
		this.currencyDecimalSeparator.Dispose();
		this.currencyGroupSeparator.Dispose();
		this.numberDecimalSeparator.Dispose();
		this.numberGroupSeparator.Dispose();
		this.positiveSign.Dispose();
		this.negativeSign.Dispose();
		this.bufferStart = 0;
	}

	private
#if RUNTIME_FEATURE_BYREF_FIELDS
	ref
#else
		unsafe
#endif
	struct Utf8Bytes : IDisposable
	{
#if RUNTIME_FEATURE_BYREF_FIELDS && NET5_0_OR_GREATER
		public Utf8Bytes(ReadOnlySpan<byte> span)
		{
			this.reference = ref MemoryMarshal.GetReference(span);
			this.length = span.Length;
		}

		private ref readonly byte reference;
#else
			public Utf8Bytes(byte* ptr, int length)
			{
				this.ptr = ptr;
				this.length = length;
			}

			private byte* ptr;
#endif

		public Utf8Bytes(byte[] rentedArray, int length)
		{
			Contract.Assert(rentedArray is not null);
			Contract.Assert(rentedArray is null || unchecked((uint)length <= (uint)rentedArray.Length));

#if RUNTIME_FEATURE_BYREF_FIELDS && NET5_0_OR_GREATER
			this.reference = ref MemoryMarshal.GetArrayDataReference(rentedArray!);
#endif
			this.rentedArray = rentedArray;
			this.length = length;
		}

		private int length;
		private byte[]? rentedArray;

		public readonly ReadOnlySpan<byte> Span
		{
			get
			{
#if RUNTIME_FEATURE_BYREF_FIELDS && NET5_0_OR_GREATER
				return MemoryMarshal.CreateReadOnlySpan(ref Unsafe.AsRef(in this.reference), this.length);
#else
					var length = this.length;
					var rentedArray = this.rentedArray;

					if (rentedArray is not null)
						return new(rentedArray, 0, length);

					return new(this.ptr, length);
#endif
			}
		}

		public void Dispose()
		{
			var length = this.length;
			this.length = 0;

#if RUNTIME_FEATURE_BYREF_FIELDS && NET5_0_OR_GREATER
			this.reference = ref Unsafe.NullRef<byte>();
#else
				this.ptr = null;
#endif
			var rentedArray = this.rentedArray;
			this.rentedArray = null;

			if (rentedArray is not null)
				ReturnArray(rentedArray, length);

			static void ReturnArray(byte[] rentedArray, int length)
			{
				Contract.Assert(rentedArray is not null);

				var clearArray = true;
				try
				{
					if (unchecked((uint)length <= (uint)rentedArray!.Length))
					{
						if (length != 0)
							Array.Clear(rentedArray, 0, length);

						clearArray = false;
					}
				}
				finally
				{
					ArrayPool<byte>.Shared.Return(rentedArray, clearArray: clearArray);
				}
			}
		}
	}
}
