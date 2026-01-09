using CourierService.Application.Interfaces;
using CourierService.Application.Models;
using CourierService.Application.Services;
using CourierService.Application.Offers;
using Microsoft.Extensions.Logging;

try
{
    // ---------- Logging ----------
    using var loggerFactory = LoggerFactory.Create(builder =>
    {
        builder
            .AddSimpleConsole(options =>
            {
                options.SingleLine = true;
                options.TimestampFormat = "HH:mm:ss ";
            })
            .SetMinimumLevel(LogLevel.Information);
    });

    ILogger logger = loggerFactory.CreateLogger("CourierService");

    logger.LogInformation("Courier Service application started");

    // ---------- Read Input ----------
    var inputLines = Console.In
        .ReadToEnd()
        .Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

    if (inputLines.Length == 0)
        throw new InvalidOperationException("Input is empty");

    // ---------- Parse Input ----------
    IInputParser parser = new InputParser();
    ParsedInput parsedInput = parser.Parse(inputLines);

    logger.LogInformation(
        "Parsed {PackageCount} packages and {VehicleCount} vehicles",
        parsedInput.Packages.Count,
        parsedInput.NumberOfVehicles);

    // ---------- Setup Vehicles ----------
    var vehicles = Enumerable.Range(0, parsedInput.NumberOfVehicles)
        .Select(_ => new Vehicle(
            parsedInput.VehicleMaxWeight,
            parsedInput.VehicleSpeed))
        .ToList();

    // ---------- Setup Services ----------
    ICostCalculator costCalculator = new DeliveryCostCalculator();

    IOfferService offerService = new OfferService(new IOffer[]
    {
        new OfferOFR001(),
        new OfferOFR002(),
        new OfferOFR003()
    });

    // ---------- Cost Calculation ----------
    foreach (var package in parsedInput.Packages)
    {
        var baseCost = costCalculator.CalculateBaseCost(
            parsedInput.BaseDeliveryCost,
            package);

        var discount = offerService.GetDiscount(package, baseCost);

        if (discount == 0 && package.OfferCode != "NA")
        {
            logger.LogWarning(
                "Offer code {OfferCode} not applicable for package {PackageId}",
                package.OfferCode,
                package.Id);
        }

        package.Discount = discount;
        package.DeliveryCost = baseCost - discount;
    }

    // ---------- Shipment Planning ----------
    IShipmentPlanner planner = new ShipmentPlanner();
    var results = planner.PlanDeliveries(parsedInput.Packages, vehicles);

    logger.LogInformation("Shipment planning completed");

    // ---------- Output (STDOUT ONLY) ----------
    foreach (var result in results)
    {
        Console.WriteLine(
            $"{result.PackageId} {result.Discount} {result.TotalCost} {Math.Round(result.DeliveryTime, 2)}");
    }
}
catch (Exception ex)
{
    // ---------- Fatal Error ----------
    Console.Error.WriteLine($"ERROR: {ex.Message}");
    Environment.Exit(1);
}
