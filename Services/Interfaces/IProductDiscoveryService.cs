using Shared.Dtos;
using Shared.Dtos.CategoryDtos.OutDto;
using Shared.Dtos.ProductDtos.OutDto;
using Shared.Dtos.SearchDtos;

namespace Services.Interfaces
{
    public interface IProductDiscoveryService
    {
        Task<IEnumerable<BestProductOutDto>> GetTopSellingProductsAsync(
            int take = 10, int days = 30, string metric = "quantity");

        Task<IEnumerable<ProductCardOutDto>> GetNewArrivalsAsync(int take = 10);

        Task<IEnumerable<BestCategoryOutDto>> GetBestSellingCategoriesAsync(
            int take = 10, int days = 30, string metric = "quantity");

        Task<UnifiedSearchOutDto> SearchAsync(UnifiedSearchQueryInDto query);
    }
}
