using CloudinaryDotNet;
using DAL.Implementations;
using DAL.Models;
using Microsoft.EntityFrameworkCore;
using Services.Interfaces;
using Services.Utils;
using Shared.Constants;
using Shared.Dtos;
using Shared.Dtos.ShoppingcartDtos;

namespace Services.Implementations
{
    public class ShoppingcartService : IShoppingcartService
    {
        private readonly ShoppingcartDAO _dao;
        private readonly CartitemDAO _cartDao;

        private readonly Cloudinary _cloudinary;

        public ShoppingcartService(ShoppingcartDAO dao, CartitemDAO cartDao, Cloudinary cloudinary)
        {
            _dao = dao;
            _cartDao = cartDao;
            _cloudinary = cloudinary;
        }

        public async Task<BaseResponseDto> GetByUserId(Guid sellerId)
        {
            var response = new BaseResponseDto();
            var item = await _dao.GetByUserId(sellerId, true, true);
            if (item == null)
            {
                response.Result = ResultValue.NoData;
                return response;
            }
            var cartItems = item.Cartitems;
            if (cartItems.Count == 0){

                response.Result = ResultValue.NoData;
                return response;
            }
            var resData = cartItems.Select(x=>
                new ShoppingCartOutDto
                {
                    ProductId = x.ProductId,
                    Quantity = x.Quantity,
                    Price = x.Product.Price,
                    ProductName = x.Product.Name,   
                    ImageUrl = x.Product.Productimages.Count >0 ? x.Product.Productimages.First().ImageUrl : null
                }).ToList();
            foreach (var productDto in resData)
            {
                productDto.ImageUrl = ImageUrlHelper.GetCloudinaryImageUrl(_cloudinary, productDto.ImageUrl);
            }
            response.Data = resData;

            response.Result = response.Data == null ? ResultValue.NoData : ResultValue.Success;
            return response;
        }

        public async Task<BaseResponseDto> Insert(ShoppingcartInsertDto entity, Guid UserId)
        {
            var response = new BaseResponseDto();

            try
            {
                if(await _dao.GetByUserId(UserId) != null)
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "User already has a shopping cart.";
                    return response;
                }
                var newE = new Shoppingcart
                {
                    UserId = UserId,
                    CreatedAt = DateTime.UtcNow,
                    LastUpdated = DateTime.UtcNow
                };
                int affectedRow = await _dao.Insert(newE);
                response.Result = affectedRow == 0 ? ResultValue.NoColumnChanged : ResultValue.Success;
                if (response.Result == ResultValue.Success && entity.CartItems != null && entity.CartItems.Count > 0)
                {
                    foreach (var item in entity.CartItems)
                    {
                        var cartItem = new Cartitem
                        {
                            CartId = newE.Id,
                            ProductId = item.ProductId,
                            Quantity = item.Quantity,
                            AddedAt = DateTime.UtcNow
                        };
                        await _cartDao.InsertCart(cartItem);
                    }
                }
            }
            catch (Exception ex)
            {
                response.Result = ResultValue.Failed;
                response.Message = ErrorMessage.ServerError;
            }
            return response;
        }

        public async Task<BaseResponseDto> Update(ShoppingcartUpdateDto entity, Guid userId)
        {
            var response = new BaseResponseDto();
            try
            {
                var existingCart = await _dao.GetByUserId(userId);
                if (existingCart == null)
                {
                    response.Result = ResultValue.NoData;
                    response.Message = ErrorMessage.ItemNotFound;
                    return response;
                }

                // Update cart's LastUpdated timestamp
                existingCart.LastUpdated = DateTime.UtcNow;
                int affectedRow = await _dao.Update(existingCart);

                // Get existing cart items
                var existingItems = _cartDao.GetAllCart().Where(x => x.CartId == existingCart.Id).ToList();

                // Map for quick lookup
                var existingItemsDict = existingItems.ToDictionary(x => x.ProductId);

                // Track productIds in DTO for removal detection
                var dtoProductIds = entity.CartItems?.Select(ci => ci.ProductId).ToHashSet() ?? new HashSet<uint>();

                // Update or add items
                if (entity.CartItems != null && entity.CartItems.Count > 0)
                {
                    foreach (var item in entity.CartItems)
                    {
                        if (existingItemsDict.TryGetValue(item.ProductId, out var existingItem))
                        {
                            // Update quantity if changed
                            if (existingItem.Quantity != item.Quantity)
                            {
                                existingItem.Quantity = item.Quantity;
                                existingItem.AddedAt = DateTime.UtcNow;
                                await _cartDao.UpdateCart(existingItem);
                            }
                        }
                        else
                        {
                            // Add new item
                            var cartItem = new Cartitem
                            {
                                CartId = existingCart.Id,
                                ProductId = item.ProductId,
                                Quantity = item.Quantity,
                                AddedAt = DateTime.UtcNow
                            };
                            await _cartDao.InsertCart(cartItem);
                        }
                    }
                }

                // Remove items not in DTO
                foreach (var existingItem in existingItems)
                {
                    if (!dtoProductIds.Contains(existingItem.ProductId))
                    {
                        await _cartDao.DeleteCart(existingItem);
                    }
                }

                response.Result = affectedRow == 0 ? ResultValue.NoColumnChanged : ResultValue.Success;
            }
            catch (DbUpdateException)
            {
                response.Result = ResultValue.ModificationError;
                response.Message = ErrorMessage.ServerError;
            }
            catch (Exception)
            {
                response.Result = ResultValue.Failed;
                response.Message = ErrorMessage.ServerError;
            }
            return response;
        }

        public async Task<BaseResponseDto> Delete(Guid guid)
        {
            var response = new BaseResponseDto();
            var entity = await _dao.GetByUserId(guid);
            if (entity == null)
            {
                response.Result = ResultValue.NoData;
                return response;
            }
            var list = _cartDao.GetAllCart().Where(x => x.CartId == entity.Id);
            response.Result = await _dao.Clear(list.ToList()) > 0 ? ResultValue.Success : ResultValue.NoColumnChanged;
            return response;
        }
    }
}
