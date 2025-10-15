using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Dtos.ChatmessageDtos
{
    public class ChatconversatiOutDto
    {
        public uint Id { get; set; }

        public Guid User1Id { get; set; }

        public Guid User2Id { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime LastUpdated { get; set; }
    }
}
