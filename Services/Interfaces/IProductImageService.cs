using DAL.Models;
using Shared.Dtos.ProductImageDtos.InDto;

namespace Services.Interfaces
{
    public interface IProductImageService
    {
        IQueryable<Productimage> GetAllImages();
        Task<Productimage?> GetImageById(int id);
        IQueryable<Productimage> GetImagesByProductId(int productId);
        Task InsertImage(InsertProductImageInDto image);
        Task UpdateImage(UpdateProductImageInDto image);
        Task DeleteImage(int id);
    }
}


