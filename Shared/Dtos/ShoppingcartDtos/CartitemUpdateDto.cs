using System.ComponentModel.DataAnnotations;

namespace Shared.Dtos.ShoppingcartDtos
{
    public class CartitemUpdateDto
    {
        [Required]
        public int Id { get; set; }

        [Required]
        public int Quantity { get; set; }
    }
}
