using CourierService.Application.Models;
using CourierService.Application.Services;
using Xunit;

public class DeliveryCostCalculatorTests
{
    [Fact]
    public void CalculateBaseCost_ShouldReturnCorrectValue()
    {
        var calculator = new DeliveryCostCalculator();
        var package = new Package("PKG1", 50, 30, "OFR001");

        var cost = calculator.CalculateBaseCost(100, package);

        Assert.Equal(750, cost);
    }
}
