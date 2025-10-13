using System.ComponentModel.DataAnnotations;

namespace Shared.Dtos.TransactionDtos
{
    public class TransactionUpdateDto
    {
        [Required]
        public uint Id { get; set; }
        [Required]
        public int SellerOrdersId { get; set; }
        [Required]
        public int SellerId { get; set; }
        [Required]
        public string TransactionType { get; set; } = null!;
        [Required]
        public decimal Amount { get; set; }

        public decimal PlatformFee { get; set; }

        public decimal TaxAmount { get; set; }

        public decimal NetSellerAmount { get; set; }

        public string? PaymentGatewayRef { get; set; }

    }
}
