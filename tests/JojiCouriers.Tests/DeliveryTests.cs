using FluentAssertions;
using System.ComponentModel.DataAnnotations;

namespace JojiCouriers.Tests;

public class DeliveryTests
{
    [Fact]
    public void Constructor_WithValidParameters_ShouldCreateDelivery()
    {
        // Arrange & Act
        var delivery = new Delivery(100f, 3);

        // Assert
        delivery.BaseCost.Should().Be(100f);
        delivery.NumberOfPackages.Should().Be(3);
        delivery.Packages.Should().BeEmpty();
    }

    [Fact]
    public void AddPackage_WithValidPackage_ShouldAddSuccessfully()
    {
        // Arrange
        var delivery = new Delivery(100f, 2);
        var package = new Package("PKG1", 10f, 50f);

        // Act
        var result = delivery.AddPackage(package);

        // Assert
        result.Should().BeTrue();
        delivery.Packages.Should().HaveCount(1);
        delivery.Packages.First().Should().Be(package);
    }

    [Fact]
    public void AddPackage_WithNullPackage_ShouldReturnFalse()
    {
        // Arrange
        var delivery = new Delivery(100f, 2);

        // Act
        var result = delivery.AddPackage(null!);

        // Assert
        result.Should().BeFalse();
        delivery.Packages.Should().BeEmpty();
    }

    [Fact]
    public void AddPackage_ExceedingNumberOfPackages_ShouldReturnFalse()
    {
        // Arrange
        var delivery = new Delivery(100f, 1);
        var package1 = new Package("PKG1", 10f, 50f);
        var package2 = new Package("PKG2", 20f, 60f);

        // Act
        delivery.AddPackage(package1);
        var result = delivery.AddPackage(package2);

        // Assert
        result.Should().BeFalse();
        delivery.Packages.Should().HaveCount(1);
    }

    [Fact]
    public void AddPackage_MultiplePackages_ShouldAddAllSuccessfully()
    {
        // Arrange
        var delivery = new Delivery(100f, 3);
        var packages = new[]
        {
            new Package("PKG1", 10f, 50f),
            new Package("PKG2", 20f, 60f),
            new Package("PKG3", 30f, 70f)
        };

        // Act
        foreach (var package in packages)
        {
            delivery.AddPackage(package);
        }

        // Assert
        delivery.Packages.Should().HaveCount(3);
        delivery.Packages.Should().BeEquivalentTo(packages);
    }

    [Fact]
    public void PrepareForDelivery_WithValidParameters_ShouldSetProperties()
    {
        // Arrange
        var delivery = new Delivery(100f, 1);
        delivery.AddPackage(new Package("PKG1", 10f, 50f));

        // Act
        delivery.PrepareForDelivery(2, 70, 200f);

        // Assert
        delivery.NumberOfVehicles.Should().Be(2);
        delivery.MaxSpeedOfVehicle.Should().Be(70);
        delivery.MaxCarriableWeightPerVehicle.Should().Be(200f);
    }

    [Fact]
    public void Validate_WithValidDelivery_ShouldReturnNoErrors()
    {
        // Arrange
        var delivery = new Delivery(100f, 2);
        delivery.AddPackage(new Package("PKG1", 10f, 50f));
        delivery.AddPackage(new Package("PKG2", 20f, 60f));
        
        var context = new ValidationContext(delivery);

        // Act
        var results = delivery.Validate(context).ToList();

        // Assert
        results.Should().BeEmpty();
    }

    [Fact]
    public void Validate_WithZeroBaseCost_ShouldReturnError()
    {
        // Arrange
        var delivery = new Delivery(0f, 1);
        delivery.AddPackage(new Package("PKG1", 10f, 50f));
        
        var context = new ValidationContext(delivery);

        // Act
        var results = delivery.Validate(context).ToList();

        // Assert
        results.Should().HaveCount(1);
        results.First().ErrorMessage.Should().Contain("Base cost");
    }

