namespace Shared.Dtos.UserAddressDtos.InDto
{
    public class UpdateUserAddressInDto
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public string AddressLine { get; set; } = null!;

        public string City { get; set; } = null!;

        public string? District { get; set; }

        public string? PhoneNumber { get; set; }

        public bool IsDefault { get; set; }

        public string AddressType { get; set; } = null!;
    }
}


