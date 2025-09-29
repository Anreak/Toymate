using System.ComponentModel.DataAnnotations;

namespace Shared.Dtos.InternalbankdepositDtos
{
    public class InternalbankdepositInsertDto
    {
        [Required]
        public Guid DepositedById { get; set; }

        [Required]
        public decimal Amount { get; set; }

        public string? BankReference { get; set; }

    }
}
