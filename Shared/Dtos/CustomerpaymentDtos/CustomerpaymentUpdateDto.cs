using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Dtos.CustomerpaymentDtos
{
    //TODO Not clear BR
    public class CustomerpaymentUpdateDto
    {
        public uint Id { get; set; }

        public Guid UserId { get; set; }

        public int OrderId { get; set; }

        public string PaymentMethod { get; set; } = null!;

        public decimal Amount { get; set; }

        public string Status { get; set; } = null!;

        public string? TransactionReference { get; set; }
    }
}
