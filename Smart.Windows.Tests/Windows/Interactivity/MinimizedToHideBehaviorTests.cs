namespace Smart.Windows.Interactivity;

using System.Windows;

using Microsoft.Xaml.Behaviors;

public sealed class MinimizedToHideBehaviorTests
{
    [Fact]
    public void HidesWindowWhenMinimizedByCommand()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            var window = TestWindow.Create();
            Interaction.GetBehaviors(window).Add(new MinimizedToHideBehavior());
            TestWindow.Show(window);

            // Act
            SystemCommands.MinimizeWindow(window);
            TestWindow.ProcessUntil(() => !window.IsVisible);
            var visible = window.IsVisible;
            var state = window.WindowState;
            window.Close();

            // Assert
            Assert.False(visible);
            Assert.Equal(WindowState.Normal, state);
        });
    }

    [Fact]
    public void HidesWindowWhenWindowStateIsMinimized()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            var window = TestWindow.Create();
            Interaction.GetBehaviors(window).Add(new MinimizedToHideBehavior());
            TestWindow.Show(window);

            // Act
            window.WindowState = WindowState.Minimized;
            var visible = window.IsVisible;
            window.Close();

            // Assert
            Assert.False(visible);
        });
    }

    [Fact]
    public void HidesWindowWhenAttachedToShownWindow()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            var window = TestWindow.Create();
            TestWindow.Show(window);
            Interaction.GetBehaviors(window).Add(new MinimizedToHideBehavior());

            // Act
            SystemCommands.MinimizeWindow(window);
            TestWindow.ProcessUntil(() => !window.IsVisible);
            var visible = window.IsVisible;
            var state = window.WindowState;
            window.Close();

            // Assert
            Assert.False(visible);
            Assert.Equal(WindowState.Normal, state);
        });
    }

    [Fact]
    public void RestoresWindowWhenShownAgain()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            var window = TestWindow.Create();
            var states = new List<WindowState>();
            window.StateChanged += (_, _) => states.Add(window.WindowState);
            Interaction.GetBehaviors(window).Add(new MinimizedToHideBehavior());
            TestWindow.Show(window);
            window.WindowState = WindowState.Minimized;

            // Act
            window.Show();
            TestWindow.ProcessUntil(() => states.Count == 2);
            var visible = window.IsVisible;
            window.Close();

            // Assert
            Assert.True(visible);
            Assert.Equal([WindowState.Minimized, WindowState.Normal], states);
        });
    }

    [Fact]
    public void DoesNotHideWindowAfterDetached()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            var window = TestWindow.Create();
            var behaviors = Interaction.GetBehaviors(window);
            behaviors.Add(new MinimizedToHideBehavior());
            TestWindow.Show(window);
            behaviors.Clear();

            // Act
            SystemCommands.MinimizeWindow(window);
            TestWindow.ProcessUntil(() => window.WindowState == WindowState.Minimized);
            var visible = window.IsVisible;
            window.Close();

            // Assert
            Assert.True(visible);
        });
    }
}
