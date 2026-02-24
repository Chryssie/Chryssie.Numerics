#if !(NETCOREAPP2_1_OR_GREATER || NETSTANDARD2_1_OR_GREATER)
global using static System.Extensions.TypeIsByRefLikeExtension;
#endif

using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.Contracts;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace System.Extensions;

internal static class TypeIsByRefLikeExtension
{
	[Conditional("DEBUG"), Conditional("CONTRACTS_FULL")]
	private static void AssertIsByRefLikeViaAttributes(Type type, bool value)
		=> Contract.Assert(!IsByRefLikeViaAttributes(type) || value, $"A type has the [{IsByRefLikeAttributeMetadataName}] attribute, but isn't being detected by the runtime as a by-ref like attribute.");

#if DEBUG || CONTRACTS_FULL || NETCOREAPP2_1_OR_GREATER || NETSTANDARD2_1_OR_GREATER
	private const string IsByRefLikeAttributeMetadataName = "System.Runtime.CompilerServices.IsByRefLikeAttribute";

	/// <summary>Gets a value that indicates whether the type is a byref-like structure without referring to the <see cref="Type.IsByRefLike"/> property.</summary>
	/// <remarks>
	/// <para>See <see href="https://github.com/dotnet/runtime/blob/f704cce5c4b12d072a060ee4902e43583d9450cf/src/libraries/System.Text.Json/src/System/Text/Json/Serialization/Metadata/JsonTypeInfo.cs#L1301-L1311">here</see> for source.</para>
	/// <para>This is used to determine if the <see cref="Type.IsByRefLike"/> property functions in the expected way for types with the attribute but not the metadata.</para>
	/// </remarks>
	private static bool IsByRefLikeViaAttributes(Type type)
	{
		if (type.IsValueType)
		{
			var attributes = type.GetCustomAttributes(inherit: false);

			for (var i = 0; i < attributes.Length; i++)
			{
				if (attributes[i].GetType().FullName is IsByRefLikeAttributeMetadataName)
					return true;
			}
		}

		return false;
	}
#endif

#if NETCOREAPP2_1_OR_GREATER || NETSTANDARD2_1_OR_GREATER
	/// <inheritdoc cref="Type.IsByRefLike"/>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[Diagnostics.CodeAnalysis.SuppressMessage("Style", "IDE1006:Naming Styles", Justification = """This is to match the extension "property" without actually introducing it as an extension. To maintain binary compatibility without polluting intellisense.""")]
	public static bool get_IsByRefLike(Type type)
	{
		var value = type.IsByRefLike;
		AssertIsByRefLikeViaAttributes(type, value);
		return value;
	}
#else
	private static readonly Func<Type, bool> get_IsByRefLikeFunc = Getget_IsByRefLikeFunc();

	private static Func<Type, bool> Getget_IsByRefLikeFunc()
	{
		var property = typeof(Type).GetProperty("IsByRefLike", BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly, binder: default, returnType: typeof(bool), Type.EmptyTypes, modifiers: default);
		
		// The property *might* be available even if we can't see at compile-time. Prefer that over the attributes as it's probably more accurate and faster.
		if (property is not null)
		{
			var getMethod = property.GetMethod;

			Contract.Assert(getMethod is { IsPublic: true, });

			if (getMethod is { IsPublic: true, })
			{
				var get_IsByRefLikeFunc = getMethod.CreateDelegate<Func<Type, bool>>();

#if DEBUG || CONTRACTS_FULL
				var get_IsByRefLikeFuncCore = get_IsByRefLikeFunc;
				get_IsByRefLikeFunc = (Type type) =>
				{
					var value = get_IsByRefLikeFuncCore(type);
					AssertIsByRefLikeViaAttributes(type, value);
					return value;
				};
#endif
				return get_IsByRefLikeFunc;
			}
		}

		return IsByRefLikeViaAttributes;
	}

	extension(Type type)
	{
		/// <summary>Gets a value that indicates whether the type is a byref-like structure.</summary>
		/// <value><see langword="true"/> if the <see cref="Type"/> is a byref-like structure; otherwise, <see langword="false"/>.</value>
		/// <remarks>
		/// <para>Byref-like structures are declared using <c>ref struct</c> keyword in C#. An instance of the byref-like structure can't be placed on the managed heap. For more information, see <see href="https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/struct#ref-struct">Ref struct</see>.</para>
		/// <para>This </para>
		/// </remarks>
		public bool IsByRefLike
		{
			get
			{
				Contract.Assert(typeof(Type).GetProperty("IsByRefLike", Reflection.BindingFlags.Public | Reflection.BindingFlags.Instance | Reflection.BindingFlags.DeclaredOnly, binder: default, returnType: typeof(bool), Type.EmptyTypes, modifiers: default) is { GetMethod.IsPublic: true, });

				if (!type.IsValueType)
					return false;

				// See: https://github.com/dotnet/runtime/blob/f704cce5c4b12d072a060ee4902e43583d9450cf/src/libraries/System.Text.Json/src/System/Text/Json/Serialization/Metadata/JsonTypeInfo.cs#L1301-L1311
				var attributes = type.GetCustomAttributes(inherit: false);

				for (var i = 0; i < attributes.Length; i++)
				{
					if (attributes[i].GetType().FullName is IsByRefLikeAttributeMetadataName)
						return true;
				}

				return false;
			}
		}
	}
#endif
}