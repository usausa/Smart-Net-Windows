namespace Smart.Windows.Interactivity;

using System.Globalization;
using System.Reflection;
using System.Windows;
using System.Windows.Data;

public sealed class CallMethodActionTests
{
    private static readonly MethodInfo InvokeMethod =
        typeof(CallMethodAction).GetMethod("Invoke", BindingFlags.Instance | BindingFlags.NonPublic, null, [typeof(object)], null)!;

    private static void Invoke(CallMethodAction action, object? parameter) =>
        InvokeMethod.Invoke(action, BindingFlags.DoNotWrapExceptions, null, [parameter], null);

    private interface IArgument;

    private sealed class Argument : IArgument;

    private sealed class MethodTarget
    {
        public bool InterfaceCalled { get; private set; }

        public object? InterfaceReceived { get; private set; }

        public bool ObjectCalled { get; private set; }

        public object? ObjectReceived { get; private set; }

        public bool ParameterlessCalled { get; private set; }

        public long LongReceived { get; private set; }

        public DayOfWeek DayReceived { get; private set; }

        public string Failure { get; } = "failed";

        public void InvokeInterface(IArgument argument)
        {
            InterfaceCalled = true;
            InterfaceReceived = argument;
        }

        public void InvokeObject(object argument)
        {
            ObjectCalled = true;
            ObjectReceived = argument;
        }

        public void InvokeParameterless() => ParameterlessCalled = true;

        public void InvokeLong(long value) => LongReceived = value;

        public void InvokeDay(DayOfWeek day) => DayReceived = day;

        public void Fail() => throw new InvalidOperationException(Failure);

        public void FailWith(object argument) => throw new InvalidOperationException($"{Failure} {argument}");
    }

    private sealed class OtherTarget
    {
        public object? ObjectReceived { get; private set; }

        public void InvokeObject(object argument) => ObjectReceived = argument;
    }

    private sealed class MethodHost : DependencyObject
    {
        public object? ObjectReceived { get; private set; }

        public void InvokeObject(object argument) => ObjectReceived = argument;
    }

    private sealed class OverloadTarget
    {
        public object? Received { get; private set; }

        public void Select(IArgument argument) => Received = argument;

        public void Select(string text) => Received = text;
    }

    private sealed class ParameterlessFirstTarget
    {
        public int ParameterlessCount { get; private set; }

        public List<object?> Received { get; } = [];

        public void Select() => ParameterlessCount++;

        public void Select(string text) => Received.Add(text);
    }

    private sealed class ParameterFirstTarget
    {
        public int ParameterlessCount { get; private set; }

        public object? Received { get; private set; }

        public void Select(string text) => Received = text;

        public void Select() => ParameterlessCount++;
    }

    private sealed class SpecificTarget
    {
        public string Called { get; private set; } = string.Empty;

        public void Select(object argument) => Called = $"object {argument}";

        public void Select(string text) => Called = $"string {text}";
    }

