using CourierService.Application.Interfaces;
using CourierService.Application.Models;

namespace CourierService.Application.Offers;

public abstract class OfferBase : IOffer
{
    public abstract string Code { get; }
    protected abstract decimal DiscountPercentage { get; }
    protected abstract bool Validate(Package package);

    public bool IsApplicable(Package package) => Validate(package);

    public decimal CalculateDiscount(decimal deliveryCost)
        => deliveryCost * DiscountPercentage;
}
