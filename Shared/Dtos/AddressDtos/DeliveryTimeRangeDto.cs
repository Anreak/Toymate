using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Dtos.AddressDtos
{
    public class DeliveryTimeRangeDto
    {
        public int MinDays { get; set; }
        public int MaxDays { get; set; }

        public DateTime EstimatedStartReceiveDate { get; set; }

        public DateTime EstimatedEndReceiveDate { get; set; }
    }
}
