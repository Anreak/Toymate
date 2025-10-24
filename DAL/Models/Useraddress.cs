using System;
using System.Collections.Generic;

namespace DAL.Models;

public partial class Useraddress
{
    public uint Id { get; set; }

    public Guid UserId { get; set; }

    public string AddressType { get; set; } = null!;

    public string AddressLine { get; set; } = null!;

    public uint ProvinceId { get; set; }

    public uint DistrictId { get; set; }

    public uint WardId { get; set; }

    public string? RecipientName { get; set; }

    public string? RecipientPhoneNumber { get; set; }

    public bool IsDefault { get; set; }

    public bool? Status { get; set; }

    public string? PickDate { get; set; }

    public string? ReceiveDate { get; set; }

    public virtual District District { get; set; } = null!;

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public virtual Province Province { get; set; } = null!;

    public virtual Sellerdetail? Sellerdetail { get; set; }

    public virtual User User { get; set; } = null!;

    public virtual Ward Ward { get; set; } = null!;
}
