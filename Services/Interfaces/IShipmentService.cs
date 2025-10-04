using DAL.Models;
using Shared.Dtos;

namespace Services.Interfaces
{
    public interface IShipmentService
    {
        IQueryable<Shipment> GetAll();
        Task<BaseResponseDto> GetById(uint id);
        Task<BaseResponseDto> Insert(Shipment entity);
        Task<BaseResponseDto> Update(Shipment entity);
        Task<BaseResponseDto> Delete(uint id);
    }
}
