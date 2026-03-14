
using System.Threading.Tasks;
using JojiCouriers.CostEstimation;
using Microsoft.Extensions.Logging;
using Spectre.Console;
using ValidationResult = Spectre.Console.ValidationResult;

namespace JojiCouriers.Commands;

class CostEstimationCommand : CommandBase
{
    private readonly IAnsiConsole _console;
    private readonly ILogger<CostEstimationCommand> _logger;
    private readonly ICostEstimation _costEstimationService;

    private Delivery? _delivery;

    public CostEstimationCommand(IAnsiConsole console, ILogger<CostEstimationCommand> logger, ICostEstimation costEstimationService)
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
                await Task.Delay(1000);
                var result = _costEstimationService.CalculateDeliveryCost(_delivery.BaseCost, _delivery.NumberOfPackages, _delivery.Packages);
                // use Spectre.Console table to display the results
                var table = new Table();
                table.AddColumn("Package ID");
                table.AddColumn("Weight (kg)");
                table.AddColumn("Distance (km)");
                table.AddColumn("Original Price");
                table.AddColumn("Offer Code");
                table.AddColumn("Discount Applied");
                table.AddColumn("Final Price");

                table.AddRow(new Markup("[bold]Base Cost[/]"), new Markup(""), new Markup(""), new Markup(""), new Markup(""), new Markup(""), new Markup($"[bold]{_delivery.BaseCost.ToString("C")}[/]"));
                foreach (var packageDetail in result.PackageCostDetails)
                {
                    table.AddRow(packageDetail.PackageId, packageDetail.Weight.ToString("F2"), packageDetail.Distance.ToString("F2"), packageDetail.OriginalCost.ToString("C"), packageDetail.OfferCode ?? "N/A", packageDetail.DiscountApplied.ToString("C"), packageDetail.FinalCost.ToString("C"));
                }

                table.AddRow(new Markup("[bold green]Total Cost[/]"), new Markup(""), new Markup(""), new Markup(""), new Markup(""), new Markup(""), new Markup($"[bold green]{result.TotalCost.ToString("C")}[/]"));
                _console.Write(table);
            });

        return true;
    }

    protected override bool Parse()
    {
        string invalidInputMessage = "[red]Invalid input. Please look at the example above and try again.[/]";
        var input = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(input))
        {
            _console.MarkupLine(invalidInputMessage);
            return false;
        }

        var inputParts = input.Split(' ');
        if (inputParts.Length != 2)
        {
            _console.MarkupLine(invalidInputMessage);
            return false;
        }

        if (!decimal.TryParse(inputParts[0], out decimal baseDeliveryCost) 
            || !int.TryParse(inputParts[1], out int numberOfPackages))
        {
            _console.MarkupLine(invalidInputMessage);
            return false;
        } 
        else if (baseDeliveryCost <= 0)
        {
            _console.MarkupLine("[red]Base delivery cost must be greater than zero.[/]");
            return false;
        }
        else if (numberOfPackages <= 0)
        {
            _console.MarkupLine("[red]Number of packages must be greater than zero.[/]");
            return false;
        }

        _delivery = new Delivery(baseDeliveryCost, numberOfPackages);
        for (int i = 0; i < numberOfPackages; i++)
        {
            var package = ParseIndividualPackage(i);
            if (package == null)
            {
                _console.MarkupLine($"[red]Invalid input for package {i + 1}. Please look at the example above and try again.[/]");
                return false;
            }

            _delivery.AddPackage(package);
        }

        return true;
    }

    private Package? ParseIndividualPackage(int index)
    {
        var packageInput = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(packageInput))
        {
            return null;
        }

        var packageInputParts = packageInput.Split(' ');
        if (packageInputParts.Length != 3 && packageInputParts.Length != 4)
        {
            return null;
        }

        var pkgId = packageInputParts[0];
        if (!decimal.TryParse(packageInputParts[1], out decimal pkgWeight) || !decimal.TryParse(packageInputParts[2], out decimal pkgDistance))
        {
            return null;
        }

        var offerCode = packageInputParts.Length == 4 ? packageInputParts[3] : string.Empty;
        var package = new Package(pkgId, pkgWeight, pkgDistance);
        if (!string.IsNullOrEmpty(offerCode))
        {
            package.ApplyOfferCode(offerCode);
        }
        return package;
    }


    protected override Task Prompt(CancellationToken cancellationToken = default)
    {
        _console.MarkupLine("[green]You selected Delivery Cost Estimation with Offers![/]");
        _console.MarkupLine("[bold yellow]Enter the delivery details as below:[/] \n");
        _console.MarkupLine("[blue]base_delivery_cost no_of_packages[/]");
        _console.MarkupLine("[blue]pkg_id1 pkg_weight1_in_kg distance1_in_km offer_code1[/] \n");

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