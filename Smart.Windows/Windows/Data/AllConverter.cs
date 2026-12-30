namespace Smart.Windows.Data;

using System.Globalization;
using System.Windows;
using System.Windows.Data;

using Smart.Windows.Internal;

public sealed class AllConverter : IMultiValueConverter
{
    private static readonly object BoxedTrue = true;
    private static readonly object BoxedFalse = false;

    public bool Invert { get; set; }

    public object Convert(object?[] values, Type targetType, object? parameter, CultureInfo culture)
    {
        if (values.Contains(DependencyProperty.UnsetValue))
        {
            return DependencyProperty.UnsetValue;
        }

        foreach (var value in values)
        {
            if (!BooleanHelper.TryConvert(value, culture, out var result))
            {
                return DependencyProperty.UnsetValue;
            }

            if (!result)
            {
                return Invert ? BoxedTrue : BoxedFalse;
            }
        }

        return Invert ? BoxedFalse : BoxedTrue;
    }

    public object?[] ConvertBack(object? value, Type[] targetTypes, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
