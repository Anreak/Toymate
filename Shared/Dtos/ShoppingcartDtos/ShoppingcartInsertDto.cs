using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Dtos.ShoppingcartDtos
{
    public class ShoppingcartInsertDto
    {
        [Required]
        public Guid UserId { get; set; }

        [Required]
        public List<CartItemDto> CartItems { get; set; }

    }
    public class CartItemDto
    {
        [Required]
        public int ProductId { get; set; }
        [Required]
        public int Quantity { get; set; }
    }
}
