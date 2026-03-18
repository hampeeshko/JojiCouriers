using FluentAssertions;
using JojiCouriers.Configuration;
using JojiCouriers.CostEstimation;
using JojiCouriers.Repositories;
using Microsoft.Extensions.Options;
using Moq;

namespace JojiCouriers.Tests;

public class CostEstimationTests
{
    private readonly Mock<IOfferRepository> _offerRepositoryMock;
    private readonly Mock<IOptions<CostCalculationSettings>> _settingsMock;
    private readonly JojiCouriers.CostEstimation.CostEstimation _sut;

    public CostEstimationTests()
    {
        _offerRepositoryMock = new Mock<IOfferRepository>();
        _settingsMock = new Mock<IOptions<CostCalculationSettings>>();
        
        var settings = new CostCalculationSettings
        {
            PerWeightCost = 10,
            PerDistanceCost = 5
        };
        
        _settingsMock.Setup(x => x.Value).Returns(settings);
        _sut = new JojiCouriers.CostEstimation.CostEstimation(_offerRepositoryMock.Object, _settingsMock.Object);
    }

    [Fact]
    public void CalculateDeliveryCost_WithValidPackagesNoOffers_ShouldCalculateCorrectly()
    {
        // Arrange
        var baseCost = 100f;
        var packages = new List<Package>
        {
            new Package("PKG1", 5, 5),
            new Package("PKG2", 15, 5),
            new Package("PKG3", 10, 100)
        };

        // Act
        var result = _sut.CalculateDeliveryCost(baseCost, packages.Count, packages);

        // Assert
        result.Should().NotBeNull();
        result.PackageCostDetails.Should().HaveCount(3);
        
        // PKG1: 100 + (5*10) + (5*5) = 175
        result.PackageCostDetails[0].FinalCost.Should().Be(175f);
        result.PackageCostDetails[0].DiscountApplied.Should().Be(0);
        
        // PKG2: 100 + (15*10) + (5*5) = 275
        result.PackageCostDetails[1].FinalCost.Should().Be(275f);
        result.PackageCostDetails[1].DiscountApplied.Should().Be(0);
        
        // PKG3: 100 + (10*10) + (100*5) = 700
        result.PackageCostDetails[2].FinalCost.Should().Be(700f);
        result.PackageCostDetails[2].DiscountApplied.Should().Be(0);
        
        // Total: 100 + 175 + 275 + 700 = 1250
        result.TotalCost.Should().Be(1250f);
    }

    [Fact]
    public void CalculateDeliveryCost_WithPercentageOffer_ShouldApplyDiscountCorrectly()
    {
        // Arrange
        var baseCost = 100f;
        var package = new Package("PKG1", 10, 100);
        package.ApplyOfferCode("OFR001");
        
        var offer = new Offer("1", "OFR001", OfferType.Percent, 10f, 5, 20, 50, 150, true);
        _offerRepositoryMock.Setup(x => x.GetByOfferCode("OFR001")).Returns(offer);

        // Act
        var result = _sut.CalculateDeliveryCost(baseCost, 1, new[] { package });

        // Assert
        var packageDetail = result.PackageCostDetails[0];
        
        // Original: 100 + (10*10) + (100*5) = 700
        packageDetail.OriginalCost.Should().Be(700f);
        
        // Discount: 700 * 0.10 = 70
        packageDetail.DiscountApplied.Should().Be(70f);
        
        // Final: 700 - 70 = 630
        packageDetail.FinalCost.Should().Be(630f);
        packageDetail.OfferCode.Should().Be("OFR001");
    }

    [Fact]
    public void CalculateDeliveryCost_WithFixedOffer_ShouldApplyDiscountCorrectly()
    {
        // Arrange
        var baseCost = 100f;
        var package = new Package("PKG1", 10, 50);
        package.ApplyOfferCode("OFR002");
        
        var offer = new Offer("2", "OFR002", OfferType.Fixed, 50f, 5, 20, 30, 100, true);
        _offerRepositoryMock.Setup(x => x.GetByOfferCode("OFR002")).Returns(offer);

        // Act
        var result = _sut.CalculateDeliveryCost(baseCost, 1, new[] { package });

        // Assert
        var packageDetail = result.PackageCostDetails[0];
        
        // Original: 100 + (10*10) + (50*5) = 450
        packageDetail.OriginalCost.Should().Be(450f);
        
        // Fixed discount: 50
        packageDetail.DiscountApplied.Should().Be(50f);
        
        // Final: 450 - 50 = 400
        packageDetail.FinalCost.Should().Be(400f);
    }

