using System;
using System.Collections.Generic;

namespace WebApplication4.Models;

public partial class Gender
{
    public int GenderId { get; set; }

    public string GenderName { get; set; } = null!;

    public virtual ICollection<Product> Products { get; } = new List<Product>();
}
