namespace Shared.Dtos.ReviewDtos.OutDto
{
    public class ReviewViewOutDto
    {
        public uint Id { get; set; }
        public uint ProductId { get; set; }
        public Guid UserId { get; set; }      
        public String UserName { get; set; }      
        public int Rating { get; set; }
        public string? Comment { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
