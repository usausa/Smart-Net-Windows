namespace Smart.Windows.Interactivity;

using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Interop;

using Microsoft.Xaml.Behaviors;

using Smart.Windows.Input;

public sealed class EnterKeyToCommandBehaviorTests
{
    private static HwndSource Show(FrameworkElement root)
    {
        var source = new HwndSource(new HwndSourceParameters { WindowStyle = 0 }) { RootVisual = root };
        root.UpdateLayout();
        return source;
    }

    private static TextBox CreateTextBox(Binding binding)
    {
        var textBox = new TextBox();
        textBox.SetBinding(TextBox.TextProperty, binding);
        return textBox;
    }

    private static void PressEnter(PresentationSource source) =>
        InputManager.Current.ProcessInput(new KeyEventArgs(Keyboard.PrimaryDevice, source, 0, Key.Enter) { RoutedEvent = Keyboard.PreviewKeyDownEvent });

    private static void ReleaseEnter(PresentationSource source) =>
        InputManager.Current.ProcessInput(new KeyEventArgs(Keyboard.PrimaryDevice, source, 0, Key.Enter) { RoutedEvent = Keyboard.PreviewKeyUpEvent });

    [Fact]
    public void ExecutesCommandWithEditedText()
    {
        FocusThread.Run(static () =>
        {
            // Arrange
            var model = new Model { Text = "old" };
            var textBox = CreateTextBox(new Binding(nameof(Model.Text)) { Source = model });
            string? received = null;
            Interaction.GetBehaviors(textBox).Add(new EnterKeyToCommandBehavior { Command = new DelegateCommand(() => received = model.Text) });
            using var source = Show(textBox);
            textBox.Focus();
            textBox.Text = "new";

            // Act
            PressEnter(source);
            ReleaseEnter(source);

            // Assert
            Assert.Equal("new", received);
        });
    }

    [Fact]
    public void KeepsSourceOfExplicitBinding()
    {
        FocusThread.Run(static () =>
        {
            // Arrange
            var model = new Model { Text = "old" };
            var textBox = CreateTextBox(new Binding(nameof(Model.Text)) { Source = model, UpdateSourceTrigger = UpdateSourceTrigger.Explicit });
            Interaction.GetBehaviors(textBox).Add(new EnterKeyToCommandBehavior { Command = new DelegateCommand(static () => { }) });
            using var source = Show(textBox);
            textBox.Focus();
            textBox.Text = "new";

            // Act
            PressEnter(source);
            ReleaseEnter(source);

            // Assert
            Assert.Equal("old", model.Text);
        });
    }

    [Fact]
    public void KeepsSourceWhenTextIsNotEdited()
    {
        FocusThread.Run(static () =>
        {
            // Arrange
            var model = new Model { Number = 1.25m };
            var textBox = CreateTextBox(new Binding(nameof(Model.Number)) { Source = model, StringFormat = "0.0", ConverterCulture = CultureInfo.InvariantCulture });
            Interaction.GetBehaviors(textBox).Add(new EnterKeyToCommandBehavior { Command = new DelegateCommand(static () => { }) });
            using var source = Show(textBox);
            textBox.Focus();

            // Act
            PressEnter(source);
            ReleaseEnter(source);

            // Assert
            Assert.Equal(1.25m, model.Number);
        });
    }

    [Fact]
    public void ExecutesCommandOnceWhileKeyIsHeld()
    {
        FocusThread.Run(static () =>
        {
            // Arrange
            var textBox = new TextBox();
            var count = 0;
            var unhandled = 0;
            Interaction.GetBehaviors(textBox).Add(new EnterKeyToCommandBehavior { Command = new DelegateCommand(() => count++) });
            var panel = new StackPanel { Children = { textBox } };
            panel.KeyDown += (_, _) => unhandled++;
            using var source = Show(panel);
            textBox.Focus();

            // Act
            PressEnter(source);
            PressEnter(source);
            PressEnter(source);
            var held = count;
            ReleaseEnter(source);
            PressEnter(source);
            ReleaseEnter(source);

            // Assert
            Assert.Equal(1, held);
            Assert.Equal(2, count);
            Assert.Equal(0, unhandled);
        });
    }

    private sealed class Model
    {
        public string? Text { get; set; }

        public decimal Number { get; set; }
    }
}
