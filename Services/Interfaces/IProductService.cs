using DAL.Models;
using Shared.Dtos;
using Shared.Dtos.ProductDtos.InDto;
using Shared.Dtos.ProductDtos.OutDto;

namespace Services.Interfaces
{
    public interface IProductService
    {
        IQueryable<ProductViewOutDto> GetProducts(uint? categoryId, uint[]? collectionId, List<string> Roles, uint? SellerId = null);
        Task<BaseResponseDto> GetProductById(uint productId, List<string> Roles);
        //Task<BaseResponseDto> GetTopSellingProducts();
        Task<BaseResponseDto> UpdateProduct(UpdateProductInDto product,string sellerId, List<string> Role);
        Task<BaseResponseDto> InsertProduct(InsertProductInDto product, string sellerId);
        Task<BaseResponseDto> DeleteProduct(uint productId, string sellerId, List<string> Role);
    }
}
