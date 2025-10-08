using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ToyMate.Web.Services;

namespace ToyMate.Web.Areas.Seller.Pages.Onboarding
{
    [Authorize] // cần đăng nhập
    public class CreateModel : PageModel
    {
        private readonly SellerClient _seller;
        public CreateModel(SellerClient seller) => _seller = seller;

        [BindProperty] public string ShopName { get; set; } = "";
        [BindProperty] public string? ReceiptEmail { get; set; }
        [BindProperty] public string? Description { get; set; }

        public async Task<IActionResult> OnPostAsync()
        {
            if (string.IsNullOrWhiteSpace(ShopName))
            {
                TempData["error"] = "Vui lòng nhập tên shop";
                return Page();
            }

            var ok = await _seller.CreateShopAsync(ShopName, Description, ReceiptEmail);
            if (!ok)
            {
                TempData["error"] = "Tạo shop thất bại.";
                return Page();
            }

            TempData["success"] = "Đã tạo shop! Bạn có thể quản lý sản phẩm.";
            return Redirect("/Seller/Products");
        }
    }
}
