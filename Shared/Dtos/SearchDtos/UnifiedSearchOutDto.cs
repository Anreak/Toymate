using Shared.Dtos.ProductDtos.OutDto;
using Shared.Dtos.SellerDtos.OutDto;
using Shared.Dtos.FilterDtos;
using Shared.Dtos.Common;

namespace Shared.Dtos.SearchDtos
{
    public class UnifiedSearchOutDto
    {
        public PagedResultDto<ProductCardOutDto> Products { get; set; } = new();
        public PagedResultDto<SellerCardOutDto>? Sellers { get; set; }

        public IEnumerable<CategoryOptionOutDto> AvailableCategories { get; set; } = Enumerable.Empty<CategoryOptionOutDto>();
        public IEnumerable<LocationOptionOutDto> AvailableLocations { get; set; } = Enumerable.Empty<LocationOptionOutDto>();
    }
}
