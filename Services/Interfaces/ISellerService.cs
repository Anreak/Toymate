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
        public Task<BaseResponseDto> AlterInformationBank(SellerSecuredDto dto, string sellerId);
        public Task<BaseResponseDto> GetDetailedSeller(string sellerId);
        public Task<BaseResponseDto> GetSellerVerifiedRequest(string sellerId);
        public Task<BaseResponseDto> VerifySeller(string sellerId, uint state);
        public BaseResponseDto GetAllSellers(int pageNumber, int pageSize,bool getPendingVerified = false);
        public Task<BaseResponseDto> CreateNewShop(InsertSellerDto dto, string userId);
        public Task<BaseResponseDto> GetSeller(uint sellerId);
        public Task<BaseResponseDto> GetSellerFinancial(string userId);
        public Task<BaseResponseDto> UpdateShopInformation(UpdateShopInformationDto dto,string userId);
        public Task<BaseResponseDto> GetAllProductsForSeller(string sellerId);
        public Task<BaseResponseDto> AddSellerAddress(UserAddressDto userAddressInDto);
        public Task<BaseResponseDto> AddUserID(
            Stream fileStream,
            string fileName,
            string contentType,
            bool front,
            string sellerId);
        public Task<BaseResponseDto> SellerRequestVerified(string sellerId);
        public Task<BaseResponseDto> UpdateSellerAddress(UserAddressDto userAddressInDto);
    }
}
