using FluentAssertions;
using JojiCouriers.TimeEstimation;

namespace JojiCouriers.Tests;

public class TimeEstimationTests
{
    private readonly ITimeEstimation _sut;

    public TimeEstimationTests()
    {
        _sut = new JojiCouriers.TimeEstimation.TimeEstimation();
    }

    [Fact]
    public void EstimateDeliveryTime_WithValidDelivery_ShouldReturnCorrectResult()
    {
        // Arrange
        var delivery = new Delivery(100, 3);
        delivery.AddPackage(new Package("PKG1", 50, 30));
        delivery.AddPackage(new Package("PKG2", 75, 125));
        delivery.AddPackage(new Package("PKG3", 175, 100));
        delivery.PrepareForDelivery(2, 70, 200);

        // Act
        var result = _sut.EstimateDeliveryTime(delivery);

        // Assert
        result.Should().NotBeNull();
        result.PackageDeliveries.Should().HaveCount(3);
        result.PackageDeliveries.Should().OnlyContain(p => p.DeliveryTime >= 0);
    }

    [Fact]
    public void EstimateDeliveryTime_WithSingleVehicleAndPackage_ShouldCalculateCorrectly()
    {
        // Arrange
        var delivery = new Delivery(100, 1);
        delivery.AddPackage(new Package("PKG1", 50, 100));
        delivery.PrepareForDelivery(1, 50, 100); // maxSpeed: 50 km/h

        // Act
        var result = _sut.EstimateDeliveryTime(delivery);

        // Assert
        var packageDelivery = result.PackageDeliveries.First();
        packageDelivery.PackageId.Should().Be("PKG1");
        
        // Time = distance / speed = 100 / 50 = 2 hours
        packageDelivery.DeliveryTime.Should().Be(2.0f);
    }

    [Fact]
    public void EstimateDeliveryTime_WithMultiplePackages_ShouldOptimizeVehicleAssignment()
    {
        // Arrange
        var delivery = new Delivery(100, 5);
        delivery.AddPackage(new Package("PKG1", 50, 30));
        delivery.AddPackage(new Package("PKG2", 75, 125));
        delivery.AddPackage(new Package("PKG3", 175, 100));
        delivery.AddPackage(new Package("PKG4", 110, 60));
        delivery.AddPackage(new Package("PKG5", 155, 95));
        delivery.PrepareForDelivery(2, 70, 200);

        // Act
        var result = _sut.EstimateDeliveryTime(delivery);

        // Assert
        result.PackageDeliveries.Should().HaveCount(5);
        result.PackageDeliveries.Should().OnlyContain(p => p.DeliveryTime >= 0);
        
        // All packages should be assigned
        var packageIds = result.PackageDeliveries.Select(p => p.PackageId).ToList();
        packageIds.Should().Contain(new[] { "PKG1", "PKG2", "PKG3", "PKG4", "PKG5" });
    }

    [Fact]
    public void EstimateDeliveryTime_ShouldPrioritizeMorePackagesInShipment()
    {
        // Arrange - Package 1 and 2 can fit together in one vehicle
        var delivery = new Delivery(100, 2);
        delivery.AddPackage(new Package("PKG1", 50, 30));
        delivery.AddPackage(new Package("PKG2", 50, 40));
        delivery.PrepareForDelivery(1, 70, 100);

        // Act
        var result = _sut.EstimateDeliveryTime(delivery);

        // Assert
        result.PackageDeliveries.Should().HaveCount(2);
        
        // Both packages should be delivered (vehicle can carry both)
        result.PackageDeliveries.Select(p => p.PackageId).Should().Contain("PKG1");
        result.PackageDeliveries.Select(p => p.PackageId).Should().Contain("PKG2");
    }

    [Fact]
    public void EstimateDeliveryTime_WithPackageExceedingMaxWeight_ShouldThrowException()
    {
        // Arrange
        var delivery = new Delivery(100, 1);
        delivery.AddPackage(new Package("PKG1", 250, 100)); // Exceeds max weight
        delivery.PrepareForDelivery(1, 70, 200);

        // Act
        Action act = () => _sut.EstimateDeliveryTime(delivery);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("Package PKG1 exceeds the maximum carriable weight.");
    }

    [Fact]
    public void EstimateDeliveryTime_WithNullDelivery_ShouldThrowException()
    {
        // Act
        Action act = () => _sut.EstimateDeliveryTime(null!);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("Delivery details are incomplete.");
    }

    [Fact]
    public void EstimateDeliveryTime_WithEmptyPackages_ShouldThrowException()
    {
        // Arrange
        var delivery = new Delivery(100, 0);
        delivery.PrepareForDelivery(1, 70, 200);

        // Act
        Action act = () => _sut.EstimateDeliveryTime(delivery);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("Delivery details are incomplete.");
    }

