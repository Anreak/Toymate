using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Dtos.PayoutDtos
{
    public class PayoutUpdateDto
    {
        [Required]
        public uint Id { get; set; }
        [Required]
        public int SellerId { get; set; }

        [Required]
        public decimal Amount { get; set; }

        public string Status { get; set; } = null!;

        public DateTime? CompletionDate { get; set; }

        public string? TransactionId { get; set; }

    }
}
