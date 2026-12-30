namespace Smart.Windows.Interactivity;

using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

using Microsoft.Xaml.Behaviors;

using Smart.Mvvm.Messaging;

public sealed class RequestTriggerTests
{
    private sealed class RecordingAction : TriggerAction<DependencyObject>
    {
        public List<object?> Parameters { get; } = [];

        protected override void Invoke(object? parameter)
        {
            Parameters.Add(parameter);
            if (parameter is CancelEventArgs cancel)
            {
                cancel.Cancel = true;
            }
            else if (parameter is ResolveEventArgs resolve)
            {
                resolve.Result = "resolved";
            }
        }
    }

    private static RecordingAction Attach(FrameworkElement element, Microsoft.Xaml.Behaviors.TriggerBase trigger)
    {
        var action = new RecordingAction();
        trigger.Actions.Add(action);
        Interaction.GetTriggers(element).Add(trigger);
        return action;
    }

    private static void RaiseLoaded(FrameworkElement element) =>
        element.RaiseEvent(new RoutedEventArgs(FrameworkElement.LoadedEvent, element));

    private static void RaiseUnloaded(FrameworkElement element) =>
        element.RaiseEvent(new RoutedEventArgs(FrameworkElement.UnloadedEvent, element));

    [Fact]
    public void ExecutesActionsWhileLoaded()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            var element = new Border();
            var request = new EventRequest<int>();
            var action = Attach(element, new EventRequestTrigger { Request = request });
            RaiseLoaded(element);

            // Act
            request.Request(5);

            // Assert
            Assert.Equal([5], action.Parameters);
        });
    }

    [Fact]
    public void ExecutesActionsWhenAttachedAfterLoaded()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            var element = new Border();
            TestWindow.Show(TestWindow.Create(element));
            var request = new EventRequest<int>();
            var action = Attach(element, new EventRequestTrigger { Request = request });

            // Act
            request.Request(5);

            // Assert
            Assert.Equal([5], action.Parameters);
        });
    }

    [Fact]
    public void IgnoresWhileUnloaded()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            var element = new Border();
            var request = new EventRequest<int>();
            var action = Attach(element, new EventRequestTrigger { Request = request });
            request.Request(1);
            RaiseLoaded(element);
            RaiseUnloaded(element);

            // Act
            request.Request(2);

            // Assert
            Assert.Empty(action.Parameters);
        });
    }

    [Fact]
    public void ExecutesActionsOnceAfterReloaded()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            var element = new Border();
            var request = new EventRequest<int>();
            var action = Attach(element, new EventRequestTrigger { Request = request });
            RaiseLoaded(element);
            RaiseUnloaded(element);
            RaiseLoaded(element);

            // Act
            request.Request(5);

            // Assert
            Assert.Equal([5], action.Parameters);
        });
    }

    [Fact]
    public void FollowsRequestChanged()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            var element = new Border();
            var old = new EventRequest<int>();
            var current = new EventRequest<int>();
            var trigger = new EventRequestTrigger { Request = old };
            var action = Attach(element, trigger);
            RaiseLoaded(element);

            // Act
            trigger.Request = current;
            old.Request(1);
            current.Request(2);

            // Assert
            Assert.Equal([2], action.Parameters);
        });
    }

    [Fact]
    public void IgnoresAfterDetached()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            var element = new Border();
            var request = new EventRequest<int>();
            var trigger = new EventRequestTrigger { Request = request };
            var action = Attach(element, trigger);
            RaiseLoaded(element);

            // Act
            Interaction.GetTriggers(element).Remove(trigger);
            request.Request(5);

            // Assert
            Assert.Empty(action.Parameters);
        });
    }

    [Fact]
    public void CancelRequestTriggerPassesEventArgs()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            var element = new Border();
            var request = new CancelRequest();
            Attach(element, new CancelRequestTrigger { Request = request });
            RaiseLoaded(element);

            // Act
            var cancel = request.IsCancel();

            // Assert
            Assert.True(cancel);
        });
    }

    [Fact]
    public void ResolveRequestTriggerPassesEventArgs()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            var element = new Border();
            var request = new ResolveRequest<string>();
            Attach(element, new ResolveRequestTrigger { Request = request });
            RaiseLoaded(element);

            // Act
            var result = request.Resolve();

            // Assert
            Assert.Equal("resolved", result);
        });
    }
}
