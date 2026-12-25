namespace Smart.Windows;

using System.Collections;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Media3D;

using Smart.Windows.Interactivity;

public sealed class DependencyObjectExtensionsTests
{
    private static (Grid Root, StackPanel Panel, Border Border, TextBlock Text) Build()
    {
        var text = new TextBlock();
        var border = new Border { Tag = "border", Child = text };
        var panel = new StackPanel { Tag = "panel", Children = { border } };
        var root = new Grid { Tag = "root", Children = { panel } };
        return (root, panel, border, text);
    }

    private static bool HasTag(FrameworkElement element, string tag) => Equals(element.Tag, tag);

    //------------------------------------------------------------
    // Parent
    //------------------------------------------------------------

    [Fact]
    public void FindParentWithPredicateSkipsNotMatching()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            var (root, _, _, text) = Build();

            // Act & Assert
            Assert.Same(root, text.FindParent<Panel>(static x => HasTag(x, "root")));
            Assert.Null(text.FindParent<Panel>(static _ => false));
        });
    }

    [Fact]
    public void FindParentWithStatePassesState()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            var (root, _, _, text) = Build();

            // Act & Assert
            Assert.Same(root, text.FindParent<Panel, string>("root", static (x, s) => HasTag(x, s)));
        });
    }

    [Fact]
    public void FindParentOrSelfReturnsSelfFirst()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            var (_, _, border, text) = Build();

            // Act & Assert
            Assert.Same(border, border.FindParentOrSelf<Border>());
            Assert.Same(border, text.FindParentOrSelf<Border>());
        });
    }

    [Fact]
    public void FindParentOrSelfWithPredicateChecksSelf()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            var (root, panel, _, _) = Build();

            // Act & Assert
            Assert.Same(panel, panel.FindParentOrSelf<Panel>(static x => HasTag(x, "panel")));
            Assert.Same(root, panel.FindParentOrSelf<Panel>(static x => HasTag(x, "root")));
            Assert.Same(root, panel.FindParentOrSelf<Panel, string>("root", static (x, s) => HasTag(x, s)));
        });
    }

    //------------------------------------------------------------
    // Children
    //------------------------------------------------------------

    [Fact]
    public void ChildrenReturnsVisualChildren()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            var visual = new ContainerVisual();
            var visualRoot = new ContainerVisual { Children = { visual } };
            var visual3D = new ModelVisual3D();
            var visual3DRoot = new ModelVisual3D { Children = { visual3D } };

            // Act & Assert
            Assert.Equal([visual], visualRoot.Children());
            Assert.Equal([visual3D], visual3DRoot.Children());
            Assert.Equal([visual], visualRoot.FindChildren<Visual>());
            Assert.Equal([visual3D], visual3DRoot.FindChildren<Visual3D>());
        });
    }

    [Fact]
    public void FindChildrenContinuesPastObjectNotVisual()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            var item = new DependencyObject();
            var button = new Button();
            var listBox = new ListBox { Items = { "text", item, button } };

            // Act & Assert
            Assert.Equal([item, button], listBox.FindChildren<DependencyObject>());
            Assert.Same(button, listBox.FindChild<Button>());
        });
    }

    [Fact]
    public void FindChildrenReturnsDescendantsInTreeOrder()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            var (first, panel, border, text) = Build();
            var second = new Button();
            var last = new Button();
            first.Children.Add(second);
            var root = new StackPanel { Children = { first, last } };

            // Act & Assert
            Assert.Equal([first, panel, border, text, second, last], root.FindChildren<FrameworkElement>());
            Assert.Same(last, root.FindChild<Button, Button>(last, static (x, s) => x == s));
        });
    }

    [Theory]
    [InlineData(1)]
    [InlineData(10)]
    public void FindChildrenDisposesEnumerators(int count)
    {
        TestDispatcher.RunSta(() =>
        {
            // Arrange
            var inner = new LogicalHost(new TextBlock(), new TextBlock());
            var root = new LogicalHost(inner, new TextBlock());

            // Act
            _ = root.FindChildren<TextBlock>().Take(count).ToList();

            // Assert
            Assert.Equal(1, inner.DisposeCount);
            Assert.Equal(1, root.DisposeCount);
        });
    }

    [Fact]
    public void FindChildrenSearchesLogicalTreeWithoutAllocation()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            var panel = new StackPanel();
            for (var i = 0; i < 100; i++)
            {
                panel.Children.Add(new Border { Child = new Border() });
            }

            // Act
            var standard = MeasureAllocation(() => EnumerateLogicalTree(panel));
            var all = MeasureAllocation(() => _ = panel.FindChildren<Button>().FirstOrDefault());
            var first = MeasureAllocation(() => _ = panel.FindChild<Button>());
            var matched = MeasureAllocation(() => _ = panel.FindChild<Border>(static _ => false));

            // Assert
            Assert.InRange(all - standard, 0, 999);
            Assert.InRange(first - standard, 0, 99);
            Assert.InRange(matched - standard, 0, 99);
        });
    }

    [Fact]
    public void FindChildrenSearchesVisualTreeWithoutAllocation()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            var root = new ContainerVisual();
            for (var i = 0; i < 100; i++)
            {
                root.Children.Add(new DrawingVisual());
            }

            // Act
            var all = MeasureAllocation(() => _ = root.FindChildren<Button>().FirstOrDefault());
            var first = MeasureAllocation(() => _ = root.FindChild<Button>());

            // Assert
            Assert.InRange(all, 0, 999);
            Assert.InRange(first, 0, 99);
        });
    }

    private static long MeasureAllocation(Action action)
    {
        for (var i = 0; i < 10; i++)
        {
            action();
        }

        var before = GC.GetAllocatedBytesForCurrentThread();
        action();
        return GC.GetAllocatedBytesForCurrentThread() - before;
    }

    private static void EnumerateLogicalTree(DependencyObject parent)
    {
        foreach (var child in LogicalTreeHelper.GetChildren(parent))
        {
            EnumerateLogicalTree((DependencyObject)child);
        }
    }

    private sealed class LogicalHost(params DependencyObject[] children) : FrameworkElement
    {
        public int DisposeCount { get; private set; }

        protected override IEnumerator LogicalChildren => new ChildEnumerator(children.GetEnumerator(), () => DisposeCount++);
    }

    private sealed class ChildEnumerator(IEnumerator source, Action disposed) : IEnumerator, IDisposable
    {
        public object? Current => source.Current;

        public bool MoveNext() => source.MoveNext();

        public void Reset() => source.Reset();

        public void Dispose() => disposed();
    }

    [Fact]
    public void FindChildWithStatePassesState()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            var (root, _, border, _) = Build();

            // Act & Assert
            Assert.Same(border, root.FindChild<FrameworkElement, string>("border", static (x, s) => HasTag(x, s)));
            Assert.Null(root.FindChild<FrameworkElement, string>("none", static (x, s) => HasTag(x, s)));
        });
    }

    [Fact]
    public void FindChildrenWithStatePassesState()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            var (root, panel, border, _) = Build();

            // Act
            var children = root.FindChildren<FrameworkElement, object?>(null, static (x, s) => x.Tag != s).ToList();

            // Assert
            Assert.Equal([panel, border], children);
        });
    }

    [Fact]
    public void FindChildOrSelfReturnsSelfFirst()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            var (root, _, border, _) = Build();

            // Act & Assert
            Assert.Same(root, root.FindChildOrSelf<Grid>());
            Assert.Same(border, root.FindChildOrSelf<Border>());
            Assert.Null(root.FindChildOrSelf<Button>());
        });
    }

    [Fact]
    public void FindChildOrSelfWithPredicateChecksSelf()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            var (root, panel, _, _) = Build();

            // Act & Assert
            Assert.Same(root, root.FindChildOrSelf<Panel>(static x => HasTag(x, "root")));
            Assert.Same(panel, root.FindChildOrSelf<Panel>(static x => HasTag(x, "panel")));
            Assert.Same(panel, root.FindChildOrSelf<Panel, string>("panel", static (x, s) => HasTag(x, s)));
        });
    }
}
