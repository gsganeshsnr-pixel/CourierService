using System;
using System.Collections.Generic;
using System.Text;

using CourierService.Application.Models;

namespace CourierService.Application.Interfaces;

public interface IShipmentPlanner
{
    IReadOnlyList<DeliveryResult> PlanDeliveries(
        IList<Package> packages,
        IList<Vehicle> vehicles);
}

