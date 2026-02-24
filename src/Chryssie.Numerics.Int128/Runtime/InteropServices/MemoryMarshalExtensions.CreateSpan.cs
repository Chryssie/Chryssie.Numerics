using System.ComponentModel;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace System.Runtime.InteropServices;

static partial class MemoryMarshalExtensions
{
#if NETCOREAPP2_1_OR_GREATER || NETSTANDARD2_1_OR_GREATER
	extension(MemoryMarshal)
	{
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static bool CanCreateSpan { [MethodImpl(MethodImplOptions.AggressiveInlining)] get => true; }
	}

#if !NET8_0_OR_GREATER
	extension(MemoryMarshal)
	{
		/// <inheritdoc cref="MemoryMarshal.CreateReadOnlySpan{T}(ref T, int)"/>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ReadOnlySpan<T> CreateReadOnlySpan<T>(scoped ref readonly T reference, int length)
			=> MemoryMarshal.CreateReadOnlySpan(ref Unsafe.AsRef(in reference), length);
	}
#else
	/// <inheritdoc cref="MemoryMarshal.CreateReadOnlySpan{T}(ref readonly T, int)"/>
	[MethodImpl(MethodImplOptions.AggressiveInlining), EditorBrowsable(EditorBrowsableState.Never)]
	public static ReadOnlySpan<T> CreateReadOnlySpan<T>(scoped ref readonly T reference, int length)
		=> MemoryMarshal.CreateReadOnlySpan(in reference, length);
#endif

	/// <inheritdoc cref="MemoryMarshal.CreateSpan{T}(ref T, int)"/>
	[MethodImpl(MethodImplOptions.AggressiveInlining), EditorBrowsable(EditorBrowsableState.Never)]
	public static Span<T> CreateSpan<T>(scoped ref T reference, int length)
		=> MemoryMarshal.CreateSpan(ref reference, length);
		
	
#elif !NETCOREAPP && !NETSTANDARD
	extension(MemoryMarshal)
	{

		[Obsolete("Not supported on this platform.")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static ReadOnlySpan<T> CreateReadOnlySpan<T>(scoped ref readonly T reference, int length)
			=> throw new PlatformNotSupportedException();
		[Obsolete("Not supported on this platform.")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static Span<T> CreateSpan<T>(scoped ref T reference, int length)
			=> throw new PlatformNotSupportedException();

		public static bool CanCreateSpan { [MethodImpl(MethodImplOptions.AggressiveInlining)] get => false; }
	}
#else
	extension(MemoryMarshal)
	{

		public static ReadOnlySpan<T> CreateReadOnlySpan<T>(scoped ref readonly T reference, int length)
			=> CreateSpanHelper.CreateReadOnlySpan(in reference, length);
		public static Span<T> CreateSpan<T>(scoped ref T reference, int length)
			=> CreateSpanHelper.CreateSpan(ref reference, length);

		public static bool CanCreateSpan { [MethodImpl(MethodImplOptions.AggressiveInlining)] get => CreateSpanHelper.CanCreateSpan; }
	}
#endif
}

#if !(NETCOREAPP2_1_OR_GREATER || NETSTANDARD2_1_OR_GREATER) && (NETCOREAPP || NETSTANDARD)

file static class CreateSpanHelper
{
	private static readonly MethodInfo? createSpanMethodDefinition, createReadOnlySpanMethodDefinition;

	public static bool CanCreateSpan => createSpanMethodDefinition is not null;

	static CreateSpanHelper()
	{
		var declaredMethods = typeof(MemoryMarshal).GetTypeInfo().DeclaredMethods;

		foreach (var method in declaredMethods)
		{
			if (IsCreateSpanMethodDefinition(method, "CreateSpan", typeof(Span<>)))
			{
				createSpanMethodDefinition = method;
				goto HasCreateSpan;
			}
		}

		return;

	HasCreateSpan:
		foreach (var method in declaredMethods)
		{
			if (IsCreateSpanMethodDefinition(method, "CreateReadOnlySpan", typeof(ReadOnlySpan<>)))
			{
				createReadOnlySpanMethodDefinition = method;
				return;
			}
		}

		static bool IsCreateSpanMethodDefinition(MethodInfo method, string methodName, Type returnTypeGenericTypeDefinition)
		{
			if (method is not { IsPublic: true, IsStatic: true, } || method.Name != methodName)
				return false;

			Type genericArgument;

			{
				var genericArguments = method.GetGenericArguments();

				if (genericArguments.Length != 1)
					return false;

				genericArgument = genericArguments[0];
			}

			{
				var returnType = method.ReturnType;

				if (!returnType.IsGenericType || returnType.GetGenericTypeDefinition() != returnTypeGenericTypeDefinition)
					return false;

				var returnTypeGenericArguments = returnType.GetGenericArguments();

				if (returnTypeGenericArguments.Length != 1 || returnTypeGenericArguments[0] != genericArgument)
					return false;
			}

			var parameters = method.GetParameters();

			if (parameters.Length != 2)
				return false;

			if (parameters[1].ParameterType != typeof(int))
				return false;

			var parameterType = parameters[0].ParameterType;

			return parameterType.IsByRef && parameterType.GetElementType() == genericArgument;
		}
	}

	private delegate ReadOnlySpan<T> CreateReadOnlySpanFunc<T>(scoped ref readonly T reference, int length);
	private delegate Span<T> CreateSpanFunc<T>(scoped ref T reference, int length);

	public static Span<T> CreateSpan<T>(scoped ref T reference, int length) => Funcs<T>.CreateSpan(ref reference, length);
	public static ReadOnlySpan<T> CreateReadOnlySpan<T>(scoped ref readonly T reference, int length) => Funcs<T>.CreateReadOnlySpan(in reference, length);

	private static class Funcs<T>
	{
		public static readonly CreateSpanFunc<T> CreateSpan;
		public static readonly CreateReadOnlySpanFunc<T> CreateReadOnlySpan;

		static Funcs()
		{
			var createReadOnlySpanFunc = createSpanMethodDefinition?.MakeGenericMethod(typeof(T)).CreateDelegate<CreateSpanFunc<T>>();
			CreateSpan = createReadOnlySpanFunc ?? CreateSpanPlatformNotSupported;

			CreateReadOnlySpan = createReadOnlySpanMethodDefinition?.MakeGenericMethod(typeof(T)).CreateDelegate<CreateReadOnlySpanFunc<T>>() ?? (createReadOnlySpanFunc is null ? CreateReadOnlySpanPlatformNotSupported : FallbackCreateReadOnlySpan);

			static ReadOnlySpan<T> FallbackCreateReadOnlySpan(scoped ref readonly T reference, int length) => CreateSpan!(ref Unsafe.AsRef(in reference), length);
			static Span<T> CreateSpanPlatformNotSupported(scoped ref T reference, int length) => throw new NotSupportedException();
			static ReadOnlySpan<T> CreateReadOnlySpanPlatformNotSupported(scoped ref readonly T reference, int length) => throw new NotSupportedException();
		}
	}
}
#endif
