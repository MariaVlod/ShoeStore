using System;
using System.Collections.Generic;

namespace WebApplication4.Models;

public partial class Order
{
    public int OrdersId { get; set; }

    public DateTime OrderDate { get; set; }

    public string ?Status { get; set; }

    public decimal TotalAmount { get; set; }

    public int UserId { get; set; }

    public int ShippingMethodsId { get; set; }

    public virtual ICollection<OrderDetail> OrderDetails { get; } = new List<OrderDetail>();

    public virtual ShippingMethod ? ShippingMethods { get; set; } 

    public virtual User ? User { get; set; }
}
