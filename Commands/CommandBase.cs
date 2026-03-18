using Microsoft.Extensions.Logging;
using Spectre.Console;

namespace JojiCouriers.Commands;

abstract class CommandBase
{
    // Template Method - defines the algorithm structure
    public async Task<(int exitCode, bool isExitRequested)> RunAsync(IAnsiConsole ansiConsole, ILogger logger, CancellationToken cancellationToken)
    {
        try
        {
            // Step 1: Prompt
            await Prompt(cancellationToken);

            // Step 2: Parse
            if (!await Parse(cancellationToken))
            {
                return (1, false);
            }

            // Step 3: Validate
            var validationResult = await Validate(cancellationToken);

            if (!validationResult.Successful)
            {
                return (1, false);
            }

            // Step 4: Execute
            var executeResult = await ExecuteAsync(cancellationToken);
            if (IsExitRequested())
            {
                return (0, true);
            }
            
            return (executeResult ? 0 : 1, false);
        }
        catch (OperationCanceledException)
        {
            throw; // Re-throw to allow proper cancellation handling up the stack
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while running the command.");
            return (1, false);
        }
    }

    // Abstract methods to be implemented by subclasses
    protected abstract Task Prompt(CancellationToken cancellationToken);
    protected abstract Task<bool> Parse(CancellationToken cancellationToken);
    protected abstract Task<ValidationResult> Validate(CancellationToken cancellationToken);
    protected abstract Task<bool> ExecuteAsync(CancellationToken cancellationToken);
    protected virtual bool IsExitRequested() => false;
}