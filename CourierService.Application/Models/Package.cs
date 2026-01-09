using System;
using System.Collections.Generic;
using System.Text;

namespace CourierService.Application.Models;

public class Package
{
    public string Id { get; }
    public decimal Weight { get; }
    public decimal Distance { get; }
    public string OfferCode { get; }

    public decimal DeliveryCost { get; set; }
    public decimal Discount { get; set; }
    public decimal DeliveryTime { get; set; }

    public Package(string id, decimal weight, decimal distance, string offerCode)
    {
        Id = id;
        Weight = weight;
        Distance = distance;
        OfferCode = offerCode;
    }
}

