using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Dtos.OrderDtos
{
    public class OrderOutDto
    {
        public uint Id { get; set; }

        public Guid UserId { get; set; }

        public uint ShippingAddressId { get; set; }

        public DateTime OrderDate { get; set; }

        public string Status { get; set; } = null!;

        public decimal SubtotalAmount { get; set; }

        public decimal TotalShippingFee { get; set; }

        public decimal FinalAmount { get; set; }

        public string? DiscountCodeApplied { get; set; }

        public decimal? DiscountAmountApplied { get; set; }

        public string? ReasonForCancelation { get; set; }

        public List<uint> SellerOrdersId { get; set; } = new List<uint>();
    }
}
