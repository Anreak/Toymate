using Shared.Dtos.ProductDtos.OutDto;

namespace Shared.Dtos.ProductDtos.OutDto
{
    public class BestProductOutDto : ProductCardOutDto
    {
        public int SoldQuantity { get; set; }
        public decimal Revenue { get; set; }
    }
}