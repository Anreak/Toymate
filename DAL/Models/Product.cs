using System;
using System.Collections.Generic;

namespace DAL.Models;

public partial class Product
{
    public uint Id { get; set; }

    public uint SellerId { get; set; }

    public uint CategoryId { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public decimal Weight { get; set; }

    public decimal Price { get; set; }

    public uint SoldItem { get; set; }

    public uint Quantity { get; set; }

    public DateTime CreatedAt { get; set; }

    public bool? IsAvailable { get; set; }

    public bool IsBanned { get; set; }

    public virtual ICollection<Cartitem> Cartitems { get; set; } = new List<Cartitem>();

    public virtual Category Category { get; set; } = null!;

    public virtual ICollection<Orderitem> Orderitems { get; set; } = new List<Orderitem>();

    public virtual ICollection<Productimage> Productimages { get; set; } = new List<Productimage>();

    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();

    public virtual Seller Seller { get; set; } = null!;

    public virtual ICollection<Productcollection> Collections { get; set; } = new List<Productcollection>();
}
