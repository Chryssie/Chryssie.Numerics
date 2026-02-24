#if NETCOREAPP2_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
#define SUPPORTS_IS_REFERENCE_OR_CONTAINS_REFERENCES
#endif
#if NETSTANDARD || NETCOREAPP || NET
#define MAY_SUPPORT_IS_REFERENCE_OR_CONTAINS_REFERENCES
#endif
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Diagnostics.Contracts;
using System.Reflection;

namespace System.Runtime.CompilerServices;

internal static partial class RuntimeHelpersExtensions
{
	extension(RuntimeHelpers)
	{
#if SUPPORTS_IS_REFERENCE_OR_CONTAINS_REFERENCES
		/// <inheritdoc cref="RuntimeHelpers.IsReferenceOrContainsReferences{T}"/>
		[EditorBrowsable(EditorBrowsableState.Never)]
#else
		/// <summary>Returns a value that indicates whether the specified type is a reference type or a value type that contains references or by-refs.</summary>
		/// <typeparam name="T">The type.</typeparam>
		/// <returns><see langword="true"/> if the given type is a reference type or a value type that contains references or by-refs; otherwise, <see langword="false"/>.</returns>
#endif
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsReferenceOrContainsReferences<T>()
#if RUNTIME_FEATURE_BYREFLIKE_GENERICS
			where T : allows ref struct
#endif
#if SUPPORTS_IS_REFERENCE_OR_CONTAINS_REFERENCES
			=> RuntimeHelpers.IsReferenceOrContainsReferences<T>();
#else
			=> IsReferenceOrContainsReferencesHelper.IsReferenceOrContainsReferences<T>();
#endif
	}
}

#if !SUPPORTS_IS_REFERENCE_OR_CONTAINS_REFERENCES
file static class IsReferenceOrContainsReferencesHelper
{
	public static bool IsReferenceOrContainsReferences<T>()
	{
#if MAY_SUPPORT_IS_REFERENCE_OR_CONTAINS_REFERENCES
		var methodDefinition = isReferenceOrContainsReferencesMethodDefinition;

		if (methodDefinition is not null)
		{
			var method = methodDefinition.MakeGenericMethod(typeof(T));
			var func = method.CreateDelegate<Func<bool>>();
			return func();
		}
#endif
		if (typeof(T).IsPrimitive)
			return false;

		if (!typeof(T).IsValueType)
			return true;

		// Should optimise away.
		if (typeof(T).IsEnum)
			return false;

		var type = typeof(T);
		if (Nullable.GetUnderlyingType(typeof(T)) is { } underlyingType)
		{
			Contract.Assert(type.IsValueType);
			Contract.Assert(Nullable.GetUnderlyingType(underlyingType) is null);
			type = underlyingType;

			if (type.IsPrimitive || type.IsEnum)
				return false;
		}

		return ContainsReferences(typeof(T));
	}

	private enum IsReferenceOutcome : byte
	{
		NotReference,
		IsReference,
		MayContainReferences,
	}

	private static IsReferenceOutcome IsReference(Type type, out Type targetType)
	{
		Contract.Assert(type is not null);

		if (type!.IsPrimitive)
		{
			targetType = type;
			return IsReferenceOutcome.NotReference;
		}

		if (!type.IsValueType)
		{
			targetType = type;
			return IsReferenceOutcome.IsReference;
		}

		if (type.IsEnum)
		{
			targetType = type;
			return IsReferenceOutcome.NotReference;
		}

		if (Nullable.GetUnderlyingType(type) is { } underlyingType1)
		{
			Contract.Assert(type.IsValueType);
			Contract.Assert(Nullable.GetUnderlyingType(underlyingType1) is null);
			targetType = type = underlyingType1;

			if (type.IsPrimitive || type.IsEnum)
				return IsReferenceOutcome.NotReference;
		}
		else
		{
			targetType = type;
		}


		return IsReferenceOutcome.MayContainReferences;
	}
	private static bool ContainsReferences(Type type)
	{
		ArgumentNullException.ThrowIfNull(type);

		Contract.Assert(IsReference(type, out var targetType) is IsReferenceOutcome.MayContainReferences && type == targetType);

		var field = typeof(PerValue<>).MakeGenericType(type).GetTypeInfo().GetDeclaredField(nameof(PerValue<>.ContainsReferences));

		Contract.Assert(field.IsStatic && field.IsPublic && field.FieldType == typeof(bool));

		return (bool)field.GetValue(null);
	}

	private static class PerValue<T>
	{
		public static readonly bool ContainsReferences;

		static PerValue()
		{
			Contract.Assert(IsReference(typeof(T), out var targetType) is IsReferenceOutcome.MayContainReferences && typeof(T) == targetType);

			foreach(var field in typeof(T).GetTypeInfo().DeclaredFields)
			{
				var outcome = IsReference(field.FieldType, out var underlyingFieldType);

				if (outcome is IsReferenceOutcome.IsReference || outcome is IsReferenceOutcome.MayContainReferences && ContainsReferences(underlyingFieldType))
				{
					ContainsReferences = true;
					break;
				}
			}

			ContainsReferences = false;
		}
	}

	private static bool IsReferenceOrContainsReferencesCore(Type type)
	{
		Contract.Assert(type is not null);

		if (type.GetTypeInfo().IsPrimitive)
			return false;

		if (!type.GetTypeInfo().IsValueType)
			return true;

		if (Nullable.GetUnderlyingType(type) is { } underlyingType)
			type = underlyingType;

		if (type.GetTypeInfo().IsEnum)
			return false;

		foreach(var field in type.GetTypeInfo().DeclaredFields)
		{
			if (!field.IsStatic && IsReferenceOrContainsReferencesCore(field.FieldType))
				return true;
		}

		return false;
	}

#if MAY_SUPPORT_IS_REFERENCE_OR_CONTAINS_REFERENCES
	private static readonly MethodInfo? isReferenceOrContainsReferencesMethodDefinition;

	static IsReferenceOrContainsReferencesHelper()
	{
		foreach (var method in typeof(RuntimeHelpers).GetTypeInfo().DeclaredMethods)
		{
			if (IsReferenceOrContainsReferencesMethod(method))
			{
				isReferenceOrContainsReferencesMethodDefinition = method;
				break;
			}
		}
	}

	static bool IsReferenceOrContainsReferencesMethod([NotNullWhen(true)] MethodInfo? method)
		=> method is not null
		&& method.IsPublic
		&& method.IsStatic
		&& method.IsGenericMethodDefinition
		&& method.DeclaringType == typeof(RuntimeHelpers)
		&& method.ReturnType == typeof(bool)
		&& method.Name is "IsReferenceOrContainsReferences"
		&& method.GetParameters().Length == 0
		&& method.GetGenericArguments().Length == 1;
#endif
}
#endif
