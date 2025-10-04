using System;
using System.Collections.Generic;

namespace DAL.Models;

public partial class Verificationtoken
{
    public uint Id { get; set; }

    public Guid UserId { get; set; }

    public string Token { get; set; } = null!;

    public string TokenType { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public DateTime ExpiresAt { get; set; }

    public bool IsUsed { get; set; }

    public virtual User User { get; set; } = null!;
}
