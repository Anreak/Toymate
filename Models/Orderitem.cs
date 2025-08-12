using System;
using System.Collections.Generic;

namespace ToyMate.Models;

public partial class Orderitem
{
    public int Id { get; set; }

    public int OrderId { get; set; }

    public int ProductId { get; set; }

    public int SellerId { get; set; }

    public int Quantity { get; set; }

    public decimal PriceAtTime { get; set; }

    public virtual Order Order { get; set; } = null!;

    public virtual Product Product { get; set; } = null!;

    public virtual Seller Seller { get; set; } = null!;
}
