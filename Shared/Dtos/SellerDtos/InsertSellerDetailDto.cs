namespace Shared.Dtos.SellerDtos
{
    public class InsertSellerDetailDto
    {

        public uint BusinessAddressId { get; set; }

        public string CitizenIdNumber { get; set; } = null!;

        public string CitizenIdFrontUrl { get; set; } = null!;

        public string CitizenIdBackUrl { get; set; } = null!;

        public string? BusinessLicenseUrl { get; set; }

    }
}
