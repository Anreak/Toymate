namespace ToyMate.Web.Models.Dtos
{
    public record CartItemDto(
        uint Id,
        uint ProductId,
        string Name,
        string? ImageUrl,
        int Quantity,
        decimal PriceAtTime);

    public record CartDto(
        uint Id,
        List<CartItemDto> Items,
        decimal Subtotal);
}
