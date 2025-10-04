using System.ComponentModel.DataAnnotations;

namespace Shared.Dtos.ShoppingcartDtos
{
    public class CartitemUpdateDto
    {
        [Required]
        public uint Id { get; set; }

        [Required]
        public int Quantity { get; set; }
    }
}
