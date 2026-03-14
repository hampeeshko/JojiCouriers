using JojiCouriers.Repositories;

namespace JojiCouriers.CostEstimation;

class CostEstimation : ICostEstimation
{
    private readonly IOfferRepository _offerRepository;

    public CostEstimation(IOfferRepository offerRepository)
    {
        _offerRepository = offerRepository;     
    }

    public DeliveryCostResult CalculateDeliveryCost(decimal baseCost, int packageCount, IEnumerable<Package> packages)
    {
        if (packageCount <= 0)
        {
            throw new ArgumentException("Package count must be greater than zero.");
        }

        if (packageCount != packages.Count())
        {
            throw new ArgumentException("Package count does not match the number of packages provided.");
        }

        List<PackageCostDetail> packageCostDetails = new();
        // Apply cost estimation logic based on package details
        foreach (var package in packages)
        {
            decimal originalCost = (package.Weight * 10) + (package.Distance * 5); // Example cost calculation
            decimal discountAmount = 0;

            // Apply any discounts or offers here if needed
            if (package.OfferCode != null)
            {
                var offer = _offerRepository.GetByOfferCode(package.OfferCode);
                if (offer != null && offer.IsValid)
                {
                    if (offer.Type == OfferType.Percent)
                    {
                        discountAmount = originalCost * (offer.Value / 100); // Apply percentage discount
                    }
                    else if (offer.Type == OfferType.Fixed)
                    {
                        discountAmount = offer.Value; // Apply fixed amount discount
                    }
                }
            }

            decimal finalCost = originalCost - discountAmount;
            packageCostDetails.Add(new PackageCostDetail(package.Id, package.Weight, package.Distance, originalCost, package.OfferCode, discountAmount, finalCost));
        }

        return new DeliveryCostResult(baseCost, packageCostDetails);
    }
}

class DeliveryCostResult
{
    public decimal TotalCost { get; private set; }
    public IReadOnlyList<PackageCostDetail> PackageCostDetails { get; init; }

    public DeliveryCostResult(decimal baseCost, IReadOnlyList<PackageCostDetail> packageCostDetails)
    {
        PackageCostDetails = packageCostDetails;
        TotalCost = baseCost + (packageCostDetails?.Sum(p => p.FinalCost) ?? 0);
    }
}

class PackageCostDetail
{
    public string PackageId { get; init; }
    public decimal Weight { get; init; }
    public decimal Distance { get; init; }
    public decimal OriginalCost { get; init; }
    public string? OfferCode { get; init; }
    public decimal DiscountApplied { get; init; }
    public decimal FinalCost { get; init; }

    public PackageCostDetail(string packageId, decimal weight, decimal distance, decimal originalCost, string? offerCode, decimal discountApplied, decimal finalCost)
    {
        PackageId = packageId;
        Weight = weight;
        Distance = distance;
        OriginalCost = originalCost;
        OfferCode = offerCode;
        DiscountApplied = discountApplied;
        FinalCost = finalCost;
    }
}
