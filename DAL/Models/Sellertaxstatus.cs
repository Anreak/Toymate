using System;
using System.Collections.Generic;

namespace DAL.Models;

public partial class Sellertaxstatus
{
    public uint Id { get; set; }

    public uint SellerId { get; set; }

    /// <summary>
    /// Tổng doanh thu chịu thuế lũy kế trong năm dương lịch.
    /// </summary>
    public decimal YtdTaxableRevenue { get; set; }

    /// <summary>
    /// Cờ hiệu cho biết người bán có phải chịu thuế không (doanh thu &gt; 100 triệu).
    /// </summary>
    public bool IsTaxApplicable { get; set; }

    public DateTime LastUpdated { get; set; }

    public virtual Seller Seller { get; set; } = null!;
}
