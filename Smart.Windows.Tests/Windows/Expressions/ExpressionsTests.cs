namespace Smart.Windows.Expressions;

public sealed class CompareExpressionsTests
{
    [Fact]
    public void EqualReturnsTrueForSameValue()
    {
        // Act & Assert
        Assert.True(CompareExpressions.Equal.Eval(42, 42));
    }

    [Fact]
    public void EqualReturnsFalseForDifferentValues()
    {
        // Act & Assert
        Assert.False(CompareExpressions.Equal.Eval(42, 99));
    }

    [Fact]
    public void EqualReturnsTrueForBothNull()
    {
        // Act & Assert
        Assert.True(CompareExpressions.Equal.Eval(null, null));
    }

    [Fact]
    public void EqualReturnsFalseForNullAndNonNull()
    {
        // Act & Assert
        Assert.False(CompareExpressions.Equal.Eval(null, 1));
    }

    [Fact]
    public void NotEqualReturnsTrueForDifferentValues()
    {
        // Act & Assert
        Assert.True(CompareExpressions.NotEqual.Eval(1, 2));
    }

    [Fact]
    public void NotEqualReturnsFalseForSameValue()
    {
        // Act & Assert
        Assert.False(CompareExpressions.NotEqual.Eval(5, 5));
    }

    [Fact]
    public void LessThanReturnsTrueWhenLeftIsSmaller()
    {
        // Act & Assert
        Assert.True(CompareExpressions.LessThan.Eval(1, 2));
    }

    [Fact]
    public void LessThanReturnsFalseWhenLeftIsGreater()
    {
        // Act & Assert
        Assert.False(CompareExpressions.LessThan.Eval(3, 2));
    }

    [Fact]
    public void LessThanOrEqualReturnsTrueForEqual()
    {
        // Act & Assert
        Assert.True(CompareExpressions.LessThanOrEqual.Eval(2, 2));
    }

    [Fact]
    public void GreaterThanReturnsTrueWhenLeftIsLarger()
    {
        // Act & Assert
        Assert.True(CompareExpressions.GreaterThan.Eval(5, 3));
    }

    [Fact]
    public void GreaterThanOrEqualReturnsTrueForEqual()
    {
        // Act & Assert
        Assert.True(CompareExpressions.GreaterThanOrEqual.Eval(4, 4));
    }

    [Fact]
    public void EqualWithStringAndIntParameter()
    {
        // Act & Assert
        // ConvertHelper converts "42" to int via TypeDescriptor
        Assert.True(CompareExpressions.Equal.Eval(42, "42"));
    }
}

public sealed class BinaryExpressionsTests
{
    [Fact]
    public void MaxReturnsLargerValue()
    {
        // Act & Assert
        Assert.Equal(10, BinaryExpressions.Max.Eval(10, 5));
    }

    [Fact]
    public void MaxReturnsRightWhenRightIsLarger()
    {
        // Act & Assert
        Assert.Equal(20, BinaryExpressions.Max.Eval(5, 20));
    }

    [Fact]
    public void MinReturnsSmallerValue()
    {
        // Act & Assert
        Assert.Equal(3, BinaryExpressions.Min.Eval(3, 7));
    }

    [Fact]
    public void MinReturnsRightWhenRightIsSmaller()
    {
        // Act & Assert
        Assert.Equal(1, BinaryExpressions.Min.Eval(9, 1));
    }

    [Fact]
    public void AddIntegers()
    {
        // Act & Assert
        Assert.Equal(7, BinaryExpressions.Add.Eval(3, 4));
    }

    [Fact]
    public void AddDoubles()
    {
        // Act & Assert
        Assert.Equal(5.5, BinaryExpressions.Add.Eval(2.5, 3.0));
    }

    [Fact]
    public void SubIntegers()
    {
        // Act & Assert
        Assert.Equal(1, BinaryExpressions.Sub.Eval(4, 3));
    }

    [Fact]
    public void AddNullLeftReturnsNull()
    {
        // Act & Assert
        Assert.Null(BinaryExpressions.Add.Eval(null, 1));
    }

    [Fact]
    public void AddNullRightReturnsNull()
    {
        // Act & Assert
        Assert.Null(BinaryExpressions.Add.Eval(1, null));
    }

    [Fact]
    public void MaxReturnsRightAsLeftType()
    {
        // Act & Assert
        Assert.Equal(10, BinaryExpressions.Max.Eval(5, "10"));
        Assert.Equal(10, BinaryExpressions.Max.Eval(5, 10L));
        Assert.Equal(5, BinaryExpressions.Max.Eval(5, "1"));
    }

    [Fact]
    public void MinReturnsRightAsLeftType()
    {
        // Act & Assert
        Assert.Equal(1, BinaryExpressions.Min.Eval(5, "1"));
        Assert.Equal(1, BinaryExpressions.Min.Eval(5, 1L));
        Assert.Equal(5, BinaryExpressions.Min.Eval(5, "10"));
    }

    [Fact]
    public void InvalidRightIsNotUsed()
    {
        // Act & Assert
        Assert.Equal(5, BinaryExpressions.Max.Eval(5, "abc"));
        Assert.Equal(5, BinaryExpressions.Min.Eval(5, "abc"));
        Assert.Null(BinaryExpressions.Add.Eval(5, "abc"));
        Assert.Null(BinaryExpressions.Sub.Eval(5, "abc"));
    }

    [Fact]
    public void MaxNullRightReturnsLeft()
    {
        // Act & Assert
        Assert.Equal(5, BinaryExpressions.Max.Eval(5, null));
    }
}
