namespace Smart.Windows.Interactivity;

using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;

using Microsoft.Xaml.Behaviors;

public sealed class ScrollIntoOnChangedBehaviorTests
{
    private static void RaiseLoaded(FrameworkElement element) =>
        element.RaiseEvent(new RoutedEventArgs(FrameworkElement.LoadedEvent, element));

    private static void RaiseUnloaded(FrameworkElement element) =>
        element.RaiseEvent(new RoutedEventArgs(FrameworkElement.UnloadedEvent, element));

    private static ListBox CreateLoaded(List<object?> scrolled, ScrollIntoOnChangedBehavior behavior, ObservableCollection<string> items)
    {
        var listBox = ScrollRecorder.Create(scrolled);
        listBox.ItemsSource = items;
        ScrollRecorder.Layout(listBox);
        Interaction.GetBehaviors(listBox).Add(behavior);
        RaiseLoaded(listBox);
        return listBox;
    }

    [Theory]
    [InlineData(ScrollPosition.First, "a")]
    [InlineData(ScrollPosition.Last, "c")]
    public void ScrollsToPositionWhenItemIsAdded(ScrollPosition position, string expected)
    {
        TestDispatcher.RunSta(() =>
        {
            // Arrange
            var scrolled = new List<object?>();
            var items = new ObservableCollection<string> { "a", "b" };
            CreateLoaded(scrolled, new ScrollIntoOnChangedBehavior { Position = position }, items);

            // Act
            items.Add("c");
            ScrollRecorder.Flush();

            // Assert
            Assert.Equal([expected], scrolled);
        });
    }

    [Fact]
    public void IgnoresWhenItemIsRemoved()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            var scrolled = new List<object?>();
            var items = new ObservableCollection<string> { "a", "b" };
            CreateLoaded(scrolled, new ScrollIntoOnChangedBehavior(), items);

            // Act
            items.Remove("b");
            ScrollRecorder.Flush();

            // Assert
            Assert.Empty(scrolled);
        });
    }

    [Fact]
    public void IgnoresWhenDisabled()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            var scrolled = new List<object?>();
            var items = new ObservableCollection<string> { "a" };
            CreateLoaded(scrolled, new ScrollIntoOnChangedBehavior { Enabled = false }, items);

            // Act
            items.Add("b");
            ScrollRecorder.Flush();

            // Assert
            Assert.Empty(scrolled);
        });
    }

    [Fact]
    public void IgnoresWhileUnloaded()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            var scrolled = new List<object?>();
            var items = new ObservableCollection<string> { "a" };
            var listBox = CreateLoaded(scrolled, new ScrollIntoOnChangedBehavior(), items);

            // Act
            RaiseUnloaded(listBox);
            items.Add("b");
            ScrollRecorder.Flush();

            // Assert
            Assert.Empty(scrolled);
        });
    }

    [Fact]
    public void FollowsItemsSourceChanged()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            var scrolled = new List<object?>();
            var old = new ObservableCollection<string> { "a" };
            var current = new ObservableCollection<string> { "1" };
            var listBox = CreateLoaded(scrolled, new ScrollIntoOnChangedBehavior(), old);
            listBox.ItemsSource = current;
            ScrollRecorder.Layout(listBox);

            // Act
            old.Add("b");
            current.Add("2");
            ScrollRecorder.Flush();

            // Assert
            Assert.Equal(["2"], scrolled);
        });
    }

    [Fact]
    public void IgnoresAfterDetached()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            var scrolled = new List<object?>();
            var items = new ObservableCollection<string> { "a" };
            var behavior = new ScrollIntoOnChangedBehavior();
            var listBox = CreateLoaded(scrolled, behavior, items);

            // Act
            Interaction.GetBehaviors(listBox).Remove(behavior);
            items.Add("b");
            ScrollRecorder.Flush();

            // Assert
            Assert.Empty(scrolled);
        });
    }
}
