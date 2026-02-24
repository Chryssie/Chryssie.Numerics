using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace System;

partial class ThrowHelper
{
	public static void ThrowZero<T>(T value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		=> throw new ArgumentOutOfRangeException(paramName: paramName, actualValue: value, message: $"{paramName} ('{value}') must be a non-zero value.");

	public static void ThrowNegative<T>(T value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		=> throw new ArgumentOutOfRangeException(paramName: paramName, actualValue: value, message: $"{paramName} ('{value}') must be a non-negative value.");

	public static void ThrowNegativeOrZero<T>(T value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		=> throw new ArgumentOutOfRangeException(paramName: paramName, actualValue: value, message: $"{paramName} ('{value}') must be a non-negative and non-zero value.");

	//public static void ThrowGreaterThan<T>(T value, T other, [CallerArgumentExpression(nameof(value))] string? paramName = null)
	//	=> throw new ArgumentOutOfRangeException(paramName: paramName, actualValue: value, message: $"{paramName} ('{value}') must be less than or equal to '{other}'.");

	//public static void ThrowGreaterThanOrEqual<T>(T value, T other, [CallerArgumentExpression(nameof(value))] string? paramName = null)
	//	=> throw new ArgumentOutOfRangeException(paramName: paramName, actualValue: value, message: $"{paramName} ('{value}') must be less than '{other}'.");

	//public static void ThrowLessThan<T>(T value, T other, [CallerArgumentExpression(nameof(value))] string? paramName = null)
	//	=> throw new ArgumentOutOfRangeException(paramName: paramName, actualValue: value, message: $"{paramName} ('{value}') must be greater than or equal to '{other}'.");

	//public static void ThrowLessThanOrEqual<T>(T value, T other, [CallerArgumentExpression(nameof(value))] string? paramName = null)
	//	=> throw new ArgumentOutOfRangeException(paramName: paramName, actualValue: value, message: $"{paramName} ('{value}') must be greater than '{other}'.");

	//public static void ThrowEqual<T>(T value, T other, [CallerArgumentExpression(nameof(value))] string? paramName = null)
	//	=> throw new ArgumentOutOfRangeException(paramName: paramName, actualValue: value, message: $"{paramName} ('{value}') must not be equal to '{other}'.");

	//public static void ThrowNotEqual<T>(T value, T other, [CallerArgumentExpression(nameof(value))] string? paramName = null)
	//	=> throw new ArgumentOutOfRangeException(paramName: paramName, actualValue: value, message: $"{paramName} ('{value}') must be equal to '{other}'.");

	private static string CreateComparisonMessage<T>(T value, string condition, T other, [CallerArgumentExpression(nameof(value))] string? paramName = null, [CallerArgumentExpression(nameof(other))] string? otherParamName = null)
	{
		if (paramName is not null)
		{
			if (otherParamName is not null)
				return $"{paramName} ('{value}') must {condition} to {otherParamName} ('{other}').";

			return $"{paramName} ('{value}') must {condition} to '{other}'.";
		}
		if (otherParamName is not null)
			return $"'{value}' must {condition} to {otherParamName} ('{other}').";
		else
			return $"'{value}' must {condition} to '{other}'.";

	}

	public static void ThrowGreaterThan<T>(T value, T other, [CallerArgumentExpression(nameof(value))] string? paramName = null, [CallerArgumentExpression(nameof(other))] string? otherParamName = null)
	{
		string message;

		if (paramName is not null && otherParamName is not null)
			message = $"{paramName} ('{value}') must be less than or equal to {otherParamName} ('{other}').";
		else if (paramName is not null)
			message = $"{paramName} ('{value}') must be less than or equal to {otherParamName} ('{other}').";
		else if (otherParamName is not null)
			message = $"{paramName} ('{value}') must be less than or equal to {otherParamName} ('{other}').";
		else
			message = $"{paramName} ('{value}') must be less than or equal to {otherParamName} ('{other}').";

		string message = otherParamName is null ? $"{paramName} ('{value}') must be less than or equal to '{other}'." : $"{paramName} ('{value}') must be less than or equal to {otherParamName} ('{other}').";
		throw new ArgumentOutOfRangeException(paramName: paramName, actualValue: value, message: message);
	}
	public static void ThrowGreaterThanOrEqual<T>(T value, T other, [CallerArgumentExpression(nameof(value))] string? paramName = null, [CallerArgumentExpression(nameof(other))] string? otherParamName = null)
	{
		string message = otherParamName is null ? $"{paramName} ('{value}') must be less than '{other}'." : $"{paramName} ('{value}') must be less than {otherParamName} ('{other}').";
		throw new ArgumentOutOfRangeException(paramName: paramName, actualValue: value, message: message);
	}
	public static void ThrowLessThan<T>(T value, T other, [CallerArgumentExpression(nameof(value))] string? paramName = null, [CallerArgumentExpression(nameof(other))] string? otherParamName = null)
	{
		string message = otherParamName is null ? $"{paramName} ('{value}') must be greater than or equal to '{other}'." : $"{paramName} ('{value}') must be greater than or equal to {otherParamName} ('{other}').";
		throw new ArgumentOutOfRangeException(paramName: paramName, actualValue: value, message: message);
	}
	public static void ThrowLessThanOrEqual<T>(T value, T other, [CallerArgumentExpression(nameof(value))] string? paramName = null, [CallerArgumentExpression(nameof(other))] string? otherParamName = null)
	{
		string message = otherParamName is null ? $"{paramName} ('{value}') must be greater than '{other}'." : $"{paramName} ('{value}') must be greater than {otherParamName} ('{other}').";
		throw new ArgumentOutOfRangeException(paramName: paramName, actualValue: value, message: message);
	}
	public static void ThrowEqual<T>(T value, T other, [CallerArgumentExpression(nameof(value))] string? paramName = null, [CallerArgumentExpression(nameof(other))] string? otherParamName = null)
	{
		string message = otherParamName is null ? $"{paramName} ('{value}') must not be equal to '{other}'." : $"{paramName} ('{value}') must not be equal to {otherParamName} ('{other}').";
		throw new ArgumentOutOfRangeException(paramName: paramName, actualValue: value, message: message);
	}
	public static void ThrowNotEqual<T>(T value, T other, [CallerArgumentExpression(nameof(value))] string? paramName = null, [CallerArgumentExpression(nameof(other))] string? otherParamName = null)
	{
		string message = otherParamName is null ? $"{paramName} ('{value}') must be equal to '{other}'." : $"{paramName} ('{value}') must be equal to {otherParamName} ('{other}').";
		throw new ArgumentOutOfRangeException(paramName: paramName, actualValue: value, message: message);
	}
}
