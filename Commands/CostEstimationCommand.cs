
using Microsoft.Extensions.Logging;
using Spectre.Console;
using ValidationResult = Spectre.Console.ValidationResult;

namespace JojiCouriers.Commands;

class CostEstimationCommand : CommandBase
{
    private readonly IAnsiConsole _console;
    private readonly ILogger<CostEstimationCommand> _logger;

    private Delivery? _delivery;

    public CostEstimationCommand(IAnsiConsole console, ILogger<CostEstimationCommand> logger)
    {
        _console = console;
        _logger = logger;
    }

    protected override Task ExecuteAsync(CancellationToken cancellationToken)
    {
       return Task.CompletedTask;
    }

    protected override bool Parse()
    {
        var input = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(input))
        {
            _console.MarkupLine("[red]Invalid input. Please try again.[/]");
            return false;
        }

        var inputParts = input.Split(' ');
        if (inputParts.Length != 2)
        {
            _console.MarkupLine("[red]Invalid input format. Please try again.[/]");
            return false;
        }

        if (!decimal.TryParse(inputParts[0], out decimal baseDeliveryCost) || !int.TryParse(inputParts[1], out int numberOfPackages))
        {
            _console.MarkupLine("[red]Invalid input values. Please try again.[/]");
            return false;
        }

        _delivery = new Delivery(baseDeliveryCost, numberOfPackages);
        for (int i = 0; i < numberOfPackages; i++)
        {
            var package = ParseIndividualPackage();
            if (package == null)
            {
                _console.MarkupLine($"[red]Invalid package values at package {i + 1}. Please try again.[/]");
                return false;
            }

            _delivery.AddPackage(package);
        }

        return true;
    }

    private Package? ParseIndividualPackage()
    {
        var packageInput = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(packageInput))
        {
            _console.MarkupLine("[red]Invalid input. Please try again.[/]");
            return null;
        }

        var packageInputParts = packageInput.Split(' ');
        if (packageInputParts.Length != 3 && packageInputParts.Length != 4)
        {
            _console.MarkupLine("[red]Invalid input format. Please try again.[/]");
            return null;
        }

        var pkgId = packageInputParts[0];
        if (!decimal.TryParse(packageInputParts[1], out decimal pkgWeight) || !decimal.TryParse(packageInputParts[2], out decimal pkgDistance))
        {
            _console.MarkupLine("[red]Invalid input values. Please try again.[/]");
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


    protected override void Prompt()
    {
        _console.MarkupLine("[green]You selected Delivery Cost Estimation with Offers![/]");
        _console.MarkupLine("[bold]Enter the delivery details as below:[/] \n");
        _console.MarkupLine("[blue]base_delivery_cost no_of_packages[/]");
        _console.MarkupLine("[blue]pkg_id1 pkg_weight1_in_kg distance1_in_km offer_code1[/] \n");

        _console.MarkupLine("[grey]Example:[/]");
        _console.MarkupLine("[grey]100 3[/]");
        _console.MarkupLine("[grey]PKG1 5 5 OFR001[/]");
        _console.MarkupLine("[grey]PKG2 15 5 OFR002[/]");
        _console.MarkupLine("[grey]PKG3 10 100 OFR003[/]");
    }

    protected override ValidationResult Validate()
    {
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
    }
}