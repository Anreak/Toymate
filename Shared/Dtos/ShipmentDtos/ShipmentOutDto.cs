using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Dtos.ShipmentDtos
{
    public class ShipmentOutDto
    {
        public uint Id { get; set; }

        public uint SellerOrderId { get; set; }

        public string TrackingCode { get; set; } = null!;

        public string Status { get; set; } = null!;

        public DateTime UpdatedAt { get; set; }
    }
}
