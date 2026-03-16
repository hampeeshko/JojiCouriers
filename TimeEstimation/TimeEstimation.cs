using System.Diagnostics;

namespace JojiCouriers.TimeEstimation;

class TimeEstimation : ITimeEstimation
{
    public TimeEstimationResult EstimateDeliveryTime(Delivery delivery)
    {
        if (delivery == null || delivery.Packages == null || delivery.Packages.Count == 0)
        {
            throw new ArgumentException("Delivery details are incomplete.");
        }

        TimeEstimationResult result = new TimeEstimationResult();

        var vehicles = new List<Vehicle>();
        for (int i = 0; i < delivery.NumberOfVehicles; i++)
        {
            vehicles.Add(new Vehicle(delivery.MaxSpeedOfVehicle));
        }

        var remainingPackages = new List<PackageDeliveryInfo>();
        foreach (var package in delivery.Packages)
        {
            if (package.Weight > delivery.MaxCarriableWeightPerVehicle)
            {
                throw new ArgumentException($"Package {package.Id} exceeds the maximum carriable weight.");
            }
            remainingPackages.Add(new PackageDeliveryInfo(package.Id, package.Weight, package.Distance));
        }

        while (remainingPackages.Count > 0)
        {
            var pickWithFirst = PickPackagesForDelivery(remainingPackages, 0, true, delivery.MaxCarriableWeightPerVehicle, 0, new List<int>());
            var pickWithoutFirst = PickPackagesForDelivery(remainingPackages, 0, false, delivery.MaxCarriableWeightPerVehicle, 0, new List<int>());

            var bestPick = PickBestShipment(remainingPackages, delivery.MaxCarriableWeightPerVehicle, pickWithFirst, pickWithoutFirst);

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
    
    static List<int> PickPackagesForDelivery(List<PackageDeliveryInfo> packages, int index, bool includeCurrent, float maxWeight, float prevWeight, List<int> bestPick)
    {   
        // currently this is a brute-force approach that checks all combinations of packages to find the best pick for delivery.
        // TODO - see if we can memoize the results to avoid redundant calculations and improve performance.

        if (index >= packages.Count)
        {
            return bestPick;
        }

        var currentPackage = packages[index];
        float newWeight;
        List<int> newBestPick;
        if (includeCurrent && prevWeight + currentPackage.Weight <= maxWeight)
        {
            newWeight = prevWeight + currentPackage.Weight;
            newBestPick = new List<int>(bestPick) { index };
        }
        else
        {
            newWeight = prevWeight;
            newBestPick = new List<int>(bestPick);
        }

        var pickWithCurrent = PickPackagesForDelivery(packages, index + 1, true, maxWeight, newWeight, newBestPick);
        var pickWithoutCurrent = PickPackagesForDelivery(packages, index + 1, false, maxWeight, prevWeight, bestPick);

        // return the pick with the maximum number of packages
        // if both picks have the same number of packages, return the one with the higher total weight
        // if both picks have the same number of packages and the same total weight, return the one that has shorter distance
        return PickBestShipment(packages, maxWeight, pickWithCurrent, pickWithoutCurrent);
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