    [Fact]
    public void CalculateDeliveryCost_WithInvalidOfferCode_ShouldNotApplyDiscount()
    {
        // Arrange
        var baseCost = 100f;
        var package = new Package("PKG1", 10, 50);
        package.ApplyOfferCode("INVALID");
        
        _offerRepositoryMock.Setup(x => x.GetByOfferCode("INVALID")).Returns((Offer?)null);

        // Act
        var result = _sut.CalculateDeliveryCost(baseCost, 1, new[] { package });

        // Assert
        var packageDetail = result.PackageCostDetails[0];
        packageDetail.DiscountApplied.Should().Be(0);
        packageDetail.FinalCost.Should().Be(packageDetail.OriginalCost);
    }

    [Fact]
    public void CalculateDeliveryCost_WithOfferNotApplicableByWeight_ShouldNotApplyDiscount()
    {
        // Arrange
        var baseCost = 100f;
        var package = new Package("PKG1", 25, 100); // Weight exceeds max
        package.ApplyOfferCode("OFR001");
        
        var offer = new Offer("1", "OFR001", OfferType.Percent, 10f, 5, 20, 50, 150, true);
        _offerRepositoryMock.Setup(x => x.GetByOfferCode("OFR001")).Returns(offer);

        // Act
        var result = _sut.CalculateDeliveryCost(baseCost, 1, new[] { package });

        // Assert
        var packageDetail = result.PackageCostDetails[0];
        packageDetail.DiscountApplied.Should().Be(0);
        packageDetail.OfferCode.Should().Be("OFR001");
    }

    [Fact]
    public void CalculateDeliveryCost_WithOfferNotApplicableByDistance_ShouldNotApplyDiscount()
    {
        // Arrange
        var baseCost = 100f;
        var package = new Package("PKG1", 10, 200); // Distance exceeds max
        package.ApplyOfferCode("OFR001");
        
        var offer = new Offer("1", "OFR001", OfferType.Percent, 10f, 5, 20, 50, 150, true);
        _offerRepositoryMock.Setup(x => x.GetByOfferCode("OFR001")).Returns(offer);

        // Act
        var result = _sut.CalculateDeliveryCost(baseCost, 1, new[] { package });

        // Assert
        var packageDetail = result.PackageCostDetails[0];
        packageDetail.DiscountApplied.Should().Be(0);
    }

    [Fact]
    public void CalculateDeliveryCost_WithMultiplePackagesAndMixedOffers_ShouldCalculateCorrectly()
    {
        // Arrange
        var baseCost = 100f;
        var packages = new List<Package>
        {
            new Package("PKG1", 5, 5),
            new Package("PKG2", 15, 5),
            new Package("PKG3", 10, 100)
        };
        
        packages[0].ApplyOfferCode("OFR001");
        packages[2].ApplyOfferCode("OFR003");
        
        var offer1 = new Offer("1", "OFR001", OfferType.Percent, 10f, 1, 10, 1, 50, true);
        var offer3 = new Offer("3", "OFR003", OfferType.Fixed, 5f, 10, 150, 50, 250, true);
        
        _offerRepositoryMock.Setup(x => x.GetByOfferCode("OFR001")).Returns(offer1);
        _offerRepositoryMock.Setup(x => x.GetByOfferCode("OFR003")).Returns(offer3);

        // Act
        var result = _sut.CalculateDeliveryCost(baseCost, packages.Count, packages);

        // Assert
        result.PackageCostDetails.Should().HaveCount(3);
        
        // PKG1 with discount
        result.PackageCostDetails[0].DiscountApplied.Should().BeGreaterThan(0);
        
        // PKG2 without discount
        result.PackageCostDetails[1].DiscountApplied.Should().Be(0);
        
        // PKG3 with discount
        result.PackageCostDetails[2].DiscountApplied.Should().Be(5f);
    }

    [Fact]
    public void CalculateDeliveryCost_WithZeroPackageCount_ShouldThrowArgumentException()
    {
        // Arrange
        var baseCost = 100f;
        var packages = new List<Package>();

        // Act
        Action act = () => _sut.CalculateDeliveryCost(baseCost, 0, packages);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("Package count must be greater than zero.");
    }

    [Fact]
    public void CalculateDeliveryCost_WithNegativePackageCount_ShouldThrowArgumentException()
    {
        // Arrange
        var baseCost = 100f;
        var packages = new List<Package>();

        // Act
        Action act = () => _sut.CalculateDeliveryCost(baseCost, -1, packages);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("Package count must be greater than zero.");
    }

