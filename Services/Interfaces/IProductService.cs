using DAL.Models;
using Shared.Dtos;
using Shared.Dtos.ProductDtos.InDto;

namespace Services.Interfaces
{
    public interface IProductService
    {
        IQueryable<Product> GetAllProducts();
        Task<BaseResponseDto> GetProductById(int productId);
        Task<BaseResponseDto> UpdateProduct(UpdateProductInDto product);
        Task<BaseResponseDto> InsertProduct(InsertProductInDto product);
        Task<BaseResponseDto> DeleteProduct(int productId);
    }
}
