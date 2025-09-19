using System;
using System.Collections.Generic;

namespace DAL.Models;

public partial class Product
{
    public string ProductArticleNumber { get; set; } = null!;

    public string ProductName { get; set; } = null!;

    public string ProductDescription { get; set; } = null!;

    public decimal ProductCost { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
