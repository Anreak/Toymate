using System;
using System.Collections.Generic;

namespace DAL.Models;

public partial class Sellerdetail
{
    public int Id { get; set; }

    public int SellerId { get; set; }

    public string SellerType { get; set; } = null!;

    public int BusinessAddressId { get; set; }

    public string CitizenIdNumber { get; set; } = null!;

    public string CitizenIdFrontUrl { get; set; } = null!;

    public string CitizenIdBackUrl { get; set; } = null!;

    public string? BusinessLicenseUrl { get; set; }

    public bool IsVerified { get; set; }

    public DateTime LastUpdatedAt { get; set; }

    public virtual Useraddress BusinessAddress { get; set; } = null!;

    public virtual Seller Seller { get; set; } = null!;
}
