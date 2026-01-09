using CourierService.Application.Interfaces;
using CourierService.Application.Models;

namespace CourierService.Application.Services;

public class InputParser : IInputParser
{
    public ParsedInput Parse(string[] lines)
    {
        if (lines == null || lines.Length == 0)
            throw new ArgumentException("Input is empty.");

        int index = 0;

        // ---------- Header ----------
        EnsureLineExists(lines, index, "base delivery cost and package count");

        var headerParts = SplitLine(lines[index++], 2, "base delivery cost and package count");

        decimal baseDeliveryCost = ParseDecimal(headerParts[0], "base delivery cost");
        int numberOfPackages = ParseInt(headerParts[1], "number of packages");

        if (numberOfPackages <= 0)
            throw new ArgumentException("Number of packages must be greater than zero.");

        // ---------- Packages ----------
        var packages = new List<Package>();

        for (int i = 0; i < numberOfPackages; i++)
        {
            EnsureLineExists(lines, index, $"package line {i + 1}");

            var packageParts = SplitLine(lines[index++], 4, "package details");

            string packageId = packageParts[0];
            decimal weight = ParseDecimal(packageParts[1], $"weight for {packageId}");
            decimal distance = ParseDecimal(packageParts[2], $"distance for {packageId}");
            string offerCode = packageParts[3];

            if (weight <= 0)
                throw new ArgumentException($"Weight must be greater than zero for package {packageId}.");

            if (distance <= 0)
                throw new ArgumentException($"Distance must be greater than zero for package {packageId}.");

            packages.Add(new Package(packageId, weight, distance, offerCode));
        }

        // ---------- Vehicle Details ----------
        EnsureLineExists(lines, index, "vehicle details");

        var vehicleParts = SplitLine(lines[index], 3, "vehicle details");

        int numberOfVehicles = ParseInt(vehicleParts[0], "number of vehicles");
        decimal vehicleSpeed = ParseDecimal(vehicleParts[1], "vehicle speed");
        decimal maxCarriableWeight = ParseDecimal(vehicleParts[2], "max carriable weight");

        if (numberOfVehicles <= 0)
            throw new ArgumentException("Number of vehicles must be greater than zero.");

        if (vehicleSpeed <= 0)
            throw new ArgumentException("Vehicle speed must be greater than zero.");

        if (maxCarriableWeight <= 0)
            throw new ArgumentException("Max carriable weight must be greater than zero.");

        return new ParsedInput
        {
            BaseDeliveryCost = baseDeliveryCost,
            Packages = packages,
            NumberOfVehicles = numberOfVehicles,
            VehicleSpeed = vehicleSpeed,
            VehicleMaxWeight = maxCarriableWeight
        };
    }

    // ---------- Helper Methods ----------

    private static void EnsureLineExists(string[] lines, int index, string context)
    {
        if (index >= lines.Length)
            throw new ArgumentException($"Missing input for {context}.");
    }

    private static string[] SplitLine(string line, int expectedParts, string context)
    {
        var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length != expectedParts)
            throw new ArgumentException(
                $"Invalid {context}. Expected {expectedParts} values but got {parts.Length}.");

        return parts;
    }

    private static decimal ParseDecimal(string value, string fieldName)
    {
        if (!decimal.TryParse(value, out var result))
            throw new ArgumentException($"Invalid decimal value for {fieldName}: '{value}'.");

        return result;
    }

    private static int ParseInt(string value, string fieldName)
    {
        if (!int.TryParse(value, out var result))
            throw new ArgumentException($"Invalid integer value for {fieldName}: '{value}'.");

        return result;
    }
}
