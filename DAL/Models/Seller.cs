using System;
using System.Collections.Generic;

namespace DAL.Models;

public partial class Seller
{
    public uint Id { get; set; }

    public Guid UserId { get; set; }

    public string ShopName { get; set; } = null!;

    public string? Description { get; set; }

    public string ReceiptEmail { get; set; } = null!;

    public string? TaxNumber { get; set; }

    public string? PinHash { get; set; }

    public string? PinSalt { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<Orderitem> Orderitems { get; set; } = new List<Orderitem>();

    public virtual ICollection<Payout> Payouts { get; set; } = new List<Payout>();

    public virtual ICollection<Productcollection> Productcollections { get; set; } = new List<Productcollection>();

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();

    public virtual Sellerdetail? Sellerdetail { get; set; }

    public virtual Sellerfinancial? Sellerfinancial { get; set; }

    public virtual ICollection<Sellerorder> Sellerorders { get; set; } = new List<Sellerorder>();

    public virtual Sellertaxstatus? Sellertaxstatus { get; set; }

    public virtual ICollection<Taxreport> Taxreports { get; set; } = new List<Taxreport>();

    public virtual ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();

    public virtual User User { get; set; } = null!;
}
