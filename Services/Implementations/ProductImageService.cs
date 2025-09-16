using DAL.Implementations;
using DAL.Models;
using Services.Interfaces;
using Services.Utils;
using Shared.Dtos.ProductImageDtos.InDto;

namespace Services.Implementations
{
    public class ProductImageService : IProductImageService
    {
        private readonly ProductimageDAO _imageDAO;

        public ProductImageService(ProductimageDAO imageDAO)
        {
            _imageDAO = imageDAO;
        }

        public IQueryable<Productimage> GetAllImages()
        {
            return _imageDAO.GetAllImages();
        }

        public async Task<Productimage?> GetImageById(int id)
        {
            return await _imageDAO.GetImageById(id);
        }

        public IQueryable<Productimage> GetImagesByProductId(int productId)
        {
            return _imageDAO.GetImagesByProductId(productId);
        }

        public async Task InsertImage(InsertProductImageInDto dto)
        {
            var entity = AutoMapperConfig.Mapper.Map<Productimage>(dto);
            await _imageDAO.InsertImage(entity);
        }

        public async Task UpdateImage(UpdateProductImageInDto dto)
        {
            var entity = AutoMapperConfig.Mapper.Map<Productimage>(dto);
            await _imageDAO.UpdateImage(entity);
        }

        public async Task DeleteImage(int id)
        {
            var entity = await _imageDAO.GetImageById(id);
            if (entity != null)
            {
                await _imageDAO.DeleteImage(entity);
            }
        }
    }
}


