using System;
using System.Collections.Generic;

namespace WebApplication4.Models;

public partial class Size
{
    public int SizeId { get; set; }

    public string SizeValue { get; set; } = null!;

    public virtual ICollection<Product> Products { get; } = new List<Product>();
}