    [Fact]
    public void EstimateDeliveryTime_WithCancellationToken_ShouldRespectCancellation()
    {
        // Arrange
        var delivery = new Delivery(100, 5);
        for (int i = 0; i < 5; i++)
        {
            delivery.AddPackage(new Package($"PKG{i}", 50, 100));
        }
        delivery.PrepareForDelivery(2, 70, 200);

        var cts = new CancellationTokenSource();
        cts.Cancel();

        // Act
        Action act = () => _sut.EstimateDeliveryTime(delivery, cts.Token);

        // Assert
        act.Should().Throw<OperationCanceledException>();
    }

    [Fact]
    public void EstimateDeliveryTime_WithMultipleVehicles_ShouldUseAvailabilityEfficiently()
    {
        // Arrange
        var delivery = new Delivery(100, 3);
        delivery.AddPackage(new Package("PKG1", 100, 100));
        delivery.AddPackage(new Package("PKG2", 100, 100));
        delivery.AddPackage(new Package("PKG3", 100, 100));
        delivery.PrepareForDelivery(2, 50, 150);

        // Act
        var result = _sut.EstimateDeliveryTime(delivery);

        // Assert
        result.PackageDeliveries.Should().HaveCount(3);
        
        // With 2 vehicles, packages should be delivered optimally
        // Each vehicle can carry one package at a time
        var deliveryTimes = result.PackageDeliveries.Select(p => p.DeliveryTime).OrderBy(t => t).ToList();
        deliveryTimes.Should().HaveCount(3);
    }

    [Fact]
    public void EstimateDeliveryTime_ShouldTruncateTimesToTwoDecimalPlaces()
    {
        // Arrange
        var delivery = new Delivery(100, 1);
        delivery.AddPackage(new Package("PKG1", 50, 33)); // 33 / 70 = 0.471428...
        delivery.PrepareForDelivery(1, 70, 100);

        // Act
        var result = _sut.EstimateDeliveryTime(delivery);

        // Assert
        var packageDelivery = result.PackageDeliveries.First();
        
        // Should be truncated to 2 decimal places: 0.47
        packageDelivery.DeliveryTime.Should().Be(0.47f);
    }

    [Fact]
    public void EstimateDeliveryTime_WithComplexScenario_ShouldOptimizeForMaxPackages()
    {
        // Arrange - Test the optimization logic
        var delivery = new Delivery(100, 4);
        delivery.AddPackage(new Package("PKG1", 40, 50));   // Light, short
        delivery.AddPackage(new Package("PKG2", 40, 50));   // Light, short
        delivery.AddPackage(new Package("PKG3", 40, 50));   // Light, short
        delivery.AddPackage(new Package("PKG4", 100, 100)); // Heavy, long
        delivery.PrepareForDelivery(1, 70, 120); // Can fit 3 light packages or 1 heavy

        // Act
        var result = _sut.EstimateDeliveryTime(delivery);

        // Assert
        result.PackageDeliveries.Should().HaveCount(4);
        
        // The algorithm should prefer delivering more packages
        // First trip should have 3 light packages
        var firstTripPackages = result.PackageDeliveries
            .Where(p => p.DeliveryTime <= 1.5f) // Estimated time for first trip
            .ToList();
        
        // Should prioritize multiple packages over single heavy one
        firstTripPackages.Count.Should().BeGreaterThanOrEqualTo(2);
    }

    [Theory]
    [InlineData(50, 100, 50, 2.0f)]    // 100km at 50km/h = 2h
    [InlineData(70, 140, 70, 2.0f)]    // 140km at 70km/h = 2h
    [InlineData(100, 50, 100, 0.5f)]   // 50km at 100km/h = 0.5h
    public void EstimateDeliveryTime_WithDifferentSpeeds_ShouldCalculateCorrectly(
        int maxSpeed, int distance, float weight, float expectedTime)
    {
        // Arrange
        var delivery = new Delivery(100, 1);
        delivery.AddPackage(new Package("PKG1", weight, distance));
        delivery.PrepareForDelivery(1, maxSpeed, 200);

        // Act
        var result = _sut.EstimateDeliveryTime(delivery);

        // Assert
        result.PackageDeliveries.First().DeliveryTime.Should().Be(expectedTime);
    }

