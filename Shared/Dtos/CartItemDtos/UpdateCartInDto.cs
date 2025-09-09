namespace Shared.Dtos.CartItemDtos
{
    public class UpdateCartInDto
    {
        public int Id { get; set; }

        public int CartId { get; set; }

        public int ProductId { get; set; }

        public int Quantity { get; set; }

        public decimal PriceAtTime { get; set; }
    }
}
