
using System.Threading.Tasks;
using JojiCouriers.CostEstimation;
using JojiCouriers.Infrastructure;
using Microsoft.Extensions.Logging;
using Spectre.Console;
using ValidationResult = Spectre.Console.ValidationResult;

namespace JojiCouriers.Commands;

class CostEstimationCommand : DeliveryCommandBase
{
    private readonly IAnsiConsole _console;
    private readonly ILogger<CostEstimationCommand> _logger;
    private readonly ICostEstimation _costEstimationService;

    private Delivery? _delivery;

    public CostEstimationCommand(IAnsiConsole console, ILogger<CostEstimationCommand> logger, ICostEstimation costEstimationService, IConsoleReader consoleReader)
        : base(consoleReader)
    {
        _console = console;
        _logger = logger;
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
            .StartAsync("Calculating delivery cost...", async ctx =>
            {
                await Task.Delay(1000, cancellationToken);
                var result = _costEstimationService.CalculateDeliveryCost(_delivery.BaseCost, _delivery.NumberOfPackages, _delivery.Packages);
                // use Spectre.Console table to display the results
                var table = new Table().BorderColor(Color.Magenta).Title("[green]Delivery Cost Estimation Results[/]");
                table.AddColumn("Package ID");
                table.AddColumn("Weight (kg)");
                table.AddColumn("Distance (km)");
                table.AddColumn("Original Price");
                table.AddColumn("Offer Code");
                table.AddColumn("Discount Applied");
                table.AddColumn("Final Price");

                foreach (var packageDetail in result.PackageCostDetails)
                {
                    table.AddRow(packageDetail.PackageId, packageDetail.Weight.ToString("F2"), packageDetail.Distance.ToString("F2"), packageDetail.OriginalCost.ToString("C"), packageDetail.OfferCode ?? "N/A", packageDetail.DiscountApplied.ToString("C"), packageDetail.FinalCost.ToString("C"));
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

        return true;
    }


    protected override Task Prompt(CancellationToken cancellationToken)
    {
        _console.MarkupLine("[green]You selected Delivery Cost Estimation with Offers![/]");
        _console.MarkupLine("[bold yellow]Enter the delivery details as below:[/]\n");
        _console.MarkupLine("[blue]<base_delivery_cost> <no_of_packages>[/]");
        _console.MarkupLine("[blue]<pkg_id1> <pkg_weight1_in_kg> <distance1_in_km> [[offer_code1]][/]\n");

        _console.MarkupLine("[grey]Example:[/]");
        _console.MarkupLine("[grey]100 3[/]");
        _console.MarkupLine("[grey]PKG1 5 5 OFR001[/]");
        _console.MarkupLine("[grey]PKG2 15 5 OFR002[/]");
        _console.MarkupLine("[grey]PKG3 10 100 OFR003[/]");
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