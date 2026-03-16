using JojiCouriers.Commands;
using JojiCouriers.CostEstimation;
using JojiCouriers.Data;
using JojiCouriers.Repositories;
using JojiCouriers.TimeEstimation;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Spectre.Console;

// DI - register infrastructure services
var services = new ServiceCollection();
services.AddLogging(builder =>
{
    builder.AddConsole();
    builder.SetMinimumLevel(LogLevel.Information);
});

// DI - register app services
services.AddSingleton(AnsiConsole.Console);
services.AddKeyedTransient<CommandBase, CostEstimationCommand>("CostEstimation");
services.AddKeyedTransient<CommandBase, TimeEstimationCommand>("TimeEstimation");
services.AddKeyedTransient<CommandBase, MainMenuCommand>("MainMenu");

services.AddSingleton<ICostEstimation, CostEstimation>();
services.AddSingleton<ITimeEstimation, TimeEstimation>();
services.AddSingleton<IOfferRepository, InMemoryOfferRepository>();

var serviceProvider = services.BuildServiceProvider();

// Seed offer data
var offerRepository = serviceProvider.GetRequiredService<IOfferRepository>();
OfferSeeder.SeedOffers(offerRepository);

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
AnsiConsole.MarkupLine("[green]Welcome to Joji Couriers![/]");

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
        var mainMenuCommand = serviceProvider.GetRequiredKeyedService<CommandBase>("MainMenu");
        var result = await mainMenuCommand.RunAsync(AnsiConsole.Console, logger, cancellationTokenSource.Token);
        if (result.isExitRequested)
        {
            Environment.Exit(result.exitCode);
        }
    }
    catch (OperationCanceledException ex)
    {
        logger.LogInformation(ex, "Operation was canceled");
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "An error occurred");
        Environment.Exit(1);
    }
}

enum MenuOptions
{
    DeliveryCostEstimationWithOffers,
    DeliveryTimeEstimation,
    Exit
}