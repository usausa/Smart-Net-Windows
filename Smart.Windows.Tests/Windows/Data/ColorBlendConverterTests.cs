namespace Smart.Windows.Data;

using System.Globalization;
using System.Windows;
using System.Windows.Media;

public sealed class ColorBlendConverterTests
{
    private static readonly CultureInfo Culture = CultureInfo.InvariantCulture;

    [Fact]
    public void BlendAtZeroReturnsOriginalColor()
    {
        // Arrange
        var converter = new ColorBlendConverter { Color = Colors.Red, Ratio = 0.0 };

        // Act
        var result = converter.Convert(Colors.Blue, typeof(Color), null, Culture);

        // Assert
        Assert.Equal(Colors.Blue, result);
    }

    [Fact]
    public void BlendAtOneReturnsTargetColor()
    {
        // Arrange
        var converter = new ColorBlendConverter { Color = Colors.Red, Ratio = 1.0 };

        // Act
        var result = converter.Convert(Colors.Blue, typeof(Color), null, Culture);

        // Assert
        var color = Assert.IsType<Color>(result);
        Assert.Equal(255, color.R);
        Assert.Equal(0, color.G);
        Assert.Equal(0, color.B);
    }

    [Theory]
    [InlineData(0d, 100, 200)]
    [InlineData(0.5d, 150, 150)]
    [InlineData(1d, 200, 100)]
    public void BlendIncludesAlpha(double ratio, byte alpha, byte red)
    {
        // Arrange
        var converter = new ColorBlendConverter { Color = Color.FromArgb(200, 100, 0, 0), Ratio = ratio };

        // Act
        var result = converter.Convert(Color.FromArgb(100, 200, 0, 0), typeof(Color), null, Culture);

        // Assert
        Assert.Equal(Color.FromArgb(alpha, red, 0, 0), result);
    }

    [Fact]
    public void BlendNonColorReturnsUnsetValue()
    {
        // Arrange
        var converter = new ColorBlendConverter { Color = Colors.Red, Ratio = 0.5 };

        // Act
        var result = converter.Convert("not a color", typeof(Color), null, Culture);

        // Assert
        Assert.Equal(DependencyProperty.UnsetValue, result);
    }

    [Fact]
    public void ConvertBackThrows()
    {
        // Arrange
        var converter = new ColorBlendConverter { Color = Colors.Red, Ratio = 0.5 };

        // Act & Assert
        Assert.Throws<NotSupportedException>(() => converter.ConvertBack(Colors.Red, typeof(Color), null, Culture));
    }

    [Fact]
    public void InvalidRatioThrows()
    {
        // Arrange
        var converter = new ColorBlendConverter();

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => converter.Ratio = 2.0);
    }
}
