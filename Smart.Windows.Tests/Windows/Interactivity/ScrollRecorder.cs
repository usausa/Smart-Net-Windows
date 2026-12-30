namespace Smart.Windows.Interactivity;

using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

internal static class ScrollRecorder
{
    public static ListBox Create(List<object?> scrolled)
    {
        var listBox = new ListBox { ItemsPanel = new ItemsPanelTemplate(new FrameworkElementFactory(typeof(StackPanel))) };
        listBox.AddHandler(
            FrameworkElement.RequestBringIntoViewEvent,
            new RequestBringIntoViewEventHandler((_, e) =>
            {
                if (e.TargetObject is ListBoxItem item)
                {
                    scrolled.Add(item.Content);
                }
            }),
            true);
        return listBox;
    }

    public static void Layout(ListBox listBox)
    {
        listBox.BeginInit();
        listBox.EndInit();
        listBox.Measure(new Size(100, 50));
        listBox.Arrange(new Rect(0, 0, 100, 50));
        listBox.UpdateLayout();
    }

    public static void Flush() =>
        Dispatcher.CurrentDispatcher.Invoke(static () => { }, DispatcherPriority.ContextIdle);
}
