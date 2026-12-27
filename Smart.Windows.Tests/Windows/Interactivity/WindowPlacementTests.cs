namespace Smart.Windows.Interactivity;

using System.Windows;

using Microsoft.Xaml.Behaviors;

public sealed class WindowPlacementTests
{
    [Fact]
    public void ActionPlacesWindowInMonitorOfWindow()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            var window = TestWindow.Create();
            var trigger = new Microsoft.Xaml.Behaviors.EventTrigger("LocationChanged");
            var action = new WindowPlacementAction { Placement = WindowPlacement.Center, IsEnabled = false };
            trigger.Actions.Add(action);
            Interaction.GetTriggers(window).Add(trigger);
            TestWindow.Show(window);
            var left = MoveToOtherMonitor(window);

            // Act
            action.IsEnabled = true;
            window.Top += 1;
            var placed = window.Left;
            window.Close();

            // Assert
            Assert.NotEqual(left, placed);
            Assert.False(IsInPrimaryMonitor(placed));
        });
    }

    [Fact]
    public void BehaviorPlacesWindowInMonitorOfWindowWhenPlacementChanged()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            var window = TestWindow.Create();
            var behavior = new WindowPlacementBehavior { Placement = WindowPlacement.TopLeft };
            Interaction.GetBehaviors(window).Add(behavior);
            var initial = window.Left;
            TestWindow.Show(window);
            var left = MoveToOtherMonitor(window);

            // Act
            behavior.Placement = WindowPlacement.Center;
            var placed = window.Left;
            window.Close();

            // Assert
            Assert.Equal(SystemParameters.WorkArea.Left, initial);
            Assert.NotEqual(left, placed);
            Assert.False(IsInPrimaryMonitor(placed));
        });
    }

    private static double MoveToOtherMonitor(Window window)
    {
        var right = SystemParameters.VirtualScreenLeft + SystemParameters.VirtualScreenWidth;
        Assert.SkipWhen(right <= SystemParameters.PrimaryScreenWidth, "Requires a monitor on the right of the primary monitor.");

        window.Left = right - window.Width - 10;
        window.Top = 100;
        return window.Left;
    }

    private static bool IsInPrimaryMonitor(double left) => (left >= 0) && (left < SystemParameters.PrimaryScreenWidth);
}
