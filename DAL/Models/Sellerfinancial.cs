using System;
using System.Collections.Generic;

namespace DAL.Models;

public partial class Sellerfinancial
{
    public uint Id { get; set; }

    public uint SellerId { get; set; }

    public decimal CurrentBalance { get; set; }

    public decimal YtdRevenue { get; set; }

    public DateTime LastUpdated { get; set; }

    public virtual Seller Seller { get; set; } = null!;
}
