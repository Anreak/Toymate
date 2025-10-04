using System;
using System.Collections.Generic;

namespace DAL.Models;

public partial class Customerpayment
{
    public uint Id { get; set; }

    public Guid UserId { get; set; }

    public uint OrderId { get; set; }

    public string PaymentMethod { get; set; } = null!;

    public decimal Amount { get; set; }

    public string Status { get; set; } = null!;

    public string? TransactionReference { get; set; }

    public DateTime CreatedAt { get; set; }

    public string? ProofOfPaymentUrl { get; set; }

    public virtual Order Order { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
