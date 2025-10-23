namespace Shared.Dtos.ChatmessageDtos
{
    public class ChatMessageOutDto
    {
        public uint Id { get; set; }

        public string Message { get; set; } = null!;

        public DateTime SentAt { get; set; }
        public Guid SenderId { get; set; }
    }
}
