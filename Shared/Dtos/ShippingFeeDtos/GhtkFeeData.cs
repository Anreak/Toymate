using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Shared.Dtos.ShippingFeeDtos
{
    public class GhtkFeeData
    {
        // The JSON property "name" will map to this property
        public string Name { get; set; } = string.Empty;

        // The JSON property "fee" will map to this property
        public int? Fee { get; set; }

        // The JSON property "insurance_fee" will map to this property
        [JsonPropertyName("insurance_fee")]
        public int InsuranceFee { get; set; }

        // The JSON property "include_vat" will map to this property
        [JsonPropertyName("include_vat")]
        public int IncludeVat { get; set; }

        // The JSON property "cost_id" will map to this property
        [JsonPropertyName("cost_id")]
        public int CostId { get; set; }

        // The JSON property "delivery_type" will map to this property
        [JsonPropertyName("delivery_type")]
        public string DeliveryType { get; set; } = string.Empty;

        // The JSON property "dt" will map to this property
        public string Dt { get; set; } = string.Empty;

        // The JSON property "extFees" (an array) will map to this property
        public List<object> ExtFees { get; set; } = new List<object>();

        // The JSON property "promotion_key" will map to this property
        [JsonPropertyName("promotion_key")]
        public string PromotionKey { get; set; } = string.Empty;

        // The JSON property "delivery" will map to this property
        public bool Delivery { get; set; }

        // The JSON property "ship_fee_only" will map to this property
        [JsonPropertyName("ship_fee_only")]
        public int ShipFeeOnly { get; set; }

        // The JSON property "distance" will map to this property
        public int Distance { get; set; }

        // The JSON property "options" will map to this OptionsDto class
        public OptionsDto Options { get; set; } = new OptionsDto();

        // **Handling the single letter property "a"**
        // It's generally a bad practice to use single-letter names in C#.
        // You can rename it and use JsonPropertyName to map it correctly.
        [JsonPropertyName("a")]
        public int SomeFlagA { get; set; }
    }

    public class OptionsDto
    {
        // The JSON property "shipMoney" will map to this property
        public int ShipMoney { get; set; }

        // The JSON property "shipMoneyText" will map to this property
        public string ShipMoneyText { get; set; } = string.Empty;

        // The JSON property "couponId" will map to this property
        public int CouponId { get; set; }

        // Other properties (left as string/int for simplicity, you can adjust as needed)
        public string Name { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string VatText { get; set; } = string.Empty;
        public string Desc { get; set; } = string.Empty;
        public string Coupon { get; set; } = string.Empty;
        public int MaxUses { get; set; }
        public int MaxDates { get; set; }
        public string MaxDateString { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string ActivatedDate { get; set; } = string.Empty;
        public string CouponTitle { get; set; } = string.Empty;
        public string Discount { get; set; } = string.Empty;
    }
}
