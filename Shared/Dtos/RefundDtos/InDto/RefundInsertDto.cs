using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Dtos.RefundDtos
{
    public class RefundInsertDto
    {
        [Required]
        public uint OrderId { get; set; }

        [Required]
        public Guid UserId { get; set; }

        [Required]
        public decimal Amount { get; set; }

        public string? Reason { get; set; }
    }
}
