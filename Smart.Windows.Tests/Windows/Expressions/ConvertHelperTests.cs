namespace Smart.Windows.Expressions;

public sealed class ConvertHelperTests
{
    [Fact]
    public void SameTypeReturnsValue()
    {
        // Act
        var result = ConvertHelper.Convert(typeof(int), 123);

        // Assert
        Assert.Equal(123, result);
    }

    [Fact]
    public void ConvertibleValueIsConverted()
    {
        // Act
        var result = ConvertHelper.Convert(typeof(long), 123);

        // Assert
        Assert.Equal(123L, result);
    }

    [Theory]
    [InlineData(typeof(int), "123", 123)]
    [InlineData(typeof(double), "1.5", 1.5)]
    [InlineData(typeof(DayOfWeek), "Monday", DayOfWeek.Monday)]
    public void StringIsConverted(Type targetType, string value, object expected)
    {
        // Act
        var result = ConvertHelper.Convert(targetType, value);

        // Assert
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(typeof(int), "abc")]
    [InlineData(typeof(int), "")]
    [InlineData(typeof(int), "99999999999")]
    [InlineData(typeof(bool), "abc")]
    [InlineData(typeof(DayOfWeek), "abc")]
    [InlineData(typeof(Guid), "abc")]
    public void InvalidStringReturnsNull(Type targetType, string value)
    {
        // Act
        var result = ConvertHelper.Convert(targetType, value);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void OverflowReturnsNull()
    {
        // Act
        var result = ConvertHelper.Convert(typeof(int), Int64.MaxValue);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void InvalidCastReturnsNull()
    {
        // Act
        var result = ConvertHelper.Convert(typeof(int), new object());

        // Assert
        Assert.Null(result);
    }
}
