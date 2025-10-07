using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ToyMate.Web.Models.Dtos;
using ToyMate.Web.Services;

namespace ToyMate.Web.Pages.Catalog
{
    public class IndexModel : PageModel
    {
        private readonly CatalogClient _catalog;
        public IndexModel(CatalogClient catalog) => _catalog = catalog;

        [BindProperty(SupportsGet = true)] public string? Q { get; set; }
        [BindProperty(SupportsGet = true)] public uint? CategoryId { get; set; }

        public List<ProductCardDto> Items { get; set; } = new();
        public List<CategoryDto> Categories { get; set; } = new();

        public async Task OnGet()
        {
            Categories = await _catalog.CategoriesAsync() ?? new();
            Items = await _catalog.SearchAsync() ?? new();

            if (!string.IsNullOrWhiteSpace(Q))
                Items = Items.Where(i => (i.Name ?? "").Contains(Q, StringComparison.OrdinalIgnoreCase)).ToList();

            if (CategoryId.HasValue)
                Items = Items.Where(i => i.CategoryId == CategoryId.Value).ToList();
        }
    }
}
