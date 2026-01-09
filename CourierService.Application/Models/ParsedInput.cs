using CourierService.Application.Models;

namespace CourierService.Application.Models;

public class ParsedInput
{
    public decimal BaseDeliveryCost { get; init; }

    public IList<Package> Packages { get; init; } = new List<Package>();

    public int NumberOfVehicles { get; init; }

    public decimal VehicleSpeed { get; init; }

    public decimal VehicleMaxWeight { get; init; }
}
