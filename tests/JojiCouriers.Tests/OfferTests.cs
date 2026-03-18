using FluentAssertions;

namespace JojiCouriers.Tests;

public class OfferTests
{
    [Fact]
    public void Constructor_WithValidParameters_ShouldCreateOffer()
    {
        // Arrange & Act
        var offer = new Offer("1", "OFR001", OfferType.Percent, 10f, 5f, 20f, 50f, 150f, true);

        // Assert
        offer.Id.Should().Be("1");
        offer.OfferCode.Should().Be("OFR001");
        offer.Type.Should().Be(OfferType.Percent);
        offer.Value.Should().Be(10f);
        offer.MinWeight.Should().Be(5f);
        offer.MaxWeight.Should().Be(20f);
        offer.MinDistance.Should().Be(50f);
        offer.MaxDistance.Should().Be(150f);
        offer.IsValid.Should().BeTrue();
    }

    [Fact]
    public void IsApplicable_WithWeightAndDistanceInRange_ShouldReturnTrue()
    {
        // Arrange
        var offer = new Offer("1", "OFR001", OfferType.Percent, 10f, 5f, 20f, 50f, 150f, true);

        // Act
        var result = offer.IsApplicable(10f, 100f);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void IsApplicable_WithWeightBelowMinimum_ShouldReturnFalse()
    {
        // Arrange
        var offer = new Offer("1", "OFR001", OfferType.Percent, 10f, 5f, 20f, 50f, 150f, true);

        // Act
        var result = offer.IsApplicable(4f, 100f);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void IsApplicable_WithWeightAboveMaximum_ShouldReturnFalse()
    {
        // Arrange
        var offer = new Offer("1", "OFR001", OfferType.Percent, 10f, 5f, 20f, 50f, 150f, true);

        // Act
        var result = offer.IsApplicable(21f, 100f);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void IsApplicable_WithDistanceBelowMinimum_ShouldReturnFalse()
    {
        // Arrange
        var offer = new Offer("1", "OFR001", OfferType.Percent, 10f, 5f, 20f, 50f, 150f, true);

        // Act
        var result = offer.IsApplicable(10f, 49f);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void IsApplicable_WithDistanceAboveMaximum_ShouldReturnFalse()
    {
        // Arrange
        var offer = new Offer("1", "OFR001", OfferType.Percent, 10f, 5f, 20f, 50f, 150f, true);

        // Act
        var result = offer.IsApplicable(10f, 151f);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void IsApplicable_WithInvalidOffer_ShouldReturnFalse()
    {
        // Arrange
        var offer = new Offer("1", "OFR001", OfferType.Percent, 10f, 5f, 20f, 50f, 150f, false);

        // Act
        var result = offer.IsApplicable(10f, 100f);

        // Assert
        result.Should().BeFalse();
    }

    [Theory]
    [InlineData(5f, 50f, true)]
    [InlineData(20f, 150f, true)]
    [InlineData(5f, 150f, true)]
    [InlineData(20f, 50f, true)]
    public void IsApplicable_WithBoundaryValues_ShouldReturnTrue(float weight, float distance, bool expected)
    {
        // Arrange
        var offer = new Offer("1", "OFR001", OfferType.Percent, 10f, 5f, 20f, 50f, 150f, true);

        // Act
        var result = offer.IsApplicable(weight, distance);

        // Assert
        result.Should().Be(expected);
    }

    [Fact]
    public void IsApplicable_WithExactMinimumValues_ShouldReturnTrue()
    {
        // Arrange
        var offer = new Offer("1", "OFR001", OfferType.Percent, 10f, 5f, 20f, 50f, 150f, true);

        // Act
        var result = offer.IsApplicable(5f, 50f);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void IsApplicable_WithExactMaximumValues_ShouldReturnTrue()
    {
        // Arrange
        var offer = new Offer("1", "OFR001", OfferType.Percent, 10f, 5f, 20f, 50f, 150f, true);

        // Act
        var result = offer.IsApplicable(20f, 150f);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void OfferType_PercentType_ShouldBeAvailable()
    {
        // Arrange & Act
        var offer = new Offer("1", "OFR001", OfferType.Percent, 10f, 5f, 20f, 50f, 150f, true);

        // Assert
        offer.Type.Should().Be(OfferType.Percent);
    }

    [Fact]
    public void OfferType_FixedType_ShouldBeAvailable()
    {
        // Arrange & Act
        var offer = new Offer("1", "OFR001", OfferType.Fixed, 50f, 5f, 20f, 50f, 150f, true);

        // Assert
        offer.Type.Should().Be(OfferType.Fixed);
    }

    [Theory]
    [InlineData(10f)]
    [InlineData(25f)]
    [InlineData(50f)]
    [InlineData(100f)]
    public void Offer_WithDifferentPercentValues_ShouldStoreCorrectly(float value)
    {
        // Arrange & Act
        var offer = new Offer("1", "OFR001", OfferType.Percent, value, 5f, 20f, 50f, 150f, true);

        // Assert
        offer.Value.Should().Be(value);
    }

    [Theory]
    [InlineData(10f)]
    [InlineData(50f)]
    [InlineData(100f)]
    [InlineData(500f)]
    public void Offer_WithDifferentFixedValues_ShouldStoreCorrectly(float value)
    {
        // Arrange & Act
        var offer = new Offer("1", "OFR001", OfferType.Fixed, value, 5f, 20f, 50f, 150f, true);

        // Assert
        offer.Value.Should().Be(value);
    }

    [Fact]
    public void Offer_WithZeroRanges_ShouldWork()
    {
        // Arrange & Act
        var offer = new Offer("1", "OFR001", OfferType.Percent, 10f, 0f, 1000f, 0f, 2000f, true);

        // Assert
        offer.IsApplicable(0f, 0f).Should().BeTrue();
        offer.IsApplicable(500f, 1000f).Should().BeTrue();
    }

    [Fact]
    public void IsApplicable_WithVeryLargeValues_ShouldWorkCorrectly()
    {
        // Arrange
        var offer = new Offer("1", "OFR001", OfferType.Percent, 10f, 0f, 10000f, 0f, 10000f, true);

        // Act
        var result = offer.IsApplicable(5000f, 5000f);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void Offer_WithNarrowRange_ShouldWorkCorrectly()
    {
        // Arrange
        var offer = new Offer("1", "OFR001", OfferType.Percent, 10f, 10f, 11f, 50f, 51f, true);

        // Act & Assert
        offer.IsApplicable(10.5f, 50.5f).Should().BeTrue();
        offer.IsApplicable(9.5f, 50.5f).Should().BeFalse();
        offer.IsApplicable(10.5f, 49.5f).Should().BeFalse();
    }

    [Fact]
    public void Offer_WithSameMinAndMaxWeight_ShouldWorkForExactValue()
    {
        // Arrange
        var offer = new Offer("1", "OFR001", OfferType.Percent, 10f, 10f, 10f, 50f, 150f, true);

        // Act & Assert
        offer.IsApplicable(10f, 100f).Should().BeTrue();
        offer.IsApplicable(10.1f, 100f).Should().BeFalse();
        offer.IsApplicable(9.9f, 100f).Should().BeFalse();
    }

    [Fact]
    public void Offer_WithSameMinAndMaxDistance_ShouldWorkForExactValue()
    {
        // Arrange
        var offer = new Offer("1", "OFR001", OfferType.Percent, 10f, 5f, 20f, 100f, 100f, true);

        // Act & Assert
        offer.IsApplicable(10f, 100f).Should().BeTrue();
        offer.IsApplicable(10f, 100.1f).Should().BeFalse();
        offer.IsApplicable(10f, 99.9f).Should().BeFalse();
    }

    [Theory]
    [InlineData("OFR001")]
    [InlineData("DISCOUNT50")]
    [InlineData("SAVE25")]
    public void Offer_WithDifferentCodes_ShouldStoreCorrectly(string offerCode)
    {
        // Arrange & Act
        var offer = new Offer("1", offerCode, OfferType.Percent, 10f, 5f, 20f, 50f, 150f, true);

        // Assert
        offer.OfferCode.Should().Be(offerCode);
    }

    [Fact]
    public void Offer_DefaultConstructor_IsValidShouldBeTrue()
    {
        // Arrange & Act
        var offer = new Offer("1", "OFR001", OfferType.Percent, 10f, 5f, 20f, 50f, 150f);

        // Assert
        offer.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Offer_WithNegativeValue_ShouldThrowArgumentException()
    {
        // Arrange & Act
        Action act = () => new Offer("1", "OFR001", OfferType.Percent, -10f, 5f, 20f, 50f, 150f, true);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*Offer value cannot be negative*")
            .WithParameterName("value");
    }

    [Fact]
    public void Offer_WithInvertedWeightRange_ShouldThrowArgumentException()
    {
        // Arrange & Act - min > max
        Action act = () => new Offer("1", "OFR001", OfferType.Percent, 10f, 20f, 5f, 50f, 150f, true);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*MinWeight cannot be greater than MaxWeight*")
            .WithParameterName("minWeight");
    }

    [Fact]
    public void Offer_WithInvertedDistanceRange_ShouldThrowArgumentException()
    {
        // Arrange & Act - min > max
        Action act = () => new Offer("1", "OFR001", OfferType.Percent, 10f, 5f, 20f, 150f, 50f, true);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*MinDistance cannot be greater than MaxDistance*")
            .WithParameterName("minDistance");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Offer_WithInvalidOfferCode_ShouldThrowArgumentException(string offerCode)
    {
        // Arrange & Act
        Action act = () => new Offer("1", offerCode, OfferType.Percent, 10f, 5f, 20f, 50f, 150f, true);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*Offer code cannot be null, empty, or whitespace*")
            .WithParameterName("offerCode");
    }

    [Fact]
    public void Offer_WithNullOfferCode_ShouldThrowArgumentException()
    {
        // Arrange & Act
        Action act = () => new Offer("1", null!, OfferType.Percent, 10f, 5f, 20f, 50f, 150f, true);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*Offer code cannot be null, empty, or whitespace*")
            .WithParameterName("offerCode");
    }

    [Fact]
    public void Offer_WithNullId_ShouldThrowArgumentException()
    {
        // Arrange & Act
        Action act = () => new Offer(null!, "OFR001", OfferType.Percent, 10f, 5f, 20f, 50f, 150f, true);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*Offer ID cannot be null, empty, or whitespace*")
            .WithParameterName("id");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Offer_WithInvalidId_ShouldThrowArgumentException(string id)
    {
        // Arrange & Act
        Action act = () => new Offer(id, "OFR001", OfferType.Percent, 10f, 5f, 20f, 50f, 150f, true);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*Offer ID cannot be null, empty, or whitespace*")
            .WithParameterName("id");
    }
}
