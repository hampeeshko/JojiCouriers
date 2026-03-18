using JojiCouriers.Configuration;
using JojiCouriers.Repositories;
using Microsoft.Extensions.Options;

namespace JojiCouriers.CostEstimation;

class CostEstimation : ICostEstimation
{
    private readonly IOfferRepository _offerRepository;
    private readonly CostCalculationSettings _costSettings;

    public CostEstimation(IOfferRepository offerRepository, IOptions<CostCalculationSettings> costSettings)
    {
        _offerRepository = offerRepository;
        _costSettings = costSettings.Value;
    }

    public DeliveryCostResult CalculateDeliveryCost(float baseCost, int packageCount, IEnumerable<Package> packages)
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
            float originalCost = baseCost + (package.Weight * (float)_costSettings.PerWeightCost) + (package.Distance * (float)_costSettings.PerDistanceCost);
            float discountAmount = 0;

            // Apply any discounts or offers here if needed
            if (package.OfferCode != null)
            {
                var offer = _offerRepository.GetByOfferCode(package.OfferCode);
                if (offer != null && offer.IsApplicable(package.Weight, package.Distance))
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

            float finalCost = originalCost - discountAmount;
            packageCostDetails.Add(new PackageCostDetail(package.Id, package.Weight, package.Distance, originalCost, package.OfferCode, discountAmount, finalCost));
        }

        return new DeliveryCostResult(baseCost, packageCostDetails);
    }
}

class DeliveryCostResult
{
    public float TotalCost { get; private set; }
    public IReadOnlyList<PackageCostDetail> PackageCostDetails { get; init; }

    public DeliveryCostResult(float baseCost, IReadOnlyList<PackageCostDetail> packageCostDetails)
    {
        PackageCostDetails = packageCostDetails;
        TotalCost = baseCost + (packageCostDetails?.Sum(p => p.FinalCost) ?? 0);
    }
}

class PackageCostDetail
{
    public string PackageId { get; init; }
    public float Weight { get; init; }
    public float Distance { get; init; }
    public float OriginalCost { get; init; }
    public string? OfferCode { get; init; }
    public float DiscountApplied { get; init; }
    public float FinalCost { get; init; }

    public PackageCostDetail(string packageId, float weight, float distance, float originalCost, string? offerCode, float discountApplied, float finalCost)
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
