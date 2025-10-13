using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Shared.Dtos.ShipmentDtos
{
    public class GhtkFeeData
    {
        public string Name { get; set; } = string.Empty;

        public int? Fee { get; set; }

        [JsonPropertyName("insurance_fee")]
        public int InsuranceFee { get; set; }

        [JsonPropertyName("include_vat")]
        public int IncludeVat { get; set; }

        [JsonPropertyName("cost_id")]
        public int CostId { get; set; }

        [JsonPropertyName("delivery_type")]
        public string DeliveryType { get; set; } = string.Empty;

        public string Dt { get; set; } = string.Empty;

        public List<object> ExtFees { get; set; } = new List<object>();

        [JsonPropertyName("promotion_key")]
        public string PromotionKey { get; set; } = string.Empty;

        public bool Delivery { get; set; }

        [JsonPropertyName("ship_fee_only")]
        public int ShipFeeOnly { get; set; }

        public int Distance { get; set; }

        public OptionsDto Options { get; set; } = new OptionsDto();

        [JsonPropertyName("a")]
        public int SomeFlagA { get; set; }
    }

    public class OptionsDto
    {
        public int ShipMoney { get; set; }
        public string ShipMoneyText { get; set; } = string.Empty;
        public int CouponId { get; set; }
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
