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

        public ShoppingcartService(ShoppingcartDAO dao, CartitemDAO cartDao)
        {
            _dao = dao;
            _cartDao = cartDao;
        }

        public IQueryable<Shoppingcart> GetAll()
        {
            return _dao.GetAll();
        }

        public async Task<BaseResponseDto> GetById(int id)
        {
            var response = new BaseResponseDto();
            response.Data = await _dao.GetById(id);
            response.Result = response.Data == null ? ResultValue.NoData : ResultValue.Success;
            return response;
        }

        public async Task<BaseResponseDto> Insert(ShoppingcartInsertDto entity)
        {
            var response = new BaseResponseDto();
            var newE = new Shoppingcart
            {
                UserId = entity.UserId,
                CreatedAt = DateTime.UtcNow,
                LastUpdated = DateTime.UtcNow
            };

            try
            {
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

        public async Task<BaseResponseDto> Update(ShoppingcartUpdateDto entity)
        {

            BaseResponseDto baseResponseDto = new BaseResponseDto();
            var product = AutoMapperConfig.Mapper.Map<Shoppingcart>(entity);
            try
            {
                var existing = await _dao.GetById(product.Id);
                if (existing == null)
                {
                    baseResponseDto.Result = ResultValue.NoData;
                    baseResponseDto.Message = ErrorMessage.ItemNotFound;
                    return baseResponseDto;
                }
                int affectedRow = await _dao.Update(product);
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

        public async Task<BaseResponseDto> Delete(int id)
        {
            var response = new BaseResponseDto();
            var entity = await _dao.GetById(id);
            if (entity == null)
            {
                response.Result = ResultValue.NoData;
                return response;
            }
            response.Result = await _dao.Delete(entity) > 0 ? ResultValue.Success : ResultValue.NoColumnChanged;
            return response;
        }
    }
}
