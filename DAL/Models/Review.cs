using System;
using System.Collections.Generic;

namespace DAL.Models;

public partial class Review
{
    public uint Id { get; set; }

    public uint ProductId { get; set; }

    public Guid UserId { get; set; }

    public int Rating { get; set; }

    public string? Comment { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Product Product { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
