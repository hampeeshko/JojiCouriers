namespace JojiCouriers.TimeEstimation;

interface ITimeEstimation
{
    TimeEstimationResult EstimateDeliveryTime(Delivery delivery);
}

class TimeEstimationResult
{
    public List<PackageDeliveryInfo> PackageDeliveries { get; set; } = new();
}