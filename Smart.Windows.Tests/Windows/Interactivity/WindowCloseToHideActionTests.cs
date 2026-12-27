namespace Smart.Windows.Interactivity;

using System.Windows;

using Microsoft.Xaml.Behaviors;

public sealed class WindowCloseToHideActionTests
{
    [Fact]
    public void HidesWindowInsteadOfClosing()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            var window = TestWindow.Create();
            var action = new WindowCloseToHideAction();
            AddTrigger(window, "Closing", action);
            TestWindow.Show(window);

            // Act
            window.Close();
            var visible = window.IsVisible;
            window.Show();
            var shown = window.IsVisible;
            action.Closable = true;
            window.Close();

            // Assert
            Assert.False(visible);
            Assert.True(shown);
        });
    }

    [Fact]
    public void IgnoresParameterOtherThanCancelEventArgs()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            var window = TestWindow.Create();
            AddTrigger(window, "LocationChanged", new WindowCloseToHideAction());
            TestWindow.Show(window);

            // Act
            window.Left += 10;
            var visible = window.IsVisible;
            window.Close();

            // Assert
            Assert.True(visible);
        });
    }

    private static void AddTrigger(Window window, string eventName, WindowCloseToHideAction action)
    {
        var trigger = new Microsoft.Xaml.Behaviors.EventTrigger(eventName);
        trigger.Actions.Add(action);
        Interaction.GetTriggers(window).Add(trigger);
    }
}
