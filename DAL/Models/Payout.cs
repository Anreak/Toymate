using System;
using System.Collections.Generic;

namespace DAL.Models;

public partial class Payout
{
    public uint Id { get; set; }

    public uint SellerId { get; set; }

    public decimal Amount { get; set; }

    public DateTime RequestDate { get; set; }

    public string Status { get; set; } = null!;

    public DateTime? CompletionDate { get; set; }

    public string? TransactionId { get; set; }

    public virtual Seller Seller { get; set; } = null!;
}
