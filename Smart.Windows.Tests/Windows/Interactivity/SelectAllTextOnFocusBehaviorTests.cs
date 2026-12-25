namespace Smart.Windows.Interactivity;

using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;

using Microsoft.Xaml.Behaviors;

public sealed class SelectAllTextOnFocusBehaviorTests
{
    private const string Text = "hello world sample";

    private static HwndSource Show(Visual root) =>
        new(new HwndSourceParameters { WindowStyle = 0 }) { RootVisual = root };

    private static TextBox CreateTextBox()
    {
        var textBox = new TextBox { Text = Text };
        Interaction.GetBehaviors(textBox).Add(new SelectAllTextOnFocusBehavior());
        return textBox;
    }

    private static StackPanel CreateFocusScope(UIElement element)
    {
        var panel = new StackPanel { Children = { element } };
        FocusManager.SetIsFocusScope(panel, true);
        return panel;
    }

    private static void Press(TextBox textBox)
    {
        textBox.RaiseEvent(new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, MouseButton.Left) { RoutedEvent = UIElement.PreviewMouseLeftButtonDownEvent });
        textBox.Focus();
    }

    private static void Release(TextBox textBox) =>
        textBox.RaiseEvent(new MouseEventArgs(Mouse.PrimaryDevice, 0) { RoutedEvent = UIElement.LostMouseCaptureEvent });

    [Fact]
    public void SelectsAllWhenFocused()
    {
        FocusThread.Run(static () =>
        {
            // Arrange
            var textBox = CreateTextBox();
            var button = new Button();
            using var source = Show(new StackPanel { Children = { button, textBox } });

            // Act
            textBox.Focus();
            var first = textBox.SelectedText;
            button.Focus();
            textBox.Select(0, 0);
            textBox.Focus();
            var second = textBox.SelectedText;

            // Assert
            Assert.Equal(Text, first);
            Assert.Equal(Text, second);
        });
    }

    [Fact]
    public void SelectsAllWhenClicked()
    {
        FocusThread.Run(static () =>
        {
            // Arrange
            var textBox = CreateTextBox();
            using var source = Show(new StackPanel { Children = { textBox } });

            // Act
            Press(textBox);
            var pressed = textBox.SelectedText;
            Release(textBox);
            var released = textBox.SelectedText;

            // Assert
            Assert.Empty(pressed);
            Assert.Equal(Text, released);
        });
    }

    [Fact]
    public void KeepsCaretWhenClickedAgain()
    {
        FocusThread.Run(static () =>
        {
            // Arrange
            var textBox = CreateTextBox();
            using var source = Show(new StackPanel { Children = { textBox } });
            Press(textBox);
            Release(textBox);

            // Act
            Press(textBox);
            textBox.Select(6, 0);
            Release(textBox);

            // Assert
            Assert.Equal(0, textBox.SelectionLength);
        });
    }

    [Fact]
    public void KeepsRangeSelectedByDrag()
    {
        FocusThread.Run(static () =>
        {
            // Arrange
            var textBox = CreateTextBox();
            using var source = Show(new StackPanel { Children = { textBox } });

            // Act
            Press(textBox);
            textBox.Select(6, 5);
            Release(textBox);

            // Assert
            Assert.Equal("world", textBox.SelectedText);
        });
    }

    [Fact]
    public void KeepsSelectionWhenReturnedFromOtherFocusScope()
    {
        FocusThread.Run(static () =>
        {
            // Arrange
            var textBox = CreateTextBox();
            var button = new Button();
            using var source = Show(new StackPanel { Children = { CreateFocusScope(button), textBox } });
            textBox.Focus();
            textBox.Select(6, 5);

            // Act
            button.Focus();
            textBox.Focus();

            // Assert
            Assert.Equal("world", textBox.SelectedText);
        });
    }

    [Fact]
    public void KeepsSelectionWhenOtherFocusScopeReturnsFocusImmediately()
    {
        FocusThread.Run(static () =>
        {
            // Arrange
            var textBox = CreateTextBox();
            var button = new Button();
            button.IsKeyboardFocusedChanged += (_, e) =>
            {
                if (e.NewValue is true)
                {
                    textBox.Focus();
                }
            };
            using var source = Show(new StackPanel { Children = { CreateFocusScope(button), textBox } });
            textBox.Focus();
            textBox.Select(6, 5);

            // Act
            button.Focus();

            // Assert
            Assert.Equal("world", textBox.SelectedText);
        });
    }

    [Fact]
    public void KeepsSelectionWhenReturnedFromOtherWindow()
    {
        FocusThread.Run(static () =>
        {
            // Arrange
            var textBox = CreateTextBox();
            var button = new Button();
            using var source = Show(new StackPanel { Children = { textBox } });
            using var other = Show(new StackPanel { Children = { button } });
            textBox.Focus();
            textBox.Select(6, 5);

            // Act
            button.Focus();
            textBox.Focus();

            // Assert
            Assert.Equal("world", textBox.SelectedText);
        });
    }

    [Fact]
    public void SelectsAllEachTimeInsideFocusScope()
    {
        FocusThread.Run(static () =>
        {
            // Arrange
            var textBox = CreateTextBox();
            var button = new Button();
            using var source = Show(new StackPanel { Children = { CreateFocusScope(textBox), button } });
            textBox.Focus();
            button.Focus();
            textBox.Select(0, 0);

            // Act
            textBox.Focus();

            // Assert
            Assert.Equal(Text, textBox.SelectedText);
        });
    }

    [Fact]
    public void SelectsTextChangedAfterLogicalFocus()
    {
        FocusThread.Run(static () =>
        {
            // Arrange
            var textBox = CreateTextBox();
            var panel = new StackPanel { Children = { textBox } };
            textBox.Text = string.Empty;
            FocusManager.SetFocusedElement(panel, textBox);
            textBox.Text = Text;
            using var source = Show(panel);

            // Act
            textBox.Focus();

            // Assert
            Assert.Equal(Text, textBox.SelectedText);
        });
    }

    [Fact]
    public void IgnoresFocusAfterDetached()
    {
        FocusThread.Run(static () =>
        {
            // Arrange
            var textBox = CreateTextBox();
            using var source = Show(new StackPanel { Children = { textBox } });
            Interaction.GetBehaviors(textBox).Clear();

            // Act
            textBox.Focus();

            // Assert
            Assert.Empty(textBox.SelectedText);
        });
    }
}
