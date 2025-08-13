using System;
using System.Collections.Generic;

namespace ToyMate.Models;

public partial class Useraddress
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public string AddressLine { get; set; } = null!;

    public string City { get; set; } = null!;

    public string? District { get; set; }

    public string? PhoneNumber { get; set; }

    public bool IsDefault { get; set; }

    public string AddressType { get; set; } = null!;

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public virtual User User { get; set; } = null!;
}
