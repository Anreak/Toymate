using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Dtos.SellerDtos.OutDto
{
    public class SellerCardOutDto
    {
        public uint SellerId { get; set; }
        public string ShopName { get; set; } = null!;
        public string? LogoUrl { get; set; }
        public uint? ProvinceId { get; set; }
        public string? ProvinceName { get; set; }

        public double AvgRating { get; set; }
        public int ReviewCount { get; set; }

        public int SoldQuantity { get; set; }
        public decimal Revenue { get; set; }
    }
}