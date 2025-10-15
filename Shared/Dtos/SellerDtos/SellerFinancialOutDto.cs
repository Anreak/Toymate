using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Dtos.SellerDtos
{
    public class SellerFinancialOutDto
    {
        public decimal CurrentBalance { get; set; }

        public decimal YtdRevenue { get; set; }

        public DateTime LastUpdated { get; set; }
    }
}
