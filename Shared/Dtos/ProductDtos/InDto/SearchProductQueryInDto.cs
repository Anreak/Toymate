using System.ComponentModel.DataAnnotations;

namespace Shared.Dtos.ProductDtos.InDto
{
    public class SearchProductQueryInDto
    {
        public string? Q { get; set; }                         
        public uint[]? CategoryIds { get; set; }              
        public uint[]? ProvinceIds { get; set; }               
        public int Page { get; set; } = 1;                     
        [Range(1, 100)]
        public int PageSize { get; set; } = 24;
        public string? Sort { get; set; }
    }
}
