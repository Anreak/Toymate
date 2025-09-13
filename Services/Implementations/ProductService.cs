using DAL.Implementations;
using DAL.Models;
using Services.Interfaces;
using Services.Utils;
using Shared.Dtos.ProductDtos.InDto;

namespace Services.Implementations
{
    public class ProductService : IProductService
    {
        private readonly ProductDAO _productDAO;

        public ProductService(ProductDAO productDAO)
        {
            _productDAO = productDAO;
        }

        public IQueryable<Product> GetAllProducts()
        {
            return _productDAO.GetAllProducts();
        }

        public async Task<Product?> GetProductById(int productId)
        {
            return await _productDAO.GetProductById(productId);
        }

        public async Task UpdateProduct(UpdateProductInDto productDto)
        {
            var product = AutoMapperConfig.Mapper.Map<Product>(productDto);
            await _productDAO.UpdateProduct(product);
        }

        public async Task InsertProduct(InsertProductInDto productDto)
        {
            var product = AutoMapperConfig.Mapper.Map<Product>(productDto);
            await _productDAO.InsertProduct(product);
        }

        public async Task DeleteProduct(int productId)
        {
            var product = await _productDAO.GetProductById(productId);
            if (product != null)
            {
                await _productDAO.DeleteProduct(product);
            }
        }
    }
}
