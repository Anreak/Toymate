using System;
using System.Collections.Generic;

namespace ToyMate.Models;

public partial class Order
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int ShippingAddressId { get; set; }

    public DateTime OrderDate { get; set; }

    public string Status { get; set; } = null!;

    public decimal TotalAmount { get; set; }

    public string? PaymentId { get; set; }

    public string? DiscountCodeApplied { get; set; }

    public decimal? DiscountAmountApplied { get; set; }

    public virtual ICollection<Orderitem> Orderitems { get; set; } = new List<Orderitem>();

    public virtual Useraddress ShippingAddress { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
