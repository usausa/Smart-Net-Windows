namespace Smart.Windows.Interactivity;

using System.Collections;
using System.ComponentModel;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;

public sealed class ValidationErrorFocusActionTests
{
    private static readonly MethodInfo InvokeMethod =
        typeof(ValidationErrorFocusAction).GetMethod("Invoke", BindingFlags.Instance | BindingFlags.NonPublic, null, [typeof(object)], null)!;

    private static HwndSource Show(FrameworkElement root)
    {
        var source = new HwndSource(new HwndSourceParameters { WindowStyle = 0 }) { RootVisual = root };
        root.UpdateLayout();
        return source;
    }

    private static T MarkInvalid<T>(T element, DependencyProperty property)
        where T : FrameworkElement
    {
        var expression = element.SetBinding(property, new Binding(nameof(FrameworkElement.Tag)) { Source = element });
        Validation.MarkInvalid(expression, new ValidationError(new ExceptionValidationRule(), expression));
        return element;
    }

    private static TextBox InvalidTextBox() => MarkInvalid(new TextBox(), TextBox.TextProperty);

    private static bool Invoke(DependencyObject element)
    {
        var action = new ValidationErrorFocusAction();
        action.Attach(element);
        var args = new CancelEventArgs();
        InvokeMethod.Invoke(action, [args]);
        return args.Cancel;
    }

    private static void ProcessQueue() =>
        Dispatcher.CurrentDispatcher.Invoke(static () => { }, DispatcherPriority.Background);

    [Fact]
    public void FocusesFirstInvalidElement()
    {
        FocusThread.Run(static () =>
        {
            // Arrange
            var expected = InvalidTextBox();
            var panel = new StackPanel { Children = { new TextBox(), expected, InvalidTextBox() } };
            using var source = Show(panel);

            // Act
            var cancel = Invoke(panel);

            // Assert
            Assert.True(expected.IsKeyboardFocused);
            Assert.True(cancel);
        });
    }

    [Fact]
    public void SkipsElementsNotFocusable()
    {
        FocusThread.Run(static () =>
        {
            // Arrange
            var disabled = InvalidTextBox();
            disabled.IsEnabled = false;
            var hidden = new StackPanel { Visibility = Visibility.Collapsed, Children = { InvalidTextBox() } };
            var textBlock = MarkInvalid(new TextBlock(), TextBlock.TextProperty);
            var expected = InvalidTextBox();
            var panel = new StackPanel { Children = { disabled, hidden, textBlock, expected } };
            using var source = Show(panel);

            // Act
            Invoke(panel);

            // Assert
            Assert.True(expected.IsKeyboardFocused);
        });
    }

    [Fact]
    public void FocusesElementInsideTemplate()
    {
        FocusThread.Run(static () =>
        {
            // Arrange
            var presenter = new ContentPresenter { ContentTemplate = new DataTemplate { VisualTree = new FrameworkElementFactory(typeof(TextBox)) } };
            var panel = new StackPanel { Children = { presenter, InvalidTextBox() } };
            using var source = Show(panel);
            var expected = MarkInvalid((TextBox)VisualTreeHelper.GetChild(presenter, 0), TextBox.TextProperty);

            // Act
            var cancel = Invoke(panel);

            // Assert
            Assert.True(expected.IsKeyboardFocused);
            Assert.True(cancel);
        });
    }

    [Fact]
    public void FocusesElementOnlyInLogicalTree()
    {
        FocusThread.Run(static () =>
        {
            // Arrange
            var expected = InvalidTextBox();
            var host = new LogicalHost(expected);
            using var source = Show(new StackPanel { Children = { host, expected } });

            // Act
            var cancel = Invoke(host);

            // Assert
            Assert.True(expected.IsKeyboardFocused);
            Assert.True(cancel);
        });
    }

    [Fact]
    public void FocusesElementInsideVisualHostOnlyInLogicalTree()
    {
        FocusThread.Run(static () =>
        {
            // Arrange
            var expected = InvalidTextBox();
            var visual = new VisualHost(expected);
            var host = new LogicalHost(visual);
            using var source = Show(new StackPanel { Children = { host, visual } });

            // Act
            var cancel = Invoke(host);

            // Assert
            Assert.True(expected.IsKeyboardFocused);
            Assert.True(cancel);
        });
    }

