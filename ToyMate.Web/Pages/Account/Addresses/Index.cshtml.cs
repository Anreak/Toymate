using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ToyMate.Web.Models.Dtos;
using ToyMate.Web.Services;

namespace ToyMate.Web.Pages.Account.Addresses
{
    [Authorize] 
    public class IndexModel : PageModel
    {
        private readonly AddressClient _client;
        public IndexModel(AddressClient client) => _client = client;

        public List<UserAddressDto> Items { get; set; } = new();

        public async Task OnGet()
        {
            Items = await _client.SafeListAsync();
        }

        public async Task<IActionResult> OnPostDeleteAsync(uint id)
        {
            var ok = await _client.DeleteAsync(id);
            TempData[ok ? "success" : "error"] = ok ? "Đã xoá địa chỉ." : "Xoá thất bại.";
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostSetDefaultAsync(uint id)
        {
            var ok = await _client.SetDefaultAsync(id);
            TempData[ok ? "success" : "error"] = ok ? "Đã đặt mặc định." : "Thao tác thất bại.";
            return RedirectToPage();
        }
    }
}
