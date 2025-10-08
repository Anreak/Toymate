using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ToyMate.Web.Models.Dtos;
using ToyMate.Web.Services;

namespace ToyMate.Web.Areas.Seller.Pages.Products
{
    [Authorize(Roles = "seller,admin")]
    public class IndexModel : PageModel
    {
        private readonly SellerProductClient _client;
        public IndexModel(SellerProductClient client) => _client = client;

        public List<ProductCardDto> Products { get; set; } = new();

        public async Task OnGet()
        {
            var list = await _client.ListAsync();
            var result = new List<ProductCardDto>();

            foreach (var p in list)
            {
                var imgs = await _client.ImagesAsync((int)p.Id);
                var first = imgs.FirstOrDefault() ?? "/images/placeholder.jpg";
                result.Add(p with { FirstImageUrl = first }); 
            }

            Products = result;
        }

        public async Task<IActionResult> OnPostDeleteAsync(uint id)
        {
            await _client.DeleteAsync(id);
            TempData["success"] = "Đã xoá sản phẩm.";
            return RedirectToPage();
        }
    }
}
