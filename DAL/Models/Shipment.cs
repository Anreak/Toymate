using System;
using System.Collections.Generic;

namespace DAL.Models;

public partial class Shipment
{
    public uint Id { get; set; }

    public uint SellerOrderId { get; set; }

    public string Carrier { get; set; } = null!;

    public string TrackingCode { get; set; } = null!;

    public string Status { get; set; } = null!; 
    public string? PickDate { get; set; } 
    public string? ReceiveDate { get; set; } 
    public DateTime UpdatedAt { get; set; }

    public string? Notes { get; set; }

    public virtual Sellerorder SellerOrder { get; set; } = null!;
}
