namespace Smart.Windows.Input;

public sealed class CommandExtensionsTests
{
    [Fact]
    public void ObserveCanExecuteNotifiesUntilDisposed()
    {
        // Arrange
        var command = new DelegateCommand(static () => { });
        var count = 0;

        // Act
        using (command.ObserveCanExecute().Subscribe(_ => count++))
        {
            command.RaiseCanExecuteChanged();
        }

        command.RaiseCanExecuteChanged();

        // Assert
        Assert.Equal(1, count);
    }
}
