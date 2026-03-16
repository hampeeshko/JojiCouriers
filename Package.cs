using System.ComponentModel.DataAnnotations;

class Package : IValidatableObject
{
    [Required]
    public string Id { get; init; }

    [Required]
    [Range(0.01, double.MaxValue, ErrorMessage = "Weight must be greater than zero.")]
    public float Weight { get; init; }

    [Required]
    [Range(0.01, double.MaxValue, ErrorMessage = "Distance must be greater than zero.")]
    public float Distance { get; init; }
    private string? offerCode;
    public string? OfferCode => offerCode;

    public Package(string id, float weight, float distance)
    {
        Id = id;
        Weight = weight;
        Distance = distance;
    }

    public bool ApplyOfferCode(string code)
    {
        offerCode = code;
        return true;
    }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        // No validation needed for offer codes
        // Only yield errors, never success
        yield break;
    }
}