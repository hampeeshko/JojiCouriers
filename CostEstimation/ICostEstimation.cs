namespace JojiCouriers.CostEstimation;

interface ICostEstimation
{
    DeliveryCostResult CalculateDeliveryCost(decimal baseCost, int packageCount, IEnumerable<Package> packages);
}