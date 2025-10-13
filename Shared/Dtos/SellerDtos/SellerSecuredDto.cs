using System.ComponentModel.DataAnnotations;

namespace Shared.Dtos.SellerDtos
{
    public class SellerSecuredDto
    {
        [Required]
        public string? BankCode { get; set; }
        [Required]
        public string? BankAccountNumber { get; set; }
        [Required]
        public string? CitizenIdNumber { get; set; }
        [Required]
        public string Password { get; set; } = null!;
    }
}
