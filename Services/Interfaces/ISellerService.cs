using Shared.Dtos;
using Shared.Dtos.SellerDtos;
using Shared.Dtos.UserDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Interfaces
{
    public interface ISellerService
    {
        public Task<BaseResponseDto> CreateNewShop(InsertSellerDto dto, string userId);
        public Task<BaseResponseDto> GetSeller(string sellerId);
        public Task<BaseResponseDto> GetSellerFinancial(string sellerId);
        public Task<BaseResponseDto> UpdateShopInformation(UpdateShopInformationDto dto,string userId);
        public BaseResponseDto GetAllProductsForSeller(string sellerId);
        public Task<BaseResponseDto> AddSellerAddress(UserAddressDto userAddressInDto);
    }
}
