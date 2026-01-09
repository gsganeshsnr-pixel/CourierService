using CourierService.Application.Models;
using CourierService.Application.Services;
using Xunit;
using System.Collections.Generic;
using System.Linq;

public class ShipmentPlannerTests
{
    [Fact]
    public void PlanDeliveries_ShouldMatchSampleOutput()
    {
        var packages = new List<Package>
        {
            new("PKG1", 50, 30, "OFR001") { DeliveryCost = 750 },
            new("PKG2", 75, 125, "OFFR0008") { DeliveryCost = 1475 },
            new("PKG3", 175, 100, "OFR003") { DeliveryCost = 2350 },
            new("PKG4", 110, 60, "OFR002") { DeliveryCost = 1395, Discount = 105 },
            new("PKG5", 155, 95, "NA") { DeliveryCost = 2125 }
        };

        var vehicles = new List<Vehicle>
        {
            new(200, 70),
            new(200, 70)
        };

        var planner = new ShipmentPlanner();
        var result = planner.PlanDeliveries(packages, vehicles)
                            .OrderBy(r => r.PackageId)
                            .ToList();

        Assert.Equal("PKG1", result[0].PackageId);
        Assert.Equal(4.00m, decimal.Round(result[0].DeliveryTime, 2));

        Assert.Equal("PKG2", result[1].PackageId);
        Assert.Equal(1.79m, decimal.Round(result[1].DeliveryTime, 2));

        Assert.Equal("PKG3", result[2].PackageId);
        Assert.Equal(1.43m, decimal.Round(result[2].DeliveryTime, 2));

        Assert.Equal("PKG4", result[3].PackageId);
        Assert.Equal(0.86m, decimal.Round(result[3].DeliveryTime, 2));

        Assert.Equal("PKG5", result[4].PackageId);
        Assert.Equal(4.21m, decimal.Round(result[4].DeliveryTime, 2));
    }
}
