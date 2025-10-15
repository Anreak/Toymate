using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Shared.Dtos.ShipmentDtos
{
    public class GhtkOrderDto
    {
        public bool Success { get; set; }
        public OrderResponseDto? Order { get; set; }
        public string? Message { get; set; }
    }

    public class OrderResponseDto
    {
        [JsonPropertyName("partner_id")]
        public string PartnerId { get; set; }

        // This is the crucial GHTK tracking code (Mã vận đơn)
        [JsonPropertyName("label")]
        public string Label { get; set; }

        [JsonPropertyName("area")]
        public string Area { get; set; }

        // Use decimal or long for monetary values, even if they are strings in JSON
        [JsonPropertyName("fee")]
        public string Fee { get; set; }

        [JsonPropertyName("insurance_fee")]
        public string InsuranceFee { get; set; }

        // The tracking ID often mirrors the numeric part of the label
        [JsonPropertyName("tracking_id")]
        public long TrackingId { get; set; }

        [JsonPropertyName("estimated_pick_time")]
        public string EstimatedPickTime { get; set; }

        [JsonPropertyName("estimated_deliver_time")]
        public string EstimatedDeliverTime { get; set; }

        // Products list, even if empty, should be included
        // Assuming 'products' is a list of simple objects or strings
        [JsonPropertyName("products")]
        public List<object> Products { get; set; }
        // You can replace 'object' with a specific ProductResponseDto if products 
        // contain detailed information.

        [JsonPropertyName("status_id")]
        public int StatusId { get; set; }
    }
}
