using DAL.Models;
using Shared.Dtos;
using Shared.Dtos.ProductCollectionDtos.InDto;

namespace Services.Interfaces
{
    public interface IProductCollectionService
    {
        IQueryable<Productcollection> GetAllCollections();
        Task<BaseResponseDto> GetCollectionById(uint id);
        IQueryable<Productcollection> GetCollectionsBySellerId(int sellerId);
        Task<BaseResponseDto> InsertCollection(InsertProductCollectionInDto collection);
        Task<BaseResponseDto> UpdateCollection(UpdateProductCollectionInDto collection);
        Task<BaseResponseDto> DeleteCollection(uint id);
    }
}


