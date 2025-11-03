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

        [JsonPropertyName("warning_message")]
        public string? WarningMessage { get; set; }
    }

    public class OrderResponseDto
    {
        [JsonPropertyName("partner_id")]
        public string PartnerId { get; set; } = string.Empty;

        [JsonPropertyName("label")]
        public string Label { get; set; } = string.Empty;

        // CHANGED: Use int/long for area
        [JsonPropertyName("area")]
        public int Area { get; set; }

        // CHANGED: Use long for fees
        [JsonPropertyName("fee")]
        public long Fee { get; set; }

        // CHANGED: Use long for fees
        [JsonPropertyName("insurance_fee")]
        public long InsuranceFee { get; set; }

        // CHANGED: Use long for Tracking ID (large number)
        [JsonPropertyName("tracking_id")]
        public long TrackingId { get; set; }

        [JsonPropertyName("estimated_pick_time")]
        public string EstimatedPickTime { get; set; } = string.Empty;

        [JsonPropertyName("estimated_deliver_time")]
        public string EstimatedDeliverTime { get; set; } = string.Empty;

        [JsonPropertyName("products")]
        public List<object> Products { get; set; } = new List<object>();

        [JsonPropertyName("status_id")]
        public int StatusId { get; set; }

        // --- New Properties ---

        [JsonPropertyName("sorting_code")]
        public string? SortingCode { get; set; }

        [JsonPropertyName("date_to_delay_pick")]
        public string? DateToDelayPick { get; set; }

        [JsonPropertyName("pick_work_shift")]
        public int PickWorkShift { get; set; }

        [JsonPropertyName("date_to_delay_deliver")]
        public string? DateToDelayDeliver { get; set; }

        [JsonPropertyName("deliver_work_shift")]
        public int DeliverWorkShift { get; set; }

        [JsonPropertyName("pkg_draft_id")]
        public long PkgDraftId { get; set; } // Changed to long

        [JsonPropertyName("package_id")]
        public string? PackageId { get; set; }

        // Use nullable string (string?) because the value is 'null' in the JSON
        [JsonPropertyName("cost_id")]
        public string? CostId { get; set; }

        // CHANGED: Use int for is_xfast
        [JsonPropertyName("is_xfast")]
        public int IsXfast { get; set; }
    }
}
