namespace Smart.Windows.Interactivity;

using System.Reflection;
using System.Windows;

using Smart.Mvvm.Messaging;

public sealed class ResolvePropertyActionTests
{
    private static readonly MethodInfo InvokeMethod =
        typeof(ResolvePropertyAction).GetMethod("Invoke", BindingFlags.Instance | BindingFlags.NonPublic, null, [typeof(object)], null)!;

    private sealed class PropertyTarget
    {
        public string Name { get; } = "target";

        public string Broken => throw new InvalidOperationException(Name);
    }

    private sealed class PropertyHost : DependencyObject
    {
        public string Name { get; } = "host";
    }

    private static void Invoke(ResolvePropertyAction action, object? parameter) =>
        InvokeMethod.Invoke(action, BindingFlags.DoNotWrapExceptions, null, [parameter], null);

    [Fact]
    public void ResolvesPropertyOfTargetObject()
    {
        // Arrange
        var action = new ResolvePropertyAction { TargetObject = new PropertyTarget(), PropertyName = nameof(PropertyTarget.Name) };
        var args = new ResolveEventArgs();

        // Act
        Invoke(action, args);

        // Assert
        Assert.Equal("target", args.Result);
    }

    [Fact]
    public void ResolvesPropertyOfAssociatedObjectWhenTargetObjectIsNotSet()
    {
        // Arrange
        var action = new ResolvePropertyAction { PropertyName = nameof(PropertyHost.Name) };
        action.Attach(new PropertyHost());
        var args = new ResolveEventArgs();

        // Act
        Invoke(action, args);

        // Assert
        Assert.Equal("host", args.Result);
    }

    [Fact]
    public void IgnoresOtherParameter()
    {
        // Arrange
        var action = new ResolvePropertyAction { TargetObject = new PropertyTarget(), PropertyName = nameof(PropertyTarget.Name) };

        // Act
        var exception = Record.Exception(() => Invoke(action, EventArgs.Empty));

        // Assert
        Assert.Null(exception);
    }

    [Fact]
    public void IgnoresNullPropertyName()
    {
        // Arrange
        var action = new ResolvePropertyAction { TargetObject = new PropertyTarget(), PropertyName = null! };
        var args = new ResolveEventArgs();

        // Act
        var exception = Record.Exception(() => Invoke(action, args));

        // Assert
        Assert.Null(exception);
        Assert.Null(args.Result);
    }

    [Fact]
    public void ThrowsWrappedExceptionWhenGetterThrows()
    {
        // Arrange
        var action = new ResolvePropertyAction { TargetObject = new PropertyTarget(), PropertyName = nameof(PropertyTarget.Broken) };
        var args = new ResolveEventArgs();

        // Act
        var exception = Assert.Throws<TargetInvocationException>(() => Invoke(action, args));

        // Assert
        var inner = Assert.IsType<InvalidOperationException>(exception.InnerException);
        Assert.Equal("target", inner.Message);
    }
}
