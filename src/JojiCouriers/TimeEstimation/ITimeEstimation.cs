namespace JojiCouriers.TimeEstimation;

interface ITimeEstimation
{
    TimeEstimationResult EstimateDeliveryTime(Delivery delivery, CancellationToken cancellationToken = default);
}

class TimeEstimationResult
{
    public List<PackageDeliveryInfo> PackageDeliveries { get; set; } = new();
}