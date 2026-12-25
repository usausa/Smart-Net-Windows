namespace Smart.Windows.Interactivity;

using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;

public sealed class SetFocusActionTests
{
    private static readonly MethodInfo InvokeMethod =
        typeof(SetFocusAction).GetMethod("Invoke", BindingFlags.Instance | BindingFlags.NonPublic, null, [typeof(object)], null)!;

    private static HwndSource Show(Visual root) =>
        new(new HwndSourceParameters { WindowStyle = 0 }) { RootVisual = root };

    private static void Invoke(SetFocusAction action) =>
        InvokeMethod.Invoke(action, [null]);

    private static void ProcessQueue() =>
        Dispatcher.CurrentDispatcher.Invoke(static () => { }, DispatcherPriority.Background);

    [Fact]
    public void FocusesAssociatedElement()
    {
        FocusThread.Run(static () =>
        {
            // Arrange
            var button = new Button();
            using var source = Show(button);
            var action = new SetFocusAction();
            action.Attach(button);

            // Act
            Invoke(action);

            // Assert
            Assert.True(button.IsKeyboardFocused);
        });
    }

    [Fact]
    public void FocusesTargetObject()
    {
        FocusThread.Run(static () =>
        {
            // Arrange
            var button = new Button();
            var panel = new StackPanel { Children = { new Button(), button } };
            using var source = Show(panel);
            var action = new SetFocusAction { TargetObject = button };
            action.Attach(panel);

            // Act
            Invoke(action);

            // Assert
            Assert.True(button.IsKeyboardFocused);
        });
    }

    [Fact]
    public void FocusesElementShownAfterInvoke()
    {
        FocusThread.Run(static () =>
        {
            // Arrange
            var button = new Button { Visibility = Visibility.Collapsed };
            using var source = Show(new StackPanel { Children = { button } });
            var action = new SetFocusAction { TargetObject = button };

            // Act
            Invoke(action);
            button.Visibility = Visibility.Visible;
            ProcessQueue();

            // Assert
            Assert.True(button.IsKeyboardFocused);
        });
    }

    [Fact]
    public void FocusesElementEnabledAfterInvoke()
    {
        FocusThread.Run(static () =>
        {
            // Arrange
            var button = new Button { IsEnabled = false };
            using var source = Show(new StackPanel { Children = { button } });
            var action = new SetFocusAction { TargetObject = button };

            // Act
            Invoke(action);
            button.IsEnabled = true;
            ProcessQueue();

            // Assert
            Assert.True(button.IsKeyboardFocused);
        });
    }

    [Fact]
    public void KeepsFocusMovedAfterInvoke()
    {
        FocusThread.Run(static () =>
        {
            // Arrange
            var button = new Button { Visibility = Visibility.Collapsed };
            var other = new Button();
            using var source = Show(new StackPanel { Children = { button, other } });
            var action = new SetFocusAction { TargetObject = button };

            // Act
            Invoke(action);
            button.Visibility = Visibility.Visible;
            other.Focus();
            ProcessQueue();

            // Assert
            Assert.True(other.IsKeyboardFocused);
        });
    }

    [Fact]
    public void DoesNotRetryWhenFocusIsRefused()
    {
        FocusThread.Run(static () =>
        {
            // Arrange
            var button = new Button();
            var count = 0;
            button.PreviewGotKeyboardFocus += (_, e) =>
            {
                count++;
                e.Handled = true;
            };
            using var source = Show(new StackPanel { Children = { button } });
            var action = new SetFocusAction { TargetObject = button };

            // Act
            Invoke(action);
            var requested = count;
            ProcessQueue();

            // Assert
            Assert.Equal(requested, count);
        });
    }
}
