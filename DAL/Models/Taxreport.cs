using System;
using System.Collections.Generic;

namespace DAL.Models;

public partial class Taxreport
{
    public uint Id { get; set; }

    public uint SellerId { get; set; }

    public string ReportPeriod { get; set; } = null!;

    public decimal GrossRevenue { get; set; }

    public decimal TaxCollected { get; set; }

    public DateTime ReportDate { get; set; }

    public virtual Seller Seller { get; set; } = null!;
}
