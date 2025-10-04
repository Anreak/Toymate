using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Dtos.RefundDtos
{
    public class RefundUpdateDto
    {
        [Required]
        public uint Id { get; set; }
        [Required]
        public int OrderId { get; set; }

        [Required]
        public Guid UserId { get; set; }

        [Required]
        public decimal Amount { get; set; }

        public string? Reason { get; set; }

        public string Status { get; set; } = null!;

        public DateTime? CompletionDate { get; set; }

        public string? RefundTransactionId { get; set; }

    }
}
