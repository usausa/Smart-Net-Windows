namespace Smart.Windows;

using System.Windows.Threading;

using Microsoft.Extensions.DependencyInjection;

using Smart.Windows.Interactivity;

public sealed class ServiceCollectionExtensionsTests
{
    [Fact]
    public void AddWindowsServicesResolvesDispatcherOfResolvingThread()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            var services = new ServiceCollection();
            services.AddWindowsServices();
            var descriptor = Assert.Single(services, static x => x.ServiceType == typeof(Dispatcher));

            // Act
            var dispatcher = descriptor.ImplementationFactory!(null!);

            // Assert
            Assert.Same(Dispatcher.CurrentDispatcher, dispatcher);
        });
    }

    [Fact]
    public void AddWindowsServicesThrowsWhenResolvedOutsideUIThread()
    {
        // Arrange
        var services = new ServiceCollection();
        services.AddWindowsServices();
        var descriptor = Assert.Single(services, static x => x.ServiceType == typeof(Dispatcher));
        var exception = default(Exception);
        var thread = new Thread(() => exception = Record.Exception(() => descriptor.ImplementationFactory!(null!)));

        // Act
        thread.Start();
        thread.Join();

        // Assert
        Assert.IsType<InvalidOperationException>(exception);
    }
}