    [Fact]
    public void FocusesElementEnabledAfterInvoke()
    {
        FocusThread.Run(static () =>
        {
            // Arrange
            var expected = InvalidTextBox();
            var panel = new StackPanel { IsEnabled = false, Children = { new TextBox(), expected, InvalidTextBox() } };
            using var source = Show(panel);

            // Act
            var cancel = Invoke(panel);
            panel.IsEnabled = true;
            ProcessQueue();

            // Assert
            Assert.True(expected.IsKeyboardFocused);
            Assert.True(cancel);
        });
    }

    [Fact]
    public void IgnoresElementCorrectedAfterInvoke()
    {
        FocusThread.Run(static () =>
        {
            // Arrange
            var corrected = InvalidTextBox();
            var expected = InvalidTextBox();
            var panel = new StackPanel { IsEnabled = false, Children = { corrected, expected } };
            using var source = Show(panel);

            // Act
            Invoke(panel);
            BindingOperations.ClearBinding(corrected, TextBox.TextProperty);
            panel.IsEnabled = true;
            ProcessQueue();

            // Assert
            Assert.True(expected.IsKeyboardFocused);
        });
    }

    [Fact]
    public void KeepsFocusMovedAfterInvoke()
    {
        FocusThread.Run(static () =>
        {
            // Arrange
            var other = new TextBox();
            var panel = new StackPanel { Children = { InvalidTextBox(), other } };
            using var source = Show(panel);

            // Act
            Invoke(panel);
            other.Focus();
            ProcessQueue();

            // Assert
            Assert.True(other.IsKeyboardFocused);
        });
    }

    [Fact]
    public void CancelsForElementInsideUnselectedTab()
    {
        FocusThread.Run(static () =>
        {
            // Arrange
            var tabControl = new TabControl { Items = { new TabItem(), new TabItem { Content = InvalidTextBox() } }, SelectedIndex = 0 };
            using var source = Show(tabControl);

            // Act
            var cancel = Invoke(tabControl);

            // Assert
            Assert.True(cancel);
        });
    }

    [Fact]
    public void IgnoresValidElements()
    {
        FocusThread.Run(static () =>
        {
            // Arrange
            var textBox = new TextBox();
            var panel = new StackPanel { Children = { textBox } };
            using var source = Show(panel);

            // Act
            var cancel = Invoke(panel);

            // Assert
            Assert.False(textBox.IsKeyboardFocused);
            Assert.False(cancel);
        });
    }

    [Fact]
    public void IgnoresItemsNotVisual()
    {
        FocusThread.Run(static () =>
        {
            // Arrange
            var listBox = new ListBox { Items = { new DependencyObject() } };
            using var source = Show(new StackPanel { Children = { listBox } });

            // Act
            var cancel = Invoke(listBox);

            // Assert
            Assert.False(cancel);
        });
    }

    [Fact]
    public void SearchesVisualTreeWithoutAllocation()
    {
        FocusThread.Run(static () =>
        {
            // Arrange
            var panel = new StackPanel();
            for (var i = 0; i < 100; i++)
            {
                panel.Children.Add(new TextBox());
            }

            panel.Children.Add(InvalidTextBox());
            using var source = Show(panel);
            for (var i = 0; i < 10; i++)
            {
                Invoke(panel);
            }

            // Act
            var before = GC.GetAllocatedBytesForCurrentThread();
            Invoke(panel);
            var allocated = GC.GetAllocatedBytesForCurrentThread() - before;

            // Assert
            Assert.InRange(allocated, 0, 999);
        });
    }

    private sealed class LogicalHost(DependencyObject child) : FrameworkElement
    {
        protected override IEnumerator LogicalChildren => new[] { child }.GetEnumerator();
    }

    private sealed class VisualHost : UIElement
    {
        private readonly Visual child;

        public VisualHost(Visual child)
        {
            this.child = child;
            AddVisualChild(child);
        }

        protected override int VisualChildrenCount => 1;

        protected override Visual GetVisualChild(int index) => child;
    }
}
