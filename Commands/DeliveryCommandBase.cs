using Spectre.Console;

namespace JojiCouriers.Commands;

/// <summary>
/// Base class for commands that handle delivery-related input parsing.
/// </summary>
abstract class DeliveryCommandBase : CommandBase
{
    // Shared helper methods for parsing delivery input
    protected bool ParseDeliveryBasics(IAnsiConsole console, out float baseDeliveryCost, out int numberOfPackages)
    {
        baseDeliveryCost = 0;
        numberOfPackages = 0;
        
        string invalidInputMessage = "[red]Invalid input. Please look at the example above and try again.[/]";
        var input = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(input))
        {
            console.MarkupLine(invalidInputMessage);
            return false;
        }

        var inputParts = input.Split(' ');
        if (inputParts.Length != 2)
        {
            console.MarkupLine(invalidInputMessage);
            return false;
        }

        if (!float.TryParse(inputParts[0], out baseDeliveryCost) 
            || !int.TryParse(inputParts[1], out numberOfPackages))
        {
            console.MarkupLine(invalidInputMessage);
            return false;
        } 
        else if (baseDeliveryCost <= 0)
        {
            console.MarkupLine("[red]Base delivery cost must be greater than zero.[/]");
            return false;
        }
        else if (numberOfPackages <= 0)
        {
            console.MarkupLine("[red]Number of packages must be greater than zero.[/]");
            return false;
        }

        return true;
    }

    protected Package? ParsePackageInput()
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
        if (!float.TryParse(packageInputParts[1], out float pkgWeight) || !float.TryParse(packageInputParts[2], out float pkgDistance))
        {
            return null;
        }

        // Validate positive values
        if (pkgWeight <= 0 || pkgDistance <= 0)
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
}
