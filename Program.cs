using JojiCouriers.Commands;
using JojiCouriers.Configuration;
using JojiCouriers.CostEstimation;
using JojiCouriers.Data;
using JojiCouriers.Infrastructure;
using JojiCouriers.Repositories;
using JojiCouriers.TimeEstimation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Spectre.Console;

// Build configuration
var environment = Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT") ?? "Development";
var configuration = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile($"appsettings.{environment}.json", optional: true, reloadOnChange: true)
    .AddEnvironmentVariables()
    .Build();

// DI - register infrastructure services
var services = new ServiceCollection();
services.AddLogging(builder =>
{
    builder.AddConsole();
    builder.AddConfiguration(configuration.GetSection("Logging"));
});

// Register configuration settings
services.Configure<CostCalculationSettings>(configuration.GetSection("CostCalculation"));
services.AddSingleton<IConfiguration>(configuration);

// DI - register app services
services.AddSingleton<IConsoleReader, ConsoleReader>();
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
using CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
Console.CancelKeyPress += (sender, e) =>
{
    e.Cancel = true; // Prevent the application from exiting immediately
    cancellationTokenSource.Cancel(); // Signal cancellation to the application
    logger.LogInformation("Requesting graceful shutdown...");
};

var cancellationToken = cancellationTokenSource.Token;

// Main menu loop
AnsiConsole.MarkupLine("[green]Welcome to Joji Couriers![/]");
var mainMenuCommand = serviceProvider.GetRequiredKeyedService<CommandBase>("MainMenu");

while (true)
{
    try
    {
        cancellationToken.ThrowIfCancellationRequested(); // Check for cancellation before each iteration
        var result = await mainMenuCommand.RunAsync(AnsiConsole.Console, logger, cancellationToken);
        if (result.isExitRequested)
        {
            logger.LogInformation("User requested exit. Shutting down gracefully...");
            break; // Exit the loop gracefully
        }
    }
    catch (OperationCanceledException)
    {
        logger.LogInformation("Application canceled by user. Shutting down gracefully...");
        break; // Exit the loop on cancellation
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "An error occurred");
        Environment.Exit(1);
    }
}

// Graceful shutdown complete
AnsiConsole.MarkupLine("[green]Thank you for using Joji Couriers. Goodbye![/]");
logger.LogInformation("Application shutdown complete.");
await Task.Delay(500); // Brief delay to ensure logs are flushed