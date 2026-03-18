namespace JojiCouriers.Infrastructure;

/// <summary>
/// Interface for reading input from console, enabling testability.
/// </summary>
public interface IConsoleReader
{
    /// <summary>
    /// Reads a line of input asynchronously with cancellation support.
    /// </summary>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>The line of input read from the console.</returns>
    Task<string?> ReadLineAsync(CancellationToken cancellationToken = default);
}
