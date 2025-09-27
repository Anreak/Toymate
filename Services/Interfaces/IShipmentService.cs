using DAL.Models;
using Shared.Dtos;

namespace Services.Interfaces
{
    public interface IShipmentService
    {
        IQueryable<Shipment> GetAll();
        Task<BaseResponseDto> GetById(int id);
        Task<BaseResponseDto> Insert(Shipment entity);
        Task<BaseResponseDto> Update(Shipment entity);
        Task<BaseResponseDto> Delete(int id);
    }
}
