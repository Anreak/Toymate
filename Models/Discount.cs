using System;
using System.Collections.Generic;

namespace ToyMate.Models;

public partial class Discount
{
    public int Id { get; set; }

    public string Code { get; set; } = null!;

    public string? Description { get; set; }

    public string DiscountType { get; set; } = null!;

    public decimal Value { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public decimal? MinimumOrderAmount { get; set; }

    public int? MaximumUses { get; set; }

    public int CurrentUses { get; set; }

    public bool? IsActive { get; set; }
}
