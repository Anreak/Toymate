using System;
using System.Collections.Generic;

namespace ToyMate.Models;

public partial class Cartitem
{
    public int Id { get; set; }

    public int CartId { get; set; }

    public int ProductId { get; set; }

    public int Quantity { get; set; }

    public decimal PriceAtTime { get; set; }

    public DateTime AddedAt { get; set; }

    public virtual Shoppingcart Cart { get; set; } = null!;

    public virtual Product Product { get; set; } = null!;
}
