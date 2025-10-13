using Shared.Dtos.UserDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Dtos.SellerDtos
{
    public class DetailedSellerOutDto
    {
        public uint Id { get; set; }

        public Guid UserId { get; set; }

        public string ShopName { get; set; } = null!;

        public string? Description { get; set; }

        public string ReceiptEmail { get; set; } = null!;

        public DateTime CreatedAt { get; set; }

        public decimal CurrentBalance { get; set; }

        public decimal YtdRevenue { get; set; }

        public DateTime LastUpdated { get; set; }


        public string? BankCode { get; set; }
        public string? BankAccountNumber { get; set; }

        public uint IsVerified { get; set; }
        public UserAddressOutDto? BusinessAddress { get; set; }
    }
}
