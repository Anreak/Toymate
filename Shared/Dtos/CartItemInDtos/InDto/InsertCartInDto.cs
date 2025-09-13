namespace Shared.Dtos.CartItemInDtos.InDto
{
    public class InsertCartInDto
    {
        public int CartId { get; set; }

        public int ProductId { get; set; }

        public int Quantity { get; set; }

        public decimal PriceAtTime { get; set; }
    }
}
