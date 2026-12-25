namespace Smart.Windows.Interactivity;

using System.Windows.Threading;

internal static class FocusThread
{
    private static readonly Lock Sync = new();

    private static readonly Lazy<Dispatcher> Worker = new(Start);

    public static void Run(Action action)
    {
        lock (Sync)
        {
            Worker.Value.Invoke(action);
        }
    }

    private static Dispatcher Start()
    {
        var source = new TaskCompletionSource<Dispatcher>();
        var thread = new Thread(() =>
        {
            source.SetResult(Dispatcher.CurrentDispatcher);
            Dispatcher.Run();
        })
        {
            IsBackground = true
        };
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        return source.Task.GetAwaiter().GetResult();
    }
}
