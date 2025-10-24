using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Dtos.CategoryDtos.OutDto
{
    public class BestCategoryOutDto
    {
        public uint CategoryId { get; set; }
        public string CategoryName { get; set; } = null!;
        public int SoldQuantity { get; set; }
        public decimal Revenue { get; set; }
        public int ProductCount { get; set; }
    }
}