using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Dtos.ShippingFeeDtos
{
    public class GhtkFeeResponse
    {
        public bool Success { get; set; }
        public GhtkFeeData? Fee { get; set; }
        public string? Message { get; set; } 
    }
}
