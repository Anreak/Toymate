using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Models;

public partial class Sellerdetail
{
    public uint Id { get; set; }

    public uint SellerId { get; set; }

    public string SellerType { get; set; } = null!;

    public uint? BusinessAddressId { get; set; }

    public string? CitizenIdFrontUrl { get; set; }

    public string? CitizenIdBackUrl { get; set; }

    public string? BusinessLicenseUrl { get; set; }

    public string? CitizenIdNumberEncrypted { get; set; }

    [NotMapped]
    public string? CitizenIdNumber
    {
        get => CitizenIdNumberEncrypted != null ? EncryptionHelper.Decrypt(CitizenIdNumberEncrypted) : null;
        set => CitizenIdNumberEncrypted = value != null ? EncryptionHelper.Encrypt(value) : null;
    }

    // Mapped database column (stores the CIPHERTEXT).
    public string? BankCodeEncrypted { get; set; }

    [NotMapped]
    public string? BankCode
    {
        get => BankCodeEncrypted != null ? EncryptionHelper.Decrypt(BankCodeEncrypted) : null;
        set => BankCodeEncrypted = value != null ? EncryptionHelper.Encrypt(value) : null;
    }

    // Mapped database column (stores the CIPHERTEXT).
    public string? BankAccountNumberEncrypted { get; set; }

    [NotMapped]
    public string? BankAccountNumber
    {
        get => BankAccountNumberEncrypted != null ? EncryptionHelper.Decrypt(BankAccountNumberEncrypted) : null;
        set => BankAccountNumberEncrypted = value != null ? EncryptionHelper.Encrypt(value) : null;
    }
    public uint? IsVerified { get; set; }

    public DateTime LastUpdatedAt { get; set; }

    public virtual Useraddress? BusinessAddress { get; set; }

    public virtual Seller Seller { get; set; } = null!;
}
