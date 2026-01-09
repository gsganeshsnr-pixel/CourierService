using System;
using System.Collections.Generic;
using System.Text;

namespace CourierService.Application.Models;

public class Vehicle
{
    public decimal MaxWeight { get; }
    public decimal Speed { get; }
    public decimal AvailableAt { get; set; }

    public Vehicle(decimal maxWeight, decimal speed)
    {
        MaxWeight = maxWeight;
        Speed = speed;
        AvailableAt = 0;
    }
}

