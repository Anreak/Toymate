using DAL.Models;
using Shared.Dtos.OrderDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Interfaces
{
    public interface IGhtkShippingService
    {
        Task<decimal> CalculateShippingFeeAsync(
            Useraddress shippingAddress,
            IEnumerable<OrderItemsDto> orderItems,
            decimal subtotalAmount);
    }
}
