using System;
using System.Collections.Generic;
using System.Text;

using CourierService.Application.Models;

namespace CourierService.Application.Interfaces;

public interface ICostCalculator
{
    decimal CalculateBaseCost(decimal baseCost, Package package);
}

