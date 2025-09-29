using System.ComponentModel.DataAnnotations;

namespace Shared.Dtos.ChatmessageDtos
{
    public class ChatconversationInsertDto: ChatmessageInsertDto
    {
        [Required]
        public Guid User1Id { get; set; }

        [Required]
        public Guid User2Id { get; set; }
    }
}
