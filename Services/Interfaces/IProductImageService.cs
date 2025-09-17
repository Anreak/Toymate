using DAL.Models;
using Shared.Dtos;
using Shared.Dtos.ProductImageDtos.InDto;

namespace Services.Interfaces
{
    public interface IProductImageService
    {
        IQueryable<Productimage> GetAllImages();
        Task<BaseResponseDto> GetImageById(int id);
        IQueryable<Productimage> GetImagesByProductId(int productId);
        Task<BaseResponseDto> InsertImage(InsertProductImageInDto image);
        Task<BaseResponseDto> UpdateImage(UpdateProductImageInDto image);
        Task<BaseResponseDto> DeleteImage(int id);
    }
}


