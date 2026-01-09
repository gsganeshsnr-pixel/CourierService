using System;
using System.Collections.Generic;
using System.Text;

namespace CourierService.Application.Models;

public record DeliveryResult(
    string PackageId,
    decimal Discount,
    decimal TotalCost,
    decimal DeliveryTime);

