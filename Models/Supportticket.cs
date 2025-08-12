using System;
using System.Collections.Generic;

namespace ToyMate.Models;

public partial class Supportticket
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public string Subject { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string Status { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public DateTime? ClosedAt { get; set; }

    public virtual User User { get; set; } = null!;
}
