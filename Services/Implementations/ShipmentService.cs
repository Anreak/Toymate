using DAL.Implementations;
using DAL.Models;
using Services.Interfaces;
using Shared.Constants;
using Shared.Dtos;
using Shared.Dtos.ShipmentDtos;

namespace Services.Implementations
{
    public class ShipmentService : IShipmentService
    {
        private readonly ShipmentDAO _dao;

        public ShipmentService(ShipmentDAO dao)
        {
            _dao = dao;
        }

        public IQueryable<ShipmentOutDto> GetAll()
        {
            return _dao.GetAll().Select(a=>new ShipmentOutDto
            {
                Id = a.Id,
                SellerOrderId = a.SellerOrderId,
                Status = a.Status,
                TrackingCode = a.TrackingCode,
                UpdatedAt = a.UpdatedAt
            });
        }

        public async Task<BaseResponseDto> GetById(uint id)
        {
            var response = new BaseResponseDto();
            var temp = await _dao.GetById(id);
            response.Data = new ShipmentOutDto
            {
                Id = temp.Id,
                SellerOrderId = temp.SellerOrderId,
                Status = temp.Status,
                TrackingCode = temp.TrackingCode,
                UpdatedAt = temp.UpdatedAt
            };
            response.Result = response.Data == null ? ResultValue.NoData : ResultValue.Success;
            return response;
        }

    }
}
