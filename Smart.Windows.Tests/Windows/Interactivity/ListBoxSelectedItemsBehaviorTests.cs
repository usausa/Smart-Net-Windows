namespace Smart.Windows.Interactivity;

using System.Windows.Controls;

using Microsoft.Xaml.Behaviors;

public sealed class ListBoxSelectedItemsBehaviorTests
{
    [Fact]
    public void ReturnsSelectedItemsWhenAttached()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            var listBox = new ListBox { Items = { "a", "b" }, SelectionMode = SelectionMode.Multiple };
            var behavior = new ListBoxSelectedItemsBehavior();

            // Act
            Interaction.GetBehaviors(listBox).Add(behavior);

            // Assert
            Assert.Same(listBox.SelectedItems, behavior.SelectedItems);
        });
    }

    [Fact]
    public void UpdatesSelectedItemsWhenSelectionChanged()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            var listBox = new ListBox { Items = { "a", "b" }, SelectionMode = SelectionMode.Multiple };
            var behavior = new ListBoxSelectedItemsBehavior();
            Interaction.GetBehaviors(listBox).Add(behavior);
            behavior.SelectedItems = Array.Empty<object>();

            // Act
            listBox.SelectedItems.Add("b");

            // Assert
            Assert.Equal(["b"], behavior.SelectedItems.Cast<object?>());
        });
    }

    [Fact]
    public void KeepsSelectedItemsAfterDetached()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            var listBox = new ListBox { Items = { "a", "b" }, SelectionMode = SelectionMode.Multiple };
            var behavior = new ListBoxSelectedItemsBehavior();
            Interaction.GetBehaviors(listBox).Add(behavior);
            behavior.SelectedItems = Array.Empty<object>();

            // Act
            Interaction.GetBehaviors(listBox).Remove(behavior);
            listBox.SelectedItems.Add("b");

            // Assert
            Assert.Empty(behavior.SelectedItems);
        });
    }
}
