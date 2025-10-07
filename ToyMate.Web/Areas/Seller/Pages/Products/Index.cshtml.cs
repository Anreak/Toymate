using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ToyMate.Web.Areas.Seller.Pages.Products
{
    [Authorize(Roles = "seller,admin")]
    public class IndexModel : PageModel
    {
        public void OnGet() { }
    }
}
