using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Models;

public partial class User
{
    public Guid Id { get; set; }

    public string UserName { get; set; } = null!;

    public string EmailEncrypted { get; set; } = null!;

    // 2. Public property used by the application for plaintext access (retains original name 'Email').
    [NotMapped]
    public string Email
    {
        // Decrypt when retrieving from the database
        get => EncryptionHelper.Decrypt(EmailEncrypted);
        // Encrypt when setting the value before saving
        set => EmailEncrypted = EncryptionHelper.Encrypt(value);
    }

    public string PasswordHash { get; set; } = null!;

    public string? PasswordSalt { get; set; }

    public string? PhoneNumberEncrypted { get; set; }

    [NotMapped]
    public string? PhoneNumber
    {
        get => PhoneNumberEncrypted != null ? EncryptionHelper.Decrypt(PhoneNumberEncrypted) : null;
        set => PhoneNumberEncrypted = value != null ? EncryptionHelper.Encrypt(value) : null;
    }

    public DateTime CreatedAt { get; set; }

    public DateTime? LastLogin { get; set; }

    public bool? IsActive { get; set; }

    public bool IsBlacklisted { get; set; }

    public virtual ICollection<Chatconversation> ChatconversationUser1s { get; set; } = new List<Chatconversation>();

    public virtual ICollection<Chatconversation> ChatconversationUser2s { get; set; } = new List<Chatconversation>();

    public virtual ICollection<Chatmessage> Chatmessages { get; set; } = new List<Chatmessage>();

    public virtual ICollection<Customerpayment> Customerpayments { get; set; } = new List<Customerpayment>();

    public virtual ICollection<Internalbankdeposit> Internalbankdeposits { get; set; } = new List<Internalbankdeposit>();

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public virtual ICollection<Refund> Refunds { get; set; } = new List<Refund>();

    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();

    public virtual Seller? Seller { get; set; }

    public virtual Shoppingcart? Shoppingcart { get; set; }

    public virtual ICollection<Supportticket> Supporttickets { get; set; } = new List<Supportticket>();

    public virtual ICollection<Useraddress> Useraddresses { get; set; } = new List<Useraddress>();

    public virtual ICollection<Verificationtoken> Verificationtokens { get; set; } = new List<Verificationtoken>();

    public virtual ICollection<Role> Roles { get; set; } = new List<Role>();
}
