namespace JojiCouriers.CostEstimation;

interface ICostEstimation
{
    decimal CalculateDeliveryCost(decimal baseCost, int packageCount, IEnumerable<Package> packages);
}