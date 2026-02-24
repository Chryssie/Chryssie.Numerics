using System.Buffers;
using System.Diagnostics.Contracts;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;

namespace System.Numerics;

partial class NumberParser
{
	internal static unsafe bool TryStringToNumber<TNumber>(ReadOnlySpan<byte> utf8Text, NumberStyles styles, scoped ref TNumber number, NumberFormatInfo info)
		where TNumber : struct, INumberBufferWriter
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
		, allows ref struct
#endif
	{
		const int StackallocSize = 32;

		ArgumentNullException.ThrowIfNull(info);

		fixed (byte* str = &MemoryMarshal.GetReference(utf8Text))
		{
			var strEnd = str + unchecked((nint)(uint)utf8Text.Length);

#if RUNTIME_FEATURE_BYREFLIKE_GENERICS && RUNTIME_FEATURE_BYREF_FIELDS
			scoped var buffer = new GenericSpan<byte>(stackalloc byte[StackallocSize]);
#else
			byte* bufferPtr = stackalloc byte[StackallocSize];
			var buffer = new GenericSpan<byte>(bufferPtr, StackallocSize);
#endif
			var internalInfo = new Utf8NumberFormatInfo(info, buffer);

			return TryStringToNumber(str, strEnd, styles, ref number, ref internalInfo);
		}
	}
}

file
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS && RUNTIME_FEATURE_BYREF_FIELDS
	ref
#else
	unsafe
#endif
	struct Utf8NumberFormatInfo : INumberFormatInfo<byte>, IDisposable
{
	private readonly NumberFormatInfo info;
	private GenericSpan<byte> buffer;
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
		int writtenCount;

		var bufferStart = this.bufferStart;
		var buffer = this.buffer.Slice(bufferStart);

		if (unchecked((uint)byteCount <= (uint)buffer.Length))
		{
			writtenCount = Encoding.UTF8.GetBytes(value, buffer);

			Contract.Assert(writtenCount == byteCount);

			var span = buffer.Slice(0, writtenCount);
			this.bufferStart = unchecked(bufferStart + writtenCount);

			return new Utf8Bytes(span);
		}

#if !SUPPORTS_ARRAY_POOL
		return new(Encoding.UTF8.GetBytes(value));
#else
		var rentedArray = ArrayPool<byte>.Shared.Rent(byteCount);
		try
		{
			writtenCount = Encoding.UTF8.GetBytes(value, 0, value.Length, rentedArray, 0);

			Contract.Assert(writtenCount == byteCount);

			return new(rentedArray, writtenCount);
		}
		catch (Exception)
		{
			ArrayPool<byte>.Shared.Return(rentedArray);
			throw;
		}
#endif
	}

	public Utf8NumberFormatInfo(NumberFormatInfo info, GenericSpan<byte> buffer)
	{
		this.info = info;
		this.buffer = buffer;
	}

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
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS && RUNTIME_FEATURE_BYREF_FIELDS
		ref
#else
		unsafe
#endif
	struct Utf8Bytes : IDisposable
	{
		private ReadOnlyGenericReference<byte> reference;
		private int length;

		public Utf8Bytes(ReadOnlyGenericSpan<byte> span)
		{
			this.reference = span.GetReference();
			this.length = span.Length;
		}

#if SUPPORTS_ARRAY_POOL
		private byte[]? rentedArray;
		public Utf8Bytes(byte[] rentedArray, int length)
		{
			Contract.Assert(rentedArray is not null);
			Contract.Assert(rentedArray is null || unchecked((uint)length <= (uint)rentedArray.Length));

			this.rentedArray = rentedArray;
			this.length = length;
		}
#else
		private byte[]? array;
		public Utf8Bytes(byte[] array)
		{
			Contract.Assert(array is not null);

			this.array = array;
		}
#endif

		public readonly ReadOnlySpan<byte> Span
		{
			get
			{
#if SUPPORTS_ARRAY_POOL
				var rentedArray = this.rentedArray;

				if (rentedArray is not null)
					return new(rentedArray, 0, this.length);
#else
				var array = this.array;

				if (array is not null)
					return new(array);
#endif

				return new ReadOnlyGenericSpan<byte>(this.reference, this.length);
			}
		}

		public void Dispose()
		{
			var length = this.length;
			this.length = 0;

			this.reference = default;


#if !SUPPORTS_ARRAY_POOL
			this.array = null;
#else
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
#endif
		}
	}
}
