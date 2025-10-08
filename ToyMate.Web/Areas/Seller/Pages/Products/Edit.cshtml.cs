using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ToyMate.Web.Services;

namespace ToyMate.Web.Areas.Seller.Pages.Products
{
    [Authorize(Roles = "seller,admin")]
    public class EditModel : PageModel
    {
        private readonly SellerProductClient _client;
        public EditModel(SellerProductClient client) => _client = client;

        [BindProperty(SupportsGet = true)] public int Id { get; set; }
        [BindProperty] public SellerProductForm Input { get; set; } = new();

        public async Task<IActionResult> OnGet()
        {
            var f = await _client.GetAsync(Id);
            if (f == null) return NotFound();
            Input = f;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();
            var ok = await _client.UpdateAsync(Id, Input);
            if (!ok)
            {
                TempData["error"] = "Lưu thất bại.";
                return Page();
            }
            TempData["success"] = "Đã lưu.";
            return Redirect("/Seller/Products");
        }
    }
}
