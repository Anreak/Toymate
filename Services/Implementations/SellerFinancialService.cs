using DAL.Implementations;
using DAL.Models;
using Services.Interfaces;
using Services.Utils;
using Shared.Dtos.SellerFinancialDtos.InDto;

namespace Services.Implementations
{
    public class SellerFinancialService : ISellerFinancialService
    {
        private readonly SellerfinancialDAO _sfDAO;

        public SellerFinancialService(SellerfinancialDAO sfDAO)
        {
            _sfDAO = sfDAO;
        }

        public IQueryable<Sellerfinancial> GetAllSellerFinancials()
        {
            return _sfDAO.GetAllSellerFinancials();
        }

        public async Task<Sellerfinancial?> GetById(int id)
        {
            return await _sfDAO.GetById(id);
        }

        public async Task<Sellerfinancial?> GetBySellerId(int sellerId)
        {
            return await _sfDAO.GetBySellerId(sellerId);
        }

        public async Task Insert(InsertSellerFinancialInDto dto)
        {
            var entity = AutoMapperConfig.Mapper.Map<Sellerfinancial>(dto);
            await _sfDAO.Insert(entity);
        }

        public async Task Update(UpdateSellerFinancialInDto dto)
        {
            var entity = AutoMapperConfig.Mapper.Map<Sellerfinancial>(dto);
            await _sfDAO.Update(entity);
        }

        public async Task Delete(int id)
        {
            var entity = await _sfDAO.GetById(id);
            if (entity != null)
            {
                await _sfDAO.Delete(entity);
            }
        }
    }
}


