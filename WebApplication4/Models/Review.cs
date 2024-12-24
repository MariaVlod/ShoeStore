using System;
using System.Collections.Generic;

namespace WebApplication4.Models;

public partial class Review
{
    public int ReviewsId { get; set; }

    public int Rating { get; set; }

    public string? Comment { get; set; }

    public DateTime? ReviewDate { get; set; }

    public int UserId { get; set; }

    public int ProductId { get; set; }

    public virtual Product ? Product { get; set; }

    public virtual User ? User { get; set; }
}
