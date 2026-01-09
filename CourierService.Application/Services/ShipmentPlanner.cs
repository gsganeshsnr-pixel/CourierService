using CourierService.Application.Interfaces;
using CourierService.Application.Models;

namespace CourierService.Application.Services;

public class ShipmentPlanner : IShipmentPlanner
{
    public IReadOnlyList<DeliveryResult> PlanDeliveries(
        IList<Package> packages,
        IList<Vehicle> vehicles)
    {
        var results = new List<DeliveryResult>();
        var vehicleQueue = new PriorityQueue<Vehicle, decimal>();

        foreach (var vehicle in vehicles)
            vehicleQueue.Enqueue(vehicle, vehicle.AvailableAt);

        var remaining = new List<Package>(packages);

        while (remaining.Any())
        {
            var vehicle = vehicleQueue.Dequeue();

            var shipment = BuildBestShipment(
                remaining
                    .OrderByDescending(p => p.Distance)
                    .ToList(),
                vehicle.MaxWeight);

            if (!shipment.Any())
                break;

            decimal maxDistance = shipment.Max(p => p.Distance);

            foreach (var pkg in shipment)
            {
                pkg.DeliveryTime =
                    vehicle.AvailableAt + (pkg.Distance / vehicle.Speed);

                results.Add(new DeliveryResult(
                    pkg.Id,
                    pkg.Discount,
                    pkg.DeliveryCost,
                    pkg.DeliveryTime));
            }

            vehicle.AvailableAt += (maxDistance / vehicle.Speed) * 2;
            vehicleQueue.Enqueue(vehicle, vehicle.AvailableAt);

            shipment.ForEach(p => remaining.Remove(p));
        }

        return results.OrderBy(r => r.PackageId).ToList();
    }

    private static List<Package> BuildBestShipment(
        List<Package> packages,
        decimal maxWeight)
    {
        List<Package> best = new();

        int n = packages.Count;

        for (int mask = 1; mask < (1 << n); mask++)
        {
            var current = new List<Package>();
            decimal totalWeight = 0;

            for (int i = 0; i < n; i++)
            {
                if ((mask & (1 << i)) != 0)
                {
                    totalWeight += packages[i].Weight;
                    if (totalWeight > maxWeight)
                        break;

                    current.Add(packages[i]);
                }
            }

            if (totalWeight <= maxWeight)
            {
                if (current.Count > best.Count ||
                    (current.Count == best.Count &&
                     current.Sum(p => p.Weight) > best.Sum(p => p.Weight)))
                {
                    best = current;
                }
            }
        }

        return best;
    }
}
