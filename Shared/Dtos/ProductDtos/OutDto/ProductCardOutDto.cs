using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Dtos.ProductDtos.OutDto
{
    public class ProductCardOutDto
    {
        public uint Id { get; set; }
        public string Name { get; set; } = null!;
        public decimal Price { get; set; }
        public string? ThumbnailUrl { get; set; }     
        public double AvgRating { get; set; }          
        public int ReviewCount { get; set; }           
        public int SoldCount { get; set; }            
        public DateTime CreatedAt { get; set; }
        public uint CategoryId { get; set; }
    }
}