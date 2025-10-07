using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Dtos.ShoppingcartDtos
{
    public class ShoppingcartUpdateDto
    {

        [Required]
        public List<CartItemUpdateDto> CartItems { get; set; }

    }


    public class CartItemUpdateDto
    {
        [Required]
        public int Id { get; set; }
        [Required]
        public uint ProductId { get; set; }
        [Required]
        public uint Quantity { get; set; }
    }
}
