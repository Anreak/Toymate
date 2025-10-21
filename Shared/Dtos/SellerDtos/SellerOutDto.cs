using Shared.Dtos.UserDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Dtos.SellerDtos
{
    public class SellerOutDto
    {
        public uint Id { get; set; }

        public Guid UserId { get; set; }

        public string ShopName { get; set; } = null!;

        public string? Description { get; set; }

        public string ReceiptEmail { get; set; } = null!;
        public DateTime CreatedAt { get; set; }


        public uint IsVerified { get; set; }

    }
}
