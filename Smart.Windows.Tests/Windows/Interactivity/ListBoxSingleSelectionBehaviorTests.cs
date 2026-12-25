namespace Smart.Windows.Interactivity;

using System.Windows.Controls;

using Microsoft.Xaml.Behaviors;

public sealed class ListBoxSingleSelectionBehaviorTests
{
    private static IEnumerable<object?> SelectedItems(ListBox listBox) =>
        listBox.SelectedItems.Cast<object?>();

    [Fact]
    public void EnablesMultipleSelection()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            var listBox = new ListBox();

            // Act
            Interaction.GetBehaviors(listBox).Add(new ListBoxSingleSelectionBehavior());

            // Assert
            Assert.Equal(SelectionMode.Multiple, listBox.SelectionMode);
        });
    }

    [Fact]
    public void KeepsLastSelectedItem()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            var listBox = new ListBox { Items = { "a", "b", "c" } };
            var behavior = new ListBoxSingleSelectionBehavior();
            Interaction.GetBehaviors(listBox).Add(behavior);

            // Act
            listBox.SelectedItems.Add("a");
            listBox.SelectedItems.Add("c");

            // Assert
            Assert.Equal(["c"], SelectedItems(listBox));
            Assert.Equal("c", behavior.SelectedItem);
        });
    }

    [Fact]
    public void ClearsSelectedItemWhenDeselected()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            var listBox = new ListBox { Items = { "a", "b" } };
            var behavior = new ListBoxSingleSelectionBehavior();
            Interaction.GetBehaviors(listBox).Add(behavior);
            listBox.SelectedItems.Add("b");

            // Act
            listBox.SelectedItems.Remove("b");

            // Assert
            Assert.Null(behavior.SelectedItem);
        });
    }

    [Fact]
    public void SelectsItemWhenSelectedItemChanged()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            var listBox = new ListBox { Items = { "a", "b", "c" } };
            var behavior = new ListBoxSingleSelectionBehavior();
            Interaction.GetBehaviors(listBox).Add(behavior);
            listBox.SelectedItems.Add("a");

            // Act
            behavior.SelectedItem = "c";

            // Assert
            Assert.Equal(["c"], SelectedItems(listBox));
        });
    }

    [Fact]
    public void ClearsSelectionWhenSelectedItemIsNull()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            var listBox = new ListBox { Items = { "a", "b" } };
            var behavior = new ListBoxSingleSelectionBehavior();
            Interaction.GetBehaviors(listBox).Add(behavior);
            listBox.SelectedItems.Add("a");

            // Act
            behavior.SelectedItem = null;

            // Assert
            Assert.Empty(SelectedItems(listBox));
        });
    }

    [Fact]
    public void SelectsItemSpecifiedBeforeAttached()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            var listBox = new ListBox { Items = { "a", "b" } };
            var behavior = new ListBoxSingleSelectionBehavior { SelectedItem = "b" };

            // Act
            Interaction.GetBehaviors(listBox).Add(behavior);

            // Assert
            Assert.Equal(["b"], SelectedItems(listBox));
        });
    }

    [Fact]
    public void SelectsItemAddedAfterSelectedItemChanged()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            var listBox = new ListBox { Items = { "a" } };
            var behavior = new ListBoxSingleSelectionBehavior();
            Interaction.GetBehaviors(listBox).Add(behavior);
            behavior.SelectedItem = "b";

            // Act
            listBox.Items.Add("b");

            // Assert
            Assert.Equal(["b"], SelectedItems(listBox));
        });
    }

    [Fact]
    public void IgnoresSelectionOfInnerControl()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            var comboBox = new ComboBox { Items = { "x", "y" } };
            var item = new ListBoxItem { Content = comboBox };
            var listBox = new ListBox { Items = { item, "a" } };
            var behavior = new ListBoxSingleSelectionBehavior();
            Interaction.GetBehaviors(listBox).Add(behavior);
            listBox.SelectedItems.Add("a");

            // Act
            comboBox.SelectedItem = "y";

            // Assert
            Assert.Equal(["a"], SelectedItems(listBox));
            Assert.Equal("a", behavior.SelectedItem);
        });
    }
}
