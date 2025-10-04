using System;
using System.Collections.Generic;

namespace DAL.Models;

public partial class Orderitem
{
    public uint Id { get; set; }

    public uint SellerOrderId { get; set; }

    public uint ProductId { get; set; }

    public uint SellerId { get; set; }

    public uint Quantity { get; set; }

    public decimal PriceAtTime { get; set; }

    public virtual Product Product { get; set; } = null!;

    public virtual Seller Seller { get; set; } = null!;

    public virtual Sellerorder SellerOrder { get; set; } = null!;
}
