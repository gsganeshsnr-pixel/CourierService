using CourierService.Application.Interfaces;
using CourierService.Application.Models;

namespace CourierService.Application.Services;

public class OfferService : IOfferService
{
    private readonly IEnumerable<IOffer> _offers;

    public OfferService(IEnumerable<IOffer> offers)
    {
        _offers = offers;
    }

    public decimal GetDiscount(Package package, decimal deliveryCost)
    {
        var offer = _offers.FirstOrDefault(o =>
            o.Code.Equals(package.OfferCode, StringComparison.OrdinalIgnoreCase)
            && o.IsApplicable(package));

        return offer?.CalculateDiscount(deliveryCost) ?? 0;
    }
}
