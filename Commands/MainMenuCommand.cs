using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Spectre.Console;

namespace JojiCouriers.Commands;

class MainMenuCommand : CommandBase
{
    private readonly IAnsiConsole _console;
    private readonly ILogger<MainMenuCommand> _logger;

    private MenuOptions _selectedOption;
    private readonly CommandBase _costEstimationCommand;
    private readonly CommandBase _timeEstimationCommand;

    public MainMenuCommand(IAnsiConsole console, ILogger<MainMenuCommand> logger, [FromKeyedServices("CostEstimation")] CommandBase costEstimationCommand, [FromKeyedServices("TimeEstimation")] CommandBase timeEstimationCommand)
    {
        _console = console;
        _logger = logger;
        _costEstimationCommand = costEstimationCommand;
        _timeEstimationCommand = timeEstimationCommand;
    }

    protected override async Task<bool> ExecuteAsync(CancellationToken cancellationToken)
    {
        if (_selectedOption == MenuOptions.Exit)
        {
            _console.MarkupLine("[green]Exiting the application. Goodbye![/]");
            await Task.Delay(2000, cancellationToken); // Give some time for the log to be flushed
            return true;
        }
        else if (_selectedOption == MenuOptions.DeliveryCostEstimationWithOffers)
        {
            await _costEstimationCommand.RunAsync(_console, _logger, cancellationToken);
        }
        else if (_selectedOption == MenuOptions.DeliveryTimeEstimation)
        {
            await _timeEstimationCommand.RunAsync(_console, _logger, cancellationToken);
        }

        return true;
    }

    protected override bool Parse()
    {
        return true;
    }

    protected override async Task Prompt(CancellationToken cancellationToken)
    {
        var selectedOption = await _console.PromptAsync(new SelectionPrompt<MenuOptions>()
        .Title("\n \n[yellow]Please select a Menu Option:[/]")
        .MoreChoicesText("[bold grey](Move up and down to select)[/]")
        .UseConverter(option => option switch
        {
            MenuOptions.DeliveryCostEstimationWithOffers => "Delivery Cost Estimation with Offers",
            MenuOptions.DeliveryTimeEstimation => "Delivery Time Estimation",
            MenuOptions.Exit => "Exit",
            _ => option.ToString()
        })
        .AddChoices(Enum.GetValues<MenuOptions>()), cancellationToken);

        _selectedOption = selectedOption;
        _logger.LogDebug("User selected: {SelectedOption}", selectedOption);
    }

    protected override Task<ValidationResult> Validate(CancellationToken cancellationToken)
    {
        if (Enum.IsDefined(_selectedOption))
        {
            return Task.FromResult(ValidationResult.Success());
        }

        return Task.FromResult(ValidationResult.Error("Invalid menu option selected."));
    }

    protected override bool IsExitRequested()
    {
        return _selectedOption == MenuOptions.Exit;
    }
}