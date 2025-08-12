using System;
using System.Collections.Generic;

namespace ToyMate.Models;

public partial class Shoppingcart
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime LastUpdated { get; set; }

    public virtual ICollection<Cartitem> Cartitems { get; set; } = new List<Cartitem>();

    public virtual User User { get; set; } = null!;
}
