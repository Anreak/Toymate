using DAL.Models;
using Shared.Dtos;
using Shared.Dtos.ProductDtos.InDto;
using Shared.Dtos.ProductDtos.OutDto;

namespace Services.Interfaces
{
    public interface IProductService
    {
        IQueryable<ProductViewOutDto> GetProducts(int? categoryId, int[]? collectionId);
        Task<BaseResponseDto> GetProductById(int productId);
        Task<BaseResponseDto> UpdateProduct(UpdateProductInDto product);
        Task<BaseResponseDto> InsertProduct(InsertProductInDto product);
        Task<BaseResponseDto> DeleteProduct(int productId);
    }
}
