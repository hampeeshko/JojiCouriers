using System.ComponentModel.DataAnnotations;

class Offer
{
    [Required]
    public string Id { get; init; }

    [Required]
    public string OfferCode { get; init; }

    [Required]
    public OfferType Type { get; init; }

    [Required]
    [Range(0, double.MaxValue, ErrorMessage = "Value must be non-negative.")]
    public float Value { get; init; }

    [Required]
    [Range(0, double.MaxValue, ErrorMessage = "MinWeight must be non-negative.")]
    public float MinWeight { get; init; }

    [Required]
    [Range(0, double.MaxValue, ErrorMessage = "MaxWeight must be non-negative.")]
    public float MaxWeight { get; init; }

    [Required]
    [Range(0, double.MaxValue, ErrorMessage = "MinDistance must be non-negative.")]
    public float MinDistance { get; init; }

    [Required]
    [Range(0, double.MaxValue, ErrorMessage = "MaxDistance must be non-negative.")]
    public float MaxDistance { get; init; }

    [Required]
    public bool IsValid { get; init; }

    public Offer(string id, string offerCode, OfferType type, float value, 
                 float minWeight, float maxWeight, float minDistance, float maxDistance, bool isValid = true)
    {
        Id = id;
        OfferCode = offerCode;
        Type = type;
        Value = value;
        MinWeight = minWeight;
        MaxWeight = maxWeight;
        MinDistance = minDistance;
        MaxDistance = maxDistance;
        IsValid = isValid;
    }

    public bool IsApplicable(float weight, float distance)
    {
        return IsValid &&
               weight >= MinWeight && weight <= MaxWeight &&
               distance >= MinDistance && distance <= MaxDistance;
    }
}

enum OfferType
{
    Fixed,
    Percent
}
