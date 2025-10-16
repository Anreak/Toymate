using DAL.Models;
using Shared.Dtos;
using Shared.Dtos.ShipmentDtos;

namespace Services.Interfaces
{
    public interface IShipmentService
    {
        IQueryable<ShipmentOutDto> GetAll();
        Task<BaseResponseDto> GetById(uint id);
    }
}
