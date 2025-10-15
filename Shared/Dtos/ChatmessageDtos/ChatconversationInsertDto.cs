using System.ComponentModel.DataAnnotations;

namespace Shared.Dtos.ChatmessageDtos
{
    public class ChatconversationInsertDto: ChatmessageInsertDto
    {

        [Required]
        public Guid UserId { get; set; }
    }
}
