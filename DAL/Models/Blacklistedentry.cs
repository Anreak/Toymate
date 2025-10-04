using System;
using System.Collections.Generic;

namespace DAL.Models;

public partial class Blacklistedentry
{
    public uint Id { get; set; }

    public string EntryType { get; set; } = null!;

    public string Value { get; set; } = null!;

    public string? Reason { get; set; }

    public DateTime AddedAt { get; set; }
}
