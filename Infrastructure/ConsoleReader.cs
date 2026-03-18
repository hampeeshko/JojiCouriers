namespace JojiCouriers.Infrastructure;

/// <summary>
/// Production implementation of IConsoleReader that reads from System.Console.
/// </summary>
public class ConsoleReader : IConsoleReader
{
    /// <inheritdoc />
    public Task<string?> ReadLineAsync(CancellationToken cancellationToken = default)
    {
        // Use Task.Run to allow cancellation during blocking ReadLine operation
        return Task.Run(() => Console.ReadLine(), cancellationToken);
    }
}
