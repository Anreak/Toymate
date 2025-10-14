using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Dtos.SupportticketDtos
{
    public class SupportTicketOutDto
    {
        public uint Id { get; set; }

        public Guid UserId { get; set; }

        public string UserName { get; set; }

        public string Subject { get; set; } = null!;

        public string Description { get; set; } = null!;

        public string Status { get; set; } = null!;

        public DateTime CreatedAt { get; set; }

        public DateTime? ClosedAt { get; set; }
    }
}