    [Fact]
    public void Validate_WithNegativeBaseCost_ShouldReturnError()
    {
        // Arrange
        var delivery = new Delivery(-100f, 1);
        delivery.AddPackage(new Package("PKG1", 10f, 50f));
        
        var context = new ValidationContext(delivery);

        // Act
        var results = delivery.Validate(context).ToList();

        // Assert
        results.Should().HaveCount(1);
        results.First().ErrorMessage.Should().Contain("Base cost");
    }

    [Fact]
    public void Validate_WithMismatchedPackageCount_ShouldReturnError()
    {
        // Arrange
        var delivery = new Delivery(100f, 3);
        delivery.AddPackage(new Package("PKG1", 10f, 50f));
        delivery.AddPackage(new Package("PKG2", 20f, 60f));
        // Only 2 packages added, but expected 3
        
        var context = new ValidationContext(delivery);

        // Act
        var results = delivery.Validate(context).ToList();

        // Assert
        results.Should().HaveCount(1);
        results.First().ErrorMessage.Should().Contain("Number of packages");
    }

    [Fact]
    public void Validate_WithInvalidPackage_ShouldReturnError()
    {
        // Arrange
        var delivery = new Delivery(100f, 1);
        delivery.AddPackage(new Package("PKG1", -10f, 50f)); // Invalid weight
        
        var context = new ValidationContext(delivery);

        // Act
        var results = delivery.Validate(context).ToList();

        // Assert
        results.Should().NotBeEmpty();
        results.Should().Contain(r => r.ErrorMessage!.Contains("Weight"));
    }

    [Fact]
    public void Validate_WithMultipleInvalidPackages_ShouldReturnMultipleErrors()
    {
        // Arrange
        var delivery = new Delivery(100f, 2);
        delivery.AddPackage(new Package("PKG1", -10f, 50f)); // Invalid weight
        delivery.AddPackage(new Package("PKG2", 20f, -60f)); // Invalid distance
        
        var context = new ValidationContext(delivery);

        // Act
        var results = delivery.Validate(context).ToList();

        // Assert
        results.Should().HaveCountGreaterThanOrEqualTo(2);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(5)]
    [InlineData(10)]
    public void Delivery_WithDifferentPackageCounts_ShouldWorkCorrectly(int packageCount)
    {
        // Arrange
        var delivery = new Delivery(100f, packageCount);

        // Act
        for (int i = 1; i <= packageCount; i++)
        {
            delivery.AddPackage(new Package($"PKG{i}", 10f, 50f));
        }

        // Assert
        delivery.Packages.Should().HaveCount(packageCount);
        
        var context = new ValidationContext(delivery);
        var results = delivery.Validate(context).ToList();
        results.Should().BeEmpty();
    }

    [Fact]
    public void Packages_ShouldBeReadOnlyCollection()
    {
        // Arrange
        var delivery = new Delivery(100f, 1);
        var package = new Package("PKG1", 10f, 50f);
        delivery.AddPackage(package);

        // Act & Assert
        delivery.Packages.Should().BeAssignableTo<IReadOnlyList<Package>>();
    }

    [Fact]
    public void Delivery_WithComplexValidation_ShouldValidateAllAspects()
    {
        // Arrange
        var delivery = new Delivery(100f, 3);
        delivery.AddPackage(new Package("PKG1", 10f, 50f));
        delivery.AddPackage(new Package("PKG2", 20f, 60f));
        delivery.AddPackage(new Package("PKG3", 30f, 70f));
        delivery.PrepareForDelivery(2, 70, 200f);
        
        var context = new ValidationContext(delivery);

        // Act
        var results = delivery.Validate(context).ToList();

        // Assert
        results.Should().BeEmpty();
        delivery.NumberOfVehicles.Should().Be(2);
        delivery.MaxSpeedOfVehicle.Should().Be(70);
        delivery.MaxCarriableWeightPerVehicle.Should().Be(200f);
    }

