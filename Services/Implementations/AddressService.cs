using DAL.Implementations;
using Microsoft.EntityFrameworkCore;
using Services.Interfaces;
using Shared.Dtos.AddressDtos;

namespace Services.Implementations
{
    public class AddressService(
        ProvinceDAO provinceDAO,
        DistrictDAO districtDAO,
        WardDAO wardDAO) : IAddressService
    {
        private readonly ProvinceDAO _provinceDAO = provinceDAO;
        private readonly DistrictDAO _districtDAO = districtDAO;
        private readonly WardDAO _wardDAO = wardDAO;

        public async Task<List<AddressOutDto>> GetProvinces()
        {
            var provinces = _provinceDAO.GetAll().AsNoTracking();
            return await provinces
                .Select(p => new AddressOutDto
                {
                    Id = p.Id,
                    Name = p.Name
                })
                .ToListAsync();
        }

        // Thời gian xử lý đơn hàng MẶC ĐỊNH của Seller (VD: 1 ngày)
        private const int SellerHandlingTimeDays = 1;

        public static DeliveryTimeRangeDto CalculateDeliveryTime(uint sellerProvinceId, uint buyerProvinceId, string shippingMethod = "Standard")
        {
            // --- 1. Xác định thời gian vận chuyển (Shipping Time) dựa trên giả định khoảng cách ---

            // Thiết lập mặc định cho vận chuyển Standard
            int minShippingDays = 2;
            int maxShippingDays = 5;

            // **Giả định:** Khoảng cách được xác định bằng cách so sánh 2 ProvinceId.
            // (Trong thực tế, bạn cần một bảng/API để tra cứu khoảng cách/vùng miền)
            bool isSameProvince = sellerProvinceId == buyerProvinceId;
            bool isNearbyRegion = Math.Abs((int)sellerProvinceId - (int)buyerProvinceId) <= 5; // Giả định gần nhau

            if (isSameProvince)
            {
                // Cùng tỉnh
                minShippingDays = 1;
                maxShippingDays = 2;
            }
            else if (isNearbyRegion)
            {
                // Tỉnh lân cận (miền Bắc <-> miền Bắc, miền Nam <-> miền Nam)
                minShippingDays = 2;
                maxShippingDays = 3;
            }
            else // Xa (Bắc <-> Nam)
            {
                minShippingDays = 3;
                maxShippingDays = 5;
            }

            // --- 2. Điều chỉnh theo Phương thức Vận chuyển (Shipping Method) ---

            // Giả định: Express sẽ nhanh hơn Standard
            if (shippingMethod.Equals("Express", StringComparison.OrdinalIgnoreCase))
            {
                minShippingDays = Math.Max(1, minShippingDays - 1); // Giảm đi 1 ngày
                maxShippingDays = Math.Max(2, maxShippingDays - 2); // Giảm đi 2 ngày
            }
            else if (shippingMethod.Equals("Economical", StringComparison.OrdinalIgnoreCase))
            {
                // Giả định: Economical sẽ chậm hơn Standard
                minShippingDays = Math.Max(3, minShippingDays + 1); // Tăng thêm 1 ngày
                maxShippingDays = Math.Max(6, maxShippingDays + 2); // Tăng thêm 2 ngày
            }

            // --- 3. Tổng hợp thời gian (Shipping Time + Handling Time) ---

            int totalMinDays = SellerHandlingTimeDays + minShippingDays;
            int totalMaxDays = SellerHandlingTimeDays + maxShippingDays;

            // --- 4. Tính toán ngày cụ thể ---

            // Bắt đầu tính từ ngày mai (Giả sử đơn hàng được xác nhận hôm nay)
            DateTime baseDate = DateTime.Today.AddDays(1);

            // Cần xử lý các ngày nghỉ (Thực tế nên có hàm loại trừ Ngày lễ, T7/CN)
            // Ví dụ đơn giản: Chỉ cộng số ngày
            DateTime estimatedStartDate = baseDate.AddDays(totalMinDays - 1);
            DateTime estimatedEndDate = baseDate.AddDays(totalMaxDays - 1);

            // Bỏ qua logic phức tạp về T7/CN ở đây để giữ tính đơn giản.

            var result = new DeliveryTimeRangeDto
            {
                MinDays = totalMinDays,
                MaxDays = totalMaxDays,
                EstimatedStartReceiveDate = estimatedStartDate,
                EstimatedEndReceiveDate = estimatedEndDate
            };

            return result;
        }

        public async Task<List<AddressOutDto>> GetDistricts(uint provinceId)
        {
            var districts = await _districtDAO.GetDistrictsByProvinceIdAsync(provinceId) ?? [];
            return districts
                .Select(d => new AddressOutDto
                {
                    Id = d.Id,
                    Name = d.Name
                })
                .ToList();
        }

        public async Task<List<AddressOutDto>> GetWards(uint districtId)
        {
            var wards = await _wardDAO.GetWardsByDistrictIdAsync(districtId) ?? [];
            return wards
                .Select(w => new AddressOutDto
                {
                    Id = w.Id,
                    Name = w.Name
                })
                .ToList();
        }
    }
}