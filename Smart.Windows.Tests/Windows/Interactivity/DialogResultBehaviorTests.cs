namespace Smart.Windows.Interactivity;

using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

using Microsoft.Xaml.Behaviors;

public sealed class DialogResultBehaviorTests
{
    private static void RaiseClick(Button button) =>
        button.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent, button));

    private static bool? ShowDialog(Button button)
    {
        var window = TestWindow.Create(new Grid { Children = { button } });
        var result = default(bool?);
        window.Loaded += (_, _) =>
        {
            RaiseClick(button);
            result = window.DialogResult;
            window.Close();
        };
        window.ShowDialog();
        return result;
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void SetsDialogResultWhenClicked(bool dialogResult)
    {
        TestDispatcher.RunSta(() =>
        {
            // Arrange
            var button = new Button();
            Interaction.GetBehaviors(button).Add(new DialogResultBehavior { DialogResult = dialogResult });

            // Act
            var result = ShowDialog(button);

            // Assert
            Assert.Equal(dialogResult, result);
        });
    }

    [Fact]
    public void IgnoresAfterDetached()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            var button = new Button();
            var behavior = new DialogResultBehavior();
            Interaction.GetBehaviors(button).Add(behavior);
            Interaction.GetBehaviors(button).Remove(behavior);

            // Act
            var result = ShowDialog(button);

            // Assert
            Assert.Null(result);
        });
    }
}
