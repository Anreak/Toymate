using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ToyMate.Web.Models.Dtos;
using ToyMate.Web.Services;

namespace ToyMate.Web.Pages.Account.Addresses
{
    [Authorize]
    public class EditModel : PageModel
    {
        private readonly AddressClient _client;
        public EditModel(AddressClient client) => _client = client;

        [BindProperty(SupportsGet = true)] public uint Id { get; set; }
        [BindProperty] public UserAddressForm Input { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            var a = await _client.GetAsync(Id);
            if (a == null) { TempData["error"] = "Không tìm thấy địa chỉ."; return RedirectToPage("Index"); }

            Input = new UserAddressForm
            {
                Id = Id,
                AddressLine = a.AddressLine,
                Province = a.Province,
                District = a.District,
                Ward = a.Ward,
                RecipientName = a.RecipientName,
                RecipientPhoneNumber = a.RecipientPhoneNumber,
                IsDefault = a.IsDefault
            };
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (Input.Id == null) return RedirectToPage("Index");

            var ok = await _client.UpdateAsync(Input.Id.Value, Input);
            TempData[ok ? "success" : "error"] = ok ? "Đã cập nhật địa chỉ." : "Cập nhật thất bại.";
            return RedirectToPage("Index");
        }
    }
}
