namespace Smart.Windows.Interactivity;

using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

using Microsoft.Xaml.Behaviors;

[TypeConstraint(typeof(TextBox))]
public sealed class SelectAllTextOnFocusBehavior : Behavior<TextBox>
{
    private bool entering;

    private bool pressing;

    protected override void OnAttached()
    {
        base.OnAttached();

        AssociatedObject.GotFocus += OnGotFocus;
        AssociatedObject.GotKeyboardFocus += OnGotKeyboardFocus;
        AssociatedObject.PreviewMouseLeftButtonDown += OnPreviewMouseLeftButtonDown;
        AssociatedObject.LostMouseCapture += OnLostMouseCapture;
    }

    protected override void OnDetaching()
    {
        AssociatedObject.GotFocus -= OnGotFocus;
        AssociatedObject.GotKeyboardFocus -= OnGotKeyboardFocus;
        AssociatedObject.PreviewMouseLeftButtonDown -= OnPreviewMouseLeftButtonDown;
        AssociatedObject.LostMouseCapture -= OnLostMouseCapture;

        base.OnDetaching();
    }

    private void OnGotFocus(object sender, RoutedEventArgs e)
    {
        entering = true;
    }

    private void OnGotKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
    {
        if (!pressing && (entering || IsEnteringFrom(e.OldFocus as DependencyObject)))
        {
            AssociatedObject.SelectAll();
        }

        entering = false;
    }

    private bool IsEnteringFrom(DependencyObject? element) =>
        (element is not null) && (element != AssociatedObject) && DependencyObjectExtensions.IsDescendantOf(AssociatedObject, FocusManager.GetFocusScope(element));

    private void OnPreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        pressing = !AssociatedObject.IsKeyboardFocusWithin;
    }

    private void OnLostMouseCapture(object sender, MouseEventArgs e)
    {
        if (!pressing)
        {
            return;
        }

        pressing = false;
        if (AssociatedObject.IsKeyboardFocusWithin && (AssociatedObject.SelectionLength == 0))
        {
            AssociatedObject.SelectAll();
        }
    }
}
