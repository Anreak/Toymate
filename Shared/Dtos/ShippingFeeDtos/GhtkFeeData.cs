using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Dtos.ShippingFeeDtos
{
    public class GhtkFeeData
    {
        public decimal? Name { get; set; } // Tên dịch vụ
        public int? Fee { get; set; } // Phí vận chuyển
        public int? InsuranceFee { get; set; } // Phí bảo hiểm
        public int? PickFee { get; set; } // Phí lấy hàng (thường là 0)
        public string? DeliveryTime { get; set; }
    }
}
