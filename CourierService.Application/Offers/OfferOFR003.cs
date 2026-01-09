using CourierService.Application.Models;

namespace CourierService.Application.Offers;

public class OfferOFR003 : OfferBase
{
    public override string Code => "OFR003";
    protected override decimal DiscountPercentage => 0.05m;

    protected override bool Validate(Package package)
        => package.Distance >= 50 &&
           package.Distance <= 250 &&
           package.Weight >= 10 &&
           package.Weight <= 150;
}
