using FluentAssertions;
using System.ComponentModel.DataAnnotations;

namespace JojiCouriers.Tests;

public class PackageTests
{
    [Fact]
    public void Constructor_WithValidParameters_ShouldCreatePackage()
    {
        // Arrange & Act
        var package = new Package("PKG1", 10f, 50f);

        // Assert
        package.Id.Should().Be("PKG1");
        package.Weight.Should().Be(10f);
        package.Distance.Should().Be(50f);
        package.OfferCode.Should().BeNull();
    }

    [Fact]
    public void ApplyOfferCode_WithValidCode_ShouldSetOfferCode()
    {
        // Arrange
        var package = new Package("PKG1", 10f, 50f);

        // Act
        var result = package.ApplyOfferCode("OFR001");

        // Assert
        result.Should().BeTrue();
        package.OfferCode.Should().Be("OFR001");
    }

    [Fact]
    public void ApplyOfferCode_WithNullOrEmptyCode_ShouldClearOfferCode()
    {
        // Arrange
        var package = new Package("PKG1", 10f, 50f);
        package.ApplyOfferCode("OFR001");

        // Act - empty string or whitespace should clear the offer code
        var result = package.ApplyOfferCode("");

        // Assert
        result.Should().BeTrue();
        package.OfferCode.Should().BeNull();
    }

    [Fact]
    public void ApplyOfferCode_WithNull_ShouldClearOfferCode()
    {
        // Arrange
        var package = new Package("PKG1", 10f, 50f);
        package.ApplyOfferCode("OFR001");

        // Act - null should clear the offer code
        var result = package.ApplyOfferCode(null);

        // Assert
        result.Should().BeTrue();
        package.OfferCode.Should().BeNull();
    }

    [Fact]
    public void ApplyOfferCode_WithWhitespace_ShouldClearOfferCode()
    {
        // Arrange
        var package = new Package("PKG1", 10f, 50f);
        package.ApplyOfferCode("OFR001");

        // Act - whitespace should clear the offer code
        var result = package.ApplyOfferCode("   ");

        // Assert
        result.Should().BeTrue();
        package.OfferCode.Should().BeNull();
    }

    [Fact]
    public void Validate_WithValidPackage_ShouldReturnNoErrors()
    {
        // Arrange
        var package = new Package("PKG1", 10f, 50f);
        var context = new ValidationContext(package);
        var results = new List<ValidationResult>();

        // Act
        var isValid = Validator.TryValidateObject(package, context, results, true);

        // Assert
        isValid.Should().BeTrue();
        results.Should().BeEmpty();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-10.5)]
    public void Validate_WithInvalidWeight_ShouldReturnError(float weight)
    {
        // Arrange
        var package = new Package("PKG1", weight, 50f);
        var context = new ValidationContext(package);
        var results = new List<ValidationResult>();

        // Act
        var isValid = Validator.TryValidateObject(package, context, results, true);

        // Assert
        isValid.Should().BeFalse();
        results.Should().Contain(r => r.ErrorMessage!.Contains("Weight"));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-50.5)]
    public void Validate_WithInvalidDistance_ShouldReturnError(float distance)
    {
        // Arrange
        var package = new Package("PKG1", 10f, distance);
        var context = new ValidationContext(package);
        var results = new List<ValidationResult>();

        // Act
        var isValid = Validator.TryValidateObject(package, context, results, true);

        // Assert
        isValid.Should().BeFalse();
        results.Should().Contain(r => r.ErrorMessage!.Contains("Distance"));
    }

    [Fact]
    public void Package_WithVeryLargeWeight_ShouldBeValid()
    {
        // Arrange
        var package = new Package("PKG1", 10000f, 50f);
        var context = new ValidationContext(package);
        var results = new List<ValidationResult>();

        // Act
        var isValid = Validator.TryValidateObject(package, context, results, true);

        // Assert
        isValid.Should().BeTrue();
    }

    [Fact]
    public void Package_WithVeryLargeDistance_ShouldBeValid()
    {
        // Arrange
        var package = new Package("PKG1", 10f, 10000f);
        var context = new ValidationContext(package);
        var results = new List<ValidationResult>();

        // Act
        var isValid = Validator.TryValidateObject(package, context, results, true);

        // Assert
        isValid.Should().BeTrue();
    }

    [Theory]
    [InlineData(0.1f, 0.1f)]
    [InlineData(0.5f, 0.5f)]
    [InlineData(1f, 1f)]
    public void Package_WithMinimalValidValues_ShouldBeValid(float weight, float distance)
    {
        // Arrange
        var package = new Package("PKG1", weight, distance);
        var context = new ValidationContext(package);
        var results = new List<ValidationResult>();

        // Act
        var isValid = Validator.TryValidateObject(package, context, results, true);

        // Assert
        isValid.Should().BeTrue();
    }

    [Fact]
    public void Package_ShouldAllowMultipleOfferCodeChanges()
    {
        // Arrange
        var package = new Package("PKG1", 10f, 50f);

        // Act
        package.ApplyOfferCode("OFR001");
        var firstCode = package.OfferCode;
        
        package.ApplyOfferCode("OFR002");
        var secondCode = package.OfferCode;

        // Assert
        firstCode.Should().Be("OFR001");
        secondCode.Should().Be("OFR002");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Package_WithInvalidId_ShouldThrowArgumentException(string packageId)
    {
        // Arrange & Act
        Action act = () => new Package(packageId, 10f, 50f);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*Package ID cannot be null, empty, or whitespace*")
            .WithParameterName("id");
    }

    [Fact]
    public void Package_WithNullId_ShouldThrowArgumentException()
    {
        // Arrange & Act
        Action act = () => new Package(null!, 10f, 50f);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*Package ID cannot be null, empty, or whitespace*")
            .WithParameterName("id");
    }

    [Fact]
    public void ApplyOfferCode_CalledMultipleTimes_ShouldOverwritePreviousCode()
    {
        // Arrange
        var package = new Package("PKG1", 10f, 50f);

        // Act
        package.ApplyOfferCode("OFR001");
        package.ApplyOfferCode("OFR002");
        package.ApplyOfferCode("OFR003");

        // Assert
        package.OfferCode.Should().Be("OFR003", "last applied code should win");
    }
}
