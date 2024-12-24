using System;
using System.Collections.Generic;

namespace WebApplication4.Models;

public partial class ShippingMethod
{
    public int ShippingMethodsId { get; set; }

    public string MethodName { get; set; } = null!;

    public decimal Cost { get; set; }

    public int? DeliveryTime { get; set; }

    public virtual ICollection<Order> Orders { get; } = new List<Order>();
}
