using DAL.Models;
using Shared.Dtos.ProductCollectionDtos.InDto;

namespace Services.Interfaces
{
    public interface IProductCollectionService
    {
        IQueryable<Productcollection> GetAllCollections();
        Task<Productcollection?> GetCollectionById(int id);
        IQueryable<Productcollection> GetCollectionsBySellerId(int sellerId);
        Task InsertCollection(InsertProductCollectionInDto collection);
        Task UpdateCollection(UpdateProductCollectionInDto collection);
        Task DeleteCollection(int id);
    }
}


