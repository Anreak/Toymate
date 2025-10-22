using System.ComponentModel.DataAnnotations;

namespace Shared.Dtos.ChatmessageDtos
{
    public class ChatmessageInsertDto
    {
        public Guid UserId { get; set; }

        [Required]
        public string Message { get; set; } = null!;

    }
}
