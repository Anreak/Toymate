using System;
using System.Collections.Generic;

namespace DAL.Models;

public partial class Useraddress
{
    public int Id { get; set; }

    public Guid UserId { get; set; }

    public string AddressType { get; set; } = null!;

    public string AddressLine { get; set; } = null!;

    public int ProvinceId { get; set; }

    public int DistrictId { get; set; }

    public int WardId { get; set; }

    public string? RecipientName { get; set; }

    public string? RecipientPhoneNumber { get; set; }

    public bool IsDefault { get; set; }

    public virtual District District { get; set; } = null!;

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public virtual Province Province { get; set; } = null!;

    public virtual Sellerdetail? Sellerdetail { get; set; }

    public virtual User User { get; set; } = null!;

    public virtual Ward Ward { get; set; } = null!;
}
