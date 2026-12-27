namespace Smart.Windows;

using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

using Smart.Windows.Interactivity;

public sealed class UIElementExtensionsTests
{
    [Fact]
    public void RenderToBitmapDoesNotStretchElementWithoutBackground()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            var element = new Canvas { Width = 40, Height = 20, Children = { CreateBox(10, 5, 20, 10) } };
            Arrange(element);

            // Act
            var bitmap = element.RenderToBitmap();

            // Assert
            Assert.Equal((40, 20), (bitmap.PixelWidth, bitmap.PixelHeight));
            Assert.Equal(new Int32Rect(10, 5, 20, 10), GetBlueArea(bitmap));
        });
    }

    [Fact]
    public void RenderToBitmapDoesNotShrinkElementWithOverflowingChild()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            var element = new Canvas { Width = 40, Height = 20, Background = Brushes.White, Children = { CreateBox(30, 10, 40, 20) } };
            Arrange(element);

            // Act
            var bitmap = element.RenderToBitmap();

            // Assert
            Assert.Equal(new Int32Rect(30, 10, 10, 10), GetBlueArea(bitmap));
        });
    }

    [Fact]
    public void RenderToBitmapIgnoresPositionInParent()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            var element = new Canvas { Width = 40, Height = 20, Margin = new Thickness(15, 5, 0, 0), Children = { CreateBox(10, 5, 20, 10) } };
            Arrange(new StackPanel { Children = { element } });

            // Act
            var bitmap = element.RenderToBitmap();

            // Assert
            Assert.Equal(new Int32Rect(10, 5, 20, 10), GetBlueArea(bitmap));
        });
    }

    [Fact]
    public void RenderToBitmapIgnoresOwnTranslation()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            var element = new Canvas { Width = 40, Height = 20, Background = Brushes.White, RenderTransform = new TranslateTransform(10, 5), Children = { CreateBox(5, 2, 20, 10) } };
            Arrange(element);

            // Act
            var bitmap = element.RenderToBitmap();

            // Assert
            Assert.Equal(new Int32Rect(5, 2, 20, 10), GetBlueArea(bitmap));
        });
    }

    [Fact]
    public void RenderToBitmapKeepsFlowDirection()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            var element = new Canvas { Width = 40, Height = 20, FlowDirection = FlowDirection.RightToLeft, Children = { CreateBox(5, 2, 20, 10) } };
            Arrange(new StackPanel { Children = { element } });

            // Act
            var bitmap = element.RenderToBitmap();

            // Assert
            Assert.Equal(new Int32Rect(15, 2, 20, 10), GetBlueArea(bitmap));
        });
    }

    [Fact]
    public void RenderToBitmapAppliesScale()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            var element = new Canvas { Width = 40, Height = 20, Children = { CreateBox(10, 5, 20, 10) } };
            Arrange(element);

            // Act
            var bitmap = element.RenderToBitmap(2d);

            // Assert
            Assert.Equal((80, 40), (bitmap.PixelWidth, bitmap.PixelHeight));
            Assert.Equal(new Int32Rect(20, 10, 40, 20), GetBlueArea(bitmap));
        });
    }

    private static Border CreateBox(double left, double top, double width, double height)
    {
        var box = new Border { Width = width, Height = height, Background = Brushes.Blue };
        Canvas.SetLeft(box, left);
        Canvas.SetTop(box, top);
        return box;
    }

    private static void Arrange(UIElement element)
    {
        element.Measure(new Size(200, 200));
        element.Arrange(new Rect(element.DesiredSize));
    }

    private static Int32Rect GetBlueArea(BitmapSource bitmap)
    {
        var pixels = new uint[bitmap.PixelWidth * bitmap.PixelHeight];
        bitmap.CopyPixels(pixels, bitmap.PixelWidth * 4, 0);
        var points = Enumerable.Range(0, pixels.Length)
            .Where(x => pixels[x] == 0xFF0000FF)
            .Select(x => (X: x % bitmap.PixelWidth, Y: x / bitmap.PixelWidth))
            .ToArray();
        var left = points.Min(static x => x.X);
        var top = points.Min(static x => x.Y);
        return new Int32Rect(left, top, points.Max(static x => x.X) - left + 1, points.Max(static x => x.Y) - top + 1);
    }
}
