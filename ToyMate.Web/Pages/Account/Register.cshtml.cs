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

            // MOCK: bỏ qua tạo user ở BE, đăng nhập luôn theo email
            var ok = await _auth.SignInAsync(Input.Email, Input.Password);
            if (!ok)
            {
                TempData["error"] = "Đăng ký thất bại (mock).";
                return Page();
            }

            TempData["success"] = "Đăng ký & đăng nhập thành công!";
            return RedirectToPage("/Index");
        }
    }
}
