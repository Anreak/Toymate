using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ToyMate.Web.Models.Dtos;
using ToyMate.Web.Services;

namespace ToyMate.Web.Pages.Account.Addresses
{
    [Authorize]
    public class CreateModel : PageModel
    {
        private readonly AddressClient _client;
        public CreateModel(AddressClient client) => _client = client;
        [BindProperty] public UserAddressForm Input { get; set; } = new();

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (string.IsNullOrWhiteSpace(Input.AddressLine) ||
                string.IsNullOrWhiteSpace(Input.Province) ||
                string.IsNullOrWhiteSpace(Input.District) ||
                string.IsNullOrWhiteSpace(Input.Ward))
            {
                TempData["error"] = "Vui lòng nhập đầy đủ địa chỉ.";
                return Page();
            }

            var ok = await _client.CreateAsync(Input);
            TempData[ok ? "success" : "error"] = ok ? "Đã thêm địa chỉ." : "Thêm thất bại.";
            return RedirectToPage("Index");
        }
    }
}
