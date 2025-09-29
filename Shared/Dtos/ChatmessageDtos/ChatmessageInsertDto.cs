using System.ComponentModel.DataAnnotations;

namespace Shared.Dtos.ChatmessageDtos
{
    public class ChatmessageInsertDto
    {

        [Required]
        public int ConversationId { get; set; }

        [Required]
        public Guid SenderId { get; set; }

        [Required]
        public string Message { get; set; } = null!;

    }
}
