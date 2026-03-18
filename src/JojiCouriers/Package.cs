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
        if (string.IsNullOrWhiteSpace(id))
        {
            throw new ArgumentException("Package ID cannot be null, empty, or whitespace.", nameof(id));
        }

        Id = id;
        Weight = weight;
        Distance = distance;
    }

    public bool ApplyOfferCode(string? code)
    {
        // Allow null to clear offer code, but convert empty string to null for consistency
        offerCode = string.IsNullOrWhiteSpace(code) ? null : code;
        return true;
    }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        // No validation needed for offer codes
        // Only yield errors, never success
        yield break;
    }
}