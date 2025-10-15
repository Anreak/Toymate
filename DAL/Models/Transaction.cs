using System;
using System.Collections.Generic;

namespace DAL.Models;

public partial class Transaction
{
    public uint Id { get; set; }

    public uint SellerOrdersId { get; set; }

    public uint SellerId { get; set; }

    public string TransactionType { get; set; } = null!;

    public decimal Amount { get; set; }

    public decimal PlatformFee { get; set; }

    public decimal TaxAmount { get; set; }

    public decimal NetSellerAmount { get; set; }

    public string? PaymentGatewayRef { get; set; }

    public DateTime CreatedAt { get; set; }

    public bool IsReversed { get; set; }

    public virtual Seller Seller { get; set; } = null!;

    public virtual Sellerorder SellerOrders { get; set; } = null!;
}
