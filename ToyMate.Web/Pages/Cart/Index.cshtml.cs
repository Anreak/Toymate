using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ToyMate.Web.Models.Dtos;
using ToyMate.Web.Services;

namespace ToyMate.Web.Pages.Cart
{
    public class IndexModel : PageModel
    {
        private readonly ISessionCartService _cartSvc;
        public IndexModel(ISessionCartService cartSvc) => _cartSvc = cartSvc;

        public CartDto Cart { get; set; } = new(0, new List<CartItemDto>(), 0);

        public void OnGet()
        {
            Cart = _cartSvc.Get();
        }

        // POST /Cart?handler=Add
        public IActionResult OnPostAdd(uint productId, int qty = 1)
        {
            // ở UI tối thiểu ta chưa gọi API chi tiết -> dùng placeholder
            _cartSvc.Add(productId, $"SP #{productId}", "/images/placeholder.jpg", 0m, qty);
            TempData["success"] = "Đã thêm vào giỏ.";
            return RedirectToPage();
        }

        // POST /Cart?handler=Update
        public IActionResult OnPostUpdate(uint itemId, int qty)
        {
            _cartSvc.Update(itemId, qty);
            return RedirectToPage();
        }

        // POST /Cart?handler=Remove
        public IActionResult OnPostRemove(uint itemId)
        {
            _cartSvc.Remove(itemId);
            return RedirectToPage();
        }
    }
}