    private sealed class NullConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) => null;

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => throw new NotSupportedException();
    }

    //------------------------------------------------------------------
    // Action
    //------------------------------------------------------------------

    [Fact]
    public void ResolvesMethodWhenArgumentIsAssignableToParameterType()
    {
        // Arrange
        var target = new MethodTarget();
        var argument = new Argument();
        var action = new CallMethodAction
        {
            TargetObject = target,
            MethodName = nameof(MethodTarget.InvokeInterface),
            MethodParameter = argument
        };

        // Act
        Invoke(action, null);

        // Assert
        Assert.True(target.InterfaceCalled);
        Assert.Same(argument, target.InterfaceReceived);
    }

    [Fact]
    public void PassesEventParameterWhenMethodParameterIsNotSet()
    {
        // Arrange
        var target = new MethodTarget();
        var action = new CallMethodAction
        {
            TargetObject = target,
            MethodName = nameof(MethodTarget.InvokeObject)
        };

        // Act
        Invoke(action, "eventArgument");

        // Assert
        Assert.True(target.ObjectCalled);
        Assert.Equal("eventArgument", target.ObjectReceived);
    }

    [Fact]
    public void PassesMethodParameterWhenSet()
    {
        // Arrange
        var target = new MethodTarget();
        var action = new CallMethodAction
        {
            TargetObject = target,
            MethodName = nameof(MethodTarget.InvokeObject),
            MethodParameter = "methodParameter"
        };

        // Act
        Invoke(action, "eventArgument");

        // Assert
        Assert.True(target.ObjectCalled);
        Assert.Equal("methodParameter", target.ObjectReceived);
    }

    [Fact]
    public void CallsMethodOfAssociatedObjectWhenTargetObjectIsNotSet()
    {
        // Arrange
        var host = new MethodHost();
        var action = new CallMethodAction
        {
            MethodName = nameof(MethodHost.InvokeObject)
        };
        action.Attach(host);

        // Act
        Invoke(action, "eventArgument");

        // Assert
        Assert.Equal("eventArgument", host.ObjectReceived);
    }

    [Fact]
    public void PassesNullWhenConverterReturnsNull()
    {
        // Arrange
        var target = new MethodTarget();
        var action = new CallMethodAction
        {
            TargetObject = target,
            MethodName = nameof(MethodTarget.InvokeObject),
            Converter = new NullConverter()
        };

        // Act
        Invoke(action, "eventArgument");

        // Assert
        Assert.True(target.ObjectCalled);
        Assert.Null(target.ObjectReceived);
    }

    [Fact]
    public void PassesNullWhenMethodParameterIsSetToNull()
    {
        // Arrange
        var target = new MethodTarget();
        var action = new CallMethodAction
        {
            TargetObject = target,
            MethodName = nameof(MethodTarget.InvokeObject),
            MethodParameter = null
        };

        // Act
        Invoke(action, "eventArgument");

        // Assert
        Assert.True(target.ObjectCalled);
        Assert.Null(target.ObjectReceived);
    }

    [Fact]
    public void CallsParameterlessMethod()
    {
        // Arrange
        var target = new MethodTarget();
        var action = new CallMethodAction
        {
            TargetObject = target,
            MethodName = nameof(MethodTarget.InvokeParameterless)
        };

        // Act
        Invoke(action, "eventArgument");

        // Assert
        Assert.True(target.ParameterlessCalled);
    }

    [Fact]
    public void ConvertsWideningArgumentToMethodParameterType()
    {
        // Arrange
        var target = new MethodTarget();
        var action = new CallMethodAction
        {
            TargetObject = target,
            MethodName = nameof(MethodTarget.InvokeLong)
        };

        // Act
        Invoke(action, 42);

        // Assert
        Assert.Equal(42L, target.LongReceived);
    }

    [Fact]
    public void ConvertsEnumArgumentFromUnderlyingValue()
    {
        // Arrange
        var target = new MethodTarget();
        var action = new CallMethodAction
        {
            TargetObject = target,
            MethodName = nameof(MethodTarget.InvokeDay)
        };

        // Act
        Invoke(action, 3);

        // Assert
        Assert.Equal(DayOfWeek.Wednesday, target.DayReceived);
    }

    [Fact]
    public void ResolvesAgainWhenMethodNameChanged()
    {
        // Arrange
        var target = new MethodTarget();
        var action = new CallMethodAction
        {
            TargetObject = target,
            MethodName = nameof(MethodTarget.InvokeObject)
        };
        Invoke(action, "eventArgument");

        // Act
        action.MethodName = nameof(MethodTarget.InvokeParameterless);
        Invoke(action, "eventArgument");

        // Assert
        Assert.True(target.ObjectCalled);
        Assert.True(target.ParameterlessCalled);
    }

    [Fact]
    public void ResolvesAgainWhenTargetTypeChanged()
    {
        // Arrange
        var first = new MethodTarget();
        var second = new OtherTarget();
        var action = new CallMethodAction
        {
            TargetObject = first,
            MethodName = nameof(MethodTarget.InvokeObject)
        };
        Invoke(action, "first");

        // Act
        action.TargetObject = second;
        Invoke(action, "second");

        // Assert
        Assert.Equal("first", first.ObjectReceived);
        Assert.Equal("second", second.ObjectReceived);
    }

    [Fact]
    public void ResolvesAgainWhenMethodParameterTypeChanged()
    {
        // Arrange
        var target = new OverloadTarget();
        var argument = new Argument();
        var action = new CallMethodAction
        {
            TargetObject = target,
            MethodName = nameof(OverloadTarget.Select),
            MethodParameter = argument
        };
        Invoke(action, null);
        var first = target.Received;

        // Act
        action.MethodParameter = "text";
        Invoke(action, null);

        // Assert
        Assert.Same(argument, first);
        Assert.Equal("text", target.Received);
    }

    [Fact]
    public void PassesMethodParameterWhenParameterlessOverloadExists()
    {
        // Arrange
        var target = new ParameterlessFirstTarget();
        var action = new CallMethodAction
        {
            TargetObject = target,
            MethodName = nameof(ParameterlessFirstTarget.Select),
            MethodParameter = "text"
        };

        // Act
        Invoke(action, null);

        // Assert
        Assert.Equal(["text"], target.Received);
        Assert.Equal(0, target.ParameterlessCount);
    }

    [Fact]
    public void PassesNullMethodParameterWhenParameterlessOverloadExists()
    {
        // Arrange
        var target = new ParameterlessFirstTarget();
        var action = new CallMethodAction
        {
            TargetObject = target,
            MethodName = nameof(ParameterlessFirstTarget.Select),
            MethodParameter = null
        };

        // Act
        Invoke(action, new Argument());

        // Assert
        Assert.Equal([null], target.Received);
        Assert.Equal(0, target.ParameterlessCount);
    }

    [Fact]
    public void CallsParameterlessOverloadWhenArgumentIsNull()
    {
        // Arrange
        var target = new ParameterFirstTarget();
        var action = new CallMethodAction
        {
            TargetObject = target,
            MethodName = nameof(ParameterFirstTarget.Select)
        };

        // Act
        Invoke(action, null);

        // Assert
        Assert.Equal(1, target.ParameterlessCount);
    }

    [Fact]
    public void IgnoresMethodWhenMethodParameterIsNotAssignable()
    {
        // Arrange
        var target = new MethodTarget();
        var action = new CallMethodAction
        {
            TargetObject = target,
            MethodName = nameof(MethodTarget.InvokeInterface),
            MethodParameter = "text"
        };

        // Act
        Invoke(action, new Argument());

        // Assert
        Assert.False(target.InterfaceCalled);
    }

    [Fact]
    public void CallsParameterlessOverloadWhenEventArgumentIsNotAssignable()
    {
        // Arrange
        var target = new ParameterFirstTarget();
        var action = new CallMethodAction
        {
            TargetObject = target,
            MethodName = nameof(ParameterFirstTarget.Select)
        };

        // Act
        Invoke(action, new Argument());

        // Assert
        Assert.Null(target.Received);
        Assert.Equal(1, target.ParameterlessCount);
    }

    [Fact]
    public void CallsMostSpecificOverload()
    {
        // Arrange
        var target = new SpecificTarget();
        var action = new CallMethodAction
        {
            TargetObject = target,
            MethodName = nameof(SpecificTarget.Select)
        };

        // Act
        Invoke(action, "text");

        // Assert
        Assert.Equal("string text", target.Called);
    }

    [Fact]
    public void ResolvesAgainWhenEventArgumentTypeChanged()
    {
        // Arrange
        var target = new OverloadTarget();
        var argument = new Argument();
        var action = new CallMethodAction
        {
            TargetObject = target,
            MethodName = nameof(OverloadTarget.Select)
        };
        Invoke(action, argument);
        var first = target.Received;

        // Act
        Invoke(action, "text");

        // Assert
        Assert.Same(argument, first);
        Assert.Equal("text", target.Received);
    }

    [Fact]
    public void ThrowsOriginalExceptionWhenMethodThrows()
    {
        // Arrange
        var action = new CallMethodAction
        {
            TargetObject = new MethodTarget(),
            MethodName = nameof(MethodTarget.Fail)
        };

        // Act
        var exception = Assert.Throws<InvalidOperationException>(() => Invoke(action, "eventArgument"));

        // Assert
        Assert.Equal("failed", exception.Message);
    }

    [Fact]
    public void ThrowsOriginalExceptionWhenMethodWithArgumentThrows()
    {
        // Arrange
        var action = new CallMethodAction
        {
            TargetObject = new MethodTarget(),
            MethodName = nameof(MethodTarget.FailWith)
        };

        // Act
        var exception = Assert.Throws<InvalidOperationException>(() => Invoke(action, "eventArgument"));

        // Assert
        Assert.Equal("failed eventArgument", exception.Message);
    }
}
