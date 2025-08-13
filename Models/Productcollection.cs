using System;
using System.Collections.Generic;

namespace ToyMate.Models;

public partial class Productcollection
{
    public int Id { get; set; }

    public int SellerId { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Seller Seller { get; set; } = null!;

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
