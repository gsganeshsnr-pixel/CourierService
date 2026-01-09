using CourierService.Application.Models;

namespace CourierService.Application.Offers;

public class OfferOFR001 : OfferBase
{
    public override string Code => "OFR001";
    protected override decimal DiscountPercentage => 0.10m;

    protected override bool Validate(Package package)
        => package.Distance < 200 &&
           package.Weight >= 70 &&
           package.Weight <= 200;
}
