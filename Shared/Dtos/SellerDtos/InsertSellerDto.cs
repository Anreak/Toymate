using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Dtos.SellerDtos
{
    public class InsertSellerDto
    {

        public string ShopName { get; set; } = null!;

        public string? Description { get; set; }

        public string ReceiptEmail { get; set; } = null!;

        public DateTime CreatedAt { get; set; }
    }
}
