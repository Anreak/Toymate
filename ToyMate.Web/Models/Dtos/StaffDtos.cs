namespace ToyMate.Web.Models.Dtos
{
    public record TicketDto(
        uint Id,
        string Subject,
        string Status,
        DateTime CreatedAt);
}
