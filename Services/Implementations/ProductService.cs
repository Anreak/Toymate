using DAL.Implementations;
using DAL.Models;
using Microsoft.EntityFrameworkCore;
using Services.Interfaces;
using Services.Utils;
using Shared.Constants;
using Shared.Dtos;
using Shared.Dtos.ProductDtos.InDto;

namespace Services.Implementations
{
    public class ProductService : IProductService
    {
        private readonly ProductDAO _productDAO;
        private readonly MarketplaceDbContext _dbContext;

        public ProductService(ProductDAO productDAO, MarketplaceDbContext dbContext)
        {
            _productDAO = productDAO;
            _dbContext = dbContext;
        }

        public IQueryable<Product> GetAllProducts()
        {
            return _productDAO.GetAllProducts();
        }

        public async Task<BaseResponseDto> GetProductById(int productId)
        {
            BaseResponseDto baseResponseDto = new BaseResponseDto();
            try
            {
                baseResponseDto.Data = await _productDAO.GetProductById(productId);
                baseResponseDto.Result = baseResponseDto.Data == null ? ResultValue.NoData : ResultValue.Success;
            }
            catch (Exception ex)
            {
                baseResponseDto.Result = ResultValue.Failed;
                baseResponseDto.Message = ex.Message;
            }
            return baseResponseDto;
        }

        public async Task<BaseResponseDto> UpdateProduct(UpdateProductInDto productDto)
        {
            BaseResponseDto baseResponseDto = new BaseResponseDto();
            var product = AutoMapperConfig.Mapper.Map<Product>(productDto);
            try
            {
                var existing = await _productDAO.GetProductById(product.Id);
                if (existing == null)
                {
                    baseResponseDto.Result = ResultValue.NoData;
                    baseResponseDto.Message = ErrorMessage.ItemNotFound;
                    return baseResponseDto;
                }
                if (!await ValidateForeignKeys(product, baseResponseDto)) return baseResponseDto;
                int affectedRow = await _productDAO.UpdateProduct(product);
                baseResponseDto.Result = affectedRow == 0 ? ResultValue.NoColumnChanged : ResultValue.Success;
            }
            catch (DbUpdateException ex)
            {
                baseResponseDto.Result = ResultValue.ModificationError;
                baseResponseDto.Message = ex.Message;
            }
            catch (Exception ex)
            {
                baseResponseDto.Result = ResultValue.Failed;
                baseResponseDto.Message = ex.Message;
            }
            return baseResponseDto;
        }

        public async Task<BaseResponseDto> InsertProduct(InsertProductInDto productDto)
        {
            BaseResponseDto baseResponseDto = new BaseResponseDto();
            var product = AutoMapperConfig.Mapper.Map<Product>(productDto);
            try
            {
                if (!await ValidateForeignKeys(product, baseResponseDto)) return baseResponseDto;
                int affectedRow = await _productDAO.InsertProduct(product);
                baseResponseDto.Result = affectedRow == 0 ? ResultValue.NoColumnChanged : ResultValue.Success;
            }
            catch (Exception ex)
            {
                baseResponseDto.Result = ResultValue.Failed;
                baseResponseDto.Message = ex.Message;
            }
            return baseResponseDto;
        }

        private async Task<bool> ValidateForeignKeys(Product product, BaseResponseDto baseResponseDto)
        {
            bool categoryExists = await _dbContext.Categories.AnyAsync(c => c.Id == product.CategoryId);
            bool sellerExists = await _dbContext.Sellers.AnyAsync(s => s.Id == product.SellerId);
            if (!(categoryExists && sellerExists))
            {
                baseResponseDto.Result = ResultValue.NoData;
                baseResponseDto.Message = ErrorMessage.ProductNotFound;
                return false;
            }
            return true;
        }

        public async Task<BaseResponseDto> DeleteProduct(int productId)
        {
            BaseResponseDto baseResponseDto = new BaseResponseDto();
            try
            {
                var product = await _productDAO.GetProductById(productId);
                if (product != null)
                {
                    int affectedRow = await _productDAO.DeleteProduct(product);
                    baseResponseDto.Result = affectedRow == 0 ? ResultValue.NoColumnChanged : ResultValue.Success;
                }
                else
                {
                    baseResponseDto.Result = ResultValue.NoData;
                    baseResponseDto.Message = ErrorMessage.ItemNotFound;
                }
            }
            catch (DbUpdateException ex)
            {
                baseResponseDto.Result = ResultValue.ModificationError;
                baseResponseDto.Message = ex.Message;
            }
            catch (Exception ex)
            {
                baseResponseDto.Result = ResultValue.Failed;
                baseResponseDto.Message = ex.Message;
            }
            return baseResponseDto;
        }
    }
}
