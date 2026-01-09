using CourierService.Application.Models;

namespace CourierService.Application.Offers;

public class OfferOFR002 : OfferBase
{
    public override string Code => "OFR002";
    protected override decimal DiscountPercentage => 0.07m;

    protected override bool Validate(Package package)
        => package.Distance >= 50 &&
           package.Distance <= 150 &&
           package.Weight >= 100 &&
           package.Weight <= 250;
}
