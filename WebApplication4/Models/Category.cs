using System;
using System.Collections.Generic;

namespace WebApplication4.Models;

public partial class Category
{
    public int CategoriesId { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public virtual ICollection<Product> Products { get; } = new List<Product>();
}
