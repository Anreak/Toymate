using DAL.Implementations;
using DAL.Models;
using Services.Interfaces;
using Services.Utils;
using Shared.Dtos.ProductCollectionDtos.InDto;

namespace Services.Implementations
{
    public class ProductCollectionService : IProductCollectionService
    {
        private readonly ProductcollectionDAO _collectionDAO;

        public ProductCollectionService(ProductcollectionDAO collectionDAO)
        {
            _collectionDAO = collectionDAO;
        }

        public IQueryable<Productcollection> GetAllCollections()
        {
            return _collectionDAO.GetAllCollections();
        }

        public async Task<Productcollection?> GetCollectionById(int id)
        {
            return await _collectionDAO.GetCollectionById(id);
        }

        public IQueryable<Productcollection> GetCollectionsBySellerId(int sellerId)
        {
            return _collectionDAO.GetCollectionsBySellerId(sellerId);
        }

        public async Task InsertCollection(InsertProductCollectionInDto dto)
        {
            var entity = AutoMapperConfig.Mapper.Map<Productcollection>(dto);
            await _collectionDAO.InsertCollection(entity);
        }

        public async Task UpdateCollection(UpdateProductCollectionInDto dto)
        {
            var entity = AutoMapperConfig.Mapper.Map<Productcollection>(dto);
            await _collectionDAO.UpdateCollection(entity);
        }

        public async Task DeleteCollection(int id)
        {
            var entity = await _collectionDAO.GetCollectionById(id);
            if (entity != null)
            {
                await _collectionDAO.DeleteCollection(entity);
            }
        }
    }
}


