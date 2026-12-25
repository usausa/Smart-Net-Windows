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
        var focused = FocusError(root, out var hasErrors);
        if (!hasErrors)
        {
            return;
        }

        if (!focused)
        {
            Dispatcher.BeginInvoke(DispatcherPriority.Loaded, new SendOrPostCallback(static x => FocusError((DependencyObject)x!, out _)), root);
        }

        if (parameter is CancelEventArgs args)
        {
            args.Cancel = true;
        }
    }

    private static bool FocusError(DependencyObject root, out bool hasErrors)
    {
        hasErrors = false;
        var target = FindTarget(root, false, ref hasErrors) ?? FindTarget(root, true, ref hasErrors);
        target?.Focus();
        return target is not null;
    }

    private static UIElement? FindTarget(DependencyObject parent, bool logical, ref bool hasErrors)
    {
        if (logical && (parent is FrameworkElement or ContentElement))
        {
            foreach (var child in LogicalTreeHelper.GetChildren(parent))
            {
                if ((child is DependencyObject obj) && (CheckTarget(obj, true, ref hasErrors) is { } target))
                {
                    return target;
                }
            }
        }
        else if (parent is Visual)
        {
            var count = VisualTreeHelper.GetChildrenCount(parent);
            for (var i = 0; i < count; i++)
            {
                if (CheckTarget(VisualTreeHelper.GetChild(parent, i), logical, ref hasErrors) is { } target)
                {
                    return target;
                }
            }
        }

        return null;
    }

    private static UIElement? CheckTarget(DependencyObject obj, bool logical, ref bool hasErrors)
    {
        if ((obj is UIElement element) && Validation.GetHasError(element))
        {
            hasErrors = true;
            if (element is { Focusable: true, IsEnabled: true, IsVisible: true })
            {
                return element;
            }
        }

        return FindTarget(obj, logical, ref hasErrors);
    }
}
