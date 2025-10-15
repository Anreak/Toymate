using System;
using System.Collections.Generic;

namespace DAL.Models;

public partial class Sellerdetail
{
    public uint Id { get; set; }

    public uint SellerId { get; set; }

    public string SellerType { get; set; } = null!;

    public uint? BusinessAddressId { get; set; }

    public string? CitizenIdNumber { get; set; }

    public string? CitizenIdFrontUrl { get; set; }

    public string? CitizenIdBackUrl { get; set; }

    public string? BusinessLicenseUrl { get; set; }

    public string? BankCode { get; set; }

    public string? BankAccountNumber { get; set; }

    public uint? IsVerified { get; set; }

    public DateTime LastUpdatedAt { get; set; }

    public virtual Useraddress? BusinessAddress { get; set; }

    public virtual Seller Seller { get; set; } = null!;
}
