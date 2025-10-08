namespace ToyMate.Web.Services
{
    internal record ApiProduct(
        int Id, string Name, decimal Price, int SoldItem, int CategoryId
    );

    internal record ApiImage(int Id, int ProductId, string ImageUrl, int? DisplayOrder);

    internal record ApiResponse<T>(int Result, string? Message, T? Data);

    internal record ApiCategory(int Id, string Name);
}
