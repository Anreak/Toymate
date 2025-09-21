using System;
using System.Collections.Generic;

namespace DAL.Models;

public partial class Order
{
    public int Id { get; set; }

    public Guid UserId { get; set; }

    public int ShippingAddressId { get; set; }

    public DateTime OrderDate { get; set; }

    public string Status { get; set; } = null!;

    public decimal SubtotalAmount { get; set; }

    public decimal PlatformFee { get; set; }

    public decimal TaxAmount { get; set; }

    public decimal FinalAmount { get; set; }

    public string? DiscountCodeApplied { get; set; }

    public decimal? DiscountAmountApplied { get; set; }

    public string? ReasonForCancelation { get; set; }

    public virtual ICollection<Customerpayment> Customerpayments { get; set; } = new List<Customerpayment>();

    public virtual ICollection<Orderitem> Orderitems { get; set; } = new List<Orderitem>();

    public virtual ICollection<Refund> Refunds { get; set; } = new List<Refund>();

    public virtual Shipment? Shipment { get; set; }

    public virtual Useraddress ShippingAddress { get; set; } = null!;

    public virtual ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();

    public virtual User User { get; set; } = null!;
}
