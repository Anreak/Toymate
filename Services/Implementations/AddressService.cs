using DAL.Implementations;
using DAL.Models;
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

        public static DeliveryTimeRangeDto CalculateDeliveryTime(
        Useraddress buyerAddress,
        Useraddress sellerAddress,        
        string shippingMethod = "Standard")
        {
            // 1. --- Thiết lập Thời gian Vận chuyển Cơ bản (Base Shipping Time) theo Tỉnh ---
            uint sellerProvinceId = sellerAddress.ProvinceId          ;
            uint buyerProvinceId   = buyerAddress.ProvinceId         ;
            uint sellerDistrictId   = sellerAddress.DistrictId        ;
            uint buyerDistrictId    = buyerAddress.DistrictId        ;
            uint buyerWardId = buyerAddress.WardId;
            int minShippingDays;
            int maxShippingDays;

            // **QUY TẮC GHTK GIẢ ĐỊNH (Không chính xác tuyệt đối, chỉ mô phỏng)**
            // - Nội thành: Cùng Quận/Huyện
            // - Nội tỉnh: Cùng Tỉnh, khác Quận/Huyện
            // - Liên vùng: Bắc -> Nam hoặc ngược lại (cần bảng tra cứu vùng miền thực tế)

            bool isSameDistrict = sellerDistrictId == buyerDistrictId;
            bool isSameProvince = sellerProvinceId == buyerProvinceId;

            if (isSameDistrict)
            {
                // Cùng Quận/Huyện (Nội thành/Nội tỉnh) - Nhanh nhất
                minShippingDays = 1;
                maxShippingDays = 2;
            }
            else if (isSameProvince)
            {
                // Cùng Tỉnh, khác Quận/Huyện (Nội tỉnh)
                minShippingDays = 1;
                maxShippingDays = 2;
            }
            else // Khác Tỉnh (Liên tỉnh/Liên vùng)
            {
                // Trong cùng vùng miền (Bắc-Bắc, Nam-Nam) - Giả định dựa vào ProvinceId gần nhau
                bool isNearbyRegion = Math.Abs((int)sellerProvinceId - (int)buyerProvinceId) <= 5;

                if (isNearbyRegion)
                {
                    minShippingDays = 2;
                    maxShippingDays = 3;
                }
                else // Xa (Bắc <-> Nam)
                {
                    minShippingDays = 3;
                    maxShippingDays = 5;
                }
            }

            // 2. --- Điều chỉnh theo Phương thức Vận chuyển (Shipping Method) ---

            // GHTK thường chỉ có Standard/Express (Nhanh). 
            // Vận tốc Express được giả định nhanh hơn Standard 1 ngày
            if (shippingMethod.Equals("Express", StringComparison.OrdinalIgnoreCase))
            {
                // Giảm 1 ngày cho cả min và max, nhưng không dưới 1 ngày
                minShippingDays = Math.Max(1, minShippingDays - 1);
                maxShippingDays = Math.Max(1, maxShippingDays - 1);
            }
            // Giữ nguyên logic Economical nếu bạn cần

            // 3. --- Điều chỉnh theo Vùng Sâu/Vùng Xa (Rural/Remote Area Surcharge) ---

            // **Giả định:** Cần một danh sách Ward/District Id được coi là vùng sâu/xa (ví dụ: các huyện đảo, xã miền núi).
            // Vì không có danh sách thực tế, ta sử dụng một hàm giả định:
            if (IsRemoteArea(buyerProvinceId, buyerDistrictId, buyerWardId))
            {
                // Thêm 1-2 ngày cho vùng sâu/vùng xa (quy tắc phổ biến của GHTK/các đơn vị VC)
                minShippingDays += 1;
                maxShippingDays += 2;
            }

            // 4. --- Tổng hợp thời gian (Shipping Time + Handling Time) ---

            int totalMinDays = SellerHandlingTimeDays + minShippingDays;
            int totalMaxDays = SellerHandlingTimeDays + maxShippingDays;

            // 5. --- Tính toán Ngày cụ thể (Loại trừ T7/CN) ---

            DateTime baseDate = DateTime.Today.AddDays(1); // Bắt đầu tính từ ngày mai

            // Hàm tính ngày làm việc (chỉ loại trừ T7/CN)
            DateTime estimatedStartDate = CalculateWorkingDate(baseDate, totalMinDays);
            DateTime estimatedEndDate = CalculateWorkingDate(baseDate, totalMaxDays);

            var result = new DeliveryTimeRangeDto
            {
                MinDays = totalMinDays,
                MaxDays = totalMaxDays,
                EstimatedStartReceiveDate = estimatedStartDate,
                EstimatedEndReceiveDate = estimatedEndDate
            };

            return result;
        }

        // --- HÀM HỖ TRỢ (Helper Functions) ---

        // Hàm giả định kiểm tra Vùng Sâu/Vùng Xa
        private static bool IsRemoteArea(uint provinceId, uint districtId, uint wardId)
        {
            // **Trong thực tế, bạn cần một bảng/cấu hình để lưu danh sách các ID này.**
            // Giả định: Các Ward Id lớn (thường là các vùng mới, vùng xa)
            // hoặc District Id cụ thể (ví dụ: Huyện đảo Côn Đảo, Trường Sa...)

            // Ví dụ: Giả sử Ward Id > 150000 là vùng xa (rất thô sơ, chỉ để minh hoạ)
            return wardId > 150000;
        }

        // Hàm tính toán ngày làm việc, loại trừ Thứ Bảy và Chủ Nhật
        private static DateTime CalculateWorkingDate(DateTime startDate, int workDaysToAdd)
        {
            DateTime resultDate = startDate;
            for (int i = 0; i < workDaysToAdd; i++)
            {
                resultDate = resultDate.AddDays(1);
                // Bỏ qua Thứ Bảy (Saturday) và Chủ Nhật (Sunday)
                while (resultDate.DayOfWeek == DayOfWeek.Saturday || resultDate.DayOfWeek == DayOfWeek.Sunday)
                {
                    resultDate = resultDate.AddDays(1);
                }
            }
            return resultDate;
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