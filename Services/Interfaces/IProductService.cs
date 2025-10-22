using DAL.Models;
using Shared.Dtos;
using Shared.Dtos.ProductDtos.InDto;
using Shared.Dtos.ProductDtos.OutDto;

namespace Services.Interfaces
{
    public interface IProductService
    {
        IQueryable<ProductViewOutDto> GetProducts(uint? categoryId, uint[]? collectionId);
        Task<BaseResponseDto> GetProductById(uint productId);
        //Task<BaseResponseDto> GetTopSellingProducts();
        Task<BaseResponseDto> UpdateProduct(UpdateProductInDto product,string sellerId);
        Task<BaseResponseDto> InsertProduct(InsertProductInDto product, string sellerId);
        Task<BaseResponseDto> DeleteProduct(uint productId, string sellerId);
    }
}
