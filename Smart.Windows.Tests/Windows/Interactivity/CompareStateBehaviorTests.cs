namespace Smart.Windows.Interactivity;

using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Markup;
using System.Windows.Media;

using Microsoft.Xaml.Behaviors;

using Smart.Windows.Expressions;

public sealed class CompareStateBehaviorTests
{
    private sealed class Model : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        public string? Text
        {
            get;
            set
            {
                field = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Text)));
            }
        }
    }

    [Fact]
    public void AppliesStateWhenValueIsSetBeforeAttached()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            var element = CreateElement();
            var behavior = new CompareStateBehavior { Binding = "a", Parameter = "a", TrueState = "On", FalseState = "Off" };

            // Act
            Load(element, behavior);

            // Assert
            Assert.Equal("On", GetState(element));
        });
    }

    [Fact]
    public void AppliesStateWhenBoundValueIsNull()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            var element = CreateElement();
            element.DataContext = new Model();
            var behavior = new CompareStateBehavior { TrueState = "On", FalseState = "Off" };
            BindingOperations.SetBinding(behavior, CompareStateBehavior.BindingProperty, new Binding(nameof(Model.Text)));

            // Act
            Load(element, behavior);

            // Assert
            Assert.Equal("On", GetState(element));
        });
    }

    [Fact]
    public void AppliesStateWhenBoundValueIsNotNull()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            var element = CreateElement();
            element.DataContext = new Model { Text = "a" };
            var behavior = new CompareStateBehavior { Parameter = "a", TrueState = "On", FalseState = "Off" };
            BindingOperations.SetBinding(behavior, CompareStateBehavior.BindingProperty, new Binding(nameof(Model.Text)));

            // Act
            Load(element, behavior);

            // Assert
            Assert.Equal("On", GetState(element));
        });
    }

    [Fact]
    public void AppliesStateWhenSourceIsBound()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            var element = CreateElement();
            var behavior = new CompareStateBehavior { Parameter = "a", TrueState = "On", FalseState = "Off" };
            BindingOperations.SetBinding(behavior, CompareStateBehavior.BindingProperty, new Binding(nameof(Model.Text)) { Source = new Model { Text = "a" } });

            // Act
            Load(element, behavior);

            // Assert
            Assert.Equal("On", GetState(element));
        });
    }

    [Fact]
    public void AppliesStateWhenGroupsAreDefinedAfterBehavior()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            var element = (FrameworkElement)XamlReader.Parse(
                """
                <Grid xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                      xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                      xmlns:i="clr-namespace:Microsoft.Xaml.Behaviors;assembly=Microsoft.Xaml.Behaviors"
                      xmlns:s="clr-namespace:Smart.Windows.Interactivity;assembly=Smart.Windows">
                    <i:Interaction.Behaviors>
                        <s:CompareStateBehavior Binding="{Binding Text}" Parameter="a" TrueState="On" FalseState="Off" />
                    </i:Interaction.Behaviors>
                    <VisualStateManager.VisualStateGroups>
                        <VisualStateGroup>
                            <VisualState x:Name="On" />
                            <VisualState x:Name="Off" />
                        </VisualStateGroup>
                    </VisualStateManager.VisualStateGroups>
                </Grid>
                """);
            element.DataContext = new Model { Text = "a" };

            // Act
            Load(element, null);

            // Assert
            Assert.Equal("On", GetState(element));
        });
    }

    [Fact]
    public void AppliesStateInDataTemplate()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            var template = (DataTemplate)XamlReader.Parse(
                """
                <DataTemplate xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                              xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                              xmlns:i="clr-namespace:Microsoft.Xaml.Behaviors;assembly=Microsoft.Xaml.Behaviors"
                              xmlns:s="clr-namespace:Smart.Windows.Interactivity;assembly=Smart.Windows">
                    <Grid>
                        <VisualStateManager.VisualStateGroups>
                            <VisualStateGroup>
                                <VisualState x:Name="On" />
                                <VisualState x:Name="Off" />
                            </VisualStateGroup>
                        </VisualStateManager.VisualStateGroups>
                        <i:Interaction.Behaviors>
                            <s:CompareStateBehavior Binding="{Binding Text}" Parameter="a" TrueState="On" FalseState="Off" />
                        </i:Interaction.Behaviors>
                    </Grid>
                </DataTemplate>
                """);
            var control = new ContentControl { Content = new Model { Text = "a" }, ContentTemplate = template };

            // Act
            var window = TestWindow.Create(control);
            TestWindow.Show(window);
            var element = (Grid)VisualTreeHelper.GetChild(VisualTreeHelper.GetChild(control, 0), 0);
            var state = GetState(element);
            window.Close();

            // Assert
            Assert.Equal("On", state);
        });
    }

    [Fact]
    public void AppliesStateWhenAttachedToLoadedElement()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            var element = CreateElement();
            var window = TestWindow.Create(element);
            TestWindow.Show(window);

            // Act
            Interaction.GetBehaviors(element).Add(new CompareStateBehavior { Binding = "a", Parameter = "a", TrueState = "On", FalseState = "Off" });
            var state = GetState(element);
            window.Close();

            // Assert
            Assert.Equal("On", state);
        });
    }

    [Fact]
    public void AppliesStateWhenBoundValueChanged()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            var element = CreateElement();
            var model = new Model { Text = "a" };
            element.DataContext = model;
            var behavior = new CompareStateBehavior { Parameter = "a", TrueState = "On", FalseState = "Off" };
            BindingOperations.SetBinding(behavior, CompareStateBehavior.BindingProperty, new Binding(nameof(Model.Text)));
            Load(element, behavior);

            // Act
            model.Text = "b";

            // Assert
            Assert.Equal("Off", GetState(element));
        });
    }

    [Fact]
    public void AppliesStateWhenExpressionChanged()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            var element = CreateElement();
            var behavior = new CompareStateBehavior { Binding = "a", Parameter = "a", TrueState = "On", FalseState = "Off" };
            Load(element, behavior);

            // Act
            behavior.Expression = CompareExpressions.NotEqual;

            // Assert
            Assert.Equal("Off", GetState(element));
        });
    }

    [Fact]
    public void AppliesStateWhenTrueStateChanged()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            var element = CreateElement();
            var behavior = new CompareStateBehavior { Binding = "a", Parameter = "a", TrueState = "On", FalseState = "Off" };
            Load(element, behavior);

            // Act
            behavior.TrueState = "Other";

            // Assert
            Assert.Equal("Other", GetState(element));
        });
    }

    [Fact]
    public void AppliesStateWhenFalseStateChanged()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            var element = CreateElement();
            var behavior = new CompareStateBehavior { Binding = "a", Parameter = "b", TrueState = "On", FalseState = "Off" };
            Load(element, behavior);

            // Act
            behavior.FalseState = "Other";

            // Assert
            Assert.Equal("Other", GetState(element));
        });
    }

    [Fact]
    public void AppliesStateToChangedTargetObject()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            var element = CreateElement();
            var target = CreateElement();
            var behavior = new CompareStateBehavior { Binding = "a", Parameter = "a", TrueState = "On", FalseState = "Off" };
            Load(element, behavior);

            // Act
            behavior.TargetObject = target;

            // Assert
            Assert.Equal("On", GetState(target));
        });
    }

    private static Grid CreateElement()
    {
        var element = new Grid();
        VisualStateManager.GetVisualStateGroups(element)?.Add(new VisualStateGroup
        {
            States =
            {
                new VisualState { Name = "On" },
                new VisualState { Name = "Off" },
                new VisualState { Name = "Other" }
            }
        });
        return element;
    }

    private static void Load(FrameworkElement element, CompareStateBehavior? behavior)
    {
        if (behavior is not null)
        {
            Interaction.GetBehaviors(element).Add(behavior);
        }

        element.RaiseEvent(new RoutedEventArgs(FrameworkElement.LoadedEvent));
        TestDispatcher.ProcessUntil(static () => false, TimeSpan.FromMilliseconds(20));
    }

    private static string? GetState(FrameworkElement element) =>
        ((VisualStateGroup)VisualStateManager.GetVisualStateGroups(element)![0]!).CurrentState?.Name;
}
