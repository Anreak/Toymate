using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ToyMate.Web.Pages.Account
{
    public class VerifiedModel : PageModel
    {
        public string? Status { get; set; }
        public string? Msg { get; set; }
        public void OnGet(string? status, string? msg)
        {
            Status = status;
            Msg = msg;
        }
    }
}
