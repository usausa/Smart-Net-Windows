namespace Smart.Windows.Interactivity;

using System.Windows;

internal static class TestWindow
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(5);

    public static Window Create(object? content = null) => new()
    {
        Content = content,
        Width = 100,
        Height = 50,
        WindowStyle = WindowStyle.None,
        AllowsTransparency = true,
        Opacity = 0,
        ShowInTaskbar = false,
        ShowActivated = false
    };

    public static void Show(Window window)
    {
        window.Show();
        TestDispatcher.ProcessUntil(() => window.IsLoaded, Timeout);
    }

    public static void ProcessUntil(Func<bool> condition) => TestDispatcher.ProcessUntil(condition, Timeout);
}
