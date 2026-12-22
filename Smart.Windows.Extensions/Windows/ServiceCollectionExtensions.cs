namespace Smart.Windows;

using System.Windows;
using System.Windows.Threading;

using Microsoft.Extensions.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddWindowsServices(this IServiceCollection services)
    {
        services.AddSingleton<Dispatcher>(static _ => Application.Current?.Dispatcher ?? Dispatcher.FromThread(Thread.CurrentThread) ?? throw new InvalidOperationException("Dispatcher must be resolved on the UI thread."));
        return services;
    }
}
