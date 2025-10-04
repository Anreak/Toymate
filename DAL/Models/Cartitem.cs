using System;
using System.Collections.Generic;

namespace DAL.Models;

public partial class Cartitem
{
    public uint Id { get; set; }

    public uint CartId { get; set; }

    public uint ProductId { get; set; }

    public uint Quantity { get; set; }

    public decimal PriceAtTime { get; set; }

    public DateTime AddedAt { get; set; }

    public virtual Shoppingcart Cart { get; set; } = null!;

    public virtual Product Product { get; set; } = null!;
}
