namespace Smart.Windows.Hosting;

using System.Windows;
using System.Windows.Threading;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

public sealed class ApplicationHostingServiceTests
{
    [Fact]
    public async Task DispatcherIsResolvedWhileCreatingApplication()
    {
        // Arrange
        var builder = Host.CreateEmptyApplicationBuilder(null);
        builder.Services.AddWindowsServices();
        builder.Services.AddWpf<Application>();
        var thread = default(Thread);
        var dispatcher = default(Dispatcher);
        builder.Services.AddSingleton<Application>(provider =>
        {
            thread = Thread.CurrentThread;
            dispatcher = provider.GetRequiredService<Dispatcher>();
            throw new NotSupportedException();
        });
        using var host = builder.Build();
        var service = (BackgroundService)host.Services.GetRequiredService<IHostedService>();

        // Act
        await service.StartAsync(TestContext.Current.CancellationToken).ConfigureAwait(true);
        await Assert.ThrowsAsync<NotSupportedException>(() => service.ExecuteTask!).ConfigureAwait(true);

        // Assert
        Assert.Same(thread, dispatcher!.Thread);
    }
}
