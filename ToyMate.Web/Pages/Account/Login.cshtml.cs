using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ToyMate.Web.Services;

namespace ToyMate.Web.Pages.Account
{
    public class LoginModel : PageModel
    {
        private readonly IAuthService _auth;
        public LoginModel(IAuthService auth) => _auth = auth;

        [BindProperty] public string Email { get; set; } = "";
        [BindProperty] public string Password { get; set; } = "";
        [BindProperty(SupportsGet = true)] public string? ReturnUrl { get; set; }

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
            {
                TempData["error"] = "Vui lòng nhập email và mật khẩu.";
                return Page();
            }

            var ok = await _auth.SignInAsync(Email, Password);
            if (!ok)
            {
                TempData["error"] = "Sai email hoặc mật khẩu.";
                return Page();
            }

            TempData["success"] = "Đăng nhập thành công!";
            if (!string.IsNullOrWhiteSpace(ReturnUrl) && Url.IsLocalUrl(ReturnUrl))
                return Redirect(ReturnUrl);
            return RedirectToPage("/Index");
        }
    }
}
