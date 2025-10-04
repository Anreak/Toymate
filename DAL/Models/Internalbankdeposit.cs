using System;
using System.Collections.Generic;

namespace DAL.Models;

public partial class Internalbankdeposit
{
    public uint Id { get; set; }

    public Guid DepositedById { get; set; }

    public decimal Amount { get; set; }

    public DateTime DepositDate { get; set; }

    public string? BankReference { get; set; }

    public string Status { get; set; } = null!;

    public virtual User DepositedBy { get; set; } = null!;
}
