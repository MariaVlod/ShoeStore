using System;
using System.Collections.Generic;

namespace WebApplication4.Models;

public partial class Product
{
    public int ProductId { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public decimal Price { get; set; }

    public int Quantity { get; set; }

    public string? Image { get; set; }

    public int? CategoriesId { get; set; }

    public string? Season { get; set; }

    public int? MaterialId { get; set; }

    public int? SizeId { get; set; }

    public int? ColorId { get; set; }

    public int? BrandId { get; set; }

    public int? GenderId { get; set; }

    public virtual Brand? Brand { get; set; }

    public virtual Category? Categories { get; set; }

    public virtual Color? Color { get; set; }

    public virtual Gender? Gender { get; set; }

    public virtual Material? Material { get; set; }

    public virtual ICollection<OrderDetail> OrderDetails { get; } = new List<OrderDetail>();

    public virtual ICollection<Review> Reviews { get; } = new List<Review>();

    public virtual Size? Size { get; set; }
}
