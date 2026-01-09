using CourierService.Application.Services;
using Xunit;

public class InputParserTests
{
    [Fact]
    public void Parse_ValidInput_ShouldParseCorrectly()
    {
        var input = new[]
        {
            "100 5",
            "PKG1 50 30 OFR001",
            "PKG2 75 125 OFFR0008",
            "PKG3 175 100 OFR003",
            "PKG4 110 60 OFR002",
            "PKG5 155 95 NA",
            "2 70 200"
        };

        var parser = new InputParser();
        var result = parser.Parse(input);

        Assert.Equal(100, result.BaseDeliveryCost);
        Assert.Equal(5, result.Packages.Count);
        Assert.Equal(2, result.NumberOfVehicles);
        Assert.Equal(70, result.VehicleSpeed);
        Assert.Equal(200, result.VehicleMaxWeight);
    }
}
