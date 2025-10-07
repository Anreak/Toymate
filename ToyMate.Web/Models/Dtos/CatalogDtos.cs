namespace ToyMate.Web.Models.Dtos
{
    public record CategoryDto(uint Id, string Name);

    public record ProductCardDto(
        uint Id,
        string Name,
        decimal Price,
        string? FirstImageUrl,
        string SellerShop,
        double AvgRating,
        int SoldItem,
        uint CategoryId
    );

    public record ProductDetailsDto(
        uint Id,
        string Name,
        string Description,
        decimal Price,
        string SellerShop,
        uint SellerId,
        uint CategoryId,
        List<string> Images,
        double AvgRating,
        int ReviewsCount
    );
}
