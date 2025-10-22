using Shared.Dtos.UserDtos;

namespace Shared.Dtos.SellerDtos
{
    public class SellerByIdOutDto
    {
        public uint Id { get; set; }

        public Guid UserId { get; set; }

        public string ShopName { get; set; } = null!;

        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; }

        public uint IsVerified { get; set; }

        public string? BankCode { get; set; }

        public string? BankAccountNumber { get; set; }

        public string? CitizenIdNumber { get; set; }

        public UserAddressOutDto? BusinessAddress { get; set; }
    }
}
