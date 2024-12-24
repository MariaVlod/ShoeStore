using System;
using System.Collections.Generic;

namespace WebApplication4.Models;

public partial class OrderDetail
{
    public int OrderDetailId { get; set; }

    public int Quantity { get; set; }

    public int OrdersId { get; set; }

    public int ProductId { get; set; }

    public virtual Order ? Orders { get; set; } 

    public virtual Product ? Product { get; set; } 

}
