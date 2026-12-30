namespace Smart.Windows.Interactivity;

using System.Windows;
using System.Windows.Controls;

using Microsoft.Xaml.Behaviors;

using Smart.Mvvm.Messaging;

public sealed class ScrollIntoActionTests
{
    private static readonly string[] Items = ["a", "b", "c"];

    private static EventRequest Attach(ListBox listBox, ScrollIntoAction action)
    {
        var request = new EventRequest();
        var trigger = new EventRequestTrigger { Request = request };
        trigger.Actions.Add(action);
        Interaction.GetTriggers(listBox).Add(trigger);
        listBox.RaiseEvent(new RoutedEventArgs(FrameworkElement.LoadedEvent, listBox));
        return request;
    }

    [Theory]
    [InlineData(ScrollPosition.First, "a")]
    [InlineData(ScrollPosition.Last, "c")]
    public void ScrollsToPosition(ScrollPosition position, string expected)
    {
        TestDispatcher.RunSta(() =>
        {
            // Arrange
            var scrolled = new List<object?>();
            var listBox = ScrollRecorder.Create(scrolled);
            listBox.ItemsSource = Items;
            ScrollRecorder.Layout(listBox);
            var request = Attach(listBox, new ScrollIntoAction { Position = position });

            // Act
            request.Request();
            ScrollRecorder.Flush();

            // Assert
            Assert.Equal([expected], scrolled);
        });
    }

    [Fact]
    public void IgnoresEmptyList()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            var scrolled = new List<object?>();
            var listBox = ScrollRecorder.Create(scrolled);
            ScrollRecorder.Layout(listBox);
            var request = Attach(listBox, new ScrollIntoAction());

            // Act
            request.Request();
            ScrollRecorder.Flush();

            // Assert
            Assert.Empty(scrolled);
        });
    }
}