    [Fact]
    public void CalculateDeliveryCost_WithMismatchedPackageCount_ShouldThrowArgumentException()
    {
        // Arrange
        var baseCost = 100f;
        var packages = new List<Package>
        {
            new Package("PKG1", 5, 5),
            new Package("PKG2", 10, 10)
        };

        // Act
        Action act = () => _sut.CalculateDeliveryCost(baseCost, 3, packages);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("Package count does not match the number of packages provided.");
    }

    [Theory]
    [InlineData(10, 5)]
    [InlineData(15, 10)]
    [InlineData(8, 3)]
    public void CalculateDeliveryCost_WithDifferentCostSettings_ShouldCalculateCorrectly(
        decimal perWeightCost, decimal perDistanceCost)
    {
        // Arrange
        var settings = new CostCalculationSettings
        {
            PerWeightCost = perWeightCost,
            PerDistanceCost = perDistanceCost
        };
        
        var settingsMock = new Mock<IOptions<CostCalculationSettings>>();
        settingsMock.Setup(x => x.Value).Returns(settings);
        
        var sut = new JojiCouriers.CostEstimation.CostEstimation(_offerRepositoryMock.Object, settingsMock.Object);
        
        var baseCost = 100f;
        var package = new Package("PKG1", 10, 20);
        
        var expectedCost = baseCost + (10 * (float)perWeightCost) + (20 * (float)perDistanceCost);

        // Act
        var result = sut.CalculateDeliveryCost(baseCost, 1, new[] { package });

        // Assert
        result.PackageCostDetails[0].OriginalCost.Should().Be(expectedCost);
        result.PackageCostDetails[0].FinalCost.Should().Be(expectedCost);
    }

    [Fact]
    public void CalculateDeliveryCost_WithInvalidOffer_ShouldNotApplyDiscount()
    {
        // Arrange
        var baseCost = 100f;
        var package = new Package("PKG1", 10, 100);
        package.ApplyOfferCode("OFR001");
        
        var offer = new Offer("1", "OFR001", OfferType.Percent, 10f, 5, 20, 50, 150, false); // Invalid offer
        _offerRepositoryMock.Setup(x => x.GetByOfferCode("OFR001")).Returns(offer);

        // Act
        var result = _sut.CalculateDeliveryCost(baseCost, 1, new[] { package });

        // Assert
        var packageDetail = result.PackageCostDetails[0];
        packageDetail.DiscountApplied.Should().Be(0);
    }

    [Fact]
    public void DeliveryCostResult_ShouldCalculateTotalCostCorrectly()
    {
        // Arrange
        var baseCost = 100f;
        var packageDetails = new List<PackageCostDetail>
        {
            new PackageCostDetail("PKG1", 5, 10, 150, null, 0, 150),
            new PackageCostDetail("PKG2", 10, 20, 300, "OFR001", 30, 270),
            new PackageCostDetail("PKG3", 15, 30, 450, "OFR002", 45, 405)
        };

        // Act
        var result = new DeliveryCostResult(baseCost, packageDetails);

        // Assert
        result.TotalCost.Should().Be(925f); // 100 + 150 + 270 + 405
    }

    [Fact]
    public void PackageCostDetail_ShouldStoreAllPropertiesCorrectly()
    {
        // Arrange & Act
        var detail = new PackageCostDetail("PKG1", 10f, 50f, 600f, "OFR001", 60f, 540f);

        // Assert
        detail.PackageId.Should().Be("PKG1");
        detail.Weight.Should().Be(10f);
        detail.Distance.Should().Be(50f);
        detail.OriginalCost.Should().Be(600f);
        detail.OfferCode.Should().Be("OFR001");
        detail.DiscountApplied.Should().Be(60f);
        detail.FinalCost.Should().Be(540f);
    }

    [Fact]
    public void CalculateDeliveryCost_WithNullPackages_ShouldThrowArgumentNullException()
    {
        // Arrange
        var baseCost = 100f;

        // Act
        Action act = () => _sut.CalculateDeliveryCost(baseCost, 1, null!);

        // Assert
        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void CalculateDeliveryCost_WithZeroBaseCost_ShouldCalculateCorrectly()
    {
        // Arrange
        var baseCost = 0f;
        var package = new Package("PKG1", 10, 50);

        // Act
        var result = _sut.CalculateDeliveryCost(baseCost, 1, new[] { package });

        // Assert
        // Cost = 0 + (10*10) + (50*5) = 350
        result.PackageCostDetails[0].OriginalCost.Should().Be(350f);
        result.TotalCost.Should().Be(350f);
    }
}
