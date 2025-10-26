using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Models;

public partial class Useraddress
{
    public uint Id { get; set; }

    public Guid UserId { get; set; }

    public string AddressType { get; set; } = null!;

    public string AddressLineEncrypted { get; set; } = null!;

    [NotMapped]
    public string AddressLine
    {
        get => EncryptionHelper.Decrypt(AddressLineEncrypted);
        set => AddressLineEncrypted = EncryptionHelper.Encrypt(value);
    }


    public uint ProvinceId { get; set; }

    public uint DistrictId { get; set; }

    public uint WardId { get; set; }
    // Mapped database column (stores the CIPHERTEXT).
    public string? RecipientNameEncrypted { get; set; }

    [NotMapped]
    public string? RecipientName
    {
        get => RecipientNameEncrypted != null ? EncryptionHelper.Decrypt(RecipientNameEncrypted) : null;
        set => RecipientNameEncrypted = value != null ? EncryptionHelper.Encrypt(value) : null;
    }

    // Mapped database column (stores the CIPHERTEXT).
    public string? RecipientPhoneNumberEncrypted { get; set; }

    [NotMapped]
    public string? RecipientPhoneNumber
    {
        get => RecipientPhoneNumberEncrypted != null ? EncryptionHelper.Decrypt(RecipientPhoneNumberEncrypted) : null;
        set => RecipientPhoneNumberEncrypted = value != null ? EncryptionHelper.Encrypt(value) : null;
    }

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
