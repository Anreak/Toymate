using DAL.Implementations;
using DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Services.Interfaces;
using Shared.Dtos.OrderDtos;
using Shared.Dtos.ShipmentDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using Microsoft.Extensions.Configuration;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Diagnostics.Contracts;
using System.Net;
using System.Reflection.Metadata;

namespace Services.Implementations
{
    public class GhtkShippingService : IGhtkShippingService
    {
        private readonly HttpClient _httpClient;
        private readonly ProductDAO _productContext;
        private readonly UseraddressDAO _addressContext;
        private readonly SellerdetailDAO _sellerContext;

        private const string BaseUrl = "https://services.giaohangtietkiem.vn";
        private string ApiToken = "2UOc89FSnjjEkwYiACSSIJKnvOfVz0sosj5MB9f"; // Lấy từ tài khoản GHTK
        private string PartnerCode = "S23008121"; // Mã đối tác


        public GhtkShippingService(HttpClient httpClient, ProductDAO context, UseraddressDAO addressContext, SellerdetailDAO sellerDAO, IConfiguration config)
        {
            _httpClient = httpClient;
            _productContext = context;

            ApiToken = config["GHTKSecret:ApiToken"];
            PartnerCode = config["GHTKSecret:PartnerCode"];
            // Thiết lập header cố định
            _httpClient.DefaultRequestHeaders.Add("Token", ApiToken);
            _httpClient.DefaultRequestHeaders.Add("X-Client-Source", PartnerCode);
            _httpClient.BaseAddress = new Uri(BaseUrl);
            _addressContext = addressContext;
            _sellerContext = sellerDAO;
        }
        public async Task<GhtkOrderDto> CreateGhtkOrderAsync(
            string sellerOrderId, // The internal ID of your order (Maps to "order.id")
            string customerName, // Maps to "order.name"
            string customerPhone, // Maps to "order.tel"
            uint shippingAddressId,
            IEnumerable<OrderItemsDto> orderItems,
            decimal totalOrderValue)
        {
            var productIds = orderItems.Select(i => i.ProductId).ToList();
            var products = await _productContext.GetProducts()
                .Where(p => productIds.Contains(p.Id))
                .ToListAsync();

            if (!products.Any()) throw new Exception("Không tìm thấy thông tin sản phẩm để tính cân nặng.");

            var sellerId = products.First().SellerId;
            int totalWeight = 0;
            foreach (var item in orderItems)
            {
                var product = products.FirstOrDefault(p => p.Id == item.ProductId);
                if (product != null) totalWeight += (int)(product.Weight * item.Quantity);
            }
            if (totalWeight < 100) totalWeight = 100;

            var sellerAddress = await GetSellerPickupAddress(sellerId);
            if (sellerAddress == null) throw new Exception($"Không tìm thấy địa chỉ kinh doanh của Seller ID: {sellerId}.");

            var fullRecipientAddress = await _addressContext.GetById(shippingAddressId);
            if (fullRecipientAddress?.Province == null || fullRecipientAddress.District == null || fullRecipientAddress.Ward == null)
                throw new Exception("Thông tin địa chỉ người nhận không đầy đủ.");

            var ghtkProducts = orderItems.Select(item =>
            {
                var product = products.First(p => p.Id == item.ProductId);
                return new
                {
                    name = product.Name,
                    weight = product.Weight,
                    quantity = item.Quantity,
                    product_code = item.ProductId
                };
            }).ToList();

            var requestBody = new
            {
                // Must match the "products" array key
                products = ghtkProducts,

                // Must match the "order" object key
                order = new
                {
                    id = sellerOrderId,
                    pick_name = sellerAddress.RecipientName ?? "ToyMate",
                    pick_address = sellerAddress.AddressLine,
                    pick_province = sellerAddress.Province.Name,
                    pick_district = sellerAddress.District.Name,
                    pick_ward = sellerAddress.Ward.Name,
                    pick_tel = sellerAddress.RecipientPhoneNumber, // Sender phone

                    name = customerName, // Recipient name
                    address = fullRecipientAddress.AddressLine,
                    province = fullRecipientAddress.Province.Name,
                    district = fullRecipientAddress.District.Name,
                    ward = fullRecipientAddress.Ward.Name,
                    tel = customerPhone,

                    hamlet = "Khác",

                    value = (int)(totalOrderValue / 100) * 95,

                    is_freeship = 0, // 0 = Recipient pays ship, 1 = Shop pays ship
                    pick_money = (int)totalOrderValue, // CoD amount
                    transport = "road",
                    pick_option = "cod"

                }
            };

            var requestUri = "/services/shipment/order"; // Assuming base URL/ver=1.5 is configured in HttpClient
            var content = JsonContent.Create(requestBody);

            var response = await _httpClient.PostAsync(requestUri, content);

            if (response.IsSuccessStatusCode)
            {
                // Assuming GhtkCreateOrderResponse has properties like Success, Order.Label, Message
                var result = await response.Content.ReadFromJsonAsync<GhtkOrderDto>();

                if (result?.Success == true)
                {
                    return result;
                }
                else
                {
                    var errorDetails = result?.Message ?? await response.Content.ReadAsStringAsync();
                    throw new Exception($"Lỗi GHTK tạo đơn: {errorDetails}");
                }
            }
            else
            {
                var result = await response.Content.ReadFromJsonAsync<GhtkOrderErrorDto>();
                var ret = new GhtkOrderDto
                {
                    Message = result.Message,
                    Success = result.Success,
                };
                return ret;
            }
        }
        public async Task<decimal> CalculateShippingFeeAsync(
            Useraddress shippingAddress,
            IEnumerable<OrderItemsDto> orderItems,
            decimal subtotalAmount)
        {
            // 1. TÍNH TOÁN TỔNG CÂN NẶNG ĐƠN HÀNG (Gram) & XÁC ĐỊNH SELLER
            var productIds = orderItems.Select(i => i.ProductId).ToList();
            var products = await _productContext.GetProducts()
                .Where(p => productIds.Contains(p.Id))
                .ToListAsync();

            if (!products.Any())
            {
                throw new Exception("Không tìm thấy thông tin sản phẩm để tính cân nặng.");
            }

            // Lấy SellerId của sản phẩm đầu tiên (Giả định đơn hàng 1 Seller)
            var sellerId = products.First().SellerId;

            int totalWeight = 0;
            foreach (var item in orderItems)
            {
                var product = products.FirstOrDefault(p => p.Id == item.ProductId);
                if (product != null)
                {
                    // LƯU Ý: Phải đảm bảo Product.Weight là Gram hoặc chuyển đổi sang Gram (Weight*1000 nếu là Kg)
                    totalWeight += (int)(product.Weight * item.Quantity);
                }
            }
            if (totalWeight < 100) totalWeight = 100; // GHTK yêu cầu trọng lượng tối thiểu 100g


            // 2. LẤY THÔNG TIN ĐỊA CHỈ LẤY HÀNG (PICKUP ADDRESS)
            var sellerAddress = await GetSellerPickupAddress(sellerId);
            if (sellerAddress == null)
            {
                throw new Exception($"Không tìm thấy địa chỉ kinh doanh của Seller ID: {sellerId}.");
            }

            var fullRecipientAddress = await _addressContext.GetById(shippingAddress.Id);

            if (fullRecipientAddress?.Province == null || fullRecipientAddress.District == null || fullRecipientAddress.Ward == null)
            {
                throw new Exception("Thông tin địa chỉ người nhận không đầy đủ.");
            }

            var parameters = new Dictionary<string, string>
            {
                {"pick_province", sellerAddress.Province.Name},
                {"pick_district", sellerAddress.District.Name},
                {"pick_ward", sellerAddress.Ward.Name},
                {"address", fullRecipientAddress.AddressLine},
                {"province", fullRecipientAddress.Province.Name},
                {"district", fullRecipientAddress.District.Name},
                {"ward", fullRecipientAddress.Ward.Name},
                
                // Cân nặng và giá trị
                {"weight", totalWeight.ToString()},
                {"value", ((int)subtotalAmount).ToString()},
            };

            var query = string.Join("&", parameters.Select(
                p => $"{p.Key}={Uri.EscapeDataString(p.Value)}"
            ));

            var requestUri = $"/services/shipment/fee?{query}";

            // 5. GỌI API VÀ PHÂN TÍCH KẾT QUẢ
            var response = await _httpClient.GetAsync(requestUri);

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<GhtkFeeResponse>();

                if (result?.Success == true && result.Fee?.Fee.HasValue == true)
                {
                    // Trả về phí vận chuyển dưới dạng decimal
                    return result.Fee.Fee.Value;
                }
                else
                {
                    throw new Exception($"Lỗi GHTK: {result?.Message ?? "Không xác định. Kiểm tra lại thông tin địa chỉ."}");
                }
            }
            else
            {
                var errorBody = await response.Content.ReadAsStringAsync();
                throw new HttpRequestException($"Lỗi HTTP gọi GHTK: {(int)response.StatusCode}. Chi tiết: {errorBody}");
            }
        }

        public async Task<GhtkCancelResponse> CancelShipmentAsync(string trackingOrder)
        {
            var requestUri = $"/services/shipment/cancel/{Uri.EscapeDataString(trackingOrder)}";

            var response = await _httpClient.GetAsync(requestUri);

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<GhtkCancelResponse>();

                return result;
            }
            else
            {
                var errorBody = await response.Content.ReadAsStringAsync();
                throw new HttpRequestException($"Lỗi HTTP gọi GHTK (Huỷ đơn): {(int)response.StatusCode}. Chi tiết: {errorBody}");
            }
        }

        /// <summary>
        /// Truy vấn địa chỉ kinh doanh của người bán
        /// </summary>
        private async Task<Useraddress?> GetSellerPickupAddress(uint sellerId)
        {
            // Tìm SellerDetail
            var sellerDetail = await _sellerContext.GetBySellerId(sellerId);
            if (sellerDetail == null) return null;

            // Load thông tin địa chỉ đầy đủ (Province, District, Ward)
            if (sellerDetail.BusinessAddressId != null)
            {
                var businessAddress = await _addressContext.GetById(sellerDetail.BusinessAddressId ?? 0);

                return businessAddress;
            }
            return null;
        }
    }
}