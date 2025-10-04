namespace Shared.Dtos.UserDtos
{
    public class UserAddressUpdateDto
    {
        public uint Id { get; set; }
        public Guid UserId { get; set; }

        public string AddressLine { get; set; } = null!;

        public uint ProvinceId { get; set; }

        public uint DistrictId { get; set; }

        public uint WardId { get; set; }

        public string? RecipientName { get; set; }

        public string? RecipientPhoneNumber { get; set; }

        public bool IsDefault { get; set; }
    }
}
