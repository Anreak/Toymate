namespace ToyMate.Web.Models.Dtos
{
    // Đổi tên để không đụng AddressDto cũ
    public record UserAddressDto(
        uint Id,
        string AddressLine,
        string Province,
        string District,
        string Ward,
        string? RecipientName,
        string? RecipientPhoneNumber,
        bool IsDefault
    );

    public class UserAddressForm
    {
        public uint? Id { get; set; }             // null khi tạo mới
        public string AddressLine { get; set; } = "";
        public string Province { get; set; } = "";
        public string District { get; set; } = "";
        public string Ward { get; set; } = "";
        public string? RecipientName { get; set; }
        public string? RecipientPhoneNumber { get; set; }
        public bool IsDefault { get; set; }
    }
}
