using System.ComponentModel.DataAnnotations;

namespace Shared.Dtos.ShoppingcartDtos
{
    public class ShoppingCartOutDto
    {
        public uint ProductId { get; set; }
        public uint Quantity { get; set; }
        public decimal? Price { get; set; }
        public string? ProductName { get; set; }
        public string? ImageUrl { get; set; }
    }
}
