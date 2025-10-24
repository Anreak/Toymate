using System;
using System.Collections.Generic;

namespace DAL.Models;

public partial class Refund
{
    public uint Id { get; set; }

    public uint OrderId { get; set; }

    public Guid UserId { get; set; }

    public decimal Amount { get; set; }

    public string? Reason { get; set; }

    public string Status { get; set; } = null!;

    public DateTime RequestDate { get; set; }

    public DateTime? CompletionDate { get; set; }

    public string? RefundTransactionId { get; set; }

    public virtual SellerOrder Order { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
