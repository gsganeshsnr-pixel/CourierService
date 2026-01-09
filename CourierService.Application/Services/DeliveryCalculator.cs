using CourierService.Application.Interfaces;
using CourierService.Application.Models;

namespace CourierService.Application.Services;

public class DeliveryCostCalculator : ICostCalculator
{
    public decimal CalculateBaseCost(decimal baseCost, Package package)
    {
        return baseCost +
               (package.Weight * 10) +
               (package.Distance * 5);
    }
}