    [Fact]
    public void Delivery_WithZeroPackageCount_ShouldFailValidation()
    {
        // Arrange
        var delivery = new Delivery(100f, 0);
        var context = new ValidationContext(delivery);

        // Act
        var results = delivery.Validate(context).ToList();

        // Assert
        results.Should().NotBeEmpty();
        results.First().ErrorMessage.Should().Contain("Number of packages");
    }

    [Theory]
    [InlineData(50f, 1)]
    [InlineData(100f, 3)]
    [InlineData(200.50f, 5)]
    public void Delivery_WithVariousBaseCosts_ShouldStoreCorrectly(float baseCost, int packageCount)
    {
        // Arrange & Act
        var delivery = new Delivery(baseCost, packageCount);

        // Assert
        delivery.BaseCost.Should().Be(baseCost);
        delivery.NumberOfPackages.Should().Be(packageCount);
    }

    [Fact]
    public void Delivery_WithNegativeBaseCost_ShouldFailValidation()
    {
        // Arrange
        var delivery = new Delivery(-100f, 1);
        delivery.AddPackage(new Package("PKG1", 10f, 50f));
        var context = new ValidationContext(delivery);

        // Act
        var results = delivery.Validate(context).ToList();

        // Assert
        results.Should().NotBeEmpty();
        results.Should().Contain(r => r.ErrorMessage!.Contains("Base cost"));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-5)]
    public void Delivery_WithInvalidPackageCount_ShouldFailValidation(int packageCount)
    {
        // Arrange
        var delivery = new Delivery(100f, packageCount);
        var context = new ValidationContext(delivery);

        // Act
        var results = delivery.Validate(context).ToList();

        // Assert
        results.Should().NotBeEmpty();
    }

    [Fact]
    public void PrepareForDelivery_WithNegativeOrZeroVehicles_ShouldThrowArgumentException()
    {
        // Arrange
        var delivery = new Delivery(100f, 1);
        delivery.AddPackage(new Package("PKG1", 10f, 50f));

        // Act & Assert
        Action act1 = () => delivery.PrepareForDelivery(0, 70, 200f);
        act1.Should().Throw<ArgumentException>()
            .WithMessage("*Number of vehicles must be greater than zero*")
            .WithParameterName("numberOfVehicles");

        Action act2 = () => delivery.PrepareForDelivery(-1, 70, 200f);
        act2.Should().Throw<ArgumentException>()
            .WithMessage("*Number of vehicles must be greater than zero*")
            .WithParameterName("numberOfVehicles");
    }

    [Fact]
    public void PrepareForDelivery_WithNegativeOrZeroMaxSpeed_ShouldThrowArgumentException()
    {
        // Arrange
        var delivery = new Delivery(100f, 1);
        delivery.AddPackage(new Package("PKG1", 10f, 50f));

        // Act & Assert
        Action act1 = () => delivery.PrepareForDelivery(1, 0, 200f);
        act1.Should().Throw<ArgumentException>()
            .WithMessage("*Max speed must be greater than zero*")
            .WithParameterName("maxSpeed");

        Action act2 = () => delivery.PrepareForDelivery(1, -70, 200f);
        act2.Should().Throw<ArgumentException>()
            .WithMessage("*Max speed must be greater than zero*")
            .WithParameterName("maxSpeed");
    }

    [Fact]
    public void PrepareForDelivery_WithNegativeOrZeroMaxWeight_ShouldThrowArgumentException()
    {
        // Arrange
        var delivery = new Delivery(100f, 1);
        delivery.AddPackage(new Package("PKG1", 10f, 50f));

        // Act & Assert
        Action act1 = () => delivery.PrepareForDelivery(1, 70, 0f);
        act1.Should().Throw<ArgumentException>()
            .WithMessage("*Max carriable weight must be greater than zero*")
            .WithParameterName("maxCarriableWeight");

        Action act2 = () => delivery.PrepareForDelivery(1, 70, -200f);
        act2.Should().Throw<ArgumentException>()
            .WithMessage("*Max carriable weight must be greater than zero*")
            .WithParameterName("maxCarriableWeight");
    }
}
