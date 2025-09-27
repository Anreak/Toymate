using DAL.Implementations;
using DAL.Models;
using Microsoft.EntityFrameworkCore;
using Services.Interfaces;
using Services.Utils;
using Shared.Constants;
using Shared.Dtos;
using Shared.Dtos.ProductDtos.InDto;
using Shared.Dtos.ProductDtos.OutDto;

namespace Services.Implementations
{
    public class ProductService : IProductService
    {
        private readonly ProductDAO _productDAO;

        public ProductService(ProductDAO productDAO)
        {
            _productDAO = productDAO;
        }

        public IQueryable<ProductViewOutDto> GetProducts(int? categoryId, int[]? collectionId)
        {
            IQueryable<Product> prod = _productDAO.GetProducts();
            if (categoryId != null) 
            {
                prod = prod.Where(a => a.CategoryId == categoryId);
            }
            if (collectionId != null && collectionId.Length > 0)
            {
                prod = prod.Where(p => p.Collections.Any(c => collectionId.Contains(c.Id)));
            }
            var res = prod.Select(a => new ProductViewOutDto
            {
                CategoryId = a.CategoryId,
                CategoryName = a.Category.Name,
                Description = a.Description,
                Id = a.Id,
                Price = a.Price,
                Quantity = a.Quantity,
                Name = a.Name,
                SellerId = a.SellerId,
                SellerName = a.Seller.ShopName
            });
            return res;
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
                baseResponseDto.Message = ErrorMessage.ServerError;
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
                int affectedRow = await _productDAO.UpdateProduct(product);
                baseResponseDto.Result = affectedRow == 0 ? ResultValue.NoColumnChanged : ResultValue.Success;
            }
            catch (DbUpdateException ex)
            {
                baseResponseDto.Result = ResultValue.ModificationError;
                baseResponseDto.Message = ErrorMessage.ServerError;
            }
            catch (Exception ex)
            {
                baseResponseDto.Result = ResultValue.Failed;
                baseResponseDto.Message = ErrorMessage.ServerError;
            }
            return baseResponseDto;
        }

        public async Task<BaseResponseDto> InsertProduct(InsertProductInDto productDto)
        {
            BaseResponseDto baseResponseDto = new BaseResponseDto();
            var product = AutoMapperConfig.Mapper.Map<Product>(productDto);
            try
            {
                int affectedRow = await _productDAO.InsertProduct(product);
                baseResponseDto.Result = affectedRow == 0 ? ResultValue.NoColumnChanged : ResultValue.Success;
            }
            catch (Exception ex)
            {
                baseResponseDto.Result = ResultValue.Failed;
                baseResponseDto.Message = ErrorMessage.ServerError;
            }
            return baseResponseDto;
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
                baseResponseDto.Message = ErrorMessage.ServerError;
            }
            catch (Exception ex)
            {
                baseResponseDto.Result = ResultValue.Failed;
                baseResponseDto.Message = ErrorMessage.ServerError;
            }
            return baseResponseDto;
        }
    }
}
