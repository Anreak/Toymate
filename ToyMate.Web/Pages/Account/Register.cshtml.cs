using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using ToyMate.Web.Services;

namespace ToyMate.Web.Pages.Account
{
    public class RegisterModel : PageModel
    {
        private readonly IAuthService _auth;
        public RegisterModel(IAuthService auth) => _auth = auth;

        public class InputModel
        {
            [Required, Display(Name = "Tên hiển thị")]
            public string UserName { get; set; } = "";

            [Required, EmailAddress, Display(Name = "Email")]
            public string Email { get; set; } = "";

            [Required, MinLength(6), DataType(DataType.Password), Display(Name = "Mật khẩu")]
            public string Password { get; set; } = "";

            [Required, DataType(DataType.Password), Display(Name = "Nhập lại mật khẩu")]
            [Compare(nameof(Password), ErrorMessage = "Mật khẩu nhập lại không khớp.")]
            public string ConfirmPassword { get; set; } = "";
        }

        [BindProperty] public InputModel Input { get; set; } = new();

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            var (ok, msg) = await _auth.RegisterAsync(Input.UserName, Input.Email, Input.Password);
            if (!ok)
            {
                TempData["error"] = string.IsNullOrWhiteSpace(msg) ? "Đăng ký thất bại." : msg;
                return Page();
            }

            TempData["success"] = "Đăng ký thành công! Vui lòng xác minh email rồi đăng nhập.";
            return RedirectToPage("/Account/Login");
        }
    }
}
