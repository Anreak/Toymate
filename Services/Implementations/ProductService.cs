using CloudinaryDotNet;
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
        private readonly SellerDAO _sellerDAO;
        private readonly Cloudinary _cloudinary; // New field
        public ProductService(ProductDAO productDAO, SellerDAO sellerDAO, Cloudinary cloudinary)
        {
            _productDAO = productDAO;
            _sellerDAO = sellerDAO;
            _cloudinary = cloudinary;
        }

        private string GetCloudinaryImageUrl(string publicId)
        {
            if (string.IsNullOrWhiteSpace(publicId)) return string.Empty;

            // Use a transformation for optimal display in product listings (e.g., width 500)
            // You can customize the transformation as needed for different views.
            return _cloudinary.Api.UrlImgUp
                .Transform(new Transformation().Width(500).Crop("limit"))
                .BuildUrl(publicId);
        }

        public IQueryable<ProductViewOutDto> GetProducts(uint? categoryId, uint[]? collectionId)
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
            // Corrected filter logic assuming IsAvailable = true means it's available for listing
            prod = prod.Where(p => p.IsAvailable == true);

            // 1. SELECT THE DTO (keeping the ImageUrl as the Public ID for now)
            var resQuery = prod.Select(a => new ProductViewOutDto
            {
                CategoryId = a.CategoryId,
                CategoryName = a.Category.Name,
                Description = a.Description,
                Id = a.Id,
                Price = a.Price,
                Quantity = a.Quantity,
                Name = a.Name,
                SellerId = a.SellerId,
                SellerName = a.Seller.ShopName,
                SoldItem = a.SoldItem,
                IsAvailable = a.IsAvailable,
                Weight = a.Weight,
                Images = a.Productimages.Select(img => new ProductImagesOutDto
                {
                    Id = img.Id,
                    ImageUrl = img.ImageUrl, // This is still the Public ID
                    DisplayOrder = img.DisplayOrder
                }).ToList()
            });

            var productsList = resQuery.ToList();

            // 3. MAP THE PUBLIC IDs TO CLOUDINARY URLs
            foreach (var productDto in productsList)
            {
                foreach (var imageDto in productDto.Images)
                {
                    // Update the ImageUrl using the C# helper method
                    imageDto.ImageUrl = GetCloudinaryImageUrl(imageDto.ImageUrl);
                }
            }

            return productsList.AsQueryable();
        }

        public async Task<BaseResponseDto> GetProductById(uint productId)
        {
            BaseResponseDto baseResponseDto = new BaseResponseDto();
            try
            {
                // 1. Fetch the entity
                var a = await _productDAO.GetProductById(productId);

                if (a == null)
                {
                    baseResponseDto.Result = ResultValue.NoData;
                    return baseResponseDto;
                }

                // 2. Map to DTO and convert ImageUrl
                baseResponseDto.Data = new ProductViewOutDto
                {
                    CategoryId = a.CategoryId,
                    CategoryName = a.Category.Name,
                    Description = a.Description,
                    Id = a.Id,
                    Price = a.Price,
                    Quantity = a.Quantity,
                    Name = a.Name,
                    SellerId = a.SellerId,
                    SellerName = a.Seller.ShopName,
                    SoldItem = a.SoldItem,
                    Weight = a.Weight,
                    IsAvailable = a.IsAvailable,
                    Images = a.Productimages.Select(img => new ProductImagesOutDto
                    {
                        Id = img.Id,
                        ImageUrl = GetCloudinaryImageUrl(img.ImageUrl),
                        DisplayOrder = img.DisplayOrder
                    }).ToList()
                };

                baseResponseDto.Result = ResultValue.Success;
            }
            catch (Exception ex)
            {
                // Log the exception (ex)
                baseResponseDto.Result = ResultValue.Failed;
                baseResponseDto.Message = ErrorMessage.ServerError;
            }
            return baseResponseDto;
        }

        public async Task<BaseResponseDto> UpdateProduct(UpdateProductInDto productDto, string sellerId)
        {
            BaseResponseDto baseResponseDto = new BaseResponseDto();
            try
            {

                if (string.IsNullOrEmpty(sellerId) || !(uint.TryParse(sellerId, out uint id)))
                {
                    baseResponseDto.Result = ResultValue.Unauthorized;
                    baseResponseDto.Message = ErrorMessage.Unauthorized;
                    return baseResponseDto;
                }
                var product = await _productDAO.GetProductById(productDto.Id);
                if (product == null)
                {
                    baseResponseDto.Result = ResultValue.NoData;
                    baseResponseDto.Message = ErrorMessage.ItemNotFound;
                    return baseResponseDto;
                }
                var seller = await _sellerDAO.GetById(product.SellerId, true, false, true, true);
                if (seller == null)
                {
                    baseResponseDto.Result = ResultValue.Unauthorized;
                    baseResponseDto.Message = ErrorMessage.Unauthorized;
                    return baseResponseDto;
                }
                if (product.SellerId != id)
                {
                    baseResponseDto.Result = ResultValue.Unauthorized;
                    baseResponseDto.Message = ErrorMessage.Unauthorized;
                    return baseResponseDto;
                }
                AutoMapperConfig.Mapper.Map(productDto, product);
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

        public async Task<BaseResponseDto> InsertProduct(InsertProductInDto productDto, string sellerId)
        {
            BaseResponseDto baseResponseDto = new BaseResponseDto();
            try
            {
                if (string.IsNullOrEmpty(sellerId) || !(uint.TryParse(sellerId, out uint id)))
                {
                    baseResponseDto.Result = ResultValue.Unauthorized;
                    baseResponseDto.Message = ErrorMessage.Unauthorized;
                    return baseResponseDto;
                }
                if (productDto.SellerId != id)
                {
                    baseResponseDto.Result = ResultValue.Unauthorized;
                    baseResponseDto.Message = ErrorMessage.Unauthorized;
                    return baseResponseDto;
                }
                var seller = await _sellerDAO.GetById(productDto.SellerId, true, false, true, true);
                if (seller == null)
                {
                    baseResponseDto.Result = ResultValue.Unauthorized;
                    baseResponseDto.Message = ErrorMessage.Unauthorized;
                    return baseResponseDto;
                }
                if (seller.Sellerdetail == null || seller.Sellerdetail.IsVerified != SellerIsVerifiedState.Verified)
                {
                    baseResponseDto.Result = ResultValue.Unauthorized;
                    baseResponseDto.Message = ErrorMessage.Unauthorized;
                    return baseResponseDto;
                }
                if (seller.User == null || seller.User.IsBlacklisted)
                {
                    baseResponseDto.Result = ResultValue.Unauthorized;
                    baseResponseDto.Message = ErrorMessage.Unauthorized;
                    return baseResponseDto;
                }
                if (seller.Sellerdetail.BusinessAddress == null)
                {
                    baseResponseDto.Result = ResultValue.Unauthorized;
                    baseResponseDto.Message = "Please Add Address";
                    return baseResponseDto;
                }
                var product = AutoMapperConfig.Mapper.Map<Product>(productDto);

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



        public async Task<BaseResponseDto> DeleteProduct(uint productId, string sellerId)
        {
            BaseResponseDto baseResponseDto = new BaseResponseDto();
            try
            {
                if (string.IsNullOrEmpty(sellerId) || !(uint.TryParse(sellerId, out uint id)))
                {
                    baseResponseDto.Result = ResultValue.Unauthorized;
                    baseResponseDto.Message = ErrorMessage.Unauthorized;
                    return baseResponseDto;
                }
                var product = await _productDAO.GetProductById(productId);
                if (product == null)
                {
                    baseResponseDto.Result = ResultValue.NoData;
                    baseResponseDto.Message = ErrorMessage.ItemNotFound;
                    return baseResponseDto;
                }
                var seller = await _sellerDAO.GetById(product.SellerId, true, false, true, true);
                if (seller == null)
                {
                    baseResponseDto.Result = ResultValue.Unauthorized;
                    baseResponseDto.Message = ErrorMessage.Unauthorized;
                    return baseResponseDto;
                }
                if (product.SellerId != id)
                {
                    baseResponseDto.Result = ResultValue.Unauthorized;
                    baseResponseDto.Message = ErrorMessage.Unauthorized;
                    return baseResponseDto;
                }
                product.IsAvailable = false;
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
    }
}
