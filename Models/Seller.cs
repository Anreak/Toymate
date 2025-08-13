using System;
using System.Collections.Generic;

namespace ToyMate.Models;

public partial class Seller
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public string ShopName { get; set; } = null!;

    public string? Description { get; set; }

    public string? TaxNumber { get; set; }

    public bool IsVerified { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<Orderitem> Orderitems { get; set; } = new List<Orderitem>();

    public virtual ICollection<Productcollection> Productcollections { get; set; } = new List<Productcollection>();

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();

    public virtual User User { get; set; } = null!;
}
