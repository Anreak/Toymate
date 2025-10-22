using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Dtos.ProductDtos.OutDto
{
    public class ProductSellerOutDto
    {
        public uint Id { get; set; }

        public uint CategoryId { get; set; }

        public string? CategoryName { get; set; }

        public string Name { get; set; } = null!;

        public string? Description { get; set; }

        public decimal Price { get; set; }

        public uint SoldItem { get; set; }

        public uint Quantity { get; set; }

        public decimal Weight { get; set; }

        public DateTime CreatedAt { get; set; }

        public bool? IsAvailable { get; set; }

        public List<ProductImagesOutDto> Images { get; set; }
    }
}
