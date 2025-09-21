using DAL.Implementations;
using DAL.Models;
using Microsoft.EntityFrameworkCore;
using Services.Interfaces;
using Services.Utils;
using Shared.Constants;
using Shared.Dtos;
using Shared.Dtos.CartItemInDtos.InDto;

namespace Services.Implementations
{
    public class CartItemService : ICartItemService
    {
        private readonly CartitemDAO _cartitemDAO;

        public CartItemService(CartitemDAO cartitemDAO)
        {
            _cartitemDAO = cartitemDAO;
        }

        public IQueryable<Cartitem> GetAllCart()
        {
            return _cartitemDAO.GetAllCart();
        }

        public async Task<BaseResponseDto> GetCartById(int cartId)
        {
            BaseResponseDto baseResponseDto = new BaseResponseDto();
            try
            {
                baseResponseDto.Data = await _cartitemDAO.GetCartById(cartId);
                if (baseResponseDto.Data == null)
                {
                    baseResponseDto.Result = ResultValue.NoData;
                }
                else
                {
                    baseResponseDto.Result = ResultValue.Success;
                }
            }
            catch (Exception ex)
            {
                baseResponseDto.Result = ResultValue.Failed;
            }
            return baseResponseDto;
        }

        public async Task<BaseResponseDto> UpdateCart(UpdateCartInDto cartitemDto)
        {
            BaseResponseDto baseResponseDto = new BaseResponseDto();
            var cartitem = AutoMapperConfig.Mapper.Map<Cartitem>(cartitemDto);

            try
            {
                if(_cartitemDAO.GetCartById(cartitem.Id)== null)
                {
                    baseResponseDto.Result = ResultValue.NoData;
                    baseResponseDto.Message = ErrorMessage.ItemNotFound;
                }
                int affectedRow = await _cartitemDAO.UpdateCart(cartitem);
                if (affectedRow == 0)
                {
                    baseResponseDto.Result = ResultValue.NoColumnChanged;
                }
                else
                {
                    baseResponseDto.Result = ResultValue.Success;
                }
            }
            catch (DbUpdateException ex)
            {
                baseResponseDto.Result = ResultValue.ModificationError;
                baseResponseDto.Message = ErrorMessage.ServerError;
            }
            catch (Exception ex)
            {
                // Handle other general errors
                baseResponseDto.Result = ResultValue.Failed;
                baseResponseDto.Message = ErrorMessage.ServerError;
            }
            return baseResponseDto;
        }

        public async Task<BaseResponseDto> InsertCart(InsertCartInDto cartitemDto)
        {
            BaseResponseDto baseResponseDto = new BaseResponseDto();

            var cartitem = AutoMapperConfig.Mapper.Map<Cartitem>(cartitemDto);
            cartitem.AddedAt = DateTime.UtcNow;
            try
            {
                int affectedRow = await _cartitemDAO.InsertCart(cartitem);
                if (affectedRow == 0)
                {
                    baseResponseDto.Result = ResultValue.NoColumnChanged;
                }
                else
                {
                    baseResponseDto.Result = ResultValue.Success;
                }
            }
            catch (Exception ex)
            {
                // Handle other general errors
                baseResponseDto.Result = ResultValue.Failed;
                baseResponseDto.Message = ErrorMessage.ServerError;
            }
            return baseResponseDto;
        }

        public async Task<BaseResponseDto> DeleteCart(int cartId)
        {
            BaseResponseDto baseResponseDto = new BaseResponseDto();
            try
            {
                var cartitem = await _cartitemDAO.GetCartById(cartId);
                if (cartitem != null)
                {
                    int affectedRow = await _cartitemDAO.DeleteCart(cartitem); 
                    if (affectedRow == 0)
                    {
                        baseResponseDto.Result = ResultValue.NoColumnChanged;
                    }
                    else
                    {
                        baseResponseDto.Result = ResultValue.Success;
                    }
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
                // Handle other general errors
                baseResponseDto.Result = ResultValue.Failed;
                baseResponseDto.Message = ErrorMessage.ServerError;
            }
            return baseResponseDto;
        }
    }
}
