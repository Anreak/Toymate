namespace Shared.Dtos.UserDtos
{
    public class UserAddressOutDto
    {
        public uint AddressId { get; set; }
        public string AddressLine { get; set; } = null!;

        public uint ProvinceId { get; set; }
        public string ProvinceName { get; set; } = null!;

        public uint DistrictId { get; set; }

        public string DistrictName { get; set; } = null!;

        public uint WardId { get; set; }
        public string WardName { get; set; } = null!;

        public string? RecipientName { get; set; }

        public string? RecipientPhoneNumber { get; set; }

        public bool IsDefault { get; set; }
    }
}
