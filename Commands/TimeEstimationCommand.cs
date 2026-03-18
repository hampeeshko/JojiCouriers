using JojiCouriers.CostEstimation;
using JojiCouriers.Infrastructure;
using JojiCouriers.TimeEstimation;
using Microsoft.Extensions.Logging;
using Spectre.Console;

namespace JojiCouriers.Commands;

class TimeEstimationCommand : DeliveryCommandBase
{
    private readonly IAnsiConsole _console;
    private readonly ILogger<TimeEstimationCommand> _logger;
    private readonly ITimeEstimation _timeEstimationService;
    private readonly ICostEstimation _costEstimationService;
    private Delivery? _delivery;

    public TimeEstimationCommand(IAnsiConsole console, ILogger<TimeEstimationCommand> logger, ITimeEstimation timeEstimationService, ICostEstimation costEstimationService, IConsoleReader consoleReader)
        : base(consoleReader)
    {
        _console = console;
        _logger = logger;
        _timeEstimationService = timeEstimationService;
        _costEstimationService = costEstimationService;
    }

    protected override async Task<bool> ExecuteAsync(CancellationToken cancellationToken)
    {
        if (_delivery == null)
        {
            _console.MarkupLine("[red]Delivery details were not parsed correctly. Please try again.[/]");
            return false;
        }

        await _console.Status()
            .StartAsync("Calculating delivery time...", async ctx =>
            {
                await Task.Delay(1000, cancellationToken);
                var costResult = _costEstimationService.CalculateDeliveryCost(_delivery.BaseCost, _delivery.NumberOfPackages, _delivery.Packages);
                var timeResult = _timeEstimationService.EstimateDeliveryTime(_delivery, cancellationToken);
                // use Spectre.Console table to display the results
                Table table = new Table().BorderColor(Color.Magenta).Title("[green]Delivery Time Estimation Results[/]");
                table.AddColumn("Package ID");
                table.AddColumn("Discount Applied");
                table.AddColumn("Final Price");
                table.AddColumn("Delivery Time (hrs)");

                foreach (var packageDetail in costResult.PackageCostDetails)
                {
                    var deliveryInfo = timeResult.PackageDeliveries.FirstOrDefault(p => p.PackageId == packageDetail.PackageId);
                    table.AddRow(packageDetail.PackageId, packageDetail.DiscountApplied.ToString("C"), packageDetail.FinalCost.ToString("C"), deliveryInfo != null ? deliveryInfo.DeliveryTime.ToString("F2") : "N/A");
                }

                _console.Write(table);
            });

        return true;
    }

    protected override async Task<bool> Parse(CancellationToken cancellationToken)
    {
        var result = await ParseDeliveryBasicsAsync(_console, cancellationToken);
        if (!result.success)
        {
            return false;
        }

        _delivery = new Delivery(result.baseDeliveryCost, result.numberOfPackages);
        for (int i = 0; i < result.numberOfPackages; i++)
        {
            cancellationToken.ThrowIfCancellationRequested(); // Check cancellation between package inputs
            
            var package = await ParsePackageInputAsync(cancellationToken);
            if (package == null)
            {
                _console.MarkupLine($"[red]Invalid input for package {i + 1}. Please look at the example above and try again.[/]");
                return false;
            }

            _delivery.AddPackage(package);
        }

        var vehicleInput = await _consoleReader.ReadLineAsync(cancellationToken);
        if (string.IsNullOrWhiteSpace(vehicleInput))
        {
            _console.MarkupLine("[red]Invalid input for vehicle details. Please look at the example above and try again.[/]");
            return false;
        }

        var vehicleInputParts = vehicleInput.Split(' ');
        if (vehicleInputParts.Length != 3)
        {
            _console.MarkupLine("[red]Invalid input for vehicle details. Please look at the example above and try again.[/]");
            return false;
        }

        if (!int.TryParse(vehicleInputParts[0], out int numberOfVehicles)
            || !int.TryParse(vehicleInputParts[1], out int maxSpeed)
            || !float.TryParse(vehicleInputParts[2], out float maxCarriableWeight))
        {
            _console.MarkupLine("[red]Invalid input for vehicle details. Please look at the example above and try again.[/]");
            return false;
        } 
        
        if (numberOfVehicles <= 0)
        {
            _console.MarkupLine("[red]Number of vehicles must be greater than zero.[/]");
            return false;
        }
        
        if (maxSpeed <= 0)
        {
            _console.MarkupLine("[red]Max speed of vehicle must be greater than zero.[/]");
            return false;
        }

        if (maxCarriableWeight <= 0)
        {
            _console.MarkupLine("[red]Max carriable weight of vehicle must be greater than zero.[/]");
            return false;
        }

        _delivery.PrepareForDelivery(numberOfVehicles, maxSpeed, maxCarriableWeight);

        return true;
    }


    protected override Task Prompt(CancellationToken cancellationToken)
    {
        _console.MarkupLine("[green]You selected Delivery Time Estimation![/]");
        _console.MarkupLine("[bold yellow]Enter the delivery details as below:[/]\n");
        _console.MarkupLine("[blue]<base_delivery_cost> <no_of_packages>[/]");
        _console.MarkupLine("[blue]<pkg_id1> <pkg_weight1_in_kg> <distance1_in_km> [[offer_code1]][/]");
        _console.MarkupLine("[blue]<no_of_vehicles> <max_speed_of_vehicle> <max_carriable_weight>[/]\n");

        _console.MarkupLine("[grey]Example:[/]");
        _console.MarkupLine("[grey]100 5[/]");
        _console.MarkupLine("[grey]PKG1 50 30 OFR001[/]");
        _console.MarkupLine("[grey]PKG2 75 125 OFFR0008[/]");
        _console.MarkupLine("[grey]PKG3 175 100 OFFR003[/]");
        _console.MarkupLine("[grey]PKG4 110 60 OFR002[/]");
        _console.MarkupLine("[grey]PKG5 155 95 NA[/]");
        _console.MarkupLine("[grey]2 70 200[/]");

        return Task.CompletedTask;
    }

    protected override async Task<ValidationResult> Validate(CancellationToken cancellationToken)
    {
        return await _console.Status()
            .StartAsync("Validating delivery details...", async ctx =>
            {
                await Task.Delay(1000, cancellationToken); // Simulate some validation delay
                if (_delivery == null)
                {
                    _console.MarkupLine("[red]Delivery details were not parsed correctly. Please try again.[/]");
                    return ValidationResult.Error("Delivery details were not parsed correctly.");
                }

                var results = _delivery.Validate(new System.ComponentModel.DataAnnotations.ValidationContext(_delivery)).ToList();
                if (!results.Any(r => r != System.ComponentModel.DataAnnotations.ValidationResult.Success))
                {
                    return ValidationResult.Success();
                }

                // Combine all error messages
                var errorMessage = string.Join(Environment.NewLine, results.Select(r => r.ErrorMessage));
                return ValidationResult.Error(errorMessage);
            });
    }
}