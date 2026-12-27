namespace Smart.Windows.Interactivity;

using System.Windows;
using System.Windows.Interop;

using Microsoft.Xaml.Behaviors;

[TypeConstraint(typeof(Window))]
public sealed class MinimizedToHideBehavior : Behavior<Window>
{
    private readonly HwndSourceHook hook;

    private WindowState lastState;

    public MinimizedToHideBehavior()
    {
        hook = WndProc;
    }

    protected override void OnAttached()
    {
        base.OnAttached();

        lastState = AssociatedObject.WindowState;
        AssociatedObject.SourceInitialized += OnSourceInitialized;
        AssociatedObject.StateChanged += OnStateChanged;
        AssociatedObject.IsVisibleChanged += OnIsVisibleChanged;
        RegisterHook();
    }

    protected override void OnDetaching()
    {
        AssociatedObject.SourceInitialized -= OnSourceInitialized;
        AssociatedObject.StateChanged -= OnStateChanged;
        AssociatedObject.IsVisibleChanged -= OnIsVisibleChanged;
        UnregisterHook();

        base.OnDetaching();
    }

    private void OnSourceInitialized(object? sender, EventArgs e)
    {
        RegisterHook();
    }

    private void OnStateChanged(object? sender, EventArgs e)
    {
        if (AssociatedObject.WindowState == WindowState.Minimized)
        {
            AssociatedObject.Hide();
        }
        else
        {
            lastState = AssociatedObject.WindowState;
        }
    }

    private void OnIsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
    {
        if (AssociatedObject.IsVisible && (AssociatedObject.WindowState == WindowState.Minimized))
        {
            Dispatcher.InvokeAsync(Restore);
        }
    }

    private void Restore()
    {
        if (AssociatedObject is { IsVisible: true, WindowState: WindowState.Minimized })
        {
            AssociatedObject.WindowState = lastState;
        }
    }

    private void RegisterHook()
    {
        (PresentationSource.FromVisual(AssociatedObject) as HwndSource)?.AddHook(hook);
    }

    private void UnregisterHook()
    {
        (PresentationSource.FromVisual(AssociatedObject) as HwndSource)?.RemoveHook(hook);
    }

    private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        // WM_SYSCOMMAND, SC_MINIMIZE
        if ((msg == 0x0112) && ((wParam.ToInt64() & 0xfff0) == 0xf020))
        {
            AssociatedObject.Hide();
            handled = true;
        }

        return IntPtr.Zero;
    }
}
