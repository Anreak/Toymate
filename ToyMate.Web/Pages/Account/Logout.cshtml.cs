using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ToyMate.Web.Services;

namespace ToyMate.Web.Pages.Account
{
    public class LogoutModel : PageModel
    {
        private readonly IAuthService _auth;
        public LogoutModel(IAuthService auth) => _auth = auth;

        public async Task<IActionResult> OnGet()
        {
            await _auth.SignOutAsync();
            TempData["success"] = "Đã đăng xuất.";
            return RedirectToPage("/Index");
        }
    }
}
