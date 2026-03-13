// See https://aka.ms/new-console-template for more information
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Spectre.Console;

// Configure services
var services = new ServiceCollection();
services.AddLogging(builder =>
{
    builder.AddConsole();
    builder.SetMinimumLevel(LogLevel.Information);
});
var serviceProvider = services.BuildServiceProvider();

var logger = serviceProvider.GetRequiredService<ILogger<Program>>();
logger.LogInformation("Application started.");

// Graceful shutdown handling
CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
Console.CancelKeyPress += (sender, e) =>
{
    e.Cancel = true; // Prevent the application from exiting immediately
    cancellationTokenSource.Cancel(); // Signal cancellation to the application
    logger.LogInformation("Requesting graceful shutdown...");
};

// Main menu loop
AnsiConsole.MarkupLine("[green]Welcome to Joji Couriers![/] \n \n");

while (true)
{
    cancellationTokenSource.Token.Register(() =>
    {
        logger.LogInformation("Cancellation requested. Exiting the application...");
        Thread.Sleep(1000); // Give some time for the log to be flushed
        Environment.Exit(0);
    });

    try
    {
        var selectedOption = await AnsiConsole.PromptAsync(new SelectionPrompt<MenuOptions>()
        .Title("Please select a Menu Option:")
        .MoreChoicesText("[grey](Move up and down to select)[/]")
        .UseConverter(option => option switch
        {
            MenuOptions.DeliveryCostEstimationWithOffers => "Delivery Cost Estimation with Offers",
            MenuOptions.DeliveryTimeEstimation => "Delivery Time Estimation",
            MenuOptions.Exit => "Exit",
            _ => option.ToString()
        })
        .AddChoices(Enum.GetValues<MenuOptions>()), cancellationTokenSource.Token);

        logger.LogDebug("User selected: {SelectedOption}", selectedOption);

        if (selectedOption == MenuOptions.DeliveryCostEstimationWithOffers)
        {
            AnsiConsole.MarkupLine("[green]You selected Delivery Cost Estimation with Offers![/]");
        }
        else if (selectedOption == MenuOptions.DeliveryTimeEstimation)
        {
            AnsiConsole.MarkupLine("[green]You selected Delivery Time Estimation![/]");
        }
        else if (selectedOption == MenuOptions.Exit)
        {
            AnsiConsole.MarkupLine("[green]Exiting the application. Goodbye![/]");
            Environment.Exit(0);
        }
    }
    catch (OperationCanceledException ex)
    {
        logger.LogInformation(ex, "Operation was canceled");
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "An error occurred");
    }
}

enum MenuOptions
{
    DeliveryCostEstimationWithOffers,
    DeliveryTimeEstimation,
    Exit
}