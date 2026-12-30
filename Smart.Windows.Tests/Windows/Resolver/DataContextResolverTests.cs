namespace Smart.Windows.Resolver;

using System.ComponentModel;
using System.Windows.Controls;

using Smart.Mvvm.Resolver;
using Smart.Windows.Interactivity;

[Collection(nameof(ResolveProvider))]
public sealed class DataContextResolverTests : IDisposable
{
    private readonly IServiceProvider original = ResolveProvider.Default.Provider;

    public void Dispose() => ResolveProvider.Default.Provider = original;

    private sealed class StubProvider : IServiceProvider
    {
        private readonly Dictionary<Type, object> services;

        public StubProvider(params object[] services)
        {
            this.services = services.ToDictionary(static x => x.GetType());
        }

        public object? GetService(Type serviceType) => services.GetValueOrDefault(serviceType);
    }

    private sealed class FirstService : IDisposable
    {
        public bool Disposed { get; private set; }

        public void Dispose() => Disposed = true;
    }

    private sealed class SecondService;

    [Fact]
    public void SetsResolvedInstanceToDataContext()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            var service = new FirstService();
            ResolveProvider.Default.Provider = new StubProvider(service);
            var element = new Border();

            // Act
            DataContextResolver.SetType(element, typeof(FirstService));

            // Assert
            Assert.Same(service, element.DataContext);
            Assert.Equal(typeof(FirstService), DataContextResolver.GetType(element));
        });
    }

    [Fact]
    public void DisposesPreviousInstanceWhenTypeChanges()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            var first = new FirstService();
            var second = new SecondService();
            ResolveProvider.Default.Provider = new StubProvider(first, second);
            var element = new Border();
            DataContextResolver.SetType(element, typeof(FirstService));

            // Act
            DataContextResolver.SetType(element, typeof(SecondService));

            // Assert
            Assert.Same(second, element.DataContext);
            Assert.True(first.Disposed);
        });
    }

    [Fact]
    public void KeepsPreviousInstanceWhenDisposeOnChangedIsFalse()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            var first = new FirstService();
            var second = new SecondService();
            ResolveProvider.Default.Provider = new StubProvider(first, second);
            var element = new Border();
            DataContextResolver.SetDisposeOnChanged(element, false);
            DataContextResolver.SetType(element, typeof(FirstService));

            // Act
            DataContextResolver.SetType(element, typeof(SecondService));

            // Assert
            Assert.Same(second, element.DataContext);
            Assert.False(first.Disposed);
        });
    }

    [Fact]
    public void ClearsDataContextWhenTypeIsCleared()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            var first = new FirstService();
            ResolveProvider.Default.Provider = new StubProvider(first);
            var element = new Border();
            DataContextResolver.SetType(element, typeof(FirstService));

            // Act
            element.ClearValue(DataContextResolver.TypeProperty);

            // Assert
            Assert.Null(element.DataContext);
            Assert.True(first.Disposed);
        });
    }

    [Fact]
    public void KeepsDataContextInDesignMode()
    {
        TestDispatcher.RunSta(static () =>
        {
            // Arrange
            ResolveProvider.Default.Provider = new StubProvider(new FirstService());
            var element = new Border();
            DesignerProperties.SetIsInDesignMode(element, true);

            // Act
            DataContextResolver.SetType(element, typeof(FirstService));

            // Assert
            Assert.Null(element.DataContext);
        });
    }
}
