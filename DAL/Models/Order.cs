using System;
using System.Collections.Generic;

namespace DAL.Models;

public partial class Order
{
    public int OrderId { get; set; }

    public string OrderStatus { get; set; } = null!;

    public DateTime OrderDeliveryDate { get; set; }

    public string OrderPickupPoint { get; set; } = null!;

    public virtual ICollection<Product> ProductArticleNumbers { get; set; } = new List<Product>();
}
