namespace Smart.Windows.Interactivity;

using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

using Microsoft.Xaml.Behaviors;

[TypeConstraint(typeof(DependencyObject))]
public sealed class ValidationErrorFocusAction : TriggerAction<DependencyObject>
{
    protected override void Invoke(object parameter)
    {
        var root = AssociatedObject;
        var elements = FindErrors(root);
        if (elements.Count > 0)
        {
            if (!FocusFirst(elements))
            {
                Dispatcher.BeginInvoke(DispatcherPriority.Loaded, () => FocusFirst(FindErrors(root)));
            }

            if (parameter is CancelEventArgs args)
            {
                args.Cancel = true;
            }
        }
    }

    private static List<UIElement> FindErrors(DependencyObject root) =>
        FindVisualChildren(root)
            .Concat(root.FindChildren<UIElement>())
            .Where(Validation.GetHasError)
            .ToList();

    private static bool FocusFirst(List<UIElement> elements)
    {
        var target = elements.Find(static x => x is { Focusable: true, IsEnabled: true, IsVisible: true });
        target?.Focus();
        return target is not null;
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
