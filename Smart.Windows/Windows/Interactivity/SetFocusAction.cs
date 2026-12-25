namespace Smart.Windows.Interactivity;

using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;

using Microsoft.Xaml.Behaviors;

[TypeConstraint(typeof(DependencyObject))]
public sealed class SetFocusAction : TriggerAction<DependencyObject>
{
    public static readonly DependencyProperty TargetObjectProperty = DependencyProperty.Register(
        nameof(TargetObject),
        typeof(FrameworkElement),
        typeof(SetFocusAction));

    public FrameworkElement? TargetObject
    {
        get => (FrameworkElement)GetValue(TargetObjectProperty);
        set => SetValue(TargetObjectProperty, value);
    }

    protected override void Invoke(object parameter)
    {
        var element = TargetObject ?? (AssociatedObject as FrameworkElement);
        if (element is null)
        {
            return;
        }

        if (!element.Focus() && !element.IsKeyboardFocusWithin)
        {
            var fs = FocusManager.GetFocusScope(element);
            FocusManager.SetFocusedElement(fs, element);

            if (!element.IsVisible || !element.IsEnabled)
            {
                PostFocus(fs, element);
            }
        }
    }

    private static void PostFocus(DependencyObject scope, FrameworkElement element) =>
        element.Dispatcher.BeginInvoke(DispatcherPriority.Loaded, () =>
        {
            if (ReferenceEquals(FocusManager.GetFocusedElement(scope), element) && element.IsVisible && element.IsEnabled)
            {
                FocusManager.SetFocusedElement(scope, null);
                element.Focus();
            }
        });
}
