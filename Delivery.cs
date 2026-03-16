using System.ComponentModel.DataAnnotations;

class Delivery : IValidatableObject
{
    public float BaseCost { get; init; }
    public int NumberOfPackages { get; init; }
    public int NumberOfVehicles { get; set; }
    public int MaxSpeedOfVehicle { get; set; }
    public float MaxCarriableWeightPerVehicle { get; set; }
    private readonly List<Package> packages = new();

    public IReadOnlyList<Package> Packages => packages;

    public Delivery(float baseCost, int numberOfPackages)
    {
        BaseCost = baseCost;
        NumberOfPackages = numberOfPackages;
    }

    public bool AddPackage(Package package)
    {
        if (package == null || packages.Count >= NumberOfPackages) return false;
        packages.Add(package);
        return true;
    }

    private bool IsValidPackageCount()
    {
        if (NumberOfPackages > 0 && packages.Count == NumberOfPackages)
        {
            return true;
        }

        return false;
    }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (BaseCost <= 0)
        {
            yield return new ValidationResult("Base cost must be greater than zero.", new[] { nameof(BaseCost) });
        }

        if (!IsValidPackageCount())
        {
            yield return new ValidationResult("Number of packages must match the expected count.", new[] { nameof(NumberOfPackages) });
        }

        foreach (var package in packages)
        {
            var packageValidationResults = new List<ValidationResult>();
            var packageValidationContext = new ValidationContext(package);
            if (!Validator.TryValidateObject(package, packageValidationContext, packageValidationResults, true))
            {
                foreach (var validationResult in packageValidationResults)
                {
                    yield return new ValidationResult($"Package {package.Id}: {validationResult.ErrorMessage}", validationResult.MemberNames.Select(m => $"{nameof(packages)}[{package.Id}].{m}"));
                }
            }
        }

        yield return ValidationResult.Success!;
    }

    public void PrepareForDelivery(int numberOfVehicles, int maxSpeed, float maxCarriableWeight)
    {
        NumberOfVehicles = numberOfVehicles;
        MaxSpeedOfVehicle = maxSpeed;
        MaxCarriableWeightPerVehicle = maxCarriableWeight;
    }
}