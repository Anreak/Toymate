using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ToyMate.Web.Services;

namespace ToyMate.Web.Areas.Seller.Pages.Products
{
    [Authorize(Roles = "seller,admin")]
    public class UploadModel : PageModel
    {
        private readonly SellerProductClient _client;
        public UploadModel(SellerProductClient client) => _client = client;

        [BindProperty(SupportsGet = true)] public int Id { get; set; }
        [BindProperty] public IFormFile? File { get; set; }
        public List<string> ExistingUrls { get; set; } = new();

        public async Task<IActionResult> OnGet()
        {
            ExistingUrls = await _client.ImagesAsync(Id);
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (File == null || File.Length == 0)
            {
                TempData["error"] = "Chọn một file ảnh.";
                return await OnGet();
            }

            try
            {
                await _client.UploadImageAsync(Id, File);
                TempData["success"] = "Đã upload ảnh.";
            }
            catch
            {
                TempData["error"] = "Upload thất bại.";
            }
            return RedirectToPage(new { id = Id });
        }
    }
}
