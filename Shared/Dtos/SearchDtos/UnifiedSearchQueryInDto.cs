namespace Shared.Dtos.SearchDtos
{
    public class UnifiedSearchQueryInDto
    {
        public string? Q { get; set; }
        public uint[]? CategoryIds { get; set; }
        public uint[]? ProvinceIds { get; set; }
        public string? Sort { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 24;

        public bool IncludeSellers { get; set; } = true;
        public int SellerPage { get; set; } = 1;
        public int SellerPageSize { get; set; } = 8;
    }
}
