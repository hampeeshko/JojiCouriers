using System.Diagnostics;

namespace JojiCouriers.TimeEstimation;

class TimeEstimation : ITimeEstimation
{
    public TimeEstimationResult EstimateDeliveryTime(Delivery delivery, CancellationToken cancellationToken = default)
    {
        if (delivery == null || delivery.Packages == null || delivery.Packages.Count == 0)
        {
            throw new ArgumentException("Delivery details are incomplete.");
        }

        if (delivery.NumberOfVehicles <= 0)
        {
            throw new ArgumentException("Number of vehicles must be greater than zero.", nameof(delivery));
        }

        TimeEstimationResult result = new TimeEstimationResult();

        var vehicles = new List<Vehicle>();
        for (int i = 0; i < delivery.NumberOfVehicles; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            vehicles.Add(new Vehicle(delivery.MaxSpeedOfVehicle));
        }

        var remainingPackages = new List<PackageDeliveryInfo>();
        foreach (var package in delivery.Packages)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (package.Weight > delivery.MaxCarriableWeightPerVehicle)
            {
                throw new ArgumentException($"Package {package.Id} exceeds the maximum carriable weight.");
            }
            remainingPackages.Add(new PackageDeliveryInfo(package.Id, package.Weight, package.Distance));
        }

        while (remainingPackages.Count > 0)
        {
            cancellationToken.ThrowIfCancellationRequested();
            
            var bestPick = PickPackagesForDelivery(remainingPackages, delivery.MaxCarriableWeightPerVehicle);

            var selectedPackages = bestPick.Select(i => remainingPackages[i]).ToList();
            var vehicle = vehicles.OrderBy(v => v.AvailableAfter).First();
            vehicle.StartForDelivery(selectedPackages);
            result.PackageDeliveries.AddRange(selectedPackages);
            // remove selected packages from remaining packages
            foreach (var index in bestPick.OrderByDescending(i => i))
            {
                remainingPackages.RemoveAt(index);
            }
        }

        return result;
    }
    
    static List<int> PickPackagesForDelivery(List<PackageDeliveryInfo> packages, float maxWeight)
    {
        // Use memoization to cache results and avoid redundant calculations
        var memo = new Dictionary<(int, float), List<int>>();
        return PickPackagesRecursive(packages, 0, maxWeight, 0, memo);
    }
    
    // TODO - This recursive top-down approach may not be the most efficient for large inputs. 
    // Consider adding a bottom-up dynamic programming approach for better performance with a 2D table.
    static List<int> PickPackagesRecursive(List<PackageDeliveryInfo> packages, int index, float maxWeight, float currentWeight, Dictionary<(int, float), List<int>> memo)
    {   
        if (index >= packages.Count)
        {
            return new List<int>();
        }

        // Check memoization cache
        var memoKey = (index, currentWeight);
        if (memo.ContainsKey(memoKey))
        {
            return new List<int>(memo[memoKey]);
        }

        var currentPackage = packages[index];
        
        // Option 1: Include current package (if it fits within weight limit)
        List<int> pickWithCurrent = new List<int>();
        if (currentWeight + currentPackage.Weight <= maxWeight)
        {
            pickWithCurrent = new List<int> { index };
            var rest = PickPackagesRecursive(packages, index + 1, maxWeight, currentWeight + currentPackage.Weight, memo);
            pickWithCurrent.AddRange(rest);
        }

        // Option 2: Skip current package
        var pickWithoutCurrent = PickPackagesRecursive(packages, index + 1, maxWeight, currentWeight, memo);

        // Pick the best shipment based on: number of packages > total weight > shorter distance
        var best = PickBestShipment(packages, maxWeight, pickWithCurrent, pickWithoutCurrent);
        
        // Cache the result
        memo[memoKey] = new List<int>(best);
        return best;
    }

    private static List<int> PickBestShipment(List<PackageDeliveryInfo> packages, float maxWeight, List<int> pick1, List<int> pick2)
    {
        if (pick1.Count > pick2.Count)
        {
            return pick1;
        }
        else if (pick1.Count < pick2.Count)
        {
            return pick2;
        }
        else
        {
            float weightWithCurrent = 0;
            foreach (var i in pick1)
            {
                weightWithCurrent += packages[i].Weight;
            }

            float weightWithoutCurrent = 0;
            foreach (var i in pick2)
            {
                weightWithoutCurrent += packages[i].Weight;
            }

            if (weightWithCurrent > weightWithoutCurrent)
            {
                return pick1;
            }
            else if (weightWithCurrent < weightWithoutCurrent)
            {
                return pick2;
            }
            else
            {
                float distanceWithCurrent = 0;
                foreach (var i in pick1)
                {
                    distanceWithCurrent += packages[i].Distance;
                }

                float distanceWithoutCurrent = 0;
                foreach (var i in pick2)
                {
                    distanceWithoutCurrent += packages[i].Distance;
                }

                if (distanceWithCurrent < distanceWithoutCurrent)
                {
                    return pick1;
                }
                else
                {
                    return pick2;
                }
            }
        }
    }
}

class PackageDeliveryInfo
{
    public string PackageId { get; init; }
    public float DeliveryTime { get; set; }
    public float Weight { get; init; }
    public float Distance { get; init; }

    public PackageDeliveryInfo(string packageId, float weight, float distance)
    {
        PackageId = packageId;
        Weight = weight;
        Distance = distance;
    }
}

class Vehicle
{
    public float MaxSpeed { get; init; }
    public float AvailableAfter { get; private set; }

    public Vehicle(float maxSpeed)
    {
        MaxSpeed = maxSpeed;
    }

    public void StartForDelivery(IEnumerable<PackageDeliveryInfo> packages)
    {
        float maxDistance = 0;
        foreach (var package in packages)
        {
            var deliveryTime = AvailableAfter + (package.Distance / MaxSpeed);
            // Truncate to 2 decimal places
            deliveryTime = (float)(Math.Floor(deliveryTime * 100) / 100);
            package.DeliveryTime = deliveryTime;
            if (package.Distance > maxDistance)
            {
                maxDistance = package.Distance;
            }
        }

        // Vehicle returns from the farthest package
        // Available after: current time + round trip to farthest package
        // Truncate the time to farthest package before multiplying by 2
        float timeToFarthest = maxDistance / MaxSpeed;
        timeToFarthest = (float)(Math.Floor(timeToFarthest * 100) / 100);
        AvailableAfter += 2 * timeToFarthest;
    }
}