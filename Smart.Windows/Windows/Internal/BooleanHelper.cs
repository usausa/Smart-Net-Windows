namespace Smart.Windows.Internal;

using System.Globalization;

internal static class BooleanHelper
{
    public static bool TryConvert(object? value, CultureInfo culture, out bool result)
    {
        switch (value)
        {
            case bool boolValue:
                result = boolValue;
                return true;
            case null:
                result = false;
                return true;
            case string text:
                return Boolean.TryParse(text, out result);
            case IConvertible convertible and not (char or DateTime or DBNull):
                result = convertible.ToBoolean(culture);
                return true;
            default:
                result = false;
                return false;
        }
    }
}