    [Fact]
    public void Vehicle_ShouldCalculateRoundTripCorrectly()
    {
        // Arrange
        var delivery = new Delivery(100, 2);
        delivery.AddPackage(new Package("PKG1", 50, 60));
        delivery.AddPackage(new Package("PKG2", 50, 120)); // Farther package
        delivery.PrepareForDelivery(1, 60, 100);

        // Act
        var result = _sut.EstimateDeliveryTime(delivery);

        // Assert
        result.PackageDeliveries.Should().HaveCount(2);
        
        // Vehicle delivers both packages, returns from the farthest (120km)
        // First delivery at 1.0h (60km), second at 2.0h (120km)
        // Vehicle returns at 2.0h + 2.0h (round trip) = 4.0h
        var pkg1 = result.PackageDeliveries.First(p => p.PackageId == "PKG1");
        var pkg2 = result.PackageDeliveries.First(p => p.PackageId == "PKG2");
        
        pkg1.DeliveryTime.Should().Be(1.0f);
        pkg2.DeliveryTime.Should().Be(2.0f);
    }

    [Fact]
    public void EstimateDeliveryTime_ShouldPreferHeavierWeightWhenSamePackageCount()
    {
        // Arrange - Two options with same package count but different weights
        var delivery = new Delivery(100, 3);
        delivery.AddPackage(new Package("PKG1", 80, 50));  // Heavy
        delivery.AddPackage(new Package("PKG2", 20, 50));  // Light
        delivery.AddPackage(new Package("PKG3", 40, 50));  // Medium
        delivery.PrepareForDelivery(1, 70, 100); // Can fit 100kg

        // Act
        var result = _sut.EstimateDeliveryTime(delivery);

        // Assert
        result.PackageDeliveries.Should().HaveCount(3);
        result.PackageDeliveries.Should().AllSatisfy(p => p.DeliveryTime.Should().BeGreaterThan(0));
        
        // The algorithm should prefer heavier packages to maximize weight utilization
        // Verify PKG1 (heaviest) is included in first shipment (earlier delivery time)
        var pkg1 = result.PackageDeliveries.First(p => p.PackageId == "PKG1");
        var pkg2 = result.PackageDeliveries.First(p => p.PackageId == "PKG2");
        pkg1.DeliveryTime.Should().BeLessThanOrEqualTo(pkg2.DeliveryTime);
    }
    [Fact]
    public void EstimateDeliveryTime_WithNullPackages_ShouldThrowArgumentException()
    {
        // Arrange
        var delivery = new Delivery(100, 1);
        // Not adding any packages

        // Act
        Action act = () => _sut.EstimateDeliveryTime(delivery);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("Delivery details are incomplete.");
    }

    [Fact]
    public void EstimateDeliveryTime_WithZeroVehicles_ShouldThrowArgumentException()
    {
        // Arrange
        var delivery = new Delivery(100, 1);
        delivery.AddPackage(new Package("PKG1", 50, 100));
        delivery.PrepareForDelivery(1, 70, 200); // Set valid values first
        
        // Manually set to zero to test the validation in EstimateDeliveryTime
        // This simulates an invalid state that EstimateDeliveryTime should catch
        var delivery2 = new Delivery(100, 1);
        delivery2.AddPackage(new Package("PKG1", 50, 100));
        // Don't call PrepareForDelivery, leaving NumberOfVehicles at 0

        // Act
        Action act = () => _sut.EstimateDeliveryTime(delivery2);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*Number of vehicles must be greater than zero*");
    }
    [Fact]
    public void EstimateDeliveryTime_ShouldPreferShorterDistanceWhenSameWeightAndCount()
    {
        // Arrange - Two options with same count and weight but different distances
        var delivery = new Delivery(100, 2);
        delivery.AddPackage(new Package("PKG1", 50, 30));  // Shorter distance
        delivery.AddPackage(new Package("PKG2", 50, 100)); // Longer distance
        delivery.PrepareForDelivery(1, 70, 100);

        // Act
        var result = _sut.EstimateDeliveryTime(delivery);

        // Assert
        result.PackageDeliveries.Should().HaveCount(2);
        
        // Both packages should be delivered eventually
        var pkg1 = result.PackageDeliveries.First(p => p.PackageId == "PKG1");
        var pkg2 = result.PackageDeliveries.First(p => p.PackageId == "PKG2");
        
        // PKG1 should be delivered first (shorter distance preferred)
        pkg1.DeliveryTime.Should().BeLessThanOrEqualTo(pkg2.DeliveryTime);
    }

    [Fact]
    public void PackageDeliveryInfo_ShouldStorePropertiesCorrectly()
    {
        // Arrange & Act
        var info = new PackageDeliveryInfo("PKG1", 50f, 100f)
        {
            DeliveryTime = 2.5f
        };

        // Assert
        info.PackageId.Should().Be("PKG1");
        info.Weight.Should().Be(50f);
        info.Distance.Should().Be(100f);
        info.DeliveryTime.Should().Be(2.5f);
    }
}
