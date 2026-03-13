using Spectre.Console;

namespace JojiCouriers.Commands;

public abstract class CommandBase
{
    // Template Method - defines the algorithm structure
    public async Task<bool> RunAsync(CancellationToken cancellationToken)
    {
        // Step 1: Prompt
        Prompt();

        // Step 2: Parse
        if (!Parse())
        {
            return false;
        }

        // Step 3: Validate
        var validationResult = Validate();
        if (!validationResult.Successful)
        {
            return false;
        }

        // Step 4: Execute
        await ExecuteAsync(cancellationToken);
        return true;
    }

    // Abstract methods to be implemented by subclasses
    protected abstract void Prompt();
    protected abstract bool Parse();
    protected abstract ValidationResult Validate();
    protected abstract Task ExecuteAsync(CancellationToken cancellationToken);
}