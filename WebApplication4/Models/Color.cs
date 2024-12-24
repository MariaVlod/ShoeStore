using System;
using System.Collections.Generic;

namespace WebApplication4.Models;

public partial class Color
{
    public int ColorId { get; set; }

    public string ColorName { get; set; } = null!;

    public virtual ICollection<Product> Products { get; } = new List<Product>();
}
