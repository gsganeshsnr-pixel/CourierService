using System;
using System.Collections.Generic;
using System.Text;

using CourierService.Application.Models;

namespace CourierService.Application.Interfaces;

public interface IOffer
{
    string Code { get; }
    bool IsApplicable(Package package);
    decimal CalculateDiscount(decimal deliveryCost);
}

