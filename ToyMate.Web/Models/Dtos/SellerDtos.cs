namespace ToyMate.Web.Models.Dtos
{
    public record SellerProductDto(
        uint Id,
        string Name,
        decimal Price,
        bool IsAvailable,
        int SoldItem);

    public record SellerBalanceDto(
        decimal CurrentBalance,
        decimal YtdRevenue);

    public record PayoutReq(decimal Amount);
}
