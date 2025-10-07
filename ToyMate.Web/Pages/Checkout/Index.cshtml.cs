using Microsoft.AspNetCore.Mvc.RazorPages;
using ToyMate.Web.Services;

namespace ToyMate.Web.Pages.Checkout
{
    public class IndexModel : PageModel
    {
        private readonly ISessionCartService _cart;
        public decimal Subtotal { get; set; }
        public IndexModel(ISessionCartService cart) => _cart = cart;

        public void OnGet() => Subtotal = _cart.Get().Subtotal;

        public void OnPostPlaceOrder()
        {
            _cart.Clear();
        }
    }
}
