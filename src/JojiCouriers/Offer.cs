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
        if (string.IsNullOrWhiteSpace(id))
        {
            throw new ArgumentException("Offer ID cannot be null, empty, or whitespace.", nameof(id));
        }

        if (string.IsNullOrWhiteSpace(offerCode))
        {
            throw new ArgumentException("Offer code cannot be null, empty, or whitespace.", nameof(offerCode));
        }

        if (value < 0)
        {
            throw new ArgumentException("Offer value cannot be negative.", nameof(value));
        }

        if (minWeight > maxWeight)
        {
            throw new ArgumentException("MinWeight cannot be greater than MaxWeight.", nameof(minWeight));
        }

        if (minDistance > maxDistance)
        {
            throw new ArgumentException("MinDistance cannot be greater than MaxDistance.", nameof(minDistance));
        }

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
