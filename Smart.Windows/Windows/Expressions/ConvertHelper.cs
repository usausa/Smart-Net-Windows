namespace Smart.Windows.Expressions;

using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;

public static class ConvertHelper
{
    [RequiresUnreferencedCode("Uses TypeDescriptor which is not trim-compatible")]
    public static object? Convert(Type targetType, object value)
    {
        if (targetType == value.GetType())
        {
            return value;
        }

#pragma warning disable CA1031
        try
        {
            if (value is string str)
            {
                var typeConverter = TypeDescriptor.GetConverter(targetType);
                if (typeConverter.CanConvertFrom(typeof(string)))
                {
                    return typeConverter.ConvertFromInvariantString(str);
                }
            }

            return System.Convert.ChangeType(value, targetType, CultureInfo.CurrentCulture);
        }
        catch (Exception ex)
        {
            Trace.WriteLine($"Convert failed. targetType=[{targetType}], valueType=[{value.GetType()}], message=[{ex.Message}]");
            return null;
        }
#pragma warning restore CA1031
    }
}
