namespace Smart.Windows.Interactivity;

using System.Reflection;
using System.Windows;

public sealed class ClipboardSetDataActionTests
{
    private static readonly MethodInfo InvokeMethod =
        typeof(ClipboardSetDataAction).GetMethod("Invoke", BindingFlags.Instance | BindingFlags.NonPublic, null, [typeof(object)], null)!;

    private sealed class MethodTarget
    {
        private readonly string message = "failed";

        public bool FirstCalled { get; private set; }

        public bool SecondCalled { get; private set; }

        public object Copy() => throw new InvalidOperationException(message);

        public object? CopyFirst()
        {
            FirstCalled = true;
            return null;
        }

        public object? CopySecond()
        {
            SecondCalled = true;
            return null;
        }
    }

    private sealed class OtherTarget
    {
        public bool FirstCalled { get; private set; }

        public object? CopyFirst()
        {
            FirstCalled = true;
            return null;
        }
    }

    private static void Invoke(ClipboardSetDataAction action, object? parameter) =>
        InvokeMethod.Invoke(action, BindingFlags.DoNotWrapExceptions, null, [parameter], null);

    [Fact]
    public void IgnoresNullMethodName()
    {
        // Arrange
        var action = new ClipboardSetDataAction { TargetObject = new MethodTarget(), MethodName = null!, Format = DataFormats.Text };

        // Act
        var exception = Record.Exception(() => Invoke(action, null));

        // Assert
        Assert.Null(exception);
    }

    [Fact]
    public void IgnoresUnknownMethod()
    {
        // Arrange
        var action = new ClipboardSetDataAction { TargetObject = new MethodTarget(), MethodName = "Unknown", Format = DataFormats.Text };

        // Act
        var exception = Record.Exception(() => Invoke(action, null));

        // Assert
        Assert.Null(exception);
    }

    [Fact]
    public void IgnoresNullResult()
    {
        // Arrange
        var target = new MethodTarget();
        var action = new ClipboardSetDataAction { TargetObject = target, MethodName = nameof(MethodTarget.CopyFirst), Format = DataFormats.Text };

        // Act
        var exception = Record.Exception(() => Invoke(action, null));

        // Assert
        Assert.Null(exception);
        Assert.True(target.FirstCalled);
    }

    [Fact]
    public void ResolvesAgainWhenMethodNameChanged()
    {
        // Arrange
        var target = new MethodTarget();
        var action = new ClipboardSetDataAction { TargetObject = target, MethodName = nameof(MethodTarget.CopyFirst), Format = DataFormats.Text };
        Invoke(action, null);

        // Act
        action.MethodName = nameof(MethodTarget.CopySecond);
        Invoke(action, null);

        // Assert
        Assert.True(target.FirstCalled);
        Assert.True(target.SecondCalled);
    }

    [Fact]
    public void ResolvesAgainWhenTargetTypeChanged()
    {
        // Arrange
        var first = new MethodTarget();
        var second = new OtherTarget();
        var action = new ClipboardSetDataAction { TargetObject = first, MethodName = nameof(MethodTarget.CopyFirst), Format = DataFormats.Text };
        Invoke(action, null);

        // Act
        action.TargetObject = second;
        Invoke(action, null);

        // Assert
        Assert.True(first.FirstCalled);
        Assert.True(second.FirstCalled);
    }

    [Fact]
    public void ThrowsOriginalExceptionWhenMethodThrows()
    {
        // Arrange
        var action = new ClipboardSetDataAction { TargetObject = new MethodTarget(), MethodName = nameof(MethodTarget.Copy), Format = DataFormats.Text };

        // Act
        var exception = Assert.Throws<InvalidOperationException>(() => Invoke(action, null));

        // Assert
        Assert.Equal("failed", exception.Message);
    }
}
