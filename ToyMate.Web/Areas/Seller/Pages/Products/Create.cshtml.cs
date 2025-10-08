using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ToyMate.Web.Services;

namespace ToyMate.Web.Areas.Seller.Pages.Products
{
    [Authorize(Roles = "seller,admin")]
    public class CreateModel : PageModel
    {
        private readonly SellerProductClient _client;
        public CreateModel(SellerProductClient client) => _client = client;

        [BindProperty] public SellerProductForm Input { get; set; } = new();

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();
            var ok = await _client.CreateAsync(Input);
            if (!ok)
            {
                TempData["error"] = "Tạo sản phẩm thất bại.";
                return Page();
            }
            TempData["success"] = "Đã tạo sản phẩm.";
            return Redirect("/Seller/Products");
        }
    }
}
