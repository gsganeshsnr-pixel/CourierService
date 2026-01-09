using CourierService.Application.Models;


namespace CourierService.Application.Interfaces;

public interface IOfferService
{
    decimal GetDiscount(Package package, decimal deliveryCost);
}

