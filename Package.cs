using System.ComponentModel.DataAnnotations;

class Package(string id, decimal weight, decimal distance) : IValidatableObject
{
    [Required]
    public string Id { get; init; } = id;

    [Required]
    [Range(0.01, double.MaxValue, ErrorMessage = "Weight must be greater than zero.")]
    public decimal Weight { get; init; } = weight;

    [Required]
    [Range(0.01, double.MaxValue, ErrorMessage = "Distance must be greater than zero.")]
    public decimal Distance { get; init; } = distance;
    private string? offerCode;
    public string? OfferCode => offerCode;

    public bool ApplyOfferCode(string code)
    {
        if (IsValidOfferCode(code))
        {
            offerCode = code;
            return true;
        }

        return false;
    }

    private bool IsValidOfferCode(string code)
    {
        // Implement offer code validation logic here
        return true;
    }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!IsValidOfferCode(offerCode ?? string.Empty))
        {
            yield return new ValidationResult("Invalid offer code.", new[] { nameof(OfferCode) });
        }
        else
        {
            yield return ValidationResult.Success!;
        }
    }
}