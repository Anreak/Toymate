using System;
using System.Collections.Generic;

namespace DAL.Models;

public partial class Productimage
{
    public uint Id { get; set; }

    public uint ProductId { get; set; }

    public string ImageUrl { get; set; } = null!;

    public uint DisplayOrder { get; set; }

    public virtual Product Product { get; set; } = null!;
}
