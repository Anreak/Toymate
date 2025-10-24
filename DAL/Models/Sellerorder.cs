using System;
using System.Collections.Generic;

namespace DAL.Models;

public partial class SellerOrder
{
    public uint Id { get; set; }

    public uint ParentOrderId { get; set; }

    public uint SellerId { get; set; }

    public string SellerOrderStatus { get; set; } = null!;

    public decimal ShippingFee { get; set; }

    public decimal TotalSellerAmount { get; set; }

    public decimal TaxAmount { get; set; }

    public decimal NetPayoutAmount { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? ConfirmedAt { get; set; }

    public virtual ICollection<Orderitem> Orderitems { get; set; } = new List<Orderitem>();

    public virtual Order ParentOrder { get; set; } = null!;

    public virtual ICollection<Refund> Refunds { get; set; } = new List<Refund>();

    public virtual Seller Seller { get; set; } = null!;

    public virtual Shipment? Shipment { get; set; }

    public virtual ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}
