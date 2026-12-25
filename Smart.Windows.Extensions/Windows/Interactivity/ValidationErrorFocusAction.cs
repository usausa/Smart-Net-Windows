namespace Smart.Windows.Interactivity;

using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

using Microsoft.Xaml.Behaviors;

[TypeConstraint(typeof(DependencyObject))]
public sealed class ValidationErrorFocusAction : TriggerAction<DependencyObject>
{
    protected override void Invoke(object parameter)
    {
        var elements = FindVisualChildren(AssociatedObject)
            .Concat(AssociatedObject.FindChildren<UIElement>())
            .Where(Validation.GetHasError)
            .ToList();
        if (elements.Count > 0)
        {
            elements.Find(static x => x is { Focusable: true, IsEnabled: true, IsVisible: true })?.Focus();

            if (parameter is CancelEventArgs args)
            {
                args.Cancel = true;
            }
        }
    }

    private static IEnumerable<UIElement> FindVisualChildren(DependencyObject parent)
    {
        var count = parent is Visual ? VisualTreeHelper.GetChildrenCount(parent) : 0;
        for (var i = 0; i < count; i++)
        {
            var child = VisualTreeHelper.GetChild(parent, i);
            if (child is UIElement element)
            {
                yield return element;
            }

            foreach (var descendant in FindVisualChildren(child))
            {
                yield return descendant;
            }
        }
    }
}
