namespace Smart.Windows.Internal;

using System.Diagnostics.CodeAnalysis;
using System.Reflection;

internal static class MethodHelper
{
    [RequiresUnreferencedCode("Uses GetRuntimeMethods to find method by name; method metadata may be trimmed.")]
    public static MethodInfo? FindMethod(Type type, string name, Type? argumentType, bool argumentSpecified)
    {
        var parameterless = default(MethodInfo);
        var first = default(MethodInfo);
        var matched = default(MethodInfo);
        var matchedType = default(Type);
        foreach (var method in type.GetRuntimeMethods())
        {
            if (method.Name != name)
            {
                continue;
            }

            var parameters = method.GetParameters();
            if (parameters.Length == 0)
            {
                parameterless ??= method;
            }
            else if (parameters.Length == 1)
            {
                first ??= method;

                var parameterType = parameters[0].ParameterType;
                if (IsAssignable(parameterType, argumentType) && ((matchedType is null) || IsMoreSpecific(parameterType, matchedType)))
                {
                    matched = method;
                    matchedType = parameterType;
                }
            }
        }

        if (argumentType is null)
        {
            return (argumentSpecified ? matched ?? parameterless : parameterless ?? matched) ?? first;
        }

        return matched ?? parameterless ?? (argumentSpecified ? null : first);
    }

    private static bool IsAssignable(Type parameterType, Type? argumentType) =>
        argumentType is null
            ? !parameterType.IsValueType || (Nullable.GetUnderlyingType(parameterType) is not null)
            : parameterType.IsAssignableFrom(argumentType);

    private static bool IsMoreSpecific(Type type, Type other) =>
        (type != other) && other.IsAssignableFrom(type);
}
