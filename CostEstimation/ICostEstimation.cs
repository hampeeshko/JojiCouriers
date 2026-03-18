namespace JojiCouriers.CostEstimation;

interface ICostEstimation
{
    DeliveryCostResult CalculateDeliveryCost(float baseCost, int packageCount, IEnumerable<Package> packages, CancellationToken cancellationToken = default);
}