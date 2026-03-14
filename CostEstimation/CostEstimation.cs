namespace JojiCouriers.CostEstimation;

class CostEstimation : ICostEstimation
{
    public decimal CalculateDeliveryCost(decimal baseCost, int packageCount, IEnumerable<Package> packages)
    {
        if (packageCount <= 0)
        {
            throw new ArgumentException("Package count must be greater than zero.");
        }

        if (packageCount != packages.Count())
        {
            throw new ArgumentException("Package count does not match the number of packages provided.");
        }

        decimal totalCost = baseCost;

        // Apply cost estimation logic based on package details
        foreach (var package in packages)
        {
            // Example: Add cost based on weight and distance
            totalCost += package.Weight * 10; // Cost per kg
            totalCost += package.Distance * 5; // Cost per km

            // Apply any discounts or offers here if needed
        }

        return totalCost;
    }
}